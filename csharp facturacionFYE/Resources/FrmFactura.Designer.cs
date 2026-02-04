namespace facturacionFYE.Resources
{
    partial class Facturacion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.rjTextBox1 = new facturacionFYE.Resources.RJTextBox();
            this.gradientPanel1 = new facturacionFYE.GradientPanel();
            this.BtnBuscarCliente = new facturacionFYE.Resources.RoundedIconButton();
            this.gradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rjTextBox1
            // 
            this.rjTextBox1.BackColor = System.Drawing.SystemColors.Window;
            this.rjTextBox1.BorderColor = System.Drawing.Color.DimGray;
            this.rjTextBox1.BorderFocusColor = System.Drawing.Color.CornflowerBlue;
            this.rjTextBox1.BorderRadius = 15;
            this.rjTextBox1.BorderSize = 2;
            this.rjTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rjTextBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.rjTextBox1.Location = new System.Drawing.Point(17, 41);
            this.rjTextBox1.Margin = new System.Windows.Forms.Padding(4);
            this.rjTextBox1.Multiline = false;
            this.rjTextBox1.Name = "rjTextBox1";
            this.rjTextBox1.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.rjTextBox1.PasswordChar = false;
            this.rjTextBox1.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.rjTextBox1.PlaceholderText = "";
            this.rjTextBox1.Size = new System.Drawing.Size(265, 31);
            this.rjTextBox1.TabIndex = 17;
            this.rjTextBox1.Texts = "";
            this.rjTextBox1.UnderlinedStyle = false;
            // 
            // gradientPanel1
            // 
            this.gradientPanel1.Controls.Add(this.BtnBuscarCliente);
            this.gradientPanel1.Controls.Add(this.rjTextBox1);
            this.gradientPanel1.GradientBottom = System.Drawing.Color.LightGray;
            this.gradientPanel1.GradientTop = System.Drawing.Color.White;
            this.gradientPanel1.Location = new System.Drawing.Point(34, 25);
            this.gradientPanel1.Name = "gradientPanel1";
            this.gradientPanel1.Size = new System.Drawing.Size(490, 184);
            this.gradientPanel1.TabIndex = 19;
            // 
            // BtnBuscarCliente
            // 
            this.BtnBuscarCliente.BackColor = System.Drawing.Color.LightSkyBlue;
            this.BtnBuscarCliente.BorderRadius = 15;
            this.BtnBuscarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnBuscarCliente.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.BtnBuscarCliente.IconColor = System.Drawing.Color.Black;
            this.BtnBuscarCliente.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.BtnBuscarCliente.IconSize = 20;
            this.BtnBuscarCliente.Location = new System.Drawing.Point(306, 41);
            this.BtnBuscarCliente.Name = "BtnBuscarCliente";
            this.BtnBuscarCliente.Size = new System.Drawing.Size(38, 31);
            this.BtnBuscarCliente.TabIndex = 18;
            this.BtnBuscarCliente.UseVisualStyleBackColor = false;
            // 
            // Facturacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 503);
            this.Controls.Add(this.gradientPanel1);
            this.Name = "Facturacion";
            this.Text = "Facturacion";
            this.gradientPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private RJTextBox rjTextBox1;
        private GradientPanel gradientPanel1;
        private RoundedIconButton BtnBuscarCliente;
    }
}