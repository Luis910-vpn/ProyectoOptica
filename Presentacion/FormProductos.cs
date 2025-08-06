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
    public partial class FormProductos : Form
    {
        private NProducto nProducto = new NProducto();

        public FormProductos()
        {
            InitializeComponent();
            MostrarProductos(nProducto.ListarTodo());
        }

        private void MostrarProductos(List<Producto> productos)
        {
            dgProductos.DataSource = productos;
            if (productos.Count > 0)
            {
                dgProductos.DataSource = productos;
                dgProductos.Columns["DetalleVenta"].Visible = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (tbNombre.Text == "" || tbMarca.Text == "" || cbTipo.Text == "" || tbPrecio.Text == "" || tbStock.Text == "")
            {
                MessageBox.Show("Complete todos los campos primero.");
                return;
            }

            // Validación de campo Stock
            int stock = 0;

            try
            {
                stock = int.Parse(tbStock.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("El stock debe ser un número entero.");
                return;
            }

            decimal precio = 0;

            try
            {
                precio = decimal.Parse(tbPrecio.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("El precio debe ser un decimal o entero");
                return;
            }

            Producto producto = new Producto()
            {
                Nombre = tbNombre.Text,
                Marca = tbMarca.Text,
                Tipo = cbTipo.Text,
                Precio = decimal.Parse(tbPrecio.Text),
                Stock = int.Parse(tbStock.Text)
            };

            String mensaje = nProducto.Registrar(producto);
            MessageBox.Show(mensaje);
            MostrarProductos(nProducto.ListarTodo());
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila primero.");
                return;
            }

            if (tbPrecio.Text == "" || tbStock.Text == "")
            {
                MessageBox.Show("Complete todos los campos primero.");
                return;
            }

            int productoID = int.Parse(dgProductos.SelectedRows[0].Cells[0].Value.ToString());

            Producto producto = new Producto()
            {
                ProductoID = productoID,
                Precio = decimal.Parse(tbPrecio.Text),
                Stock = int.Parse(tbStock.Text)
            };

            String mensaje = nProducto.Modificar(producto);
            MessageBox.Show(mensaje);
            MostrarProductos(nProducto.ListarTodo());


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila primero.");
                return;
            }

            int productoID = int.Parse(dgProductos.SelectedRows[0].Cells[0].Value.ToString());

            String mensaje = nProducto.Eliminar(productoID);
            MessageBox.Show(mensaje);
            MostrarProductos(nProducto.ListarTodo());
        }

        private void btnListarTodo_Click(object sender, EventArgs e)
        {
            MostrarProductos(nProducto.ListarTodo());
        }

        private void btnOrdenarPorPrecio_Click(object sender, EventArgs e)
        {
            MostrarProductos(nProducto.OrdenarPorPrecio());
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgSelectionChanged(object sender, EventArgs e)
        {
            if (dgProductos.SelectedRows.Count == 0)
            {
                return;
            }
            
            tbPrecio.Text = dgProductos.SelectedRows[0].Cells["Precio"].Value.ToString();
            tbStock.Text = dgProductos.SelectedRows[0].Cells["Stock"].Value.ToString();

        }
    }
}
