using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace WebAPI.MODEL
{
    public class USER_ROLE
    {
        public int Id_Usuario { get; set; }
        public USERS User { get; set; }
        public int Id_Rol { get; set; }
        public ROLE Role { get; set; }
        public string Secret { get; set; } = string.Empty;

    }
}
