using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Datos;
using Negocio;

namespace Presentacion
{
    public partial class FormClientes : Form
    {
        private NCliente nCliente = new NCliente();

        public FormClientes()
        {
            InitializeComponent();
            MostrarClientes(nCliente.ListarTodo());
        }

        private void MostrarClientes(List<Cliente> clientes)
        {
            dgClientes.DataSource = null;
            if (clientes.Count > 0)
            {
                dgClientes.DataSource = clientes;
                dgClientes.Columns["Venta"].Visible = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombreCompleto.Text == "" || tbDNI.Text == "" || tbTelefono.Text == "" || tbEmail.Text == "" || dtpFechaNacimiento.Text == "" || tbDireccion.Text == "")
            {
                MessageBox.Show("Complete todos los campos primero.");
                return;
            }

            Cliente cliente = new Cliente()
            {
                NombreCompleto = tbNombreCompleto.Text,
                DNI = tbDNI.Text,
                Telefono = tbTelefono.Text,
                Email = tbEmail.Text,
                FechaNacimiento = dtpFechaNacimiento.Value.Date,
                Direccion = tbDireccion.Text,
            };

            String mensaje = nCliente.Registrar(cliente);
            MessageBox.Show(mensaje);

            MostrarClientes(nCliente.ListarTodo());

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila primero.");
                return;
            }

            if (tbTelefono.Text == "" || tbEmail.Text == "" || tbDireccion.Text == "")
            {
                MessageBox.Show("Complete todos los campos primero.");
                return;
            }

            int clienteID = int.Parse(dgClientes.SelectedRows[0].Cells[0].Value.ToString());

            MessageBox.Show("Recuerde que solo puede modificar los campos Telefono, Email y Direccion.");

            Cliente cliente = new Cliente()
            {
                ClienteID = clienteID,
                Telefono = tbTelefono.Text,
                Email = tbEmail.Text,
                Direccion = tbDireccion.Text,
            };

            

            String mensaje = nCliente.Modificar(cliente);
            MessageBox.Show(mensaje);

            MostrarClientes(nCliente.ListarTodo());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila primero.");
                return;
            }

            int clienteID = int.Parse(dgClientes.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nCliente.Eliminar(clienteID);
            MessageBox.Show(mensaje);

            MostrarClientes(nCliente.ListarTodo());
        }

        private void btnListarTodo_Click(object sender, EventArgs e)
        {
            MostrarClientes(nCliente.ListarTodo());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscarPorNombre_Click(object sender, EventArgs e)
        {
            if (tbNombreBuscar.Text == "")
            {
                MessageBox.Show("Ingrese el nombre a buscar primero.");
                return;
            }
            String nombre = tbNombreBuscar.Text;
            MostrarClientes(nCliente.BuscarPorNombre(nombre));
        }

        private void dgSelectionChanged(object sender, EventArgs e)
        {
            if (dgClientes.SelectedRows.Count == 0)
            {
                return;
            }


            tbTelefono.Text = dgClientes.SelectedRows[0].Cells["Telefono"].Value.ToString();
            tbEmail.Text = dgClientes.SelectedRows[0].Cells["Email"].Value.ToString();
            tbDireccion.Text = dgClientes.SelectedRows[0].Cells["Direccion"].Value.ToString();
        }
    }
}
