using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
     public class CreateSaleDTO
    {
        public int Id_Cliente { get; set; }
        public DateTime Fecha_venta { get; set; }
        public List<CreateSaleDetailDTO> Detalle_Venta { get; set; } = new List<CreateSaleDetailDTO>();

    }
}
