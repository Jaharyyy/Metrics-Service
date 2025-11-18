using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
    public class PurchaseResponseDTO
    {
        public  HttpStatusCode StatusCode { get; set; }
        public bool Result { get; set; }
        public List<string> Message { get; set; } = new List<string>();
    }
}
 