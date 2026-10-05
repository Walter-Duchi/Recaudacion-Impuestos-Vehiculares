namespace RecaudaciónImpuestosVehiculos
{
    partial class frmControlPagos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmControlPagos));
            btnRegresar = new Button();
            groupBox1 = new GroupBox();
            txtInformacion = new TextBox();
            label3 = new Label();
            btnBuscarPersona = new Button();
            txtBusqueda = new TextBox();
            label2 = new Label();
            cmbTipoPago = new ComboBox();
            label1 = new Label();
            btnRegistrarPago = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegresar
            // 
            btnRegresar.BackgroundImage = (Image)resources.GetObject("btnRegresar.BackgroundImage");
            btnRegresar.ForeColor = Color.White;
            btnRegresar.Location = new Point(0, 0);
            btnRegresar.Margin = new Padding(3, 4, 3, 4);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(54, 54);
            btnRegresar.TabIndex = 0;
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(txtInformacion);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnBuscarPersona);
            groupBox1.Controls.Add(txtBusqueda);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbTipoPago);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(70, 40);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(783, 467);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Registrar Pago";
            // 
            // txtInformacion
            // 
            txtInformacion.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtInformacion.Location = new Point(34, 267);
            txtInformacion.Margin = new Padding(3, 4, 3, 4);
            txtInformacion.Multiline = true;
            txtInformacion.Name = "txtInformacion";
            txtInformacion.ReadOnly = true;
            txtInformacion.ScrollBars = ScrollBars.Vertical;
            txtInformacion.Size = new Size(714, 172);
            txtInformacion.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 233);
            label3.Name = "label3";
            label3.Size = new Size(172, 20);
            label3.TabIndex = 5;
            label3.Text = "Información de la deuda";
            // 
            // btnBuscarPersona
            // 
            btnBuscarPersona.Location = new Point(571, 173);
            btnBuscarPersona.Margin = new Padding(3, 4, 3, 4);
            btnBuscarPersona.Name = "btnBuscarPersona";
            btnBuscarPersona.Size = new Size(103, 33);
            btnBuscarPersona.TabIndex = 4;
            btnBuscarPersona.Text = "Buscar";
            btnBuscarPersona.UseVisualStyleBackColor = true;
            btnBuscarPersona.Click += btnBuscarPersona_Click;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Location = new Point(251, 175);
            txtBusqueda.Margin = new Padding(3, 4, 3, 4);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.Size = new Size(297, 27);
            txtBusqueda.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 179);
            label2.Name = "label2";
            label2.Size = new Size(199, 20);
            label2.TabIndex = 2;
            label2.Text = "Buscar por cédula o nombre:";
            // 
            // cmbTipoPago
            // 
            cmbTipoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoPago.FormattingEnabled = true;
            cmbTipoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia" });
            cmbTipoPago.Location = new Point(251, 80);
            cmbTipoPago.Margin = new Padding(3, 4, 3, 4);
            cmbTipoPago.Name = "cmbTipoPago";
            cmbTipoPago.Size = new Size(297, 28);
            cmbTipoPago.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 84);
            label1.Name = "label1";
            label1.Size = new Size(102, 20);
            label1.TabIndex = 0;
            label1.Text = "Tipo de pago:";
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Anchor = AnchorStyles.Bottom;
            btnRegistrarPago.Location = new Point(384, 527);
            btnRegistrarPago.Margin = new Padding(3, 4, 3, 4);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(206, 47);
            btnRegistrarPago.TabIndex = 2;
            btnRegistrarPago.Text = "Registrar Pago";
            btnRegistrarPago.UseVisualStyleBackColor = true;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // frmControlPagos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(914, 600);
            Controls.Add(btnRegistrarPago);
            Controls.Add(groupBox1);
            Controls.Add(btnRegresar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmControlPagos";
            Text = "Registrar Pago";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtInformacion;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBuscarPersona;
        private System.Windows.Forms.TextBox txtBusqueda;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTipoPago;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRegistrarPago;
    }
}
