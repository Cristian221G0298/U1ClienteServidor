using Cliente.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Cliente.ViewModels
{
    public partial class ClienteViewModel : ObservableObject
    {
        private readonly UdpCliente cliente = new UdpCliente();

        public string NombrePC { get; } = Environment.MachineName;

        [ObservableProperty]
        private string estadoTexto = "Iniciando…";

        [ObservableProperty]
        private string colorEstado = "#95A5A6";

        [ObservableProperty]
        private bool apagarVisible = false;

        [ObservableProperty]
        private int segundosRestantes = 30;

        public ClienteViewModel()
        {
            cliente.ApagarSolicitado += OnApagarSolicitado;
            cliente.ApagarCancelado += OnApagarCancelado;
            cliente.IniciarCliente();
            EstadoTexto = "Escuchando comandos…";
            ColorEstado = "#27AE60";
        }

        private void OnApagarSolicitado(int segundos)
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
                EstadoTexto = "Apagado cancelado. Escuchando…";
                ColorEstado = "#27AE60";
            });
        }

        [RelayCommand]
        private void CancelarApagado() => cliente.CancelarApagado();
    }
}