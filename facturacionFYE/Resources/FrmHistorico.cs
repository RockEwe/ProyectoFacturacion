using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos; // <- añadido


namespace facturacionFYE.Resources
{
    public partial class Historico : Form
    {
        private FacturacioDAO factDAO = new FacturacioDAO();   // DAO para ventas
        private InventarioDAO inventDAO = new InventarioDAO(); // DAO para compras

        public Historico()
        {
            InitializeComponent();
            SetupDataGridViewStyle();

            // recargar datos cada vez que se abre el formulario
            this.Load += Historico_Load;
        }

        private void Historico_Load(object sender, EventArgs e)
        {
            RefreshGrids();
        }

        // Método público para permitir refrescar desde otros formularios
        public void RefreshData()
        {
            RefreshGrids();
        }

        // Única implementación de RefreshGrids (evita duplicados)
        private void RefreshGrids()
        {
            try
            {
                // Compras
                DataTable dtCompras = inventDAO.MostrarCompras();
                dgvCompra.AutoGenerateColumns = true;
                dgvCompra.DataSource = dtCompras;

                // Ventas
                DataTable dtVentas = factDAO.MostrarVentas();
                dgvVentas.AutoGenerateColumns = true;
                dgvVentas.DataSource = dtVentas;

                // Actualizar label de total de items vendidos (si existe)
                try
                {
                    if (this.lblTotalItems != null)
                    {
                        int totalItems = factDAO.ObtenerTotalItemsVendidos();
                        lblTotalItems.Text = totalItems.ToString();
                    }
                }
                catch
                {
                    if (this.lblTotalItems != null) lblTotalItems.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar histórico: " + ex.Message);
            }
            try
            {
                if (this.lblCantidadUsuarios != null)
                {
                    int totalClientes = factDAO.ObtenerCantidadClientes();
                    lblCantidadUsuarios.Text = totalClientes.ToString();
                }
            }
            catch
            {
                if (this.lblCantidadUsuarios != null) lblCantidadUsuarios.Text = "0";
            }
            try
            {
                var balance = factDAO.ObtenerBalance();
                if (balance != null)
                {
                    if (this.lblInventoryValue != null) lblInventoryValue.Text = "C$ " + balance.InventoryValue.ToString("0.00");
                    if (this.lblSalesValue != null) lblSalesValue.Text = "C$ " + balance.SalesValue.ToString("0.00");
                    if (this.lblBalance != null) lblBalance.Text = "C$ " + balance.BalanceValue.ToString("0.00");
                }
            }
            catch
            {
                if (this.lblInventoryValue != null) lblInventoryValue.Text = "C$ 0.00";
                if (this.lblSalesValue != null) lblSalesValue.Text = "C$ 0.00";
                if (this.lblBalance != null) lblBalance.Text = "C$ 0.00";
            }
        }

        private void SetupDataGridViewStyle()
        {
            // Desactivar estilos visuales del sistema para personalizar encabezados
            dgvCompra.EnableHeadersVisualStyles = false;
            dgvVentas.EnableHeadersVisualStyles = false;

            // Colores usados (ajusta según prefieras)
            Color headerBack = Color.FromArgb(50, 115, 168);
            Color rowBack = Color.FromArgb(137, 193, 240);
            Color altRowBack = Color.FromArgb(218, 222, 224);
            Color selectionBack = Color.FromArgb(130, 88, 245);
            Color gridColor = Color.FromArgb(176, 171, 171);

            // dgvCompra encabezados
            dgvCompra.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgvCompra.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCompra.ColumnHeadersDefaultCellStyle.Font = new Font(dgvCompra.Font, FontStyle.Bold);
            dgvCompra.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCompra.ColumnHeadersHeight = 36;

            // dgvCompra filas
            dgvCompra.DefaultCellStyle.BackColor = rowBack;
            dgvCompra.AlternatingRowsDefaultCellStyle.BackColor = altRowBack;
            dgvCompra.DefaultCellStyle.SelectionBackColor = selectionBack;
            dgvCompra.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCompra.DefaultCellStyle.ForeColor = Color.Black;
            dgvCompra.RowTemplate.Height = 30;

            // dgvCompra apariencia
            dgvCompra.BackgroundColor = Color.FromArgb(255, 242, 242);
            dgvCompra.GridColor = gridColor;
            dgvCompra.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvCompra.BorderStyle = BorderStyle.None;
            dgvCompra.RowHeadersVisible = false;
            dgvCompra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCompra.AllowUserToAddRows = false;
            dgvCompra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // dgvVentas encabezados
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new Font(dgvVentas.Font, FontStyle.Bold);
            dgvVentas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvVentas.ColumnHeadersHeight = 36;

            // dgvVentas filas
            dgvVentas.DefaultCellStyle.BackColor = rowBack;
            dgvVentas.AlternatingRowsDefaultCellStyle.BackColor = altRowBack;
            dgvVentas.DefaultCellStyle.SelectionBackColor = selectionBack;
            dgvVentas.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvVentas.DefaultCellStyle.ForeColor = Color.Black;
            dgvVentas.RowTemplate.Height = 30;

            // dgvVentas apariencia
            dgvVentas.BackgroundColor = Color.FromArgb(255, 242, 242);
            dgvVentas.GridColor = gridColor;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void label8_Click(object sender, EventArgs e)
        {
            // placeholder
        }
    }
}