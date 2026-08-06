using Cliente.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows;

namespace Cliente.ViewModels
{
    public partial class ClienteViewModel : ObservableObject
    {
        UdpCliente cliente;

        public string NombrePC { get; }

        [ObservableProperty]
        private string estadoTexto = "Iniciando…";

        [ObservableProperty]
        private string colorEstado = "#95A5A6";

        [ObservableProperty]
        private bool apagarVisible = false;

        [ObservableProperty]
        private int segundosRestantes = 30;

        public ClienteViewModel(string identificador)
        {
            NombrePC = Environment.MachineName;
            cliente = new UdpCliente();

            cliente.ApagarSolicitado += OnApagarSolicitado;
            cliente.ApagarCancelado += OnApagarCancelado;
            cliente.IniciarCliente(identificador);

            EstadoTexto = "Escuchando comandos…";
            ColorEstado = "#27AE60";
        }

        void OnApagarSolicitado(int segundos)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                ApagarVisible = true;
                SegundosRestantes = segundos;
                EstadoTexto = $"⚠ Apagado en {segundos} segundos";
                ColorEstado = "#E74C3C";
            });
        }

        private void OnApagarCancelado()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                ApagarVisible = false;
                EstadoTexto = "Escuchando…";
                ColorEstado = "#27AE60";
            });
        }

        [RelayCommand]
        private void CancelarApagado() => cliente.CancelarApagado();
    }
}