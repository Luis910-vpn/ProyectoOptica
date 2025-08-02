using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DProducto
    {
        public String Registrar(Producto producto)
        {
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Producto.Add(producto);
                    context.SaveChanges();
                }
                return "Producto registrado exitosamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Producto producto)
        {
            // Solo se debe modificar el precio y stock
            try
            {
                using (var context = new BDEFEntities())
                {
                    Producto productoTemporal = context.Producto.Find(producto.ProductoID);
                    productoTemporal.Precio = producto.Precio;
                    productoTemporal.Stock = producto.Stock;
                    context.SaveChanges();
                }
                return "Producto modificado exitosamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Eliminación lógica
        public String Eliminar(int productoID)
        {
            try
            {
                using (var context = new BDEFEntities())
                {
                    Producto productoTemporal = context.Producto.Find(productoID);
                    context.Producto.Remove(productoTemporal);
                    context.SaveChanges();
                }
                return "Producto eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Producto> ListarTodo()
        {
            List<Producto> productos = new List<Producto>();
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    productos = context.Producto.ToList();
                }
                return productos;
            }
            catch (Exception ex)
            {
                return productos;
            }
        }

        public List<Producto> OrdenarPorPrecio()
        {
            List<Producto> productos = new List<Producto>();
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    productos = context.Producto.OrderByDescending(p => p.Precio).ToList();
                }
                return productos;
            }
            catch (Exception ex)
            {
                return productos;
            }
        }

    }
}
