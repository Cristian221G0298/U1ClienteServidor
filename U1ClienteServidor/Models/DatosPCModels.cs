using System;
using System.Net;

namespace MonitorPCs_Server.Models
{
    public enum EstadoPC { EncendidaConInternet, EncendidaSinInternet, Apagada, Historial }

    public class DatosPCModel
    {
        public string Id { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public IPAddress Ip { get; set; } = null!;
        public int Puerto { get; set; }
        public string Laboratorio { get; set; } = "Sin grupo";
        public EstadoPC Estado { get; set; }
        public DateTime? UltimaVezActiva { get; set; }

        public string TextoUltimaVez => UltimaVezActiva is not null ? UltimaVezActiva.Value.ToString("dd/MM/yyyy HH:mm:ss") : "Nunca";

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
            EstadoPC.Apagada => "Apagada / Sin respuesta",
            EstadoPC.Historial => "Historial",
            _ => "Desconocido"
        };
    }
}