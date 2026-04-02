using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Hmi.Wpf.Services;

namespace Vcd.Hmi.Wpf.Views.Recipe;

public partial class RecipeViewModel : ObservableObject
{
  #region Variable

  private readonly IDialogService _dialogs;
  private readonly string _recipeRoot;

  private string? _selectedFile;
  private string _statusMessage = "No Recipe";

  #endregion

  public RecipeViewModel()
  {
    _dialogs = App.Dialogs;
    _recipeRoot = App.Paths.RecipeRoot;
    Files = new ObservableCollection<string>();
    InitRecipeList();
  }

  #region Construction / initialization

  private void InitRecipeList()
  {
    RefreshListCore();
  }

  private void RefreshListCore()
  {
    Files.Clear();
    if (!Directory.Exists(_recipeRoot))
    {
      StatusMessage = "No Recipe (folder missing)";
      return;
    }

    foreach (string path in Directory.GetFiles(_recipeRoot, "*.json").OrderBy(Path.GetFileName))
      Files.Add(path);

    StatusMessage = Files.Count == 0 ? "No Recipe" : $"{Files.Count} file(s)";
  }

  #endregion

  public ObservableCollection<string> Files { get; }

  public string? SelectedFile
  {
    get { return _selectedFile; }
    set { SetProperty(ref _selectedFile, value); }
  }

  public string StatusMessage
  {
    get { return _statusMessage; }
    set { SetProperty(ref _statusMessage, value); }
  }

  #region Commands

  [RelayCommand]
  private void Refresh()
  {
    RefreshListCore();
  }

  [RelayCommand]
  private void ApplySelected()
  {
    if (SelectedFile is null)
    {
      _dialogs.ShowInformation("Recipe", "Select a recipe file.");
      return;
    }

    StatusMessage = $"Applied: {Path.GetFileName(SelectedFile)}";
    App.ActiveRecipeId = Math.Abs(
        SelectedFile.GetHashCode(StringComparison.OrdinalIgnoreCase));
    _dialogs.ShowInformation("Recipe", StatusMessage);
  }

  [RelayCommand]
  private void CopySelected()
  {
    if (SelectedFile is null || !File.Exists(SelectedFile))
      return;

    string dir = Path.GetDirectoryName(SelectedFile) ?? _recipeRoot;
    string name = Path.GetFileNameWithoutExtension(SelectedFile) + "_Copy.json";
    string target = Path.Combine(dir, name);
    int n = 1;
    while (File.Exists(target))
      target = Path.Combine(dir, $"{Path.GetFileNameWithoutExtension(SelectedFile)}_Copy{n++}.json");

    File.Copy(SelectedFile, target);
    RefreshListCore();
    _dialogs.ShowInformation("Recipe", $"Copied to {Path.GetFileName(target)}");
  }

  [RelayCommand]
  private void DeleteSelected()
  {
    if (SelectedFile is null || !File.Exists(SelectedFile))
      return;

    if (!_dialogs.Confirm("Recipe", $"Delete {Path.GetFileName(SelectedFile)}?"))
      return;

    File.Delete(SelectedFile);
    SelectedFile = null;
    RefreshListCore();
  }

  [RelayCommand]
  private void SaveAs()
  {
    _dialogs.ShowInformation(
        "Recipe",
        "Use external editor or future save dialog; path: " + _recipeRoot);
  }

  [RelayCommand]
  private void OpenFolder()
  {
    Directory.CreateDirectory(_recipeRoot);
    System.Diagnostics.Process.Start(
        new System.Diagnostics.ProcessStartInfo
        {
          FileName = _recipeRoot,
          UseShellExecute = true,
        });
  }

  #endregion
}
