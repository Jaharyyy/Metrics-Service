using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAPI.MODEL
{
    public class PURCHASE
    {
        public int Id_compra { get; set; }
        public int Proveedor_Id { get; set; }
        public DateTime Fecha_Compra { get; set; }
        public decimal Cantidad_Total { get; set; }
        public List<PURCHASEDETAIL> Detalle_Compra { get; set; } = new List<PURCHASEDETAIL>();
        public string Nombre_Negocio { get; set; } = string.Empty;
        public string Secret { get; set; } = string.Empty;

    }
}
