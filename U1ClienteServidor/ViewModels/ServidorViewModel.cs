using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonitorPCs_Server.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using U1ClienteServidor.Services;

namespace U1ClienteServidor.ViewModels
{
    public partial class ServidorViewModel : ObservableObject
    {
        private readonly UDPServidor Servidor = new();

        public ObservableCollection<DatosPCModel> PCModels => Servidor.PCModels;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TextoBotonServidor))]
        [NotifyPropertyChangedFor(nameof(ColorBotonServidor))]
        bool servidorActivo = false;

        public string TextoBotonServidor => ServidorActivo ? "⏹  Apagar Servidor" : "▶  Iniciar Servidor";
        public string ColorBotonServidor => ServidorActivo ? "#555566" : "#E94560";

        [ObservableProperty]
        private string estadoServidor = "Inactivo";

        [ObservableProperty]
        private DatosPCModel? pcSeleccionada;

        partial void OnPcSeleccionadaChanged(DatosPCModel? value) =>
            Servidor.PcSeleccionada = value;

        public string NombrePcSeleccionada => PcSeleccionada?.Nombre ?? "(ninguna)";

        [ObservableProperty]
        private string filtroLab = "";

        partial void OnFiltroLabChanged(string value) =>
            OnPropertyChanged(nameof(PCsFiltradas));

        public List<string> OpcionesFiltroEstado { get; } = new()
        {
            "Todas", "Conectadas", "Desconectadas", "Apagadas", "Historial"
        };

        [ObservableProperty]
        private string filtroEstado = "Todas";

        partial void OnFiltroEstadoChanged(string value) =>
            OnPropertyChanged(nameof(PCsFiltradas));

        public IEnumerable<DatosPCModel> PCsFiltradas
        {
            get
            {
                var q = string.IsNullOrWhiteSpace(FiltroLab)
                    ? PCModels.AsEnumerable()
                    : PCModels.Where(p => p.Laboratorio
                        .Contains(FiltroLab, StringComparison.OrdinalIgnoreCase));

                return FiltroEstado switch
                {
                    "Conectadas" => q.Where(p => p.Estado == EstadoPC.EncendidaConInternet ||
                                                    p.Estado == EstadoPC.EncendidaSinInternet),
                    "Desconectadas" => q.Where(p => p.Estado == EstadoPC.Apagada ||
                                                    p.Estado == EstadoPC.Historial),
                    "Apagadas" => q.Where(p => p.Estado == EstadoPC.Apagada),
                    "Historial" => q.Where(p => p.Estado == EstadoPC.Historial),
                    _ => q
                };
            }
        }

        [ObservableProperty]
        private string ultimaActualizacion = "—";

        public ServidorViewModel()
        {
            Servidor.PCDetectada += _ => OnPropertyChanged(nameof(PCsFiltradas));
            Servidor.EstadoActualizado += _ => OnPropertyChanged(nameof(PCsFiltradas));
            Servidor.ActualizacionPeriodica += () =>
            {
                UltimaActualizacion = DateTime.Now.ToString("HH:mm:ss");
                OnPropertyChanged(nameof(PCsFiltradas));
            };
        }

        [RelayCommand]
        private void ToggleServidor()
        {
            if (!ServidorActivo)
            {
                Servidor.IniciarServidor();
                ServidorActivo = true;
                EstadoServidor = "Activo";
            }
            else
            {
                Servidor.CerrarServidor();
                ServidorActivo = false;
                EstadoServidor = "Inactivo";
            }
        }

        [RelayCommand]
        private void ConsultarRed() => Servidor.ConsultarEnLaRed();

        [RelayCommand]
        private void ApagarPc() => Servidor.ApagarPC();

        [RelayCommand]
        private void EliminarHistorial()
        {
            if (PcSeleccionada is null) return;
            bool ok = Servidor.EliminarDelHistorial(PcSeleccionada);
            if (!ok)
                System.Windows.MessageBox.Show(
                    "Solo se pueden eliminar PCs en estado Historial.",
                    "Aviso",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);
        }
    }
}