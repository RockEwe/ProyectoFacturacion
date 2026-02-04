using CapaDatos;
using CapaEntidades;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace facturacionFYE.Resources
{
    public partial class FrmAgregarInventario : Form
    {
        private CapaEntidades.Inventario editingInventario = null;
        private InventarioDAO dao = new InventarioDAO();

        public FrmAgregarInventario()
        {
            InitializeComponent();
            this.Load += FrmAgregarInventario_Load;

            // Ocultar controles que solo deben mostrarse en modo edición
            var ctrlAgregar = FindControlByName("txtAgregarStock");
            if (ctrlAgregar != null) ctrlAgregar.Visible = false;
            if (this.Controls.Contains(label12)) label12.Visible = false;

            // Asegurar que categoría esté visible por defecto al agregar
            if (this.Controls.Contains(cmbCategoria)) cmbCategoria.Visible = true;
            if (this.Controls.Contains(lblcategoria)) lblcategoria.Visible = true;

            // Asegurar que txtCantidad sea editable por defecto (modo agregar)
            var ctrlCantidad = FindControlByName("txtCantidad");
            if (ctrlCantidad != null) ctrlCantidad.Enabled = true;
        }

        // Buscar control por nombre (busca en todo el formulario)
        private Control FindControlByName(string name)
        {
            var controles = this.Controls.Find(name, true);
            return controles.Length > 0 ? controles[0] : null;
        }

        // Obtener texto de un control (soporta controles personalizados con propiedad "Texts" o la estándar "Text")
        private string GetControlText(string name)
        {
            var c = FindControlByName(name);
            if (c == null) return string.Empty;

            var tProp = c.GetType().GetProperty("Texts");
            if (tProp != null)
            {
                var val = tProp.GetValue(c);
                return val?.ToString() ?? string.Empty;
            }

            var textProp = c.GetType().GetProperty("Text");
            if (textProp != null)
            {
                var val = textProp.GetValue(c);
                return val?.ToString() ?? string.Empty;
            }

            return string.Empty;
        }

        // Asignar texto a un control (soporta "Texts" o "Text")
        private void SetControlText(string name, string value)
        {
            var c = FindControlByName(name);
            if (c == null) return;

            var tProp = c.GetType().GetProperty("Texts");
            if (tProp != null && tProp.CanWrite)
            {
                tProp.SetValue(c, value ?? string.Empty);
                return;
            }

            var textProp = c.GetType().GetProperty("Text");
            if (textProp != null && textProp.CanWrite)
            {
                textProp.SetValue(c, value ?? string.Empty);
            }
        }

        // Obtener texto de categoría robusto (si el control está enlazado a DataTable devuelve NombreCategoria en lugar del id)
        private string GetCategoriaText()
        {
            if (cmbCategoria == null) return string.Empty;

            // 1) Preferir Text si está presente
            if (!string.IsNullOrWhiteSpace(cmbCategoria.Text)) return cmbCategoria.Text.Trim();

            var tipo = cmbCategoria.GetType();

            // 2) Intentar SelectedItem -> DataRowView.NombreCategoria
            var propSelectedItem = tipo.GetProperty("SelectedItem");
            if (propSelectedItem != null)
            {
                var sel = propSelectedItem.GetValue(cmbCategoria);
                if (sel is DataRowView drv && drv.Row.Table.Columns.Contains("NombreCategoria"))
                    return drv["NombreCategoria"]?.ToString() ?? string.Empty;
                if (sel != null) return sel.ToString();
            }

            // 3) Si hay SelectedValue y DataSource es DataTable, buscar fila que tenga ValueMember = SelectedValue y devolver NombreCategoria
            var propSelectedValue = tipo.GetProperty("SelectedValue");
            if (propSelectedValue != null)
            {
                var val = propSelectedValue.GetValue(cmbCategoria);
                if (val != null)
                {
                    if (cmbCategoria.DataSource is DataTable dt)
                    {
                        var propValueMember = tipo.GetProperty("ValueMember");
                        var valueMemberName = propValueMember != null ? propValueMember.GetValue(cmbCategoria) as string : null;
                        if (string.IsNullOrWhiteSpace(valueMemberName))
                        {
                            valueMemberName = "IdCategoria";
                        }

                        var row = dt.Rows.Cast<DataRow>()
                                    .FirstOrDefault(r => string.Equals(Convert.ToString(r[valueMemberName]), Convert.ToString(val), StringComparison.OrdinalIgnoreCase));
                        if (row != null && dt.Columns.Contains("NombreCategoria"))
                        {
                            return Convert.ToString(row["NombreCategoria"]) ?? string.Empty;
                        }
                    }
                    return val.ToString();
                }
            }

            // 4) Intentar SelectedIndex + Items (cuando Items contienen DataRowView u otros objetos)
            var propSelectedIndex = tipo.GetProperty("SelectedIndex");
            var propItems = tipo.GetProperty("Items");
            if (propSelectedIndex != null && propItems != null)
            {
                var idxObj = propSelectedIndex.GetValue(cmbCategoria);
                if (idxObj is int idx && idx >= 0)
                {
                    var itemsObj = propItems.GetValue(cmbCategoria) as IList;
                    if (itemsObj != null && idx < itemsObj.Count)
                    {
                        var item = itemsObj[idx];
                        if (item is DataRowView drv2 && drv2.Row.Table.Columns.Contains("NombreCategoria"))
                            return drv2["NombreCategoria"]?.ToString() ?? string.Empty;
                        if (item != null) return item.ToString();
                    }
                }
            }

            return string.Empty;
        }

        private void SelectCategoriaByText(string text)
        {
            if (cmbCategoria == null) return;
            if (string.IsNullOrWhiteSpace(text))
            {
                cmbCategoria.SelectedIndex = -1;
                return;
            }

            if (cmbCategoria.DataSource is DataTable dt)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    var row = dt.Rows[i];
                    if (string.Equals(Convert.ToString(row["NombreCategoria"]), text, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbCategoria.SelectedIndex = i;
                        return;
                    }
                }
            }

            for (int i = 0; i < cmbCategoria.Items.Count; i++)
            {
                var item = cmbCategoria.Items[i];
                string itemText;
                if (item is DataRowView drvItem && drvItem.Row.Table.Columns.Contains("NombreCategoria"))
                {
                    itemText = drvItem["NombreCategoria"]?.ToString() ?? string.Empty;
                }
                else
                {
                    itemText = item?.ToString() ?? string.Empty;
                }

                if (string.Equals(itemText, text, StringComparison.OrdinalIgnoreCase))
                {
                    cmbCategoria.SelectedIndex = i;
                    return;
                }
            }

            cmbCategoria.SelectedIndex = -1;
        }

        public void CargarParaEdicionInventario(CapaEntidades.Inventario c)
        {
            if (c == null) return;

            editingInventario = c;

            // RJTextBox personalizado tiene propiedad "Texts" — usamos SetControlText para asegurar compatibilidad
            SetControlText("txtCodigoBarras", editingInventario.CodigoProducto);
            SetControlText("txtNombreProducto", editingInventario.Nombre);
            SetControlText("txtDescripcion", editingInventario.Descripcion);

            // Seleccionar categoría por texto (no por id)
            SelectCategoriaByText(editingInventario.Categoria);

            SetControlText("txtPrecioCompra", editingInventario.PrecioCompra);
            SetControlText("txtPrecioVenta", editingInventario.PrecioVenta);
            SetControlText("txtGarantia", editingInventario.GarantiaRecomendada);
            SetControlText("txtCantidad", editingInventario.Stock.ToString());

            try
            {
                var ultima = dao.ObtenerUltimaCompraPorCodigo(editingInventario.CodigoProducto);
                if (ultima != null)
                {
                    SetControlText("txtProveedor", ultima.Proveedor ?? string.Empty);

                    if (!string.IsNullOrWhiteSpace(ultima.Categoria))
                        SelectCategoriaByText(ultima.Categoria);
                }
            }
            catch { }

            // Mostrar controles de "agregar stock" y ocultar categoría en modo edición
            var ctrlAgregar = FindControlByName("txtAgregarStock");
            if (ctrlAgregar != null)
            {
                ctrlAgregar.Enabled = true;
                ctrlAgregar.Visible = true;
                SetControlText("txtAgregarStock", "0");
            }
            if (this.Controls.Contains(label12)) label12.Visible = true;

            // Ocultar categoría cuando viene en modo edición
            if (this.Controls.Contains(cmbCategoria)) cmbCategoria.Visible = false;
            if (this.Controls.Contains(lblcategoria)) lblcategoria.Visible = false;

            // Hacer txtCantidad solo lectura en modo edición (mostrar valor pero no permitir edición)
            var ctrlCantidad = FindControlByName("txtCantidad");
            if (ctrlCantidad != null) ctrlCantidad.Enabled = false;

            btnAgregarCliente.Text = "Guardar";
            btnAgregarCliente.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            btnAgregarCliente.BackColor = Color.MediumSeaGreen;
        }

        private void FrmAgregarInventario_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            CargarCategorias();
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(GetControlText("txtCodigoBarras")))
                {
                    MessageBox.Show("Campo Codigo de barras no puede ser vacio");
                    return;
                }
                if (string.IsNullOrWhiteSpace(GetControlText("txtNombreProducto")))
                {
                    MessageBox.Show("Campo Nombre de producto no puede ser vacio");
                    return;
                }
                if (string.IsNullOrWhiteSpace(GetControlText("txtPrecioCompra")))
                {
                    MessageBox.Show("Campo precio de compra no puede ser vacio");
                    return;
                }
                if (string.IsNullOrWhiteSpace(GetControlText("txtPrecioVenta")))
                {
                    MessageBox.Show("Campo precio de venta no puede ser vacio");
                    return;
                }
                if (string.IsNullOrWhiteSpace(GetControlText("txtCantidad")) && editingInventario == null)
                {
                    MessageBox.Show("Campo cantidad no puede ser vacio");
                    return;
                }

                // Valores recogidos desde controles
                string proveedorText = GetControlText("txtProveedor");
                string agregarStockText = GetControlText("txtAgregarStock");
                string categoriaText = GetCategoriaText();
                string nuevoCodigo = GetControlText("txtCodigoBarras").Trim();

                // --- Validación: evitar códigos duplicados ---
                if (editingInventario == null)
                {
                    // Modo inserción: si existe código, impedir insertar
                    if (dao.ExisteCodigoProducto(nuevoCodigo))
                    {
                        MessageBox.Show("El código de producto ya existe en inventario. Use otro código o edite el producto existente.");
                        return;
                    }
                }
                else
                {
                    // Modo edición: si cambió el código y el nuevo ya existe (en otro registro), impedir
                    string codigoAnterior = editingInventario.CodigoProducto ?? string.Empty;
                    if (!string.Equals(codigoAnterior.Trim(), nuevoCodigo, StringComparison.OrdinalIgnoreCase))
                    {
                        if (dao.ExisteCodigoProducto(nuevoCodigo, editingInventario.IdProducto))
                        {
                            MessageBox.Show("El código de producto ya existe en inventario. Use otro código.");
                            return;
                        }
                    }
                }
                // --- Fin validación duplicados ---

                if (editingInventario != null)
                {
                    // Modo edición: actualizar la entidad y persistir
                    editingInventario.CodigoProducto = nuevoCodigo;
                    editingInventario.Nombre = GetControlText("txtNombreProducto").Trim();
                    editingInventario.Descripcion = GetControlText("txtDescripcion").Trim();
                    editingInventario.Categoria = categoriaText;
                    editingInventario.PrecioCompra = GetControlText("txtPrecioCompra").Trim();
                    editingInventario.PrecioVenta = GetControlText("txtPrecioVenta").Trim();
                    editingInventario.GarantiaRecomendada = GetControlText("txtGarantia").Trim();

                    int currentStock = editingInventario.Stock;
                    int addStock = 0;
                    int.TryParse(agregarStockText, out addStock);

                    if (addStock > 0)
                    {
                        editingInventario.Stock = currentStock + addStock;

                        var compra = new Compra()
                        {
                            CodigoProductoCompra = editingInventario.CodigoProducto,
                            Nombre = GetControlText("txtNombreProducto").Trim(),
                            Cantidad = addStock,
                            Categoria = categoriaText,
                            Valor = GetControlText("txtPrecioCompra").Trim(),
                            Proveedor = string.IsNullOrWhiteSpace(proveedorText) ? null : proveedorText.Trim(),
                            Fecha = DateTime.Now
                        };
                        dao.InsertarCompra(compra);
                    }
                    else
                    {
                        if (int.TryParse(GetControlText("txtCantidad").Trim(), out int stockVal))
                            editingInventario.Stock = stockVal;
                    }

                    dao.ModificarInventario(editingInventario);

                    MessageBox.Show("Producto actualizado correctamente.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Modo inserción
                    var p = new CapaEntidades.Inventario()
                    {
                        CodigoProducto = nuevoCodigo,
                        Nombre = GetControlText("txtNombreProducto").Trim(),
                        Descripcion = GetControlText("txtDescripcion").Trim(),
                        Categoria = categoriaText,
                        PrecioCompra = GetControlText("txtPrecioCompra").Trim(),
                        PrecioVenta = GetControlText("txtPrecioVenta").Trim(),
                        GarantiaRecomendada = GetControlText("txtGarantia").Trim(),
                        Stock = int.TryParse(GetControlText("txtCantidad").Trim(), out int s) ? s : 0
                    };

                    dao.InsertarInventario(p);

                    var compraInicial = new Compra()
                    {
                        CodigoProductoCompra = p.CodigoProducto,
                        Nombre = p.Nombre,
                        Cantidad = p.Stock,
                        Categoria = p.Categoria,
                        Valor = p.PrecioCompra,
                        Proveedor = string.IsNullOrWhiteSpace(proveedorText) ? null : proveedorText.Trim(),
                        Fecha = DateTime.Now
                    };
                    dao.InsertarCompra(compraInicial);

                    LimpiarCampos();
                    MessageBox.Show("Producto agregado correctamente a inventario y registrado en Compras.");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar Producto a inventario: " + ex.Message);
            }
        }

        void CargarCategorias()
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT IdCategoria, NombreCategoria FROM Categoria", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (cmbCategoria == null) throw new InvalidOperationException("cmbCategoria no fue inicializado por el diseñador.");

                    cmbCategoria.DisplayMember = "NombreCategoria";
                    cmbCategoria.ValueMember = "IdCategoria";
                    cmbCategoria.DataSource = dt;
                    cmbCategoria.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            SetControlText("txtCodigoBarras", "");
            SetControlText("txtNombreProducto", "");
            SetControlText("txtDescripcion", "");
            SetControlText("txtPrecioVenta", "");
            SetControlText("txtPrecioCompra", "");
            SetControlText("txtGarantia", "");
            SetControlText("txtCantidad", "");

            SetControlText("txtProveedor", "");
            var ctrlAgregar = FindControlByName("txtAgregarStock");
            if (ctrlAgregar != null) { SetControlText("txtAgregarStock", "0"); ctrlAgregar.Enabled = false; ctrlAgregar.Visible = false; }
            if (this.Controls.Contains(label12)) label12.Visible = false;

            // restaurar visibilidad de categoría para nuevo registro
            if (this.Controls.Contains(cmbCategoria)) cmbCategoria.Visible = true;
            if (this.Controls.Contains(lblcategoria)) lblcategoria.Visible = true;

            // restaurar edición de cantidad para nuevo registro
            var ctrlCantidad = FindControlByName("txtCantidad");
            if (ctrlCantidad != null) ctrlCantidad.Enabled = true;

            editingInventario = null;
            btnAgregarCliente.Text = "Agregar";
            btnAgregarCliente.IconChar = FontAwesome.Sharp.IconChar.Plus;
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
    }
}