using System.Windows;
using DemoSolution.Empty.App.ViewModels;

namespace DemoSolution.Empty.App;

/// <summary>
/// The single window of the shell. It holds no logic: the view model owns the
/// state and the command, and every field is bound in XAML.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
