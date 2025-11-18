using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class DETAIL_INCOME
    {
        public int Id_Detalle_Ingreso { get; set; }
        public int Cantidad { get; set; }
        public int Precio_Unitario { get; set; }
        public int Total { get; set; }
        public int Id_Productos { get; set; }
        public int Id_Ingreso { get; set; }
        public int Id_Detalle_Factura { get; set; }
        public decimal Precio_compra { get; set; }
        public decimal Precio_venta { get; set; }
        public int Stock_Inicial { get; set; }
        public int Stock_actual { get; set; }
        public string Secret { get; set; } = string.Empty;
    }
}
