namespace kiosco
{
    partial class FormVentas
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.txtBuscarProducto = new System.Windows.Forms.TextBox();
            this.dgvDetalle = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtPagoCliente = new System.Windows.Forms.TextBox();
            this.lblVuelto = new System.Windows.Forms.Label();
            this.cmbCliente = new System.Windows.Forms.ComboBox();
            this.btnConfirmarVenta = new System.Windows.Forms.Button();
            this.chkEnviarEmail = new System.Windows.Forms.CheckBox();
            this.lblPagoCliente = new System.Windows.Forms.Label();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.btnAgregarCliente = new System.Windows.Forms.Button();
            this.panelNuevoCliente = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMetodoPago = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbTipoComprobante = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).BeginInit();
            this.SuspendLayout();
            // 
            // txtBuscarProducto
            // 
            this.txtBuscarProducto.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtBuscarProducto.Location = new System.Drawing.Point(30, 42);
            this.txtBuscarProducto.Name = "txtBuscarProducto";
            this.txtBuscarProducto.Size = new System.Drawing.Size(500, 34);
            this.txtBuscarProducto.TabIndex = 0;
            this.txtBuscarProducto.TextChanged += new System.EventHandler(this.txtBuscarProducto_TextChanged);
            this.txtBuscarProducto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBuscarProducto_KeyDown);
            // 
            // dgvDetalle
            // 
            this.dgvDetalle.ColumnHeadersHeight = 29;
            this.dgvDetalle.Location = new System.Drawing.Point(30, 82);
            this.dgvDetalle.Name = "dgvDetalle";
            this.dgvDetalle.RowHeadersWidth = 51;
            this.dgvDetalle.Size = new System.Drawing.Size(1458, 491);
            this.dgvDetalle.TabIndex = 1;
            this.dgvDetalle.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetalle_CellContentClick);
            // 
            // lblTotal
            // 
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(29, 576);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(242, 42);
            this.lblTotal.TabIndex = 2;
            this.lblTotal.Text = "TOTAL: $0,00";
            // 
            // txtPagoCliente
            // 
            this.txtPagoCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPagoCliente.Location = new System.Drawing.Point(171, 630);
            this.txtPagoCliente.Name = "txtPagoCliente";
            this.txtPagoCliente.Size = new System.Drawing.Size(100, 30);
            this.txtPagoCliente.TabIndex = 4;
            this.txtPagoCliente.TextChanged += new System.EventHandler(this.txtPagoCliente_TextChanged);
            // 
            // lblVuelto
            // 
            this.lblVuelto.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblVuelto.Location = new System.Drawing.Point(29, 669);
            this.lblVuelto.Name = "lblVuelto";
            this.lblVuelto.Size = new System.Drawing.Size(529, 42);
            this.lblVuelto.TabIndex = 5;
            // 
            // cmbCliente
            // 
            this.cmbCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCliente.Location = new System.Drawing.Point(1115, 607);
            this.cmbCliente.Name = "cmbCliente";
            this.cmbCliente.Size = new System.Drawing.Size(180, 31);
            this.cmbCliente.TabIndex = 8;
            this.cmbCliente.SelectedIndexChanged += new System.EventHandler(this.cmbCliente_SelectedIndexChanged);
            // 
            // btnConfirmarVenta
            // 
            this.btnConfirmarVenta.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnConfirmarVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmarVenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmarVenta.ForeColor = System.Drawing.SystemColors.Window;
            this.btnConfirmarVenta.Location = new System.Drawing.Point(1266, 666);
            this.btnConfirmarVenta.Name = "btnConfirmarVenta";
            this.btnConfirmarVenta.Size = new System.Drawing.Size(200, 40);
            this.btnConfirmarVenta.TabIndex = 10;
            this.btnConfirmarVenta.Text = "💾 Confirmar venta";
            this.btnConfirmarVenta.UseVisualStyleBackColor = false;
            this.btnConfirmarVenta.Click += new System.EventHandler(this.btnConfirmarVenta_Click);
            // 
            // chkEnviarEmail
            // 
            this.chkEnviarEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkEnviarEmail.Location = new System.Drawing.Point(1315, 607);
            this.chkEnviarEmail.Name = "chkEnviarEmail";
            this.chkEnviarEmail.Size = new System.Drawing.Size(160, 25);
            this.chkEnviarEmail.TabIndex = 9;
            this.chkEnviarEmail.Text = "Enviar por email";
            // 
            // lblPagoCliente
            // 
            this.lblPagoCliente.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblPagoCliente.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblPagoCliente.Location = new System.Drawing.Point(27, 627);
            this.lblPagoCliente.Name = "lblPagoCliente";
            this.lblPagoCliente.Size = new System.Drawing.Size(131, 42);
            this.lblPagoCliente.TabIndex = 3;
            this.lblPagoCliente.Text = "Pago cliente:";
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.lblBuscar.Location = new System.Drawing.Point(30, 17);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(165, 25);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar producto:";
            // 
            // btnAgregarCliente
            // 
            this.btnAgregarCliente.BackColor = System.Drawing.Color.Lime;
            this.btnAgregarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarCliente.Location = new System.Drawing.Point(1266, 40);
            this.btnAgregarCliente.Name = "btnAgregarCliente";
            this.btnAgregarCliente.Size = new System.Drawing.Size(200, 36);
            this.btnAgregarCliente.TabIndex = 14;
            this.btnAgregarCliente.Text = "Agregar cliente";
            this.btnAgregarCliente.UseVisualStyleBackColor = false;
            this.btnAgregarCliente.Click += new System.EventHandler(this.btnAgregarCliente_Click);
            // 
            // panelNuevoCliente
            // 
            this.panelNuevoCliente.Location = new System.Drawing.Point(12, 17);
            this.panelNuevoCliente.Name = "panelNuevoCliente";
            this.panelNuevoCliente.Size = new System.Drawing.Size(1480, 760);
            this.panelNuevoCliente.TabIndex = 15;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(1115, 587);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 17);
            this.label3.TabIndex = 20;
            this.label3.Text = "Cliente";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(711, 588);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 17);
            this.label1.TabIndex = 18;
            this.label1.Text = "Medio de pago";
            // 
            // cmbMetodoPago
            // 
            this.cmbMetodoPago.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMetodoPago.Location = new System.Drawing.Point(714, 607);
            this.cmbMetodoPago.Name = "cmbMetodoPago";
            this.cmbMetodoPago.Size = new System.Drawing.Size(180, 31);
            this.cmbMetodoPago.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(911, 588);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 17);
            this.label2.TabIndex = 19;
            this.label2.Text = "Comprobante";
            // 
            // cmbTipoComprobante
            // 
            this.cmbTipoComprobante.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTipoComprobante.Location = new System.Drawing.Point(914, 607);
            this.cmbTipoComprobante.Name = "cmbTipoComprobante";
            this.cmbTipoComprobante.Size = new System.Drawing.Size(180, 31);
            this.cmbTipoComprobante.TabIndex = 17;
            // 
            // FormVentas
            // 
            this.ClientSize = new System.Drawing.Size(1500, 789);
            this.Controls.Add(this.panelNuevoCliente);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbMetodoPago);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbTipoComprobante);
            this.Controls.Add(this.btnAgregarCliente);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.txtBuscarProducto);
            this.Controls.Add(this.dgvDetalle);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblPagoCliente);
            this.Controls.Add(this.txtPagoCliente);
            this.Controls.Add(this.lblVuelto);
            this.Controls.Add(this.cmbCliente);
            this.Controls.Add(this.chkEnviarEmail);
            this.Controls.Add(this.btnConfirmarVenta);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Ventas";
            this.Load += new System.EventHandler(this.FormVentas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBuscarProducto;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtPagoCliente;
        private System.Windows.Forms.Label lblVuelto;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Button btnConfirmarVenta;
        private System.Windows.Forms.CheckBox chkEnviarEmail;
        private System.Windows.Forms.Label lblPagoCliente;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Button btnAgregarCliente;
        private System.Windows.Forms.Panel panelNuevoCliente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbMetodoPago;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbTipoComprobante;
    }
}
