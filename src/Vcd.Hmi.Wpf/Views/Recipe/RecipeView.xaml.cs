using System.Windows.Controls;

namespace Vcd.Hmi.Wpf.Views.Recipe;

public partial class RecipeView
{
  public RecipeView()
  {
    InitializeComponent();
  }

  private void MotorPositionsGrid_OnCellEditEnding(object? sender, DataGridCellEditEndingEventArgs e)
  {
    if (DataContext is RecipeViewModel vm)
      vm.MarkDirtyFromUi();
  }
}
