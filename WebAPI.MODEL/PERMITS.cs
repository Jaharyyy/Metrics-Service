using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class PERMITS
    {
        public int Id_Permiso { get; set; }
        public string Nombre_Permiso { get; set; } = string.Empty;
        public int Id_Rol { get; set; }
    }
}
