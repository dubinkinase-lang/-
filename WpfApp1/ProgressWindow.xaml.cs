using System.Windows;
using WpfApp1.viewmodels;

namespace WpfApp1
{
    public partial class ProgressWindow : Window
    {
        private MainViewModel _viewModel;

        public ProgressWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}