using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI.MODEL
{
    public class CATEGORY
    {
        public int Id_Categoria { get; set; } 
        public string Nombre_Categoria { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int Productos_Id { get; set; }
        public string Secret { get; set; } = string.Empty;
        public string PropertyName { get; set; } = string.Empty;
    }
    
}
