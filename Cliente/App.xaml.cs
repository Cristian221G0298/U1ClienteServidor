using System.Windows;

namespace Cliente
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            new ConexionWindow().Show();
        }
    }
}