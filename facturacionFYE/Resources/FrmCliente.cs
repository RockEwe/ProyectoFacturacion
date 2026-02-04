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
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
        }

        private void FrmCliente_Load(object sender, EventArgs e)
        {
            SetupDataGridViewStyle();
            CargarProductos();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            // Botón Editar: abrir modal parametrizado con datos de la fila seleccionada
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente para editar.");
                return;
            }

            var row = dgvClientes.CurrentRow;

            Cliente cliente = new Cliente();

            try
            {
                object v;
                // Usar dgvClientes.Columns.Contains(...) y obtener el índice de la columna.
                if (dgvClientes.Columns.Contains("IdCliente"))
                    v = row.Cells[dgvClientes.Columns["IdCliente"].Index].Value;
                else
                    v = row.Cells[0].Value;
                if (v != null && v != DBNull.Value) cliente.IdCliente = Convert.ToInt32(v);

                if (dgvClientes.Columns.Contains("Nombre"))
                    v = row.Cells[dgvClientes.Columns["Nombre"].Index].Value;
                else
                    v = row.Cells[1].Value;
                cliente.Nombre = Convert.ToString(v);

                if (dgvClientes.Columns.Contains("Direccion"))
                    v = row.Cells[dgvClientes.Columns["Direccion"].Index].Value;
                else
                    v = row.Cells[2].Value;
                cliente.Direccion = Convert.ToString(v);

                if (dgvClientes.Columns.Contains("Telefono"))
                    v = row.Cells[dgvClientes.Columns["Telefono"].Index].Value;
                else
                    v = row.Cells[3].Value;
                cliente.Telefono = Convert.ToString(v);

                if (dgvClientes.Columns.Contains("Email"))
                    v = row.Cells[dgvClientes.Columns["Email"].Index].Value;
                else
                    v = row.Cells[4].Value;
                cliente.Email = Convert.ToString(v);

                if (dgvClientes.Columns.Contains("CantidadDeCompras"))
                    v = row.Cells[dgvClientes.Columns["CantidadDeCompras"].Index].Value;
                else if (dgvClientes.Columns.Contains("CantidadCompras"))
                    v = row.Cells[dgvClientes.Columns["CantidadCompras"].Index].Value;
                else
                    v = null;

                if (v != null && v != DBNull.Value) cliente.CantidadDeCompras = Convert.ToInt32(v);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer la fila seleccionada: " + ex.Message);
                return;
            }

            // Abrir formulario como modal en modo edición
            using (var frm = new FrmClienteNuevo())
            {
                frm.CargarParaEdicion(cliente); // método público que carga los controles
                var result = frm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    CargarProductos();
                }
            }
        }

        private void btnFacturar_Click(object sender, EventArgs e)
        {
            FrmClienteNuevo frmClienteNuevo = new FrmClienteNuevo();
            // Recargar cuando se cierre el formulario nuevo
            frmClienteNuevo.FormClosed += (s, args) => { CargarProductos(); };
            frmClienteNuevo.Show();
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvClientes.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un cliente para eliminar.");
                    return;
                }

                // Obtener id de manera segura (por nombre de columna si existe)
                object idObj;
                if (dgvClientes.Columns.Contains("IdCliente"))
                    idObj = dgvClientes.CurrentRow.Cells[dgvClientes.Columns["IdCliente"].Index].Value;
                else
                    idObj = dgvClientes.CurrentRow.Cells[0].Value;

                if (idObj == null || idObj == DBNull.Value || !int.TryParse(idObj.ToString(), out int id))
                {
                    MessageBox.Show("Id de cliente inválido.");
                    return;
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que desea eliminar este cliente?",
                    "Confirmación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.No) return;

                // Crear instancia y llamar al método de instancia
                ClientesDAO dao = new ClientesDAO();
                dao.EliminarCliente(id);

                MessageBox.Show("Cliente eliminado correctamente.");

                // Refrescar la grilla
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cliente: " + ex.Message);
            }
        }

        void CargarProductos()
        {
            ClientesDAO clientesDAO = new ClientesDAO();
            dgvClientes.DataSource = clientesDAO.MostrarCliente();

            // Cambiar los encabezados si existen las columnas (adaptar nombres a los usados por el DataTable)
            if (dgvClientes.Columns.Contains("IdCliente"))
                dgvClientes.Columns["IdCliente"].HeaderText = "ID";
            else if (dgvClientes.Columns.Contains("Id"))
                dgvClientes.Columns["Id"].HeaderText = "ID";

            if (dgvClientes.Columns.Contains("Nombre"))
                dgvClientes.Columns["Nombre"].HeaderText = "Nombre";

            if (dgvClientes.Columns.Contains("Direccion"))
                dgvClientes.Columns["Direccion"].HeaderText = "Dirección";

            if (dgvClientes.Columns.Contains("Telefono"))
                dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";

            if (dgvClientes.Columns.Contains("Email"))
                dgvClientes.Columns["Email"].HeaderText = "Correo electrónico";

            // La columna en su captura aparece como 'CantidadCompras' o 'CantidadDeCompras'
            if (dgvClientes.Columns.Contains("CantidadDeCompras"))
                dgvClientes.Columns["CantidadDeCompras"].HeaderText = "Cantidad de Compras";
            else if (dgvClientes.Columns.Contains("CantidadCompras"))
                dgvClientes.Columns["CantidadCompras"].HeaderText = "Cantidad de Compras";
        }

        private void SetupDataGridViewStyle()
        {
            // Desactivar estilos visuales del sistema para personalizar encabezados
            dgvClientes.EnableHeadersVisualStyles = false;

            // Colores usados (ajusta según prefieras)
            Color headerBack = Color.FromArgb(50, 115, 168);       // rojo oscuro
            Color rowBack = Color.FromArgb(137, 193, 240);        // rosa claro
            Color altRowBack = Color.FromArgb(218, 222, 224);     // rosa medio
            Color selectionBack = Color.FromArgb(130, 88, 245);    // mismo rojo oscuro
            Color gridColor = Color.FromArgb(176, 171, 171);      // línea muy suave

            // Encabezados
            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.Font = new Font(dgvClientes.Font, FontStyle.Bold);
            dgvClientes.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvClientes.ColumnHeadersHeight = 36;

            // Filas
            dgvClientes.DefaultCellStyle.BackColor = rowBack;
            dgvClientes.AlternatingRowsDefaultCellStyle.BackColor = altRowBack;
            dgvClientes.DefaultCellStyle.SelectionBackColor = selectionBack;
            dgvClientes.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvClientes.DefaultCellStyle.ForeColor = Color.Black;
            dgvClientes.RowTemplate.Height = 30;

            // Apariencia
            dgvClientes.BackgroundColor = Color.FromArgb(255, 242, 242);
            dgvClientes.GridColor = gridColor;
            dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}