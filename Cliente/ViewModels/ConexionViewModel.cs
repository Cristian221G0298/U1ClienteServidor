using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace Cliente.ViewModels
{
    public partial class ConexionViewModel : ObservableObject
    {
        Window ventana;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ConectarCommand))]
        private string identificador = "";

        public ConexionViewModel(Window ventana)
        {
            this.ventana = ventana;
        }

        [RelayCommand(CanExecute = nameof(PuedeConectar))]
        private void Conectar()
        {
            var main = new MainWindow(Identificador);
            main.Show();
            ventana.Close();
        }

        bool PuedeConectar() => !string.IsNullOrWhiteSpace(Identificador);
    }
}