using CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidades;

namespace facturacionFYE.Resources
{
    public partial class FrmClienteNuevo : Form
    {
        private Cliente editingCliente = null;

        public FrmClienteNuevo()
        {
            InitializeComponent();
        }

        // Método público para parametrizar el formulario en modo edición
        public void CargarParaEdicion(Cliente c)
        {
            if (c == null) return;
            editingCliente = c;

            // Cargar valores en los controles (textboxes)
            txtNombreCliente.Text = c.Nombre;
            TxtDireccionCliente.Text = c.Direccion;
            txtTelefonoCliente.Text = c.Telefono;
            txtCorreoCliente.Text = c.Email;

            // Si tiene comboboxes, asignar su SelectedValue o SelectedIndex aquí.
            // Ejemplo (descomente y ajuste nombres si existen):
            // if (comboBoxTipo != null) comboBoxTipo.SelectedValue = c.AlgunIdRelacionado;

            // Cambiar apariencia del botón para indicar edición
            btnAgregarCliente.Text = "Guardar";
            btnAgregarCliente.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnAgregarCliente.BackColor = Color.MediumSeaGreen;
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        //Close-Maximize-Minimize
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FormMainMenu_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
                FormBorderStyle = FormBorderStyle.None;
            else
                FormBorderStyle = FormBorderStyle.Sizable;
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombreCliente.Text) ||
                    string.IsNullOrWhiteSpace(txtTelefonoCliente.Text))
                {
                    MessageBox.Show("Campos Nombre y Teléfono son exigidos");
                    return;
                }

                ClientesDAO dao = new ClientesDAO();

                if (editingCliente != null)
                {
                    // Modo edición: actualizar la entidad y persistir
                    editingCliente.Nombre = txtNombreCliente.Text.Trim();
                    editingCliente.Direccion = TxtDireccionCliente.Text.Trim();
                    editingCliente.Telefono = txtTelefonoCliente.Text.Trim();
                    editingCliente.Email = txtCorreoCliente.Text.Trim();

                    // Si usa comboboxes que afectan a la entidad, leer sus valores aquí:
                    // editingCliente.AlgunIdRelacionado = (int)comboBoxTipo.SelectedValue;

                    dao.ModificarCliente(editingCliente);

                    MessageBox.Show("Cliente actualizado correctamente.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Modo inserción
                    Cliente p = new Cliente()
                    {
                        Nombre = txtNombreCliente.Text.Trim(),
                        Direccion = TxtDireccionCliente.Text.Trim(),
                        Telefono = txtTelefonoCliente.Text.Trim(),
                        Email = txtCorreoCliente.Text.Trim()
                    };

                    dao.InsertarCliente(p);

                    LimpiarCampos();
                    MessageBox.Show("Cliente agregado correctamente.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cliente: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtCorreoCliente.Clear();
            txtNombreCliente.Clear();
            txtTelefonoCliente.Clear();
            TxtDireccionCliente.Clear();
            editingCliente = null;
            btnAgregarCliente.Text = "Agregar";
            btnAgregarCliente.IconChar = FontAwesome.Sharp.IconChar.Plus;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    
}