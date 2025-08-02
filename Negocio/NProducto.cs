using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class NProducto
    {
        private DProducto dProducto = new DProducto();
        public String Registrar(Producto producto)
        {
            return dProducto.Registrar(producto);
        }

        public String Modificar(Producto producto)
        {
           return dProducto.Modificar(producto);
        }

        // Eliminación lógica
        public String Eliminar(int productoID)
        {
           return dProducto.Eliminar(productoID);
        }
        public List<Producto> ListarTodo()
        {
           return dProducto.ListarTodo();
        }
        public List<Producto> OrdenarPorPrecio()
        {
            return dProducto.OrdenarPorPrecio();
        }
    }
}

