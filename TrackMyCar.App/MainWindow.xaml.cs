using System.Windows;
using TrackMyCar.App.ViewModels;

namespace TrackMyCar.App;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}