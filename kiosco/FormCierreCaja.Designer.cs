namespace kiosco
{
    partial class FormCierreCaja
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
            this.LblFechaTexto = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblTotalVentasTexto = new System.Windows.Forms.Label();
            this.lblTotalPagosTexto = new System.Windows.Forms.Label();
            this.txtTotalVentas = new System.Windows.Forms.TextBox();
            this.txtTotalPagos = new System.Windows.Forms.TextBox();
            this.lblTotalEsperadoTexto = new System.Windows.Forms.Label();
            this.txtTotalEsperado = new System.Windows.Forms.TextBox();
            this.lblTotalRetirosTexto = new System.Windows.Forms.Label();
            this.txtTotalRetiros = new System.Windows.Forms.TextBox();
            this.lblTotalRealTexto = new System.Windows.Forms.Label();
            this.txtTotalReal = new System.Windows.Forms.TextBox();
            this.lblDiferenciaTexto = new System.Windows.Forms.Label();
            this.txtDiferencia = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtMontoApertura = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtTotalTarjeta = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtTotalBilletera = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvHistorialCaja = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorialCaja)).BeginInit();
            this.SuspendLayout();
            // 
            // LblFechaTexto
            // 
            this.LblFechaTexto.AutoSize = true;
            this.LblFechaTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFechaTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.LblFechaTexto.Location = new System.Drawing.Point(1723, 8);
            this.LblFechaTexto.Name = "LblFechaTexto";
            this.LblFechaTexto.Size = new System.Drawing.Size(92, 29);
            this.LblFechaTexto.TabIndex = 1;
            this.LblFechaTexto.Text = "Fecha:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(1833, 18);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(0, 16);
            this.lblFecha.TabIndex = 2;
            // 
            // lblTotalVentasTexto
            // 
            this.lblTotalVentasTexto.AutoSize = true;
            this.lblTotalVentasTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalVentasTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalVentasTexto.Location = new System.Drawing.Point(14, 83);
            this.lblTotalVentasTexto.Name = "lblTotalVentasTexto";
            this.lblTotalVentasTexto.Size = new System.Drawing.Size(154, 20);
            this.lblTotalVentasTexto.TabIndex = 3;
            this.lblTotalVentasTexto.Text = "Ventas en Efectivo:";
            // 
            // lblTotalPagosTexto
            // 
            this.lblTotalPagosTexto.AutoSize = true;
            this.lblTotalPagosTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPagosTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalPagosTexto.Location = new System.Drawing.Point(14, 117);
            this.lblTotalPagosTexto.Name = "lblTotalPagosTexto";
            this.lblTotalPagosTexto.Size = new System.Drawing.Size(166, 20);
            this.lblTotalPagosTexto.TabIndex = 4;
            this.lblTotalPagosTexto.Text = "Pagos Cta Corriente:";
            // 
            // txtTotalVentas
            // 
            this.txtTotalVentas.Location = new System.Drawing.Point(230, 73);
            this.txtTotalVentas.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalVentas.Name = "txtTotalVentas";
            this.txtTotalVentas.ReadOnly = true;
            this.txtTotalVentas.Size = new System.Drawing.Size(167, 30);
            this.txtTotalVentas.TabIndex = 5;
            // 
            // txtTotalPagos
            // 
            this.txtTotalPagos.Location = new System.Drawing.Point(230, 107);
            this.txtTotalPagos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalPagos.Name = "txtTotalPagos";
            this.txtTotalPagos.ReadOnly = true;
            this.txtTotalPagos.Size = new System.Drawing.Size(167, 30);
            this.txtTotalPagos.TabIndex = 6;
            // 
            // lblTotalEsperadoTexto
            // 
            this.lblTotalEsperadoTexto.AutoSize = true;
            this.lblTotalEsperadoTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEsperadoTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalEsperadoTexto.Location = new System.Drawing.Point(14, 182);
            this.lblTotalEsperadoTexto.Name = "lblTotalEsperadoTexto";
            this.lblTotalEsperadoTexto.Size = new System.Drawing.Size(127, 20);
            this.lblTotalEsperadoTexto.TabIndex = 7;
            this.lblTotalEsperadoTexto.Text = "Total Esperado:";
            // 
            // txtTotalEsperado
            // 
            this.txtTotalEsperado.Location = new System.Drawing.Point(230, 175);
            this.txtTotalEsperado.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalEsperado.Name = "txtTotalEsperado";
            this.txtTotalEsperado.ReadOnly = true;
            this.txtTotalEsperado.Size = new System.Drawing.Size(167, 30);
            this.txtTotalEsperado.TabIndex = 8;
            // 
            // lblTotalRetirosTexto
            // 
            this.lblTotalRetirosTexto.AutoSize = true;
            this.lblTotalRetirosTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRetirosTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalRetirosTexto.Location = new System.Drawing.Point(14, 150);
            this.lblTotalRetirosTexto.Name = "lblTotalRetirosTexto";
            this.lblTotalRetirosTexto.Size = new System.Drawing.Size(126, 20);
            this.lblTotalRetirosTexto.TabIndex = 9;
            this.lblTotalRetirosTexto.Text = "Retiros del Día:";
            // 
            // txtTotalRetiros
            // 
            this.txtTotalRetiros.Location = new System.Drawing.Point(230, 141);
            this.txtTotalRetiros.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalRetiros.Name = "txtTotalRetiros";
            this.txtTotalRetiros.ReadOnly = true;
            this.txtTotalRetiros.Size = new System.Drawing.Size(167, 30);
            this.txtTotalRetiros.TabIndex = 10;
            // 
            // lblTotalRealTexto
            // 
            this.lblTotalRealTexto.AutoSize = true;
            this.lblTotalRealTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRealTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblTotalRealTexto.Location = new System.Drawing.Point(14, 216);
            this.lblTotalRealTexto.Name = "lblTotalRealTexto";
            this.lblTotalRealTexto.Size = new System.Drawing.Size(166, 20);
            this.lblTotalRealTexto.TabIndex = 11;
            this.lblTotalRealTexto.Text = "Total Real (contado):";
            // 
            // txtTotalReal
            // 
            this.txtTotalReal.BackColor = System.Drawing.Color.LightYellow;
            this.txtTotalReal.Location = new System.Drawing.Point(230, 209);
            this.txtTotalReal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalReal.Name = "txtTotalReal";
            this.txtTotalReal.Size = new System.Drawing.Size(167, 30);
            this.txtTotalReal.TabIndex = 12;
            this.txtTotalReal.TextChanged += new System.EventHandler(this.txtTotalReal_TextChanged);
            // 
            // lblDiferenciaTexto
            // 
            this.lblDiferenciaTexto.AutoSize = true;
            this.lblDiferenciaTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiferenciaTexto.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblDiferenciaTexto.Location = new System.Drawing.Point(14, 255);
            this.lblDiferenciaTexto.Name = "lblDiferenciaTexto";
            this.lblDiferenciaTexto.Size = new System.Drawing.Size(96, 20);
            this.lblDiferenciaTexto.TabIndex = 13;
            this.lblDiferenciaTexto.Text = "Diferencia: ";
            // 
            // txtDiferencia
            // 
            this.txtDiferencia.Location = new System.Drawing.Point(230, 248);
            this.txtDiferencia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDiferencia.Name = "txtDiferencia";
            this.txtDiferencia.ReadOnly = true;
            this.txtDiferencia.Size = new System.Drawing.Size(167, 30);
            this.txtDiferencia.TabIndex = 14;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.btnGuardar.Location = new System.Drawing.Point(1728, 804);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(158, 44);
            this.btnGuardar.TabIndex = 16;
            this.btnGuardar.Text = "Guardar Cierre";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click_1);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtMontoApertura);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.lblDiferenciaTexto);
            this.groupBox1.Controls.Add(this.txtDiferencia);
            this.groupBox1.Controls.Add(this.lblTotalVentasTexto);
            this.groupBox1.Controls.Add(this.lblTotalPagosTexto);
            this.groupBox1.Controls.Add(this.lblTotalRetirosTexto);
            this.groupBox1.Controls.Add(this.lblTotalRealTexto);
            this.groupBox1.Controls.Add(this.lblTotalEsperadoTexto);
            this.groupBox1.Controls.Add(this.txtTotalReal);
            this.groupBox1.Controls.Add(this.txtTotalRetiros);
            this.groupBox1.Controls.Add(this.txtTotalEsperado);
            this.groupBox1.Controls.Add(this.txtTotalVentas);
            this.groupBox1.Controls.Add(this.txtTotalPagos);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(205, 83);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(420, 341);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Resumen del Día en Efectivo";
            // 
            // txtMontoApertura
            // 
            this.txtMontoApertura.Location = new System.Drawing.Point(230, 40);
            this.txtMontoApertura.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtMontoApertura.Name = "txtMontoApertura";
            this.txtMontoApertura.ReadOnly = true;
            this.txtMontoApertura.Size = new System.Drawing.Size(167, 30);
            this.txtMontoApertura.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(14, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 20);
            this.label3.TabIndex = 20;
            this.label3.Text = "Monto Inicial caja:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtTotalTarjeta);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(807, 83);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(425, 341);
            this.groupBox2.TabIndex = 18;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Resumen del Día en Tarjeta";
            // 
            // txtTotalTarjeta
            // 
            this.txtTotalTarjeta.Location = new System.Drawing.Point(198, 51);
            this.txtTotalTarjeta.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalTarjeta.Name = "txtTotalTarjeta";
            this.txtTotalTarjeta.ReadOnly = true;
            this.txtTotalTarjeta.Size = new System.Drawing.Size(205, 26);
            this.txtTotalTarjeta.TabIndex = 19;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(35, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 20);
            this.label1.TabIndex = 19;
            this.label1.Text = "Total Tarjeta:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtTotalBilletera);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(1433, 83);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox3.Size = new System.Drawing.Size(419, 341);
            this.groupBox3.TabIndex = 18;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Resumen del Día en Transferencia";
            // 
            // txtTotalBilletera
            // 
            this.txtTotalBilletera.Location = new System.Drawing.Point(219, 50);
            this.txtTotalBilletera.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTotalBilletera.Name = "txtTotalBilletera";
            this.txtTotalBilletera.ReadOnly = true;
            this.txtTotalBilletera.Size = new System.Drawing.Size(181, 26);
            this.txtTotalBilletera.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(36, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(159, 20);
            this.label2.TabIndex = 20;
            this.label2.Text = "Total Transferencia:";
            // 
            // dgvHistorialCaja
            // 
            this.dgvHistorialCaja.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorialCaja.Location = new System.Drawing.Point(167, 456);
            this.dgvHistorialCaja.Margin = new System.Windows.Forms.Padding(4);
            this.dgvHistorialCaja.Name = "dgvHistorialCaja";
            this.dgvHistorialCaja.RowHeadersWidth = 51;
            this.dgvHistorialCaja.Size = new System.Drawing.Size(1719, 342);
            this.dgvHistorialCaja.TabIndex = 19;
            // 
            // FormCierreCaja
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1942, 875);
            this.Controls.Add(this.dgvHistorialCaja);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.LblFechaTexto);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormCierreCaja";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormCierreCaja";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorialCaja)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label LblFechaTexto;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblTotalVentasTexto;
        private System.Windows.Forms.Label lblTotalPagosTexto;
        private System.Windows.Forms.TextBox txtTotalVentas;
        private System.Windows.Forms.TextBox txtTotalPagos;
        private System.Windows.Forms.Label lblTotalEsperadoTexto;
        private System.Windows.Forms.TextBox txtTotalEsperado;
        private System.Windows.Forms.Label lblTotalRetirosTexto;
        private System.Windows.Forms.TextBox txtTotalRetiros;
        private System.Windows.Forms.Label lblTotalRealTexto;
        private System.Windows.Forms.TextBox txtTotalReal;
        private System.Windows.Forms.Label lblDiferenciaTexto;
        private System.Windows.Forms.TextBox txtDiferencia;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtTotalTarjeta;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTotalBilletera;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvHistorialCaja;
        private System.Windows.Forms.TextBox txtMontoApertura;
        private System.Windows.Forms.Label label3;
    }
}