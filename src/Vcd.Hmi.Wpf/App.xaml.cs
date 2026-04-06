using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Vcd.Contracts.Configuration;
using Vcd.Equipment.Core.Sequence;
using Vcd.Equipment.History;
using Vcd.Equipment.Logging;
using Vcd.Hmi.Wpf.Services;
using Vcd.Motion.SpiiPlus;

namespace Vcd.Hmi.Wpf;

public partial class App : System.Windows.Application
{
  public static EquipmentPathsOptions Paths { get; private set; } = new();

  public static PlcEndpointOptions Plc { get; private set; } = new();

  public static MotionUiOptions MotionUi { get; private set; } = new();

  public static LoggingOptions Logging { get; private set; } = new();

  public static HistoryOptions History { get; private set; } = new();

  public static string HistoryFileHint { get; private set; } = "";

  public static HistorySamplingService? HistorySampler { get; private set; }

  /// <summary>Last applied recipe id for history samples (stub hash from path).</summary>
  public static int? ActiveRecipeId { get; set; }

  public static CsvLogWriter? CsvLog { get; private set; }

  public static HmiPlcService PlcRuntime { get; private set; } = null!;

  public static SequenceHostController Sequence { get; private set; } = null!;

  public static IMotionGateway Motion { get; private set; } = null!;

  /// <summary>Domain motion API (buffer contract); uses <see cref="Motion"/> for transport.</summary>
  public static IMotionCommands MotionCommands { get; private set; } = null!;

  public static IDialogService Dialogs { get; } = new MessageBoxDialogService();

  public static ActiveRecipeService ActiveRecipe { get; private set; } = null!;

  public static string ResolveLogDirectory() =>
      LogDirectoryLayout.Resolve(Paths.RecipeRoot, Paths.LogsSubfolder);

  protected override void OnStartup(StartupEventArgs e)
  {
    string basePath = AppContext.BaseDirectory;
    IConfigurationRoot config = new ConfigurationBuilder()
        .SetBasePath(basePath)
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .Build();

    Paths = config.GetSection(EquipmentPathsOptions.SectionName)
            .Get<EquipmentPathsOptions>() ?? new EquipmentPathsOptions();
    Plc = config.GetSection(PlcEndpointOptions.SectionName)
          .Get<PlcEndpointOptions>() ?? new PlcEndpointOptions();
    MotionUi = config.GetSection(MotionUiOptions.SectionName)
               .Get<MotionUiOptions>() ?? new MotionUiOptions();
    Logging = config.GetSection(LoggingOptions.SectionName)
              .Get<LoggingOptions>() ?? new LoggingOptions();
    History = config.GetSection(HistoryOptions.SectionName)
              .Get<HistoryOptions>() ?? new HistoryOptions();
    HistoryFileHint = string.IsNullOrWhiteSpace(History.FileSamplePath)
        ? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Vcd",
            "history_samples.jsonl")
        : History.FileSamplePath!;

    string logDir = ResolveLogDirectory();
    Directory.CreateDirectory(logDir);
    LogRetentionCleanup.Run(logDir, Logging.LogRetentionDays);
    CsvLog = new CsvLogWriter(logDir);
    CsvLog.Write(CsvLogLevel.Information, nameof(App), "Application started.");

    var motionOptions = new MotionOptions
    {
      ConnectTimeout = TimeSpan.FromMilliseconds(MotionUi.ConnectTimeoutMs),
      DefaultJobTimeout = TimeSpan.FromMilliseconds(MotionUi.JobTimeoutMs),
    };
    Motion = MotionUi.UseSpiiPlusSimulator
        ? new SpiiPlusMotionGateway(motionOptions)
        : new StubMotionGateway(motionOptions);
    MotionCommands = new MotionCommands(Motion);

    ActiveRecipe = new ActiveRecipeService();

    PlcRuntime = new HmiPlcService(TimeSpan.FromMilliseconds(Plc.PollIntervalMs));

    string seqDir = Path.Combine(basePath, "sequences");
    if (!Directory.Exists(seqDir))
      Directory.CreateDirectory(seqDir);

    SequenceDefinitionStore store = SequenceDefinitionStore.LoadDirectory(seqDir);
    ICycleLog cycleLog = CsvLog is null
        ? new NullCycleLog()
        : new CsvCycleLogAdapter(CsvLog);
    var seqEnv = new WpfSequenceEnvironment(
        PlcRuntime,
        () => PlcRuntime.IsPollingEnabled && Plc.UseSimulator);
    Sequence = new SequenceHostController(
        store,
        seqEnv,
        cycleLog,
        SequenceComposition.CreateDefaultStepRegistry());

    base.OnStartup(e);
  }

  protected override void OnExit(ExitEventArgs e)
  {
    Sequence?.RequestStop();
    if (HistorySampler is not null)
      HistorySampler.DisposeAsync().AsTask().GetAwaiter().GetResult();
    HistorySampler = null;
    PlcRuntime?.Dispose();
    Motion?.DisposeAsync().AsTask().GetAwaiter().GetResult();
    CsvLog?.Dispose();
    CsvLog = null;
    base.OnExit(e);
  }
}
