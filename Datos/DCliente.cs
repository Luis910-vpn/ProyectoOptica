using System;
using System.Collections.Generic;
using System.Linq;

namespace Datos
{
    public class DCliente
    {
        public String Registrar(Cliente cliente)
        {
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Cliente.Add(cliente);
                    context.SaveChanges();
                }
                return "Cliente registrado exitosamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Cliente cliente)
        {
            // Solo se debe modificar el telefono, email y direccion
            try
            {
                using (var context = new BDEFEntities())
                {
                    Cliente clienteTemporal = context.Cliente.Find(cliente.ClienteID);
                    clienteTemporal.Telefono = cliente.Telefono;
                    clienteTemporal.Email = cliente.Email;
                    clienteTemporal.Direccion = cliente.Direccion;
                    context.SaveChanges();
                }
                return "Cliente modificado exitosamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Eliminación lógica
        public String Eliminar(int clienteID)
        {
            try
            {
                using (var context = new BDEFEntities())
                {
                    Cliente clienteTemporal = context.Cliente.Find(clienteID);
                    context.Cliente.Remove(clienteTemporal);
                    context.SaveChanges();
                }
                return "Cliente eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public List<Cliente> ListarTodo()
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
            catch (Exception ex)
            {
                return clientes;
            }
        }
        public List<Cliente> BuscarPorNombre(String nombre)
        {
            List<Cliente> clientes = new List<Cliente>();
            try
            {
                using (var context = new BDEFEntities())
                {
                    context.Configuration.LazyLoadingEnabled = false;
                    clientes = context.Cliente.Where(c => c.NombreCompleto.Contains(nombre)).ToList();
                }
                return clientes;
            }
            catch (Exception ex)
            {
                return clientes;
            }
        }

    }
}
