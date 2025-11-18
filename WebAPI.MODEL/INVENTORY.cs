using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class INVENTORY
    {
        public int Id_Inventario { get; set; }
        public int Id_Productos { get; set; }

        public string Nombre_Producto { get; set; }
        public int  Stock_Unitario { get; set; }
        public string Secret { get; set; } = string.Empty;

    }
}
