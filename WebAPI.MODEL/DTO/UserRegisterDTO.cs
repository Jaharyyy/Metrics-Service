using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
    public class UserRegisterDTO
    {
        public string Nombre_Usuario { get; set; }
        public string PasswordHash { get; set; }
        public string Secret { get; set; } = string.Empty;

    }
}
