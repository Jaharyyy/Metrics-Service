using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL.DTO
{
    public class InvoiceDTO
    {
        public int Id_Factura { get; set; }
        public int Id_venta { get; set; }
        public string Nombre_Negocio { get; set; }
        public string Direccion { get; set; }
        public string Telefono_Negocio { get; set; }
        public DateTime Fecha { get; set; }

    }
}
