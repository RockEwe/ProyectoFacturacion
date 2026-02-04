using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;


namespace facturacionFYE.Resources
{
    public partial class Inventario : Form
    {
        public Inventario()
        {
            // Inicializar componentes antes de usar controles del diseñador
            InitializeComponent();

            // Configurar estilo y cargar datos después de que los controles existan
            SetupDataGridViewStyle();
            CargarInventario();
        }

        private void btnFacturar_Click(object sender, EventArgs e)
        {
            FrmAgregarInventario frmAgregarInventario = new FrmAgregarInventario();
            frmAgregarInventario.FormClosed += (s, args) => { CargarInventario(); };
            frmAgregarInventario.Show();
        }

        void CargarInventario()
        {
            // Protecciones: evitar acceso si el control no existe
            if (dgvInventario == null) return;

            try
            {
                InventarioDAO inventarioDAO = new InventarioDAO();
                dgvInventario.DataSource = inventarioDAO.MostrarInventario();

                // Ajustar encabezados a las columnas reales de Inventario
                if (dgvInventario.Columns.Contains("IdProducto"))
                    dgvInventario.Columns["IdProducto"].HeaderText = "ID";
                else if (dgvInventario.Columns.Contains("Id"))
                    dgvInventario.Columns["Id"].HeaderText = "ID";

                if (dgvInventario.Columns.Contains("CodigoProducto"))
                    dgvInventario.Columns["CodigoProducto"].HeaderText = "Código";

                if (dgvInventario.Columns.Contains("Nombre"))
                    dgvInventario.Columns["Nombre"].HeaderText = "Nombre";

                if (dgvInventario.Columns.Contains("Descripcion"))
                    dgvInventario.Columns["Descripcion"].HeaderText = "Descripción";

                if (dgvInventario.Columns.Contains("Categoria"))
                    dgvInventario.Columns["Categoria"].HeaderText = "Categoría";

                if (dgvInventario.Columns.Contains("PrecioCompra"))
                    dgvInventario.Columns["PrecioCompra"].HeaderText = "Precio Compra";

                if (dgvInventario.Columns.Contains("PrecioVenta"))
                    dgvInventario.Columns["PrecioVenta"].HeaderText = "Precio Venta";

                if (dgvInventario.Columns.Contains("GarantiaRecomendada"))
                    dgvInventario.Columns["GarantiaRecomendada"].HeaderText = "Garantía";

                if (dgvInventario.Columns.Contains("Stock"))
                    dgvInventario.Columns["Stock"].HeaderText = "Stock";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventario: " + ex.Message);
            }
        }


        private void iconButton2_Click(object sender, EventArgs e)
        {
            // Botón Editar: abrir modal parametrizado con datos de la fila seleccionada
            if (dgvInventario?.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para editar.");
                return;
            }

            var row = dgvInventario.CurrentRow;
            var producto = new CapaEntidades.Inventario();

            try
            {
                object v;

                // IdProducto
                if (dgvInventario.Columns.Contains("IdProducto"))
                    v = row.Cells[dgvInventario.Columns["IdProducto"].Index].Value;
                else
                    v = row.Cells[0].Value;
                if (v != null && v != DBNull.Value && int.TryParse(v.ToString(), out int id)) producto.IdProducto = id;

                // CodigoProducto
                if (dgvInventario.Columns.Contains("CodigoProducto"))
                    v = row.Cells[dgvInventario.Columns["CodigoProducto"].Index].Value;
                else
                    v = row.Cells[1].Value;
                producto.CodigoProducto = Convert.ToString(v);

                // Nombre
                if (dgvInventario.Columns.Contains("Nombre"))
                    v = row.Cells[dgvInventario.Columns["Nombre"].Index].Value;
                else
                    v = row.Cells[2].Value;
                producto.Nombre = Convert.ToString(v);

                // Descripcion
                if (dgvInventario.Columns.Contains("Descripcion"))
                    v = row.Cells[dgvInventario.Columns["Descripcion"].Index].Value;
                else
                    v = row.Cells[3].Value;
                producto.Descripcion = Convert.ToString(v);

                // Categoria
                if (dgvInventario.Columns.Contains("Categoria"))
                    v = row.Cells[dgvInventario.Columns["Categoria"].Index].Value;
                else
                    v = row.Cells[4].Value;
                producto.Categoria = Convert.ToString(v);

                // PrecioCompra
                if (dgvInventario.Columns.Contains("PrecioCompra"))
                    v = row.Cells[dgvInventario.Columns["PrecioCompra"].Index].Value;
                else
                    v = row.Cells[5].Value;
                producto.PrecioCompra = Convert.ToString(v);

                // PrecioVenta
                if (dgvInventario.Columns.Contains("PrecioVenta"))
                    v = row.Cells[dgvInventario.Columns["PrecioVenta"].Index].Value;
                else
                    v = row.Cells[6].Value;
                producto.PrecioVenta = Convert.ToString(v);

                // GarantiaRecomendada
                if (dgvInventario.Columns.Contains("GarantiaRecomendada"))
                    v = row.Cells[dgvInventario.Columns["GarantiaRecomendada"].Index].Value;
                else
                    v = row.Cells[7].Value;
                producto.GarantiaRecomendada = Convert.ToString(v);

                // Stock
                if (dgvInventario.Columns.Contains("Stock"))
                    v = row.Cells[dgvInventario.Columns["Stock"].Index].Value;
                else
                    v = row.Cells[8].Value;
                if (v != null && v != DBNull.Value && int.TryParse(v.ToString(), out int stock)) producto.Stock = stock;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer la fila seleccionada: " + ex.Message);
                return;
            }

            // Abrir formulario de edición de inventario
            using (var frm = new FrmAgregarInventario())
            {
                frm.CargarParaEdicionInventario(producto);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CargarInventario();
                }
            }
        }

        public void SetupDataGridViewStyle()
        {
            // Desactivar estilos visuales del sistema para personalizar encabezados
            if (dgvInventario == null) return;

            dgvInventario.EnableHeadersVisualStyles = false;

            Color headerBack = Color.FromArgb(50, 115, 168);
            Color rowBack = Color.FromArgb(137, 193, 240);
            Color altRowBack = Color.FromArgb(218, 222, 224);
            Color selectionBack = Color.FromArgb(130, 88, 245);
            Color gridColor = Color.FromArgb(176, 171, 171);

            dgvInventario.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgvInventario.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInventario.ColumnHeadersDefaultCellStyle.Font = new Font(dgvInventario.Font, FontStyle.Bold);
            dgvInventario.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInventario.ColumnHeadersHeight = 36;

            dgvInventario.DefaultCellStyle.BackColor = rowBack;
            dgvInventario.AlternatingRowsDefaultCellStyle.BackColor = altRowBack;
            dgvInventario.DefaultCellStyle.SelectionBackColor = selectionBack;
            dgvInventario.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvInventario.DefaultCellStyle.ForeColor = Color.Black;
            dgvInventario.RowTemplate.Height = 30;

            dgvInventario.BackgroundColor = Color.FromArgb(255, 242, 242);
            dgvInventario.GridColor = gridColor;
            dgvInventario.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvInventario.BorderStyle = BorderStyle.None;
            dgvInventario.RowHeadersVisible = false;
            dgvInventario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
    }
}