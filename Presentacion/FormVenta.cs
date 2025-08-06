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
    public partial class FormVenta : Form
    {
        private NVenta nVenta = new NVenta();
        public FormVenta()
        {
            InitializeComponent();
            MostrarVentas(nVenta.ListarTodo());
            MostrarClientesComboBox(nVenta.ListarClientesComboBox());
            
        }
        private void MostrarClientesComboBox(List<Cliente> clientes)
        {
            cbClientes.DataSource = null;
            if (clientes.Count > 0)
            {
                cbClientes.DataSource = clientes;
                cbClientes.ValueMember = "ClienteID";
                cbClientes.DisplayMember = "NombreCompleto";
            }
        }

        private void MostrarVentas(List<Venta> ventas)
        {
            dgVentas.DataSource = null;
            if (ventas.Count > 0)
            {
                dgVentas.DataSource = ventas;
                dgVentas.Columns["Cliente"].Visible = false;
                dgVentas.Columns["DetalleVenta"].Visible = false;
            }
        }

        private void btnBuscarPorCliente_Click(object sender, EventArgs e)
        {
            if (cbClientes.Text == "")
            {
                MessageBox.Show("Seleccione un cliente primero");
                return;
            }

            int clienteID = int.Parse(cbClientes.SelectedValue.ToString());

            var ventasCliente = nVenta.BuscarPorCliente(clienteID);

            if (ventasCliente == null || ventasCliente.Count == 0)
            {
                MessageBox.Show("No se encontraron ventas registradas para ese cliente.");
                return;
            }
         
            MostrarVentas(nVenta.BuscarPorCliente(clienteID));
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnListarTodo_Click(object sender, EventArgs e)
        {
            MostrarVentas(nVenta.ListarTodo());
        }

       
        
    }
}
