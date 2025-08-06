using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class NVenta
    {
        private DVenta dVenta = new DVenta();
        public String Registrar(Venta venta)
        {
            return dVenta.Registrar(venta);
        }

        public List<Venta> ListarTodo()
        {
            return dVenta.ListarTodo();
        }
        public List<Cliente> ListarClientesComboBox()
        {
            return dVenta.ListarClientesComboBox();
        }
        public List<Producto> ListarProductosComboBox()
        {
            return dVenta.ListarProductosComboBox();
        }
        public List<Venta> BuscarPorCliente(int clienteID)
        {
            return dVenta.BuscarPorCliente(clienteID);
        }
        
    }
}
