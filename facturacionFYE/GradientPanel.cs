using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace facturacionFYE
{
    public class GradientPanel : Panel
    {
        public Color GradientTop { get; set; }
        public Color GradientBottom { get; set; }

        public GradientPanel()
        {
            // Valores por defecto razonables
            this.GradientTop = Color.White;
            this.GradientBottom = Color.LightGray;

            // Mejorar el repintado
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Usar using para disponer el brush correctamente
            using (var linear = new LinearGradientBrush(
                this.ClientRectangle,
                this.GradientTop,
                this.GradientBottom,
                90F))
            {
                Graphics g = e.Graphics;
                g.FillRectangle(linear, this.ClientRectangle);
            }

            base.OnPaint(e);
        }
    }
}