namespace RecaudaciónImpuestosVehiculos
{
    partial class frmSeguimientoPagos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSeguimientoPagos));
            this.btnRegresar = new System.Windows.Forms.Button();
            this.txtNombrePropietario = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.DatosInforme = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnGuardarPDF = new System.Windows.Forms.Button();
            this.btnConsultarPagos = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTipoPago = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DatosInforme)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnRegresar.BackgroundImage")));
            this.btnRegresar.ForeColor = System.Drawing.Color.White;
            this.btnRegresar.Location = new System.Drawing.Point(0, 0);
            this.btnRegresar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(48, 41);
            this.btnRegresar.TabIndex = 1;
            this.btnRegresar.UseVisualStyleBackColor = true;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // txtNombrePropietario
            // 
            this.txtNombrePropietario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombrePropietario.Location = new System.Drawing.Point(274, 89);
            this.txtNombrePropietario.Name = "txtNombrePropietario";
            this.txtNombrePropietario.Size = new System.Drawing.Size(424, 23);
            this.txtNombrePropietario.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.DatosInforme);
            this.groupBox1.Location = new System.Drawing.Point(12, 182);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(833, 320);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Registro de Informes";
            // 
            // DatosInforme
            // 
            this.DatosInforme.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DatosInforme.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DatosInforme.Location = new System.Drawing.Point(5, 20);
            this.DatosInforme.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.DatosInforme.Name = "DatosInforme";
            this.DatosInforme.RowHeadersWidth = 51;
            this.DatosInforme.RowTemplate.Height = 25;
            this.DatosInforme.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DatosInforme.Size = new System.Drawing.Size(822, 296);
            this.DatosInforme.TabIndex = 3;
            this.DatosInforme.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(123, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "Propietario de Vehiculo:";
            // 
            // btnGuardarPDF
            // 
            this.btnGuardarPDF.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnGuardarPDF.BackColor = System.Drawing.Color.Transparent;
            this.btnGuardarPDF.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnGuardarPDF.BackgroundImage")));
            this.btnGuardarPDF.Location = new System.Drawing.Point(398, 114);
            this.btnGuardarPDF.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardarPDF.Name = "btnGuardarPDF";
            this.btnGuardarPDF.Size = new System.Drawing.Size(72, 60);
            this.btnGuardarPDF.TabIndex = 10;
            this.btnGuardarPDF.UseVisualStyleBackColor = false;
            this.btnGuardarPDF.Click += new System.EventHandler(this.btnGuardarPDF_Click);
            // 
            // btnConsultarPagos
            // 
            this.btnConsultarPagos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConsultarPagos.BackColor = System.Drawing.Color.Transparent;
            this.btnConsultarPagos.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnConsultarPagos.BackgroundImage")));
            this.btnConsultarPagos.Location = new System.Drawing.Point(703, 78);
            this.btnConsultarPagos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnConsultarPagos.Name = "btnConsultarPagos";
            this.btnConsultarPagos.Size = new System.Drawing.Size(48, 41);
            this.btnConsultarPagos.TabIndex = 9;
            this.btnConsultarPagos.UseVisualStyleBackColor = false;
            this.btnConsultarPagos.Click += new System.EventHandler(this.btnConsultarPagos_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(123, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 15);
            this.label1.TabIndex = 11;
            this.label1.Text = "Tipo de dato";
            // 
            // cmbTipoPago
            // 
            this.cmbTipoPago.FormattingEnabled = true;
            this.cmbTipoPago.Items.AddRange(new object[] { "DNI", "Matrícula", "Nombre del Dueño" });
            this.cmbTipoPago.Location = new System.Drawing.Point(274, 46);
            this.cmbTipoPago.Name = "cmbTipoPago";
            this.cmbTipoPago.Size = new System.Drawing.Size(121, 23);
            this.cmbTipoPago.TabIndex = 12;
            // 
            // frmSeguimientoPagos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(844, 504);
            this.Controls.Add(this.cmbTipoPago);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGuardarPDF);
            this.Controls.Add(this.btnConsultarPagos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNombrePropietario);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnRegresar);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "frmSeguimientoPagos";
            this.Text = "Seguimiento de Pagos";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DatosInforme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.TextBox txtNombrePropietario;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView DatosInforme;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnGuardarPDF;
        private System.Windows.Forms.Button btnConsultarPagos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTipoPago;
    }
}
