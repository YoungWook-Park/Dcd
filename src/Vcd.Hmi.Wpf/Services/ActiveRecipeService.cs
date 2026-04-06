using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Vcd.Contracts.Recipe;

namespace Vcd.Hmi.Wpf.Services;

/// <summary>Runtime-applied recipe snapshot (Teach, sequences, etc.).</summary>
public sealed class ActiveRecipeService : ObservableObject
{
  private EquipmentRecipeDocument? _applied;

  private string? _appliedFilePath;

  public EquipmentRecipeDocument? AppliedDocument
  {
    get => _applied;
    private set => SetProperty(ref _applied, value);
  }

  public string? AppliedFilePath
  {
    get => _appliedFilePath;
    private set => SetProperty(ref _appliedFilePath, value);
  }

  public event EventHandler? AppliedRecipeChanged;

  public void Apply(EquipmentRecipeDocument document, string? sourceFilePath)
  {
    AppliedDocument = RecipeSerializer.Clone(document);
    AppliedFilePath = sourceFilePath;
    if (sourceFilePath is not null)
      App.ActiveRecipeId = Math.Abs(sourceFilePath.GetHashCode(StringComparison.OrdinalIgnoreCase));
    else
      App.ActiveRecipeId = null;
    AppliedRecipeChanged?.Invoke(this, EventArgs.Empty);
  }

  public void Clear()
  {
    AppliedDocument = null;
    AppliedFilePath = null;
    App.ActiveRecipeId = null;
    AppliedRecipeChanged?.Invoke(this, EventArgs.Empty);
  }

  /// <summary>Persists <see cref="AppliedDocument"/> to <see cref="AppliedFilePath"/>.</summary>
  public void SaveAppliedToDisk()
  {
    if (AppliedDocument is null || AppliedFilePath is null)
      throw new InvalidOperationException("No applied recipe or file path.");
    string json = RecipeSerializer.Serialize(AppliedDocument);
    string? dir = Path.GetDirectoryName(AppliedFilePath);
    if (!string.IsNullOrEmpty(dir))
      Directory.CreateDirectory(dir);
    File.WriteAllText(AppliedFilePath, json);
  }

  /// <summary>Updates applied document motor positions for one axis (e.g. from Teach) and optionally saves.</summary>
  public void UpdateAppliedMotorAxisPositions(int axisBufferIndex, IReadOnlyList<MotorPositionEntry> positions)
  {
    if (AppliedDocument is null)
      return;
    MotorAxisRecipeEntry? axis = AppliedDocument.Motor.Axes.FirstOrDefault(
        a => a.AxisBufferIndex == axisBufferIndex);
    if (axis is null)
      return;
    axis.Positions.Clear();
    foreach (MotorPositionEntry p in positions)
      axis.Positions.Add(ClonePosition(p));
    OnPropertyChanged(nameof(AppliedDocument));
    AppliedRecipeChanged?.Invoke(this, EventArgs.Empty);
  }

  private static MotorPositionEntry ClonePosition(MotorPositionEntry p) =>
      new()
      {
        PositionName = p.PositionName,
        TargetPosition = p.TargetPosition,
        Velocity = p.Velocity,
        Accel = p.Accel,
        Decel = p.Decel,
        Jerk = p.Jerk,
      };
}
