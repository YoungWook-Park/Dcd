using System.Windows;
using System.Windows.Forms;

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

  public string? PromptText(string title, string message, string defaultText = "")
  {
    using var form = new Form
    {
      Text = title,
      Width = 440,
      Height = 160,
      FormBorderStyle = FormBorderStyle.FixedDialog,
      StartPosition = FormStartPosition.CenterScreen,
      MaximizeBox = false,
      MinimizeBox = false,
    };

    var label = new Label
    {
      Left = 12,
      Top = 12,
      Width = 400,
      Height = 40,
      Text = message,
    };
    var textBox = new TextBox
    {
      Left = 12,
      Top = 52,
      Width = 400,
      Text = defaultText,
    };
    var ok = new Button
    {
      Text = "OK",
      Left = 220,
      Width = 90,
      Top = 90,
      DialogResult = DialogResult.OK,
    };
    var cancel = new Button
    {
      Text = "Cancel",
      Left = 320,
      Width = 90,
      Top = 90,
      DialogResult = DialogResult.Cancel,
    };

    form.Controls.Add(label);
    form.Controls.Add(textBox);
    form.Controls.Add(ok);
    form.Controls.Add(cancel);
    form.AcceptButton = ok;
    form.CancelButton = cancel;

    return form.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : null;
  }
}
