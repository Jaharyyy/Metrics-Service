using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class EMPLOYEES
    {
        public int Id_Empleados { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Numero_Cedula { get; set; }
        public bool Estado { get; set; }

        public int Rol {  get; set; }
        public string Secret { get; set; } = string.Empty;
    }
}
