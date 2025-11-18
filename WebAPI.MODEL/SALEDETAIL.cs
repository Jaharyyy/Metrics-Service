using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace WebAPI.MODEL
{
    public class SALEDETAIL
    {
        public int Id_Productos { get; set; }
        public string Nombre_Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Precio_Unitario { get; set; }
        public decimal Linea_Total { get; set; }
    }
}
