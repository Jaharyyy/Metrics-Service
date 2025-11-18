using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class INCOME
    {
        public int Id_Ingreso { get; set; }
        public int Cliente_Id { get; set; }
        public int Empleados_Id { get; set; }
        public DateTime Fecha_Venta { get; set; }
        public decimal Cantidad_Venta { get; set; }
        public int Proveedor_Id { get; set; }
        public string Secret { get; set; } = string.Empty;
    }
}
