using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace facturacionFYE.Resources
{
    public class RoundedIconButton : IconButton
    {
        private int borderRadius = 15;
        private int borderSize = 0;
        private Color borderColor = Color.PaleVioletRed;

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                if (value >= 0)
                {
                    borderRadius = value;
                    this.Invalidate();
                }
            }
        }

        [Category("Appearance")]
        public int BorderSize
        {
            get => borderSize;
            set
            {
                if (value >= 0)
                {
                    borderSize = value;
                    this.Invalidate();
                }
            }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        // Hacemos visible y serializable la propiedad IconSize para el diseñador
        [Category("Appearance")]
        [Browsable(true)]
        [DefaultValue(20)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public new int IconSize
        {
            get => base.IconSize;
            set
            {
                base.IconSize = value;
                this.Invalidate();
            }
        }

        // Patrón para forzar la serialización en el diseñador
        public bool ShouldSerializeIconSize()
        {
            return this.IconSize != 20;
        }

        public void ResetIconSize()
        {
            this.IconSize = 20;
        }

        public RoundedIconButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = Color.LightSkyBlue;
            this.ForeColor = Color.Black;
            this.Resize += (s, e) => this.Invalidate();
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                path.CloseFigure();
                return path;
            }

            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            Rectangle arc = new Rectangle(rect.Location, new Size(d, d));

            // top-left
            path.AddArc(arc, 180, 90);

            // top-right
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);

            // bottom-right
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);

            // bottom-left
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectSurface = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);

            using (GraphicsPath pathSurface = GetFigurePath(rectSurface, borderRadius))
            using (SolidBrush brushSurface = new SolidBrush(this.BackColor))
            {
                pevent.Graphics.FillPath(brushSurface, pathSurface);
            }

            if (borderSize > 0)
            {
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, Math.Max(0, borderRadius - borderSize)))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    penBorder.Alignment = PenAlignment.Center;
                    pevent.Graphics.DrawPath(penBorder, pathBorder);
                }
            }

            this.Region = new Region(GetFigurePath(rectSurface, borderRadius));

            // Dejar que la clase base dibuje el icono y el texto encima
            base.OnPaint(pevent);
        }
    }
}