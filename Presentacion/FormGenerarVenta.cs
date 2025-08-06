using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Datos;
using Negocio;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Presentacion
{
    public partial class FormGenerarVenta : Form
    {
        private NVenta nVenta = new NVenta();
        public FormGenerarVenta()
        {
            InitializeComponent();
            MostrarClientesComboBox(nVenta.ListarClientesComboBox());
            MostrarProductosComboBox(nVenta.ListarProductosComboBox());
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

        private void MostrarProductosComboBox(List<Producto> productos)
        {
            cbProductos.DataSource = null;
            if (productos.Count > 0)
            {
                cbProductos.DataSource = productos;
                cbProductos.ValueMember = "ProductoID";
                cbProductos.DisplayMember = "Nombre";
            }
        }

        private void MostrarDetalleVentaDataGrid(List<DetalleVenta> detalleVentas)
        {
            dgDetalleVenta.DataSource = null;
            dgDetalleVenta.Columns.Clear();
            if (detalleVentas.Count > 0)
            {
                dgDetalleVenta.DataSource = detalleVentas;
                dgDetalleVenta.Columns["Producto"].Visible = false;
                dgDetalleVenta.Columns["Venta"].Visible = false;

                // Agregar columna de botón "Quitar"
                DataGridViewButtonColumn btnQuitar = new DataGridViewButtonColumn();
                btnQuitar.Name = "Quitar";
                btnQuitar.HeaderText = "";
                btnQuitar.Text = "Quitar";
                btnQuitar.UseColumnTextForButtonValue = true;
                dgDetalleVenta.Columns.Add(btnQuitar);

            }
        }

        // Metodo para calcular el total y mostrarlo en el label dinámicamente
        private void CalcularTotal()
        {
            decimal total = carritoTemporal.Sum(d => d.Cantidad * d.PrecioUnitario);
            lblTotal.Text = total.ToString();
        }

        // Lista temporal que almacena los productos
        private List<DetalleVenta> carritoTemporal = new List<DetalleVenta>();

        // Metodo para agregar al datagridview los productos, aún no se registra nada
        private void btnAgregarCarrito_Click(object sender, EventArgs e)
        {
            Producto productoSeleccionado = (Producto)cbProductos.SelectedItem;

            if (nudCantidad.Value > productoSeleccionado.Stock)
            {
                MessageBox.Show("No hay suficiente stock.");
                return;
            }

            DetalleVenta detalleVenta = new DetalleVenta()
            {
                ProductoID = productoSeleccionado.ProductoID,
                Cantidad = (int)nudCantidad.Value,
                PrecioUnitario = productoSeleccionado.Precio
            };

            carritoTemporal.Add(detalleVenta);
            MostrarDetalleVentaDataGrid(carritoTemporal);
            CalcularTotal();

            // Bloquea el combobox de clientes para que no cambie
            cbClientes.Enabled = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (carritoTemporal.Count == 0)
            {
                MessageBox.Show("Agrega productos al carrito.");
                return;
            }

            Venta venta = new Venta()
            {
                ClienteID = int.Parse(cbClientes.SelectedValue.ToString()),
                FechaVenta = dtpFechaVenta.Value,
                Total = decimal.Parse(lblTotal.Text),
                DetalleVenta = carritoTemporal
            };

            DialogResult dialog = MessageBox.Show("¿Desea guardar como PDF?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog.Equals(DialogResult.Yes))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "PDF Files|*.pdf";
                saveFileDialog.Title = "Guardar Boleta";
                saveFileDialog.FileName = "Boleta_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    doc.Open();

                    // Encabezado
                    doc.Add(new Paragraph("Óptica Vision - Boleta de Venta"));
                    doc.Add(new Paragraph("Fecha: " + dtpFechaVenta.Value.ToString()));
                    doc.Add(new Paragraph("Cliente: " + cbClientes.Text));
                    doc.Add(new Paragraph("------------------------------------------------------"));

                    // Detalle de productos
                    PdfPTable table = new PdfPTable(4);
                    table.AddCell("Producto");
                    table.AddCell("Cantidad");
                    table.AddCell("Precio Unitario");
                    table.AddCell("Subtotal");

                    foreach (var item in carritoTemporal)
                    {
                        table.AddCell(item.ProductoID.ToString()); // Puedes mostrar nombre si lo tienes
                        table.AddCell(item.Cantidad.ToString());
                        table.AddCell(item.PrecioUnitario.ToString("F2"));
                        table.AddCell((item.Cantidad * item.PrecioUnitario).ToString("F2"));
                    }

                    doc.Add(table);

                    // Total
                    doc.Add(new Paragraph("------------------------------------------------------"));
                    doc.Add(new Paragraph("Total: S/ " + lblTotal.Text));

                    doc.Close();
                    MessageBox.Show("Boleta generada correctamente.");
                }
            }

            String mensaje = nVenta.Registrar(venta);
            MessageBox.Show(mensaje);
            carritoTemporal.Clear();
            MostrarDetalleVentaDataGrid(carritoTemporal);
            CalcularTotal();

            
        }

        // Para cambiar el precio dinamicamente
        private void dgSelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProductos.SelectedItem != null)
            {
                Producto productoSeleccionado = (Producto)cbProductos.SelectedItem;
                lblPrecio.Text = productoSeleccionado.Precio.ToString();
            }

        }

        private void dgCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgDetalleVenta.Columns[e.ColumnIndex].Name == "Quitar")
            {
                int productoID = int.Parse(dgDetalleVenta.Rows[e.RowIndex].Cells["ProductoID"].Value.ToString());
                carritoTemporal = carritoTemporal.Where(d => d.ProductoID != productoID).ToList();

                MostrarDetalleVentaDataGrid(carritoTemporal);
                CalcularTotal();

                // Si el carrito está vacío, el combobox de clientes se desbloquea
                if (carritoTemporal.Count == 0)
                {
                    cbClientes.Enabled = true;
                }
            }
        }
    }
}
