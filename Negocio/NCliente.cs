using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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
            if (cliente.FechaNacimiento > DateTime.Now)
            {
                return "La fecha de nacimiento no puede ser mayor a la actual";
            }
            else if (cliente.DNI.Length <= 7 || cliente.DNI.Length > 8)
            {
                return "El DNI debe tener 8 dígitos.";
            }
            else if (cliente.Telefono.Length <= 8 || cliente.Telefono.Length > 9)
            {
                return "El teléfono debe tener 9 dígitos (Perú)";
            }
            else
            {
                return dCliente.Registrar(cliente);
            }
                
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
