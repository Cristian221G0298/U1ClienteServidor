using Cliente.ViewModels;
using System.Windows;

namespace Cliente
{
    public partial class ConexionWindow : Window
    {
        public ConexionWindow()
        {
            InitializeComponent();
            DataContext = new ConexionViewModel(this);
        }
    }
}