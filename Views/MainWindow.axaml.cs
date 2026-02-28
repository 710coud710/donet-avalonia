using Avalonia.Controls;
using Auto.ViewModels;

namespace Auto.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}
