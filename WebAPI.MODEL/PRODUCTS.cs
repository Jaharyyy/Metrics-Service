using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class PRODUCTS
    {
        public int Id_Productos { get; set; }
        public string Nombre_Producto { get; set; }
        public int Cantidad_Existente { get; set; }
        public decimal Precio { get; set; }
        public int categoria_Id { get; set; }
        public bool Estado { get; set; }
        public string Secret { get; set; } = string.Empty;

    }
}
