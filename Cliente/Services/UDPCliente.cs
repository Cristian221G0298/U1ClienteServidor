using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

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
        IPEndPoint Servidor = new IPEndPoint(IPAddress.Any, 15000);

        private Timer? timerAnuncio;

        public void IniciarCliente()
        {
            if (!ClienteActivo)
            {
                Cliente = new UdpClient();
                ClienteActivo = true;

                Thread hilo = new Thread(Escuchar);
                hilo.IsBackground = true;
                hilo.Start();

                timerAnuncio = new Timer(_ => EnviarEstadoInternet(), null, TimeSpan.Zero, TimeSpan.FromSeconds(20));
            }
        }

        private void Escuchar(object? obj)
        {
            while (ClienteActivo)
            {
                try
                {
                    Servidor = new IPEndPoint(IPAddress.Parse("10.3.135.35"), Puerto);
                    byte[] bufferRecibido = Cliente.Receive(ref Servidor);
                    string mensaje = Encoding.UTF8.GetString(bufferRecibido);

                    if (mensaje == "CONSULTAR_INTERNET")
                        EnviarEstadoInternet();

                    if (mensaje == "APAGAR")
                        IniciarContadorApagado();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al recibir mensaje: {ex.Message}");
                }
            }
        }

        private void IniciarContadorApagado()
        {
            ctsApagado?.Cancel();
            ctsApagado = new CancellationTokenSource();
            var token = ctsApagado.Token;
            int segundos = 30;

            ApagarSolicitado?.Invoke(segundos);

            Thread hilo = new Thread(() =>
            {
                while (segundos > 0 && !token.IsCancellationRequested)
                {
                    Thread.Sleep(1000);
                    segundos--;
                    ApagarSolicitado?.Invoke(segundos);
                }
                if (!token.IsCancellationRequested)
                    Process.Start("shutdown", "/s /t 0");
            });
            hilo.IsBackground = true;
            hilo.Start();
        }

        public void CancelarApagado()
        {
            ctsApagado?.Cancel();
            Process.Start("shutdown", "/a");
            ApagarCancelado?.Invoke();
        }

        private void EnviarEstadoInternet()
        {
            Ping ping = new Ping();
            PingReply reply = ping.Send("8.8.8.8", 1000);
            bool tiene = reply.Status == IPStatus.Success;

            string mac = ObtenerMac();
            string ip = ObtenerIpLocal();
            string idUnico = ip + "|" + mac;
            string lab = "Lab-A";

            string mensaje = "ONLINE|id:" + idUnico + "|nombre:" + Environment.MachineName + "|lab:" + lab + (tiene ? "|INTERNET" : "");

            byte[] buffer = Encoding.UTF8.GetBytes(mensaje);
            Cliente.Send(buffer, buffer.Length, Servidor);
        }

        private string ObtenerMac()
        {
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                if (ni.OperationalStatus == OperationalStatus.Up &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                    return ni.GetPhysicalAddress().ToString();
            return "000000000000";
        }

        private string ObtenerIpLocal()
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
