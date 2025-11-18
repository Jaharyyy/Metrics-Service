using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class SALE
    {
        public int Id_Venta { get; set; }
        public int Id_Cliente { get; set; }
        public string Nombre_Cliente { get; set; } = string.Empty;
        public DateTime Fecha_venta { get; set; }
        public decimal Cantidad_Total { get; set; }
        public List<SALEDETAIL> Detalle_Venta { get; set; } = new List<SALEDETAIL>();
        public string Secret { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;

    }
}
