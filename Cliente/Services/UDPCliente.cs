using System;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace Cliente.Services
{
    public class UdpCliente
    {
        public UdpClient Cliente { get; set; } = null!;
        public int Puerto = 15000;
        bool ClienteActivo = false;

        public event Action<int>? ApagarSolicitado;
        public event Action? ApagarCancelado;

        CancellationTokenSource? ctsApagado;
        IPEndPoint ServidorBroadcast = new IPEndPoint(IPAddress.Broadcast, 15000);
        int PuertoEscucha = 15001;

        Timer? timerAnuncio;
        string identificador = "SIN-NOMBRE";

        public void IniciarCliente(string identificador)
        {
            this.identificador = identificador.Trim();

            if (!ClienteActivo)
            {
                Cliente = new UdpClient(new IPEndPoint(IPAddress.Any, PuertoEscucha));
                Cliente.EnableBroadcast = true;
                ClienteActivo = true;

                Thread hilo = new Thread(Escuchar) { IsBackground = true };
                hilo.Start();

                timerAnuncio = new Timer(_ => EnviarEstadoInternet(), null,
                    TimeSpan.Zero, TimeSpan.FromSeconds(20));
            }
        }

        void Escuchar(object? obj)
        {
            while (ClienteActivo)
            {
                try
                {
                    IPEndPoint remoto = new IPEndPoint(IPAddress.Any, 0);
                    byte[] buf = Cliente.Receive(ref remoto);
                    string msg = Encoding.UTF8.GetString(buf);

                    if (msg == "CONSULTAR_INTERNET") EnviarEstadoInternet();
                    if (msg == "APAGAR") IniciarContadorApagado();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al recibir: {ex.Message}");
                }
            }
        }

        void IniciarContadorApagado()
        {
            ctsApagado?.Cancel();
            ctsApagado = new CancellationTokenSource();
            var token = ctsApagado.Token;
            int segs = 30;

            ApagarSolicitado?.Invoke(segs);

            Thread hilo = new Thread(() =>
            {
                while (segs > 0 && !token.IsCancellationRequested)
                {
                    Thread.Sleep(1000);
                    segs--;
                    ApagarSolicitado?.Invoke(segs);
                }
                if (!token.IsCancellationRequested)
                    Process.Start("shutdown", "/s /t 0");
            })
            { IsBackground = true };
            hilo.Start();
        }

        public void CancelarApagado()
        {
            ctsApagado?.Cancel();
            try { Process.Start("shutdown", "/a"); } catch { }
            ApagarCancelado?.Invoke();
        }

        void EnviarEstadoInternet()
        {
            try
            {
                var reply = new Ping().Send("8.8.8.8", 1000);
                bool tiene = reply.Status == IPStatus.Success;

                string mac = ObtenerMac();
                string ip = ObtenerIpLocal();
                string id = ip + "|" + mac;

                string msg = "ONLINE|id:" + id +
                             "|nombre:" + Environment.MachineName +
                             "|lab:" + identificador +
                             (tiene ? "|INTERNET" : "");

                byte[] buf = Encoding.UTF8.GetBytes(msg);
                Cliente.Send(buf, buf.Length, ServidorBroadcast);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al enviar: {ex.Message}");
            }
        }

        string ObtenerMac()
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    return ni.GetPhysicalAddress().ToString();
            return "000000000000";
        }

        string ObtenerIpLocal()
        {
            try
            {
                using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
                s.Connect("8.8.8.8", 65530);
                return ((IPEndPoint)s.LocalEndPoint!).Address.ToString();
            }
            catch { return "0.0.0.0"; }
        }
    }
}