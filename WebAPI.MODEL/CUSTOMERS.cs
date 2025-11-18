using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class CUSTOMERS
    {
        public int Id_Cliente { get; set; }
        public int Id_Empleados { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public bool Estado { get; set; }
        public string Secret { get; set; } = string.Empty;
    }
}
