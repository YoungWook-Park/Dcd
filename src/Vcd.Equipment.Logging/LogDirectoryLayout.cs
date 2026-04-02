namespace Vcd.Equipment.Logging;

/// <summary>Resolves `{RecipeRoot}/{logsSubfolder}` per SPEC_Logging_Csv.</summary>
public static class LogDirectoryLayout
{
  public static string Resolve(string recipeRoot, string logsSubfolder = "Logs") =>
      Path.Combine(recipeRoot, logsSubfolder);
}
