using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void btnVerClientes_Click(object sender, EventArgs e)
        {
            FormClientes form = new FormClientes();
            form.Show();
        }

        private void btnVerProductos_Click(object sender, EventArgs e)
        {
            FormProductos form = new FormProductos();   
            form.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGenerarVenta_Click(object sender, EventArgs e)
        {
            FormGenerarVenta form = new FormGenerarVenta();
            form.Show();
        }

        private void btnVerVentas_Click(object sender, EventArgs e)
        {
            FormVenta form = new FormVenta();
            form.Show();
        }
    }
}
