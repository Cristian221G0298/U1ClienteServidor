using System;
using System.Collections.Generic;
using System.Text;

namespace Cliente.Models
{
    public class EstadoClienteModel
    {
        public string NombrePC { get; set; } = Environment.MachineName;
        public string WinUsuario { get; set; } = Environment.UserName;
    }
}
