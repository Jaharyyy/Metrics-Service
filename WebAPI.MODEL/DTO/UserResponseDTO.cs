using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
    public class UserResponseDTO
    {
        public bool Result { get; set; }
        public string Token { get; set; }
        public List<string> Errors { get; set; }
        public string Secret { get; set; } = string.Empty;

    }
}
