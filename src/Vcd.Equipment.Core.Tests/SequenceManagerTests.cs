using Vcd.Contracts.Define;
using Vcd.Equipment.Core.Sequence;

namespace Vcd.Equipment.Core.Tests;

public class SequenceManagerTests
{
  private sealed class StubEnvironment : ISequenceEnvironment
  {
    public required bool LinkOk { get; init; }

    public required EquipmentSnapshot Snapshot { get; init; }

    public bool IsPlcConnected => LinkOk;

    public EquipmentSnapshot GetEquipmentSnapshot() => Snapshot;
  }

  private static EquipmentSnapshot PreflightOkSnapshot() =>
      new(
          EStopOk: true,
          DoorClosed: true,
          AirSupplyOk: true,
          VacPumpRunning: false,
          LowStageVacSensor: true,
          HighStageVacSensor: true,
          LowerAtBond: false,
          UpperAtBond: false,
          LowerAtReady: true,
          UpperAtReady: true,
          AtAtmospheric: true,
          VentValveOpen: false,
          ChamberPressure_kPa_x100: 10_000,
          UpperChamberZ_mm: null,
          LowerChamberZ_mm: null);

  [Fact]
  public async Task AutoMain_runs_preflight_then_semi_ref()
  {
    string seqRoot = Path.Combine(
        FindRepoRoot(),
        "sequences");
    if (!Directory.Exists(seqRoot))
      seqRoot = WriteEmbeddedSequencesToTemp();

    SequenceDefinitionStore store = SequenceDefinitionStore.LoadDirectory(seqRoot);
    SequenceStepRegistry registry = SequenceComposition.CreateDefaultStepRegistry();
    var manager = new SequenceManager(store, registry);

    var env = new StubEnvironment
    {
      LinkOk = true,
      Snapshot = PreflightOkSnapshot(),
    };

    SequenceRunResult result = await manager.RunAsync(
        SequenceDef.AutoMain,
        new DefaultModelFlowDescriptor(),
        env,
        new NullCycleLog(),
        CancellationToken.None);

    Assert.True(result.IsSuccess);
  }

  [Fact]
  public async Task Preflight_fails_when_plc_offline()
  {
    string seqRoot = Path.Combine(FindRepoRoot(), "sequences");
    if (!Directory.Exists(seqRoot))
      seqRoot = WriteEmbeddedSequencesToTemp();

    var store = SequenceDefinitionStore.LoadDirectory(seqRoot);
    var registry = SequenceComposition.CreateDefaultStepRegistry();
    var manager = new SequenceManager(store, registry);

    var env = new StubEnvironment
    {
      LinkOk = false,
      Snapshot = PreflightOkSnapshot(),
    };

    SequenceRunResult result = await manager.RunAsync(
        SequenceDef.AutoMain,
        new DefaultModelFlowDescriptor(),
        env,
        new NullCycleLog(),
        CancellationToken.None);

    Assert.False(result.IsSuccess);
    Assert.Equal(SequenceDef.Step_PreFlightChecks, result.FailedStepId);
  }

  [Fact]
  public async Task Preflight_fails_when_stage_vacuum_missing()
  {
    string seqRoot = Path.Combine(FindRepoRoot(), "sequences");
    if (!Directory.Exists(seqRoot))
      seqRoot = WriteEmbeddedSequencesToTemp();

    var store = SequenceDefinitionStore.LoadDirectory(seqRoot);
    var registry = SequenceComposition.CreateDefaultStepRegistry();
    var manager = new SequenceManager(store, registry);

    EquipmentSnapshot snap = PreflightOkSnapshot() with
    {
      LowStageVacSensor = false,
    };

    var env = new StubEnvironment { LinkOk = true, Snapshot = snap };

    SequenceRunResult result = await manager.RunAsync(
        SequenceDef.AutoMain,
        new DefaultModelFlowDescriptor(),
        env,
        new NullCycleLog(),
        CancellationToken.None);

    Assert.False(result.IsSuccess);
    Assert.Equal(SequenceDef.Step_PreFlightChecks, result.FailedStepId);
  }

  [Fact]
  public async Task Circular_ref_returns_failure()
  {
    string dir = Path.Combine(Path.GetTempPath(), "vcd_seq_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    try
    {
      File.WriteAllText(
          Path.Combine(dir, "A.json"),
          """
          {"id":"LoopA","root":{"type":"ref","id":"LoopB"}}
          """);
      File.WriteAllText(
          Path.Combine(dir, "B.json"),
          """
          {"id":"LoopB","root":{"type":"ref","id":"LoopA"}}
          """);

      var store = SequenceDefinitionStore.LoadDirectory(dir);
      var registry = SequenceComposition.CreateDefaultStepRegistry();
      var executor = new SequenceGraphExecutor(store, registry);
      var ctx = new SequenceContext(
          new Dictionary<string, object?>(),
          CancellationToken.None,
          new DefaultModelFlowDescriptor(),
          new StubEnvironment { LinkOk = true, Snapshot = PreflightOkSnapshot() },
          new NullCycleLog());

      SequenceRunResult r = await executor.ExecuteDefinitionAsync("LoopA", ctx);

      Assert.False(r.IsSuccess);
      Assert.Contains("Circular", r.ErrorMessage ?? "", StringComparison.OrdinalIgnoreCase);
    }
    finally
    {
      try
      {
        Directory.Delete(dir, true);
      }
      catch
      {
        // ignore
      }
    }
  }

  private static string FindRepoRoot()
  {
    string? dir = AppContext.BaseDirectory;
    for (int i = 0; i < 8 && dir is not null; i++)
    {
      string candidate = Path.Combine(dir, "sequences");
      if (Directory.Exists(candidate))
        return dir;
      dir = Directory.GetParent(dir)?.FullName;
    }

    return AppContext.BaseDirectory;
  }

  private static string WriteEmbeddedSequencesToTemp()
  {
    string dir = Path.Combine(Path.GetTempPath(), "vcd_seq_embed_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(Path.Combine(dir, "auto"));
    Directory.CreateDirectory(Path.Combine(dir, "semi"));
    string mainJson =
        $@"{{
  ""id"": ""{SequenceDef.AutoMain}"",
  ""root"": {{
    ""type"": ""sequence"",
    ""children"": [
      {{ ""type"": ""step"", ""id"": ""{SequenceDef.Step_PreFlightChecks}"" }},
      {{ ""type"": ""ref"", ""id"": ""{SequenceDef.Semi_LoadAndBond}"" }}
    ]
  }}
}}";
    File.WriteAllText(Path.Combine(dir, "auto", "Main.json"), mainJson);

    string semiJson =
        $@"{{
  ""id"": ""{SequenceDef.Semi_LoadAndBond}"",
  ""root"": {{
    ""type"": ""sequence"",
    ""children"": [
      {{ ""type"": ""step"", ""id"": ""{SequenceDef.Step_NoOp}"" }}
    ]
  }}
}}";
    File.WriteAllText(Path.Combine(dir, "semi", "Semi.json"), semiJson);
    return dir;
  }
}
