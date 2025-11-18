using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
    public class PurchaseDTO
    {
        //public object Id_Proveedor;

        public int Id_Proveedor { get; set; }
        public DateTime Fecha_Compra { get; set; }
        public List<PurchaseDetailDTO> Detalle_Compra { get; set; } = new List<PurchaseDetailDTO>();

    }
}
