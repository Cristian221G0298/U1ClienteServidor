using System.Windows;

namespace Cliente
{
    public partial class MainWindow : Window
    {
        public MainWindow(string identificador)
        {
            InitializeComponent();
            DataContext = new ViewModels.ClienteViewModel(identificador);
        }
    }
}