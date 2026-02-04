using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace facturacionFYE.Resources
{
    [DefaultEvent("SelectedIndexChanged")]
    public partial class RJComboBox : UserControl
    {
        // fields
        // Nota: no volver a declarar 'comboBox1' si existe en el archivo designer (evita ambigüedad)
        private Label placeholderLabel;

        private Color borderColor = Color.MediumSlateBlue;
        private Color borderFocusColor = Color.HotPink;
        private int borderSize = 2;
        private int borderRadius = 0;
        private bool isFocused = false;

        // ctor
        public RJComboBox()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Si el designer ya declara comboBox1, aquí simplemente lo usamos (se asignará/reutilizará)
            this.comboBox1 = this.comboBox1 ?? new ComboBox();
            this.placeholderLabel = new Label();

            // comboBox
            comboBox1.Dock = DockStyle.Fill;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.DrawMode = DrawMode.OwnerDrawFixed;
            comboBox1.DrawItem += ComboBox1_DrawItem;
            comboBox1.SelectedIndexChanged += (s, e) => UpdatePlaceholderVisibility();
            comboBox1.TextChanged += (s, e) => UpdatePlaceholderVisibility();
            comboBox1.Enter += (s, e) => { isFocused = true; Invalidate(); UpdatePlaceholderVisibility(); };
            comboBox1.Leave += (s, e) => { isFocused = false; Invalidate(); UpdatePlaceholderVisibility(); };

            // placeholder label sits above comboBox content to simulate placeholder
            placeholderLabel.Dock = DockStyle.Fill;
            placeholderLabel.TextAlign = ContentAlignment.MiddleLeft;
            placeholderLabel.ForeColor = Color.DarkGray;
            placeholderLabel.BackColor = Color.Transparent;
            placeholderLabel.Padding = new Padding(6, 0, 0, 0);
            placeholderLabel.Click += (s, e) =>
            {
                comboBox1.Focus();
                comboBox1.DroppedDown = true;
            };

            this.Controls.Add(placeholderLabel);
            this.Controls.Add(comboBox1);

            // default size
            this.MinimumSize = new Size(100, 30);
            this.Padding = new Padding(5);
            this.BackColor = SystemColors.Window;

            UpdatePlaceholderVisibility();
        }

        // Draw items (fallback to default except when no items)
        private void ComboBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index >= 0 && e.Index < comboBox1.Items.Count)
            {
                string text = comboBox1.GetItemText(comboBox1.Items[e.Index]);
                using (SolidBrush br = new SolidBrush(e.ForeColor))
                {
                    e.Graphics.DrawString(text, e.Font, br, e.Bounds);
                }
            }
            e.DrawFocusRectangle();
        }

        // Properties (expose common ComboBox ones)
        [Category("RJ ComboBox")]
        public object DataSource
        {
            get => comboBox1.DataSource;
            set => comboBox1.DataSource = value;
        }

        [Category("RJ ComboBox")]
        public string DisplayMember
        {
            get => comboBox1.DisplayMember;
            set => comboBox1.DisplayMember = value;
        }

        [Category("RJ ComboBox")]
        public string ValueMember
        {
            get => comboBox1.ValueMember;
            set => comboBox1.ValueMember = value;
        }

        [Category("RJ ComboBox")]
        public object SelectedValue
        {
            get => comboBox1.SelectedValue;
            set => comboBox1.SelectedValue = value;
        }

        [Category("RJ ComboBox")]
        public int SelectedIndex
        {
            get => comboBox1.SelectedIndex;
            set => comboBox1.SelectedIndex = value;
        }

        [Category("RJ ComboBox")]
        public ComboBox.ObjectCollection Items => comboBox1.Items;

        [Category("RJ ComboBox")]
        public ComboBoxStyle DropDownStyle
        {
            get => comboBox1.DropDownStyle;
            set => comboBox1.DropDownStyle = value;
        }

        // Visual properties
        [Category("RJ ComboBox")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("RJ ComboBox")]
        public Color BorderFocusColor
        {
            get => borderFocusColor;
            set { borderFocusColor = value; Invalidate(); }
        }

        [Category("RJ ComboBox")]
        public int BorderSize
        {
            get => borderSize;
            set { borderSize = Math.Max(1, value); Invalidate(); }
        }

        [Category("RJ ComboBox")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("RJ ComboBox")]
        public string PlaceholderText
        {
            get => placeholderLabel.Text;
            set { placeholderLabel.Text = value; UpdatePlaceholderVisibility(); }
        }

        [Category("RJ ComboBox")]
        public Color PlaceholderColor
        {
            get => placeholderLabel.ForeColor;
            set { placeholderLabel.ForeColor = value; }
        }

        // Event passthrough (sin 'new')
        public event EventHandler SelectedIndexChanged
        {
            add => comboBox1.SelectedIndexChanged += value;
            remove => comboBox1.SelectedIndexChanged -= value;
        }

        public event EventHandler TextsChanged
        {
            add => comboBox1.TextChanged += value;
            remove => comboBox1.TextChanged -= value;
        }

        // Helper
        private void UpdatePlaceholderVisibility()
        {
            bool show = string.IsNullOrEmpty(comboBox1.Text) && comboBox1.SelectedIndex == -1;
            placeholderLabel.Visible = show;
        }

        // Painting rounded border
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectBorderSmooth = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectBorderSmooth, -borderSize, -borderSize);

            using (GraphicsPath pathBorderSmooth = GetFigurePath(rectBorderSmooth, borderRadius))
            using (GraphicsPath pathBorder = GetFigurePath(rectBorder, Math.Max(0, borderRadius - borderSize)))
            using (Pen penBorderSmooth = new Pen(this.Parent?.BackColor ?? SystemColors.Control, borderSize))
            using (Pen penBorder = new Pen(isFocused ? borderFocusColor : borderColor, borderSize))
            {
                this.Region = new Region(pathBorderSmooth);
                g.DrawPath(penBorderSmooth, pathBorderSmooth);
                g.DrawPath(penBorder, pathBorder);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            // keep reasonable height
            if (!DesignMode)
            {
                // nothing special
            }
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            float curveSize = radius * 2F;
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Expose Focus and Text
        public new void Focus() => comboBox1.Focus();
        public string Texts
        {
            get => comboBox1.Text;
            set => comboBox1.Text = value;
        }
    }
}