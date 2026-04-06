using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Contracts.Define;
using Vcd.Contracts.Recipe;
using Vcd.Hmi.Wpf.Services;
using Vcd.Motion.SpiiPlus;

namespace Vcd.Hmi.Wpf.Views.Teach;

public enum TeachUnitKind
{
  Uvw,
  Chamber,
}

public partial class TeachViewModel : ObservableObject
{
  private readonly IDialogService _dialogs;
  private readonly IMotionCommands _motion;
  private readonly ActiveRecipeService _activeRecipe;
  private readonly DispatcherTimer _refreshTimer;

  private TeachUnitKind _selectedUnit = TeachUnitKind.Uvw;
  private double _jogVelocity = 10;
  private double _incMoveDistance = 1;
  private double _incMoveVelocity = 50;
  private MotionAxisDescriptor _selectedJogAxis = null!;
  private bool _refreshing;
  private bool _monitoringStarted;

  public TeachViewModel()
  {
    _dialogs = App.Dialogs;
    _motion = App.MotionCommands;
    _activeRecipe = App.ActiveRecipe;
    _selectedJogAxis = EqpDefine.UvwAxes[0];

    _activeRecipe.AppliedRecipeChanged += (_, _) => RebuildTeachingGrid();

    _refreshTimer = new DispatcherTimer
    {
      Interval = TimeSpan.FromMilliseconds(500),
    };
    _refreshTimer.Tick += OnRefreshTick;
    RebuildUnitContent();
    _refreshTimer.Start();
  }

  public ObservableCollection<TeachMotorStatusRow> MotorStatuses { get; } = new();

  public ObservableCollection<TeachPositionRow> TeachingPositions { get; } = new();

  public ObservableCollection<MotionAxisDescriptor> JogAxisOptions { get; } = new();

  public TeachUnitKind SelectedUnit
  {
    get => _selectedUnit;
    set
    {
      if (!SetProperty(ref _selectedUnit, value))
        return;
      OnPropertyChanged(nameof(IsUvwSelected));
      OnPropertyChanged(nameof(IsChamberSelected));
      RebuildUnitContent();
    }
  }

  public bool IsUvwSelected
  {
    get => SelectedUnit == TeachUnitKind.Uvw;
    set
    {
      if (value)
        SelectedUnit = TeachUnitKind.Uvw;
    }
  }

  public bool IsChamberSelected
  {
    get => SelectedUnit == TeachUnitKind.Chamber;
    set
    {
      if (value)
        SelectedUnit = TeachUnitKind.Chamber;
    }
  }

  public double JogVelocity
  {
    get => _jogVelocity;
    set => SetProperty(ref _jogVelocity, value);
  }

  public double IncMoveDistance
  {
    get => _incMoveDistance;
    set => SetProperty(ref _incMoveDistance, value);
  }

  public double IncMoveVelocity
  {
    get => _incMoveVelocity;
    set => SetProperty(ref _incMoveVelocity, value);
  }

  public MotionAxisDescriptor SelectedJogAxis
  {
    get => _selectedJogAxis;
    set
    {
      if (!SetProperty(ref _selectedJogAxis, value))
        return;
      OnPropertyChanged(nameof(JogAxisBufferIndex));
      RebuildTeachingGrid();
    }
  }

  public int JogAxisBufferIndex => SelectedJogAxis.AxisBufferIndex;

  private void RebuildUnitContent()
  {
    MotorStatuses.Clear();
    JogAxisOptions.Clear();

    IReadOnlyList<MotionAxisDescriptor> axes =
        SelectedUnit == TeachUnitKind.Uvw ? EqpDefine.UvwAxes : EqpDefine.ChamberAxes;

    foreach (MotionAxisDescriptor d in axes)
    {
      JogAxisOptions.Add(d);
      MotorStatuses.Add(new TeachMotorStatusRow(ToAxisLabel(d), d.AxisBufferIndex));
    }

    SelectedJogAxis = axes[0];
    RebuildTeachingGrid();
  }

  private void RebuildTeachingGrid()
  {
    TeachingPositions.Clear();
    EquipmentRecipeDocument? applied = _activeRecipe.AppliedDocument;
    if (applied is null)
      return;

    MotorAxisRecipeEntry? axisEntry = applied.Motor.Axes.FirstOrDefault(
        a => a.AxisBufferIndex == SelectedJogAxis.AxisBufferIndex);
    if (axisEntry is null)
      return;

    string axisLabel = ToAxisLabel(SelectedJogAxis);
    foreach (MotorPositionEntry p in axisEntry.Positions)
    {
      TeachingPositions.Add(
          new TeachPositionRow(
              axisLabel,
              SelectedJogAxis.AxisBufferIndex,
              p.PositionName,
              p.TargetPosition,
              p.Velocity,
              p.Accel,
              p.Decel,
              p.Jerk));
    }
  }

  private static string ToAxisLabel(MotionAxisDescriptor d) =>
      d.AxisBufferIndex switch
      {
        EqpDefine.Axis_LowerChamberZ => "Chamber Z1",
        EqpDefine.Axis_UpperChamberZ => "Chamber Z2",
        EqpDefine.Axis_StageU => "Stage U",
        EqpDefine.Axis_StageV => "Stage V",
        EqpDefine.Axis_StageW => "Stage W",
        _ => d.MotionName,
      };

  private async void OnRefreshTick(object? sender, EventArgs e)
  {
    if (_refreshing)
      return;
    _refreshing = true;
    try
    {
      if (!App.Motion.IsConnected)
      {
        _monitoringStarted = false;
        return;
      }

      if (!_monitoringStarted)
      {
        await App.Motion.SetMonitoringAsync(true).ConfigureAwait(true);
        _monitoringStarted = true;
      }

      foreach (TeachMotorStatusRow m in MotorStatuses)
      {
        AxisMonitorState st = await App.Motion.ReadAxisMonitorStateAsync(m.AxisBufferIndex).ConfigureAwait(true);
        m.Home = st.AtHome;
        m.IsMoving = st.IsMoving;
        m.Fault = st.Fault;
        m.PlusLimit = st.PlusLimit;
        m.MinusLimit = st.MinusLimit;
      }

      foreach (IGrouping<int, TeachPositionRow> g in TeachingPositions.GroupBy(r => r.AxisBufferIndex))
      {
        double pos = await App.Motion.ReadAxisPositionAsync(g.Key).ConfigureAwait(true);
        string s = pos.ToString("F3", CultureInfo.InvariantCulture);
        foreach (TeachPositionRow r in g)
          r.FeedbackText = s;
      }
    }
    catch
    {
      // Polling must not break the UI timer.
    }
    finally
    {
      _refreshing = false;
    }
  }

  private async Task EnsureMotionConnectedAsync()
  {
    if (App.Motion.IsConnected)
      return;
    await App.Motion.ConnectAsync().ConfigureAwait(true);
    await App.Motion.SetMonitoringAsync(true).ConfigureAwait(true);
    _monitoringStarted = true;
  }

  [RelayCommand]
  private async Task MotorEnableOnAsync(TeachMotorStatusRow? row)
  {
    if (row is null)
      return;
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion.EnableAxisAsync(row.AxisBufferIndex).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task MotorEnableOffAsync(TeachMotorStatusRow? row)
  {
    if (row is null)
      return;
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion.DisableAxisAsync(row.AxisBufferIndex).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task MotorFaultClearAsync(TeachMotorStatusRow? row)
  {
    if (row is null)
      return;
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion.FaultClearAsync(row.AxisBufferIndex).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogPositivePressAsync()
  {
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion
          .JogPressAsync(JogAxisBufferIndex, JogVelocity, JogDirection.Plus)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogPositiveReleaseAsync()
  {
    try
    {
      await _motion.JogReleaseAsync(JogAxisBufferIndex, JogDirection.Plus).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogNegativePressAsync()
  {
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion
          .JogPressAsync(JogAxisBufferIndex, JogVelocity, JogDirection.Minus)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogNegativeReleaseAsync()
  {
    try
    {
      await _motion.JogReleaseAsync(JogAxisBufferIndex, JogDirection.Minus).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task IncMoveAsync()
  {
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion
          .MoveIncrementalAsync(JogAxisBufferIndex, IncMoveDistance, IncMoveVelocity)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task StopMotionAsync()
  {
    try
    {
      if (!App.Motion.IsConnected)
        return;
      await _motion.StopAxisAsync(JogAxisBufferIndex).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task TeachMoveAsync(TeachPositionRow? row)
  {
    if (row is null)
      return;
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      var profile = new AbsoluteMoveProfile(row.Speed, row.Accel, row.Decel, row.Jerk);
      await _motion
          .MoveAbsoluteAsync(row.AxisBufferIndex, row.CommandValue, profile)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private void ReloadTeachingFromApplied()
  {
    RebuildTeachingGrid();
    _dialogs.ShowInformation("Teach", "티칭 표를 적용 중인 레시피 기준으로 다시 불러왔습니다.");
  }

  [RelayCommand]
  private void SaveTeachingToAppliedRecipe()
  {
    if (_activeRecipe.AppliedDocument is null)
    {
      _dialogs.ShowInformation("Teach", "먼저 Recipe 탭에서 레시피를 적용하세요.");
      return;
    }

    if (_activeRecipe.AppliedFilePath is null)
    {
      _dialogs.ShowInformation(
          "Teach",
          "적용된 레시피에 파일 경로가 없습니다. Recipe 탭에서 저장된 파일을 적용하세요.");
      return;
    }

    try
    {
      List<MotorPositionEntry> list = TeachingPositions
          .Select(
              r => new MotorPositionEntry
              {
                PositionName = r.PositionLabel,
                TargetPosition = r.CommandValue,
                Velocity = r.Speed,
                Accel = r.Accel,
                Decel = r.Decel,
                Jerk = r.Jerk,
              })
          .ToList();

      _activeRecipe.UpdateAppliedMotorAxisPositions(SelectedJogAxis.AxisBufferIndex, list);
      _activeRecipe.SaveAppliedToDisk();
      _dialogs.ShowInformation("Teach", "적용 레시피 파일에 저장했습니다.");
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }
}

public sealed class TeachMotorStatusRow : ObservableObject
{
  public TeachMotorStatusRow(string axisName, int axisBufferIndex)
  {
    AxisName = axisName;
    AxisBufferIndex = axisBufferIndex;
  }

  public string AxisName { get; }

  public int AxisBufferIndex { get; }

  private bool _home;

  private bool _isMoving;

  private bool _fault;

  private bool _plusLimit;

  private bool _minusLimit;

  public bool Home
  {
    get => _home;
    set => SetProperty(ref _home, value);
  }

  public bool IsMoving
  {
    get => _isMoving;
    set => SetProperty(ref _isMoving, value);
  }

  public bool Fault
  {
    get => _fault;
    set => SetProperty(ref _fault, value);
  }

  public bool PlusLimit
  {
    get => _plusLimit;
    set => SetProperty(ref _plusLimit, value);
  }

  public bool MinusLimit
  {
    get => _minusLimit;
    set => SetProperty(ref _minusLimit, value);
  }
}

public sealed class TeachPositionRow : ObservableObject
{
  public TeachPositionRow(
      string axisName,
      int axisBufferIndex,
      string positionLabel,
      double commandValue,
      double speed,
      double accel,
      double decel,
      double jerk)
  {
    AxisName = axisName;
    AxisBufferIndex = axisBufferIndex;
    _positionLabel = positionLabel;
    _commandValue = commandValue;
    _speed = speed;
    _accel = accel;
    _decel = decel;
    _jerk = jerk;
    _feedbackText = commandValue.ToString("F3", CultureInfo.InvariantCulture);
  }

  public string AxisName { get; }

  public int AxisBufferIndex { get; }

  private string _positionLabel;

  public string PositionLabel
  {
    get => _positionLabel;
    set => SetProperty(ref _positionLabel, value);
  }

  private double _commandValue;

  private string _feedbackText;

  private double _speed;

  private double _accel;

  private double _decel;

  private double _jerk;

  public double CommandValue
  {
    get => _commandValue;
    set => SetProperty(ref _commandValue, value);
  }

  public string FeedbackText
  {
    get => _feedbackText;
    set => SetProperty(ref _feedbackText, value);
  }

  public double Speed
  {
    get => _speed;
    set => SetProperty(ref _speed, value);
  }

  public double Accel
  {
    get => _accel;
    set => SetProperty(ref _accel, value);
  }

  public double Decel
  {
    get => _decel;
    set => SetProperty(ref _decel, value);
  }

  public double Jerk
  {
    get => _jerk;
    set => SetProperty(ref _jerk, value);
  }
}
