using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class ROLE
    {
        public int Id_Rol { get; set; }
        public string Nombre_Rol { get; set; } = string.Empty;
        public int Id_Permiso { get; set; }

        public ICollection<USER_ROLE> UserRoles { get; set; }
        public string Secret { get; set; } = string.Empty;
    }
}
