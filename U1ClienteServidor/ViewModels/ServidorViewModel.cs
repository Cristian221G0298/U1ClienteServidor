using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MonitorPCs_Server.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using U1ClienteServidor.Services;

namespace U1ClienteServidor.ViewModels
{
    public partial class ServidorViewModel : ObservableObject
    {
        private readonly UDPServidor Servidor = new UDPServidor();

        public ObservableCollection<DatosPCModel> PCModels => Servidor.PCModels;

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

        public IEnumerable<DatosPCModel> PCsFiltradas =>
            string.IsNullOrWhiteSpace(FiltroLab)
                ? PCModels
                : PCModels.Where(p => p.Laboratorio
                    .Contains(FiltroLab, StringComparison.OrdinalIgnoreCase));

        public ServidorViewModel()
        {
            Servidor.PCDetectada += _ => OnPropertyChanged(nameof(PCsFiltradas));
            Servidor.EstadoActualizado += _ => OnPropertyChanged(nameof(PCsFiltradas));
        }

        [RelayCommand]
        private void IniciarServidor()
        {
            Servidor.IniciarServidor();
            EstadoServidor = "Activo";
        }

        [RelayCommand]
        private void ConsultarRed() => Servidor.ConsultarEnLaRed();

        [RelayCommand]
        private void ApagarPc() => Servidor.ApagarPC();

        [RelayCommand]
        private void EliminarHistorial()
        {
            if (PcSeleccionada != null)
                Servidor.EliminarDelHistorial(PcSeleccionada);
        }
    }
}
