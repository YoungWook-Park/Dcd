using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;

namespace Vcd.Hmi.Wpf;

public partial class MainWindow : Window
{
  public MainWindow()
  {
    InitializeComponent();
    DataContext = new MainWindowViewModel();
    SourceInitialized += (_, _) => ApplyFullScreenToMonitor();
  }

  /// <summary>
  /// Cover the entire monitor including the taskbar (use <see cref="System.Windows.Forms.Screen.Bounds"/>, not WorkingArea).
  /// </summary>
  private void ApplyFullScreenToMonitor()
  {
    var helper = new WindowInteropHelper(this);
    nint handle = helper.EnsureHandle();
    System.Windows.Forms.Screen screen = handle != 0
        ? System.Windows.Forms.Screen.FromHandle(handle)
        : System.Windows.Forms.Screen.PrimaryScreen
          ?? throw new InvalidOperationException("No screen.");

    System.Drawing.Rectangle b = screen.Bounds;
    DpiScale dpi = VisualTreeHelper.GetDpi(this);
    Left = b.Left / dpi.DpiScaleX;
    Top = b.Top / dpi.DpiScaleY;
    Width = b.Width / dpi.DpiScaleX;
    Height = b.Height / dpi.DpiScaleY;
    WindowState = WindowState.Normal;
  }

  private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
  {
    if (e.ChangedButton == MouseButton.Left)
      DragMove();
  }

  private void Minimize_Click(object sender, RoutedEventArgs e) =>
      WindowState = WindowState.Minimized;

  private void Close_Click(object sender, RoutedEventArgs e) =>
      System.Windows.Application.Current.Shutdown();

  private void OpenLogs_Click(object sender, RoutedEventArgs e)
  {
    var viewer = new LogViewerWindow(App.ResolveLogDirectory()) { Owner = this };
    viewer.Show();
  }
}
