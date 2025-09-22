using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class USERS
    {
        public int Id_Usuario { get; set; }
        public int Id_Rol { get; set; }
        public string Nombre_Usuario { get; set; }
        public string PasswordHash { get; set; }
        public bool Estado { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }
        public ICollection<USER_ROLE> UserRoles { get; set; }

    }
}
