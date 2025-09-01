namespace pryLozaAppRVentaDeHardware
{
    partial class frmVentas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnRegistrar = new Button();
            cmbPrecio = new ComboBox();
            cmbCantidad = new ComboBox();
            dtpFecha = new DateTimePicker();
            txtPrecioUnitario = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(92, 108);
            label1.Name = "label1";
            label1.Size = new Size(52, 19);
            label1.TabIndex = 0;
            label1.Text = "Fecha:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(89, 164);
            label2.Name = "label2";
            label2.Size = new Size(77, 19);
            label2.TabIndex = 1;
            label2.Text = "Producto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(89, 222);
            label3.Name = "label3";
            label3.Size = new Size(73, 19);
            label3.TabIndex = 2;
            label3.Text = "Cantidad:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(92, 276);
            label4.Name = "label4";
            label4.Size = new Size(116, 19);
            label4.TabIndex = 3;
            label4.Text = "Precio Unitario:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Calisto MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(309, 328);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(96, 33);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // cmbPrecio
            // 
            cmbPrecio.FormattingEnabled = true;
            cmbPrecio.Location = new Point(205, 160);
            cmbPrecio.Name = "cmbPrecio";
            cmbPrecio.Size = new Size(121, 23);
            cmbPrecio.TabIndex = 5;
            // 
            // cmbCantidad
            // 
            cmbCantidad.FormattingEnabled = true;
            cmbCantidad.Location = new Point(205, 222);
            cmbCantidad.Name = "cmbCantidad";
            cmbCantidad.Size = new Size(121, 23);
            cmbCantidad.TabIndex = 6;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(205, 108);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 7;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(205, 272);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(121, 23);
            txtPrecioUnitario.TabIndex = 8;
            // 
            // frmVentas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(dtpFecha);
            Controls.Add(cmbCantidad);
            Controls.Add(cmbPrecio);
            Controls.Add(btnRegistrar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmVentas";
            Text = "Inicio Reg Ventas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnRegistrar;
        private ComboBox cmbPrecio;
        private ComboBox cmbCantidad;
        private DateTimePicker dtpFecha;
        private TextBox txtPrecioUnitario;
    }
}
