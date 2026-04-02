using System.Windows;

namespace Vcd.Hmi.Wpf.Services;

public sealed class MessageBoxDialogService : IDialogService
{
  public void ShowInformation(string title, string message) =>
      System.Windows.MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

  public void ShowError(string title, string message) =>
      System.Windows.MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);

  public bool Confirm(string title, string message) =>
      System.Windows.MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question)
      == MessageBoxResult.Yes;
}
