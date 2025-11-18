using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.MODEL;

namespace WebAPI.MODEL
{
    public class INVOICE
    {
        public int Id_Factura { get; set; }
        public int Id_venta { get; set; }
        public string Nombre_Negocio { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string Telefono_Negocio { get; set; }
        public DateTime Fecha { get; set; }
        public string Secret { get; set; } = string.Empty;
    }
    }
    public class NodoINVOICE
    {
        public INVOICE iNVOICE { get; set; }
        public NodoINVOICE Siguiente { get; set; }
        public NodoINVOICE(INVOICE iNVOICE)
        {
            iNVOICE = iNVOICE;
            Siguiente = null;
        }
    }

