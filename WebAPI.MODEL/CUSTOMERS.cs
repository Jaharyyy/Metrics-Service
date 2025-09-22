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
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Direccion{ get; set; }
        public bool Estado { get; set; }
    }
}
