namespace Vcd.Hmi.Wpf.Services;

public interface IDialogService
{
  void ShowInformation(string title, string message);

  void ShowError(string title, string message);

  bool Confirm(string title, string message);

  /// <summary>Simple text prompt; returns null if cancelled.</summary>
  string? PromptText(string title, string message, string defaultText = "");
}
