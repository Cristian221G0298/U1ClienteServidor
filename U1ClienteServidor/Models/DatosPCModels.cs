using System;
using System.ComponentModel;
using System.Net;

namespace MonitorPCs_Server.Models
{
    public enum EstadoPC { EncendidaConInternet, EncendidaSinInternet, Apagada, Historial }

    public class DatosPCModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void Notify(string prop) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));

        public string Id { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public IPAddress Ip { get; set; } = null!;
        public int Puerto { get; set; }
        public string Laboratorio { get; set; } = "Sin grupo";

        EstadoPC estado;
        public EstadoPC Estado
        {
            get => estado;
            set
            {
                if (estado == value) return;
                estado = value;
                Notify(nameof(Estado));
                Notify(nameof(ColorEstado));
                Notify(nameof(DescripcionEstado));
                Notify(nameof(EsHistorial));
            }
        }

        DateTime? ultimaVezActiva;
        public DateTime? UltimaVezActiva
        {
            get => ultimaVezActiva;
            set
            {
                ultimaVezActiva = value;
                Notify(nameof(UltimaVezActiva));
                Notify(nameof(TextoUltimaVez));
            }
        }

        public bool EsHistorial => Estado == EstadoPC.Historial;

        public string TextoUltimaVez => UltimaVezActiva is not null
            ? UltimaVezActiva.Value.ToString("dd/MM/yyyy HH:mm:ss")
            : "Nunca";

        public string ColorEstado => Estado switch
        {
            EstadoPC.EncendidaConInternet => "#27AE60",
            EstadoPC.EncendidaSinInternet => "#F39C12",
            EstadoPC.Apagada => "#E74C3C",
            EstadoPC.Historial => "#95A5A6",
            _ => "#BDC3C7"
        };

        public string DescripcionEstado => Estado switch
        {
            EstadoPC.EncendidaConInternet => "Encendida ✔ Internet",
            EstadoPC.EncendidaSinInternet => "Encendida ✘ Internet",
            EstadoPC.Apagada => "Apagada",
            EstadoPC.Historial => "Historial",
            _ => "Desconocido"
        };
    }
}