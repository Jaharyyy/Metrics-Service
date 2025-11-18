using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class PURCHASEDETAIL
    {
        public int Id_Detalle_Compra { get; set; }
        public int Id_compra { get; set; }
        public int Id_Productos { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio_Unitario { get; set; }
        public decimal Linea_Total { get; set; }
        public string Nombre_Producto { get; set; } = string.Empty;
        public string Secret { get; set; } = string.Empty;

    }
}
