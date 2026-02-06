using MahApps.Metro.Controls;
using System.Windows;
using TaskManagerApp.ViewModels;

namespace TaskManagerApp
{
    public partial class MainWindow : MetroWindow
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}