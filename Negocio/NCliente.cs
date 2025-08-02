using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class NCliente
    {
        private DCliente dCliente = new DCliente();
        public String Registrar(Cliente cliente)
        {
            return dCliente.Registrar(cliente);
        }

        public String Modificar(Cliente cliente)
        {
            return dCliente.Modificar(cliente);
        }

        // Eliminación lógica
        public String Eliminar(int clienteID)
        {
            return dCliente.Eliminar(clienteID);
        }

        public List<Cliente> ListarTodo()
        {
            return dCliente.ListarTodo();
        }
        public List<Cliente> BuscarPorNombre(String nombre)
        {
            return dCliente.BuscarPorNombre(nombre);
        }
    }
}
