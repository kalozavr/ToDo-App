using System.Windows;
using TodoApp.ViewModels;

namespace TodoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Set up the data source for the bindings in the XAML.
            DataContext = new MainViewModel();
        }
    }
}
