using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Vcd.Equipment.Logging;

namespace Vcd.Hmi.Wpf;

public partial class LogViewerWindow : Window
{
  private readonly string _logDirectory;

  public LogViewerWindow(string logDirectory)
  {
    InitializeComponent();
    _logDirectory = logDirectory;
    FolderText.Text = _logDirectory;
    Loaded += (_, _) => RefreshList();
  }

  private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshList();

  private void RefreshList()
  {
    FileList.Items.Clear();
    foreach (string path in CsvLogFileList.ListNewestFirst(_logDirectory))
      FileList.Items.Add(path);

    ContentBox.Clear();
  }

  private void FileList_SelectionChanged(object sender, SelectionChangedEventArgs e)
  {
    ContentBox.Clear();
    if (FileList.SelectedItem is not string path || !File.Exists(path))
      return;

    try
    {
      ContentBox.Text = File.ReadAllText(path, Encoding.UTF8);
    }
    catch (Exception ex)
    {
      ContentBox.Text = ex.ToString();
    }
  }
}
