using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
    public class PurchaseDetailDTO
    {
        public int Id_Productos { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio_Unitario { get; set; }

    }
}
