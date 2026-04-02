namespace Vcd.Contracts.Configuration;

/// <summary>Recipe and log paths (see ROADMAP Phase 0).</summary>
public sealed class EquipmentPathsOptions
{
  public const string SectionName = "EquipmentPaths";

  /// <summary>Root folder for recipe JSON (default per PRD).</summary>
  public string RecipeRoot { get; set; } = @"D:\VCD_Recipe";

  /// <summary>Subfolder under app base for CSV logs (joined at runtime).</summary>
  public string LogsSubfolder { get; set; } = "Logs";
}
