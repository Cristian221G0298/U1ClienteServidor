using MonitorPCs_Server.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace U1ClienteServidor.Services
{
    public class UDPServidor : INotifyPropertyChanged
    {
        DatosPCModel? pcSeleccionada;
        public DatosPCModel? PcSeleccionada
        {
            get => pcSeleccionada;
            set
            {
                pcSeleccionada = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PcSeleccionada)));
            }
        }

        public ObservableCollection<DatosPCModel> PCModels { get; set; } = new();
        public UdpClient Server { get; set; } = null!;
        bool ServidorActivo;
        public int Puerto = 15000;

        public event Action<DatosPCModel>? PCDetectada;
        public event Action<DatosPCModel>? EstadoActualizado;
        public event Action? ActualizacionPeriodica;
        public event PropertyChangedEventHandler? PropertyChanged;

        Timer? timer;

        public void IniciarServidor()
        {
            if (!ServidorActivo)
            {
                IPEndPoint ep = new IPEndPoint(IPAddress.Any, Puerto);
                Server = new UdpClient(ep);
                Server.EnableBroadcast = true;
                ServidorActivo = true;

                Thread hilo = new Thread(RecibirMensajes) { IsBackground = true };
                hilo.Start();

                timer = new Timer(_ => ActualizarPorTiempo(), null,
                    TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30));
            }
        }

        void RecibirMensajes()
        {
            while (ServidorActivo)
            {
                try
                {
                    IPEndPoint client = new IPEndPoint(IPAddress.Any, 0);
                    byte[] buffer = Server.Receive(ref client);
                    string mensaje = Encoding.UTF8.GetString(buffer);

                    if (mensaje.Contains("ONLINE"))
                    {
                        string id = ExtraerCampo(mensaje, "id") ?? client.Address.ToString();
                        string nombre = ExtraerCampo(mensaje, "nombre") ?? "PC-" + client.Address;
                        string lab = ExtraerCampo(mensaje, "lab") ?? "Sin grupo";
                        bool internet = mensaje.Contains("INTERNET");

                        var pc = PCModels.FirstOrDefault(x => x.Id == id);

                        if (pc is null)
                        {
                            string nombreFinal = PCModels.Any(x => x.Nombre == nombre)
                                ? nombre + " [" + id[^6..] + "]"
                                : nombre;

                            pc = new DatosPCModel
                            {
                                Id = id,
                                Nombre = nombreFinal,
                                Ip = client.Address,
                                Puerto = client.Port,
                                Laboratorio = lab,
                                Estado = internet ? EstadoPC.EncendidaConInternet : EstadoPC.EncendidaSinInternet,
                                UltimaVezActiva = DateTime.Now
                            };

                            App.Current.Dispatcher.Invoke(() => PCModels.Add(pc));
                            PCDetectada?.Invoke(pc);
                        }
                        else
                        {
                            pc.Ip = client.Address;
                            pc.Puerto = client.Port;
                            pc.Estado = internet ? EstadoPC.EncendidaConInternet : EstadoPC.EncendidaSinInternet;
                            pc.UltimaVezActiva = DateTime.Now;
                            EstadoActualizado?.Invoke(pc);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al recibir mensaje: {ex.Message}");
                }
            }
        }

        void ActualizarPorTiempo()
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                foreach (var pc in PCModels)
                {
                    if (pc.Estado == EstadoPC.Historial) continue;
                    if (pc.UltimaVezActiva is null) continue;

                    var inactivo = DateTime.Now - pc.UltimaVezActiva.Value;

                    if (inactivo > TimeSpan.FromMinutes(2))
                    {
                        pc.Estado = EstadoPC.Historial;
                        EstadoActualizado?.Invoke(pc);
                    }
                    else if (inactivo > TimeSpan.FromMinutes(1))
                    {
                        pc.Estado = EstadoPC.Apagada;
                        EstadoActualizado?.Invoke(pc);
                    }
                }

                ActualizacionPeriodica?.Invoke();
            });
        }

        public void ConsultarEnLaRed()
        {
            if (!ServidorActivo) return;

            string mensaje = "CONSULTAR_INTERNET";
            byte[] buffer = Encoding.UTF8.GetBytes(mensaje);

            foreach (var p in PCModels.Where(x => x.Estado != EstadoPC.Historial))
            {
                IPEndPoint destino = new IPEndPoint(p.Ip, p.Puerto);
                try { Server.Send(buffer, buffer.Length, destino); } catch { }
            }
        }

        public void ApagarPC()
        {
            if (PcSeleccionada is null) return;
            string mensaje = "APAGAR";
            byte[] buffer = Encoding.UTF8.GetBytes(mensaje);
            IPEndPoint dest = new IPEndPoint(PcSeleccionada.Ip, PcSeleccionada.Puerto);
            Server.Send(buffer, buffer.Length, dest);
        }

        public bool EliminarDelHistorial(DatosPCModel pc)
        {
            if (pc.Estado != EstadoPC.Historial) return false;
            PCModels.Remove(pc);
            return true;
        }

        public void CerrarServidor()
        {
            ServidorActivo = false;
            timer?.Dispose();
            Server?.Close();
        }

        static string? ExtraerCampo(string mensaje, string campo)
        {
            string token = "|" + campo + ":";
            int ini = mensaje.IndexOf(token);
            if (ini < 0) return null;
            ini += token.Length;
            int fin = mensaje.IndexOf('|', ini);
            return fin < 0 ? mensaje[ini..] : mensaje[ini..fin];
        }
    }
}