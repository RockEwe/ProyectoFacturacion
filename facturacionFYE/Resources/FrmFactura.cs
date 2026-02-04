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
using System.Drawing.Printing;
using System.IO;

namespace facturacionFYE.Resources
{
    public partial class Facturacion : Form
    {
        private Timer relojTimer;
        private FacturacioDAO daoFact = new FacturacioDAO(); // instancia para consultas usadas en el formulario
        private InventarioDAO inventarioDAO = new InventarioDAO();

        // Estructura auxiliar para imprimir
        private class TicketItem
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public decimal Precio { get; set; }
            public int Cantidad { get; set; }
            public string Garantia { get; set; }
            public string Categoria { get; set; }
        }

        public Facturacion()
        {
            InitializeComponent();

            // Forzar valores que el diseñador puede no conservar en runtime
         
            
            if (this.BtnEliminarProducto != null)
            {
                this.BtnEliminarProducto.AutoSize = false;
                this.BtnEliminarProducto.IconSize = 20;
                this.BtnEliminarProducto.BorderRadius = 15;
            }
            if (this.BtnBuscarProductos != null)
            {
                this.BtnBuscarProductos.AutoSize = false;
                this.BtnBuscarProductos.IconSize = 20;
                this.BtnBuscarProductos.BorderRadius = 15;
            }
            if (this.BtnBuscarCliente != null)
            {
                this.BtnBuscarCliente.AutoSize = false;
                this.BtnBuscarCliente.IconSize = 20;
                this.BtnBuscarCliente.BorderRadius = 15;
                this.BtnBuscarCliente.Click += BtnBuscarCliente_Click; // suscribir evento
            }

            // Bloquear la edición de los campos: nombre cliente, teléfono cliente y vendedor
            // Usamos Enabled = false para asegurar que el usuario no pueda editar.
            if (this.txtNombreCliente != null)
                this.txtNombreCliente.Enabled = false;
            if (this.txtClienteTelefono != null)
                this.txtClienteTelefono.Enabled = false;
            if (this.txtVendedor != null)
                this.txtVendedor.Enabled = false;

            // Suscribir eventos para búsqueda de producto, cálculo y facturación
            if (this.BtnBuscarProductos != null)
                this.BtnBuscarProductos.Click += BtnBuscarProductos_Click;
            if (this.txtEnvio != null)
                this.txtEnvio.TextChanged += AnyAmount_TextChanged;
            if (this.txtDescuento != null)
                this.txtDescuento.TextChanged += AnyAmount_TextChanged;
            if (this.txtPago != null)
                this.txtPago.TextChanged += TxtPago_TextChanged;
            if (this.rbEfectivo != null)
                this.rbEfectivo.CheckedChanged += RbPago_CheckedChanged;
            if (this.rbTransferencia != null)
                this.rbTransferencia.CheckedChanged += RbPago_CheckedChanged;
            if (this.btnFacturar != null)
                this.btnFacturar.Click += BtnFacturar_Click;

            this.Load += FrmFactura_Load;
        }

        private void FrmFactura_Load(object sender, EventArgs e)
        {
            relojTimer = new Timer();
            relojTimer.Tick += new EventHandler(HoraMenu);
            relojTimer.Interval = 1000;
            relojTimer.Start();

            HoraMenu(null, EventArgs.Empty);

            // Mostrar nombre del vendedor (usuario logueado)
            try
            {
                string vendedor = daoFact.ObtenerNombreUsuarioActual();
                // RJTextBox usa la propiedad Texts
                if (!string.IsNullOrWhiteSpace(vendedor))
                    txtVendedor.Texts = vendedor;
            }
            catch { }

            // Asegurar columnas del dgv
            EnsureDgvColumns();

            // Aplicar modo de pago inicial
            ApplyPaymentMode();
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                string q = txtBusquedaCliente.Texts?.Trim();
                if (string.IsNullOrWhiteSpace(q))
                {
                    System.Windows.Forms.MessageBox.Show("Ingrese nombre o número de cliente para buscar.");
                    return;
                }

                var cliente = daoFact.BuscarClientePorNombreOTelefono(q);
                if (cliente != null)
                {
                    txtNombreCliente.Texts = cliente.Nombre ?? "";
                    txtClienteTelefono.Texts = cliente.Telefono ?? "";
                }
                else
                {
                    var resp = System.Windows.Forms.MessageBox.Show("Cliente no encontrado. ¿Desea crear uno nuevo?", "Buscar cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resp == DialogResult.Yes)
                    {
                        using (var frm = new FrmClienteNuevo())
                        {
                            var result = frm.ShowDialog();
                            if (result == DialogResult.OK)
                            {
                                // reintentar buscar por el mismo query para rellenar campos si fue creado
                                var creado = daoFact.BuscarClientePorNombreOTelefono(q);
                                if (creado != null)
                                {
                                    txtNombreCliente.Texts = creado.Nombre ?? "";
                                    txtClienteTelefono.Texts = creado.Telefono ?? "";
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error al buscar cliente: " + ex.Message);
            }
        }

        // Asegura las columnas necesarias en dgvCompra
        private void EnsureDgvColumns()
        {
            if (dgvCompra == null) return;
            if (dgvCompra.Columns.Count > 0) return;

            dgvCompra.Columns.Clear();
            dgvCompra.AutoGenerateColumns = false;

            dgvCompra.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Codigo", HeaderText = "Código", DataPropertyName = "Codigo" });
            dgvCompra.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Nombre", HeaderText = "Nombre", DataPropertyName = "Nombre" });
            dgvCompra.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Descripcion", HeaderText = "Descripción", DataPropertyName = "Descripcion" });
            dgvCompra.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Precio", HeaderText = "Precio", DataPropertyName = "Precio" });
            dgvCompra.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Cantidad", HeaderText = "Cantidad", DataPropertyName = "Cantidad" });
            dgvCompra.Columns.Add(new DataGridViewTextBoxColumn() { Name = "Garantia", HeaderText = "Garantía", DataPropertyName = "Garantia" });
            // columna oculta para categoría (no mostrarla en la grilla pero la necesitamos para insertar en BD)
            var colCat = new DataGridViewTextBoxColumn() { Name = "Categoria", HeaderText = "Categoria", DataPropertyName = "Categoria", Visible = false };
            dgvCompra.Columns.Add(colCat);

            dgvCompra.AllowUserToAddRows = false;
            dgvCompra.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCompra.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Evento: buscar producto por código de barras y agregar a dgvCompra
        private void BtnBuscarProductos_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtBusquedaProducto.Texts?.Trim();
                if (string.IsNullOrWhiteSpace(codigo))
                {
                    MessageBox.Show("Ingrese código de barras del producto.");
                    return;
                }

                var prod = inventarioDAO.ObtenerProductoPorCodigo(codigo);
                if (prod == null)
                {
                    MessageBox.Show("Producto no encontrado en inventario.");
                    // limpiar campo de búsqueda si no existe y enfocar
                    if (this.txtBusquedaProducto != null) { this.txtBusquedaProducto.Texts = ""; this.txtBusquedaProducto.Focus(); }
                    return;
                }

                // validar stock antes de agregar
                if (prod.Stock <= 0)
                {
                    MessageBox.Show($"El producto '{prod.Nombre}' no tiene stock disponible ({prod.Stock}). No se puede agregar.");
                    if (this.txtBusquedaProducto != null) { this.txtBusquedaProducto.Texts = ""; this.txtBusquedaProducto.Focus(); }
                    return;
                }

                EnsureDgvColumns();

                // Si ya existe la fila para ese código, aumentar cantidad (pero validar no exceder stock)
                foreach (DataGridViewRow row in dgvCompra.Rows)
                {
                    var existing = Convert.ToString(row.Cells["Codigo"].Value);
                    if (string.Equals(existing, prod.CodigoProducto, StringComparison.OrdinalIgnoreCase))
                    {
                        int qty = 1;
                        int.TryParse(Convert.ToString(row.Cells["Cantidad"].Value), out qty);

                        // no permitir sobrepasar stock
                        if (qty + 1 > prod.Stock)
                        {
                            MessageBox.Show($"No hay suficiente stock para aumentar la cantidad. Stock disponible: {prod.Stock}");
                            if (this.txtBusquedaProducto != null) { this.txtBusquedaProducto.Texts = ""; this.txtBusquedaProducto.Focus(); }
                            return;
                        }

                        qty++;
                        row.Cells["Cantidad"].Value = qty.ToString();
                        UpdateTotals();
                        if (this.txtBusquedaProducto != null) { this.txtBusquedaProducto.Texts = ""; this.txtBusquedaProducto.Focus(); }
                        return;
                    }
                }

                // Agregar nueva fila
                decimal precio = 0m;
                decimal.TryParse(prod.PrecioVenta?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out precio);

                dgvCompra.Rows.Add(
                    prod.CodigoProducto ?? "",
                    prod.Nombre ?? "",
                    prod.Descripcion ?? "",
                    precio.ToString("0.00"),
                    "1",
                    prod.GarantiaRecomendada ?? "",
                    prod.Categoria ?? ""
                );

                // limpiar campo de búsqueda para entrada rápida
                if (this.txtBusquedaProducto != null) { this.txtBusquedaProducto.Texts = ""; this.txtBusquedaProducto.Focus(); }

                UpdateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar/agregar producto: " + ex.Message);
            }
        }

        // Recalcula subtotal y total
        private void UpdateTotals()
        {
            try
            {
                decimal subtotal = 0m;
                foreach (DataGridViewRow row in dgvCompra.Rows)
                {
                    decimal precio = 0m;
                    int cantidad = 0;
                    decimal.TryParse(Convert.ToString(row.Cells["Precio"].Value), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out precio);
                    int.TryParse(Convert.ToString(row.Cells["Cantidad"].Value), out cantidad);
                    subtotal += precio * cantidad;
                }

                txtSubtotal.Texts = subtotal.ToString("0.00");

                decimal envio = 0m;
                decimal descuento = 0m;
                decimal.TryParse(txtEnvio.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out envio);
                decimal.TryParse(txtDescuento.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out descuento);

                decimal total = subtotal + envio - descuento;
                if (total < 0) total = 0;
                txtTotal.Texts = total.ToString("0.00");

                // Actualizar pago / cambio
                UpdateCambio();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error UpdateTotals: " + ex.Message);
            }
        }

        private void AnyAmount_TextChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void TxtPago_TextChanged(object sender, EventArgs e)
        {
            UpdateCambio();
        }

        private void RbPago_CheckedChanged(object sender, EventArgs e)
        {
            ApplyPaymentMode();
        }

        private void ApplyPaymentMode()
        {
            if (rbEfectivo != null && rbTransferencia != null && txtPago != null && lblCambio != null)
            {
                if (rbEfectivo.Checked)
                {
                    txtPago.Enabled = true;
                    lblCambio.Visible = true;
                }
                else if (rbTransferencia.Checked)
                {
                    // transferencia: el pago no debe ser editable, ocultar cambio
                    txtPago.Enabled = false;
                    txtPago.Texts = txtTotal.Texts;
                    lblCambio.Visible = false;
                }
                else
                {
                    // ninguno seleccionado: mantener pago editable por defecto y ocultar cambio
                    txtPago.Enabled = true;
                    lblCambio.Visible = false;
                }
            }
            UpdateCambio();
        }

        private void UpdateCambio()
        {
            try
            {
                // Si transferencia está seleccionada mostramos/ocultamos y no calculamos cambio
                if (rbTransferencia != null && rbTransferencia.Checked)
                {
                    if (lblCambio != null) lblCambio.Visible = false;
                    return;
                }

                if (lblCambio != null) lblCambio.Visible = true;

                decimal total = 0m;
                decimal.TryParse(txtTotal.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out total);

                decimal pago = 0m;
                decimal.TryParse(txtPago.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out pago);

                decimal diff = pago - total;
                if (diff >= 0)
                {
                    lblCambio.Text = "C$ " + diff.ToString("0.00");
                }
                else
                {
                    lblCambio.Text = "Falta C$ " + Math.Abs(diff).ToString("0.00");
                }
            }
            catch
            {
                if (lblCambio != null) lblCambio.Text = "C$ 0";
            }
        }

        private void BtnFacturar_Click(object sender, EventArgs e)
        {
            try
            {
                // validar método de pago seleccionado
                if ((rbEfectivo == null || !rbEfectivo.Checked) && (rbTransferencia == null || !rbTransferencia.Checked))
                {
                    MessageBox.Show("Seleccione un método de pago (Efectivo o Transferencia) antes de facturar.");
                    return;
                }

                if (dgvCompra.Rows.Count == 0)
                {
                    MessageBox.Show("No hay productos para facturar.");
                    return;
                }

                string vendedor = txtVendedor.Texts ?? "";
                string cliente = txtNombreCliente.Texts ?? "";
                string metodoPago = rbEfectivo != null && rbEfectivo.Checked ? "Efectivo" : "Transferencia";
                int envio = 0;
                int descuento = 0;
                int.TryParse(txtEnvio.Texts, out envio);
                int.TryParse(txtDescuento.Texts, out descuento);

                DateTime fecha = DateTime.Now;

                bool allInserted = true;
                bool anyInserted = false;

                // recolectar items para impresión
                List<TicketItem> ticketItems = new List<TicketItem>();

                // Validar stock actual antes de insertar: si algún producto tiene stock 0 o stock < cantidad, abortar.
                foreach (DataGridViewRow row in dgvCompra.Rows)
                {
                    string codigo = Convert.ToString(row.Cells["Codigo"].Value) ?? "";
                    string cantidadStr = Convert.ToString(row.Cells["Cantidad"].Value) ?? "1";
                    int qty = 1;
                    int.TryParse(cantidadStr, out qty);

                    var prodDb = inventarioDAO.ObtenerProductoPorCodigo(codigo);
                    if (prodDb == null)
                    {
                        MessageBox.Show($"Producto {codigo} ya no existe en inventario. Revise la lista.");
                        return;
                    }

                    if (prodDb.Stock <= 0)
                    {
                        MessageBox.Show($"No hay stock disponible para el producto {codigo} ('{prodDb.Nombre}'). No se puede facturar.");
                        return;
                    }

                    if (prodDb.Stock < qty)
                    {
                        MessageBox.Show($"Stock insuficiente para el producto {codigo} ('{prodDb.Nombre}'). Cantidad deseada: {qty}. Stock disponible: {prodDb.Stock}.");
                        return;
                    }
                }

                foreach (DataGridViewRow row in dgvCompra.Rows)
                {
                    string codigo = Convert.ToString(row.Cells["Codigo"].Value) ?? "";
                    string nombre = Convert.ToString(row.Cells["Nombre"].Value) ?? "";
                    string descripcion = Convert.ToString(row.Cells["Descripcion"].Value) ?? "";
                    string precioStr = Convert.ToString(row.Cells["Precio"].Value) ?? "0";
                    string cantidadStr = Convert.ToString(row.Cells["Cantidad"].Value) ?? "1";
                    string garantia = Convert.ToString(row.Cells["Garantia"].Value) ?? "";
                    string categoria = Convert.ToString(row.Cells["Categoria"].Value) ?? "";

                    decimal precio = 0m;
                    int qty = 1;
                    decimal.TryParse(precioStr?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out precio);
                    int.TryParse(cantidadStr, out qty);

                    decimal valorTotalProducto = precio * qty;

                    // Guardar cada producto como una fila en Venta (Valor guardamos como string con el monto)
                    bool ok = daoFact.InsertarVenta(
                        vendedor,
                        cliente,
                        $"{codigo} - {nombre}",
                        categoria,
                        valorTotalProducto.ToString("0.00"),
                        metodoPago,
                        fecha,
                        envio,
                        descuento,
                        garantia
                    );

                    if (ok)
                    {
                        anyInserted = true;
                        ticketItems.Add(new TicketItem()
                        {
                            Codigo = codigo,
                            Nombre = nombre,
                            Descripcion = descripcion,
                            Precio = precio,
                            Cantidad = qty,
                            Garantia = garantia,
                            Categoria = categoria
                        });

                        // Intentar reducir stock en inventario; si falla lo marcamos pero seguimos
                        bool reduced = inventarioDAO.ReducirStockPorCodigo(codigo, qty);
                        if (!reduced)
                        {
                            allInserted = false;
                            // Notificar posible falta de stock para este producto
                            MessageBox.Show($"Venta registrada pero no se pudo reducir stock para el producto {codigo}. Verifique inventario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        allInserted = false;
                    }
                }

                if (anyInserted)
                {
                    if (allInserted)
                    {
                        MessageBox.Show("Venta registrada correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("Venta registrada parcialmente. Revise advertencias y el inventario.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // intentar imprimir ticket (no bloqueante)
                    try
                    {
                        decimal subtotal = 0m;
                        decimal.TryParse(txtSubtotal.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out subtotal);
                        decimal total = 0m;
                        decimal.TryParse(txtTotal.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out total);
                        decimal pago = 0m;
                        decimal.TryParse(txtPago.Texts?.Replace(",", "."), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out pago);
                        decimal cambio = pago - total;

                        // printerName vacío -> impresora por defecto del sistema
                        string printerName = ""; // si deseas una impresora concreta, pon su nombre aquí
                        PrintTicket(vendedor, cliente, fecha, ticketItems, subtotal, envio, descuento, total, pago, cambio, metodoPago, printerName);
                    }
                    catch (Exception pex)
                    {
                        MessageBox.Show("Error al imprimir ticket: " + pex.Message, "Impresión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    // limpiar grilla y valores
                    dgvCompra.Rows.Clear();
                    txtBusquedaProducto.Texts = "";
                    txtSubtotal.Texts = "0.00";
                    txtEnvio.Texts = "0";
                    txtDescuento.Texts = "0";
                    txtTotal.Texts = "0.00";
                    txtPago.Texts = "0.00";
                    lblCambio.Text = "C$ 0";

                    // Limpiar campos de cliente
                    if (this.txtNombreCliente != null) this.txtNombreCliente.Texts = "";
                    if (this.txtClienteTelefono != null) this.txtClienteTelefono.Texts = "";
                    if (this.txtBusquedaCliente != null) this.txtBusquedaCliente.Texts = "";

                    // Resetear radio buttons de pago
                    if (this.rbEfectivo != null) this.rbEfectivo.Checked = false;
                    if (this.rbTransferencia != null) this.rbTransferencia.Checked = false;
                    // Aplicar modo de pago para actualizar txtPago y lblCambio
                    ApplyPaymentMode();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar la venta. Revise logs.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al facturar: " + ex.Message);
            }
        }

        // Método que imprime el ticket en impresora térmica (usa PrintDocument).
        // printerName: si vacío -> impresora por defecto, si no vacío -> nombre de la impresora instalada.

        private Image GetLogoFromResources()
        {
            try
            {
                var rm = Properties.Resources.ResourceManager;
                // probar nombres comunes
                string[] keys = new[]
                {
            "Logo", "logo",
            "F_E_Tech_logo_transparente",
            "F&E_Tech_logo_transparente",
            "F&amp;E_Tech_logo_transparente",
            "F_E_Tech_logo_transparente_png"
        };

                foreach (var k in keys)
                {
                    try
                    {
                        var obj = rm.GetObject(k);
                        if (obj is Image img) return img;
                    }
                    catch { /* ignorar clave inválida */ }
                }

                // Si no hay propiedad conocida, recorrer el ResourceSet y devolver la primera Image
                var rs = rm.GetResourceSet(System.Globalization.CultureInfo.CurrentUICulture, true, true);
                if (rs != null)
                {
                    foreach (System.Collections.DictionaryEntry entry in rs)
                    {
                        if (entry.Value is Image img) return img;
                    }
                }
            }
            catch { /* ignorar errores de ResourceManager */ }

            // Fallback: buscar fichero físico en rutas comunes (para casos donde el .resx referencia archivos externos)
            try
            {
                string exe = Application.StartupPath;
                string[] candidates = new[]
                {
            Path.Combine(exe, "Resources", "F_E_Tech_logo_transparente.png"),
            Path.Combine(exe, "Resources", "F&E_Tech_logo_transparente.png"),
            Path.Combine(exe, "Resources", "Logo.png"),
            Path.Combine(exe, "F_E_Tech_logo_transparente.png"),
            Path.Combine(exe, "Logo.png")
        };

                foreach (var c in candidates)
                {
                    if (File.Exists(c))
                    {
                        try { return Image.FromFile(c); } catch { /* continuar buscando */ }
                    }
                }
            }
            catch { /* ignorar IO errors */ }

            return null;
        }

        private void PrintTicket(string vendedor, string cliente, DateTime fecha, List<TicketItem> items, decimal subtotal, int envio, int descuento, decimal total, decimal pago, decimal cambio, string metodoPago, string printerName = "")
        {
            if (items == null)
                items = new List<TicketItem>();

            PrintDocument pd = new PrintDocument();

            if (!string.IsNullOrWhiteSpace(printerName))
                pd.PrinterSettings.PrinterName = printerName;

            pd.DefaultPageSettings.Margins = new Margins(2, 2, 2, 2);

            const int LINE_WIDTH = 30;
            List<string> lines = new List<string>();

            string Center(string text)
            {
                if (string.IsNullOrEmpty(text)) return "";
                if (text.Length >= LINE_WIDTH) return text.Substring(0, LINE_WIDTH);
                int left = (LINE_WIDTH - text.Length) / 2;
                return new string(' ', left) + text;
            }

            IEnumerable<string> Wrap(string text)
            {
                if (string.IsNullOrEmpty(text))
                    yield break;
                for (int i = 0; i < text.Length; i += LINE_WIDTH)
                    yield return text.Substring(i, Math.Min(LINE_WIDTH, text.Length - i));
            }

            string LR(string left, string right)
            {
                if (right == null) right = "";
                if (right.Length > 12) right = right.Substring(0, 12);
                if (left.Length + right.Length >= LINE_WIDTH)
                    left = left.Substring(0, Math.Max(0, LINE_WIDTH - right.Length - 1));
                int spaces = LINE_WIDTH - left.Length - right.Length;
                if (spaces < 1) spaces = 1;
                return left + new string(' ', spaces) + right;
            }

            // Contenido
            lines.Add(Center("+505 8900-0892"));
            lines.Add(Center("TICKET DE VENTA"));
            lines.Add(Center($"Fecha {fecha:dd/MM/yyyy}"));
            lines.Add($"Vendedor: {vendedor}");
            lines.Add($"Cliente: {cliente}");
            lines.Add("");
            lines.Add(LR("Producto", "Cant x PU"));
            lines.Add(new string('-', LINE_WIDTH));

            foreach (var it in items)
            {
                foreach (var l in Wrap(it.Nombre ?? ""))
                    lines.Add(l);

                string precio = it.Precio % 1 == 0 ? it.Precio.ToString("0") : it.Precio.ToString("0.00");
                lines.Add(LR("", $"{it.Cantidad} x {precio}"));

                if (!string.IsNullOrWhiteSpace(it.Garantia))
                    lines.Add($"Garantía: {it.Garantia}");

                lines.Add("");
            }

            lines.Add(new string('-', LINE_WIDTH));
            lines.Add(LR("Subtotal:", "C$ " + subtotal.ToString("0.##")));
            lines.Add(LR("Envío:", "C$ " + envio.ToString("0")));
            lines.Add(LR("Descuento:", "C$ " + descuento.ToString("0")));
            lines.Add(LR("TOTAL:", "C$ " + total.ToString("0.##")));
            lines.Add(LR("Método:", metodoPago));
            lines.Add(LR("Pago:", "C$ " + pago.ToString("0.##")));
            lines.Add(LR("Cambio:", "C$ " + (cambio > 0 ? cambio.ToString("0.##") : "0")));
            lines.Add("");
            lines.Add(Center("Gracias por su compra"));

            int index = 0;

            // obtener logo de forma robusta
            Image logo = GetLogoFromResources();

            pd.PrintPage += (s, ev) =>
            {
                using (Font font = new Font("Consolas", 7.5f))
                {
                    float y = ev.MarginBounds.Top;
                    float lineHeight = font.GetHeight(ev.Graphics);

                    // dibujar logo si hay
                    if (logo != null)
                    {
                        int maxWidth = ev.MarginBounds.Width;
                        int logoWidth = Math.Min(maxWidth, logo.Width); // no ampliar más del original
                        if (logoWidth <= 0) logoWidth = Math.Min(maxWidth, 200);
                        int logoHeight = (int)((float)logo.Height / Math.Max(1, logo.Width) * logoWidth);
                        int x = ev.MarginBounds.Left + (maxWidth - logoWidth) / 2;
                        ev.Graphics.DrawImage(logo, x, (int)y, logoWidth, logoHeight);
                        y += logoHeight + 5;
                    }

                    while (index < lines.Count)
                    {
                        if (y + lineHeight > ev.MarginBounds.Bottom)
                        {
                            ev.HasMorePages = true;
                            return;
                        }

                        ev.Graphics.DrawString(lines[index], font, Brushes.Black, ev.MarginBounds.Left, y);
                        y += lineHeight;
                        index++;
                    }

                    ev.HasMorePages = false;
                    index = 0;
                }
            };

            if (!pd.PrinterSettings.IsValid)
                throw new InvalidOperationException("No hay impresora válida.");

            pd.Print();
        }


        public void HoraMenu(object sender, EventArgs e)
        {
            lblReloj.Text = DateTime.Now.ToString("hh:mm:ss tt");
            lblFecha.Text = DateTime.Now.ToLongDateString();
        }
    }
}