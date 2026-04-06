using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Contracts.Recipe;
using Vcd.Hmi.Wpf.Services;

namespace Vcd.Hmi.Wpf.Views.Recipe;

public sealed class RecipeFileItem
{
  public required string FullPath { get; init; }

  public string DisplayName => Path.GetFileName(FullPath);
}

public partial class RecipeViewModel : ObservableObject
{
  private readonly IDialogService _dialogs;
  private readonly string _recipeRoot;
  private readonly ActiveRecipeService _activeRecipe;

  private RecipeFileItem? _selectedFile;
  private EquipmentRecipeDocument? _workingDocument;
  private MotorAxisRecipeEntry? _selectedMotorAxis;
  private string? _workingFilePath;
  private bool _isDirty;
  private MotorPositionEntry? _selectedMotorPosition;

  public RecipeViewModel()
  {
    _dialogs = App.Dialogs;
    _recipeRoot = App.Paths.RecipeRoot;
    _activeRecipe = App.ActiveRecipe;
    Files = new ObservableCollection<RecipeFileItem>();
    RefreshListCore();
    if (Files.Count > 0)
    {
      SelectedFile = Files[0];
      LoadFromPath(Files[0].FullPath);
    }
    else
    {
      WorkingDocument = RecipeDocumentFactory.CreateNew();
      WorkingFilePath = null;
      IsDirty = false;
      SelectedMotorAxis = WorkingDocument.Motor.Axes.FirstOrDefault();
      StatusMessage = "New recipe — save to create a file.";
    }
  }

  public ObservableCollection<RecipeFileItem> Files { get; }

  public RecipeFileItem? SelectedFile
  {
    get => _selectedFile;
    set
    {
      if (!SetProperty(ref _selectedFile, value))
        return;
      if (value is not null && File.Exists(value.FullPath))
        TryLoadFromPath(value.FullPath);
    }
  }

  public EquipmentRecipeDocument? WorkingDocument
  {
    get => _workingDocument;
    private set
    {
      if (!SetProperty(ref _workingDocument, value))
        return;
      OnPropertyChanged(nameof(SkipDelamination));
    }
  }

  public bool SkipDelamination
  {
    get => WorkingDocument?.Sequence.SkipDelamination ?? false;
    set
    {
      if (WorkingDocument is null || WorkingDocument.Sequence.SkipDelamination == value)
        return;
      WorkingDocument.Sequence.SkipDelamination = value;
      OnPropertyChanged();
      IsDirty = true;
    }
  }

  public MotorAxisRecipeEntry? SelectedMotorAxis
  {
    get => _selectedMotorAxis;
    set => SetProperty(ref _selectedMotorAxis, value);
  }

  public MotorPositionEntry? SelectedMotorPosition
  {
    get => _selectedMotorPosition;
    set => SetProperty(ref _selectedMotorPosition, value);
  }

  public string? WorkingFilePath
  {
    get => _workingFilePath;
    private set => SetProperty(ref _workingFilePath, value);
  }

  public bool IsDirty
  {
    get => _isDirty;
    set => SetProperty(ref _isDirty, value);
  }

  public string StatusMessage
  {
    get => _statusMessage;
    set => SetProperty(ref _statusMessage, value);
  }

  private string _statusMessage = "No recipe";

  private void TryLoadFromPath(string path)
  {
    if (IsDirty
        && !_dialogs.Confirm(
            "Recipe",
            "Discard unsaved changes and load the selected file?"))
      return;
    LoadFromPath(path);
  }

  private void LoadFromPath(string path)
  {
    try
    {
      string json = File.ReadAllText(path);
      WorkingDocument = RecipeSerializer.Deserialize(json);
      WorkingFilePath = path;
      IsDirty = false;
      SelectedMotorAxis = WorkingDocument.Motor.Axes.FirstOrDefault();
      StatusMessage = $"Loaded: {Path.GetFileName(path)}";
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Recipe", ex.Message);
    }
  }

  private void RefreshListCore()
  {
    Files.Clear();
    Directory.CreateDirectory(_recipeRoot);
    foreach (string path in Directory.GetFiles(_recipeRoot, "*.json").OrderBy(Path.GetFileName))
      Files.Add(new RecipeFileItem { FullPath = path });

    StatusMessage = Files.Count == 0 ? "No recipe files" : $"{Files.Count} file(s)";
  }

  [RelayCommand]
  private void RefreshList()
  {
    RefreshListCore();
  }

  [RelayCommand]
  private void OpenFolder()
  {
    System.Diagnostics.Process.Start(
        new System.Diagnostics.ProcessStartInfo
        {
          FileName = _recipeRoot,
          UseShellExecute = true,
        });
  }

  [RelayCommand]
  private void ContextApply()
  {
    if (WorkingDocument is null)
    {
      _dialogs.ShowInformation("Recipe", "Load or create a recipe first.");
      return;
    }

    _activeRecipe.Apply(WorkingDocument, WorkingFilePath);
    _dialogs.ShowInformation("Recipe", "Recipe applied for Teach / sequence.");
  }

  [RelayCommand]
  private void ContextNew()
  {
    if (IsDirty
        && !_dialogs.Confirm("Recipe", "Discard unsaved changes and create a new recipe?"))
      return;

    WorkingDocument = RecipeDocumentFactory.CreateNew();
    WorkingFilePath = null;
    SelectedFile = null;
    IsDirty = true;
    SelectedMotorAxis = WorkingDocument.Motor.Axes.FirstOrDefault();
    StatusMessage = "New recipe (not saved)";
  }

  [RelayCommand]
  private void ContextCopy()
  {
    if (SelectedFile is null || !File.Exists(SelectedFile.FullPath))
      return;

    string dir = Path.GetDirectoryName(SelectedFile.FullPath) ?? _recipeRoot;
    string name = Path.GetFileNameWithoutExtension(SelectedFile.FullPath) + "_Copy.json";
    string target = Path.Combine(dir, name);
    int n = 1;
    while (File.Exists(target))
      target = Path.Combine(
          dir,
          $"{Path.GetFileNameWithoutExtension(SelectedFile.FullPath)}_Copy{n++}.json");

    File.Copy(SelectedFile.FullPath, target);
    RefreshListCore();
    SelectedFile = Files.FirstOrDefault(f => f.FullPath == target);
    _dialogs.ShowInformation("Recipe", $"Copied to {Path.GetFileName(target)}");
  }

  [RelayCommand]
  private void ContextDelete()
  {
    if (SelectedFile is null || !File.Exists(SelectedFile.FullPath))
      return;

    if (!_dialogs.Confirm("Recipe", $"Delete {SelectedFile.DisplayName}?"))
      return;

    File.Delete(SelectedFile.FullPath);
    if (WorkingFilePath == SelectedFile.FullPath)
    {
      WorkingDocument = null;
      WorkingFilePath = null;
      SelectedMotorAxis = null;
    }

    RefreshListCore();
    SelectedFile = Files.FirstOrDefault();
    if (SelectedFile is not null)
      LoadFromPath(SelectedFile.FullPath);
  }

  [RelayCommand]
  private void ContextRename()
  {
    if (SelectedFile is null || !File.Exists(SelectedFile.FullPath))
      return;

    string? newName = _dialogs.PromptText(
        "Rename recipe",
        "New file name (with or without .json):",
        SelectedFile.DisplayName);
    if (string.IsNullOrWhiteSpace(newName))
      return;

    if (!newName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
      newName += ".json";

    string dir = Path.GetDirectoryName(SelectedFile.FullPath) ?? _recipeRoot;
    string target = Path.Combine(dir, newName);
    if (File.Exists(target))
    {
      _dialogs.ShowError("Recipe", "A file with that name already exists.");
      return;
    }

    File.Move(SelectedFile.FullPath, target);
    bool wasWorking = WorkingFilePath == SelectedFile.FullPath;
    RefreshListCore();
    SelectedFile = Files.FirstOrDefault(f => f.FullPath == target);
    if (wasWorking)
      WorkingFilePath = target;
  }

  [RelayCommand]
  private void ContextSave()
  {
    if (WorkingDocument is null)
    {
      _dialogs.ShowInformation("Recipe", "Nothing to save.");
      return;
    }

    string? path = WorkingFilePath;
    if (string.IsNullOrEmpty(path))
    {
      string? name = _dialogs.PromptText(
          "Save recipe",
          "File name (saved under recipe folder):",
          "recipe");
      if (string.IsNullOrWhiteSpace(name))
        return;
      if (!name.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
        name += ".json";
      path = Path.Combine(_recipeRoot, name);
    }

    try
    {
      Directory.CreateDirectory(_recipeRoot);
      File.WriteAllText(path, RecipeSerializer.Serialize(WorkingDocument));
      WorkingFilePath = path;
      IsDirty = false;
      RefreshListCore();
      SelectedFile = Files.FirstOrDefault(f => f.FullPath == path);
      StatusMessage = $"Saved: {Path.GetFileName(path)}";
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Recipe", ex.Message);
    }
  }

  [RelayCommand]
  private void AddMotorPosition()
  {
    if (SelectedMotorAxis is null)
      return;
    int n = SelectedMotorAxis.Positions.Count + 1;
    SelectedMotorAxis.Positions.Add(
        new MotorPositionEntry
        {
          PositionName = $"Pos{n}",
          TargetPosition = 0,
          Velocity = 100,
          Accel = 500,
          Decel = 500,
          Jerk = 1000,
        });
    IsDirty = true;
  }

  [RelayCommand]
  private void RemoveMotorPosition()
  {
    if (SelectedMotorAxis is null || SelectedMotorPosition is null)
      return;
    SelectedMotorAxis.Positions.Remove(SelectedMotorPosition);
    SelectedMotorPosition = null;
    IsDirty = true;
  }

  public void MarkDirtyFromUi() => IsDirty = true;
}

