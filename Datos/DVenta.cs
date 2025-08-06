using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DVenta
    {
        public String Registrar(Venta venta)
        {
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Venta.Add(venta);
                    context.SaveChanges();

                    // Actualizar el stock
                    foreach (var detalle in venta.DetalleVenta)
                    {
                        Producto producto = context.Producto.Find(detalle.ProductoID);
                        if (producto != null)
                        {
                            producto.Stock -= detalle.Cantidad;
                        }
                    }
                    context.SaveChanges();

                }
                return "Venta registrada exitosamente.";
            }
            catch (Exception e) {
                return e.Message;
            }
        }
        public List<Venta> ListarTodo()
        {
            List<Venta> ventas = new List<Venta>();
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    ventas = context.Venta.ToList();
                }
                return ventas;
            }
            catch
            {
                return ventas;
            }
        }

        public List<Cliente> ListarClientesComboBox()
        {
            List<Cliente> clientes = new List<Cliente>();
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    clientes = context.Cliente.ToList();
                }
                return clientes;
            }
            catch
            {
                return clientes;
            }
        }
        public List<Producto> ListarProductosComboBox()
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
            catch
            {
                return productos;
            }
        }

        public List<Venta> BuscarPorCliente(int clienteID)
        {
            List<Venta> ventas = new List<Venta>();
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    ventas = context.Venta.Where(v => v.ClienteID == clienteID).ToList();
                }
                return ventas;
            }
            catch
            {
                return ventas;
            }
        }
        
       

    }
}
