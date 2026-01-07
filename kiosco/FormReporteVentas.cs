using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using System.Drawing;
using System.Drawing.Printing; // NECESARIO PARA IMPRIMIR
using OfficeOpenXml; // NECESARIO PARA EXPORTAR EXCEL CON FORMATO (EPPlus)

namespace kiosco
{
    public partial class FormReporteVentas : Form
    {
        private readonly string cadenaConexion = "Server=localhost;Database=kiosco;Uid=root;Pwd=1234;";

        public FormReporteVentas()
        {
            InitializeComponent();
            this.Load += FormReporteVentas_Load;

            btnBuscar.Click += btnBuscar_Click;
            dgvVentas.SelectionChanged += dgvVentas_SelectionChanged;
            

            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpHasta.Value = DateTime.Now;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void FormReporteVentas_Load(object sender, EventArgs e)
        {
            CargarFiltros();
            CargarReporte();
        }

        private DataTable EjecutarConsulta(string querySQL)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(cadenaConexion))
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(querySQL, conn))
                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al ejecutar la consulta: " + ex.Message, "Error de Base de Datos");
                }
            }
            return dt;
        }

        private void CargarFiltros()
        {
            string queryClientes = "SELECT idpersona, nombre FROM persona WHERE cliente = 1 ORDER BY nombre";
            DataTable dtClientes = EjecutarConsulta(queryClientes);

            DataRow rowTodos = dtClientes.NewRow();
            rowTodos["idpersona"] = 0;
            rowTodos["nombre"] = "TODOS";
            dtClientes.Rows.InsertAt(rowTodos, 0);

            cmbCliente.DataSource = dtClientes;
            cmbCliente.DisplayMember = "nombre";
            cmbCliente.ValueMember = "idpersona";
            cmbCliente.SelectedIndex = 0;

            cmbComp.Items.Clear();
            cmbComp.Items.Add("TODOS");
            cmbComp.Items.AddRange(new object[] { "Ticket", "Factura A", "Factura B", "Factura C" });
            cmbComp.SelectedIndex = 0;

            cmbMedioPago.Items.Clear();
            cmbMedioPago.Items.Add("TODOS");
            cmbMedioPago.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "Billetera Virtual", "Cuenta Corriente" });
            cmbMedioPago.SelectedIndex = 0;
        }

        private void CargarReporte()
        {
            string consulta = ConstruirConsultaReporte();
            DataTable dt = EjecutarConsulta(consulta);

            dgvVentas.DataSource = dt;
            dgvDetalleVenta.DataSource = null;

            if (dgvVentas.Columns.Contains("idVentas"))
                dgvVentas.Columns["idVentas"].Visible = false;

            dgvVentas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // Calcular total general
            decimal totalGeneral = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (decimal.TryParse(row["Total"].ToString(), out decimal valor))
                    totalGeneral += valor;
            }

            lblTotalGeneral.Text = $"${totalGeneral:N2}";
        }
        private string ConstruirConsultaReporte()
        {
            // VALIDACIÓN DE RANGO DE FECHAS
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                                "Rango de fechas inválido",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return null;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("SELECT V.idVentas, P.nombre AS Cliente, V.tipo_comprobante AS Comprobante, ");
            sb.Append("V.metodo_pago AS 'Método de Pago', V.total AS Total, V.fecha AS FechaVenta ");
            sb.Append("FROM ventas V ");
            sb.Append("INNER JOIN persona P ON V.idPersona = P.idPersona ");
            sb.Append("WHERE 1=1 AND cuenta_cancelada = 1 ");

            // Filtro por Fechas
            string fechaDesde = dtpDesde.Value.ToString("yyyy-MM-dd 00:00:00");
            string fechaHasta = dtpHasta.Value.ToString("yyyy-MM-dd 23:59:59");
            sb.Append($"AND V.fecha BETWEEN '{fechaDesde}' AND '{fechaHasta}' ");

            // Filtro por Cliente
            if (cmbCliente.SelectedValue != null && Convert.ToInt32(cmbCliente.SelectedValue) != 0)
            {
                sb.Append($"AND V.idPersona = {cmbCliente.SelectedValue} ");
            }

            // Filtro por Tipo de Comprobante
            if (cmbComp.SelectedIndex > 0)
            {
                string comprobante = cmbComp.SelectedItem.ToString();
                sb.Append($"AND V.tipo_comprobante = '{comprobante}' ");
            }

            // Filtro por Método de Pago
            if (cmbMedioPago.SelectedIndex > 0)
            {
                string pago = cmbMedioPago.SelectedItem.ToString();
                sb.Append($"AND V.metodo_pago = '{pago}' ");
            }

            sb.Append("ORDER BY V.fecha DESC");

            return sb.ToString();
        }



        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // VALIDAR RANGO DE FECHAS
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show(
                    "La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                    "Rango de fechas inválido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return; // Detener ejecución
            }

            CargarReporte();
            string query = ConstruirConsultaReporte();

            try
            {
                DataTable dtVentas = EjecutarConsulta(query);

                dgvVentas.DataSource = dtVentas;
                dgvDetalleVenta.DataSource = null; // Limpiar detalle

                // Ocultar el idVentas
                if (dgvVentas.Columns.Contains("idVentas"))
                {
                    dgvVentas.Columns["idVentas"].Visible = false;
                }

                dgvVentas.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al generar el reporte: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        // Detalle de Venta (Selección de Fila)

        private void dgvVentas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count > 0 && dgvVentas.DataSource != null)
            {
                try
                {
                    // 1. Obtener el idVentas
                    int idVenta = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["idVentas"].Value);

                    // 2. Consulta para el detalle
                    string queryDetalle = $@"
                        SELECT 
                            P.nombre AS Producto, 
                            DV.cantidad, 
                            DV.precio, 
                            (DV.cantidad * DV.precio) AS Subtotal
                        FROM detalle_venta DV 
                        INNER JOIN productos P ON DV.idproducto = P.idproductos
                        WHERE DV.idVenta = {idVenta}";

                    DataTable dtDetalle = EjecutarConsulta(queryDetalle);

                    dgvDetalleVenta.DataSource = dtDetalle;
                    dgvDetalleVenta.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
                catch (Exception)
                {
                    dgvDetalleVenta.DataSource = null;
                }
            }
            else
            {
                dgvDetalleVenta.DataSource = null;
            }
        }
        // EXPORTAR A EXCEL (usa ClosedXML)
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvVentas.DataSource == null || dgvVentas.Rows.Count == 1)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "Reporte_Ventas.xlsx";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                DataTable dt = (DataTable)dgvVentas.DataSource;

                using (var wb = new ClosedXML.Excel.XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Ventas");
                    wb.SaveAs(sfd.FileName);
                }
                MessageBox.Show("Exportado a Excel correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exportando a Excel: " + ex.Message);
            }
        }

        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (dgvVentas.DataSource == null || dgvVentas.Rows.Count == 1)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF|*.pdf";
            sfd.FileName = "Reporte_Ventas.pdf";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                DataTable dt = (DataTable)dgvVentas.DataSource;

                using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
                    var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    doc.Add(new iTextSharp.text.Paragraph("Reporte de Ventas"));

                    var table = new iTextSharp.text.pdf.PdfPTable(dt.Columns.Count);
                    table.WidthPercentage = 100;

                    foreach (DataColumn col in dt.Columns)
                    {
                        var cel = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(col.ColumnName));
                        cel.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        table.AddCell(cel);
                    }

                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (var item in row.ItemArray)
                            table.AddCell(item?.ToString() ?? "");
                    }

                    doc.Add(table);
                    doc.Close();
                }

                MessageBox.Show("Exportado a PDF correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exportando a PDF: " + ex.Message);
            }
        }




        // IMPRIMIR / VER FACTURA (Requiere System.Drawing.Printing)
        private void btnVerFactura_Click(object sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una venta.");
                return;
            }

            int idVenta = Convert.ToInt32(dgvVentas.CurrentRow.Cells["idventas"].Value);

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF|*.pdf";
            sfd.FileName = $"Venta_{idVenta}.pdf";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            DataTable dt = new DataTable();

            string query = @"
        SELECT 
            v.idventas,
            v.fecha,
            v.tipo_comprobante,
            v.metodo_pago,
            p.nombre AS cliente,
            p.direccion,
            p.telefono,
            p.email,
            pr.nombre AS producto,
            dv.cantidad,
            dv.precio,
            (dv.cantidad * dv.precio) AS subtotal
        FROM ventas v
        JOIN persona p ON v.idpersona = p.idpersona
        JOIN detalle_venta dv ON dv.idventa = v.idventas
        JOIN productos pr ON dv.idproducto = pr.idproductos
        WHERE v.idventas = @idventa;
    ";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idventa", idVenta);
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No se encontró la venta.");
                return;
            }

            // Crear PDF con iTextSharp
            using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 20f, 20f, 20f, 20f);
                var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // Título
                var titulo = new iTextSharp.text.Paragraph("Factura de Venta",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD));
                titulo.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                doc.Add(titulo);
                doc.Add(new iTextSharp.text.Paragraph("\n"));

                // Datos del cliente y de la venta
                DataRow first = dt.Rows[0];
                doc.Add(new iTextSharp.text.Paragraph($"Venta N°: {first["idventas"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Fecha: {Convert.ToDateTime(first["fecha"]).ToString("dd/MM/yyyy HH:mm")}"));
                doc.Add(new iTextSharp.text.Paragraph($"Cliente: {first["cliente"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Dirección: {first["direccion"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Teléfono: {first["telefono"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Email: {first["email"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Comprobante: {first["tipo_comprobante"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Método de pago: {first["metodo_pago"]}"));
                doc.Add(new iTextSharp.text.Paragraph("\n"));

                // Tabla detalle de productos
                var table = new iTextSharp.text.pdf.PdfPTable(4);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 50, 15, 15, 20 });

                // Encabezados
                string[] headers = { "Producto", "Cantidad", "Precio Unitario", "Subtotal" };
                foreach (string h in headers)
                {
                    var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(h));
                    cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    cell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                    table.AddCell(cell);
                }

                decimal total = 0;

                // Filas de productos
                foreach (DataRow row in dt.Rows)
                {
                    table.AddCell(row["producto"].ToString());
                    table.AddCell(row["cantidad"].ToString());
                    table.AddCell(string.Format("{0:C}", row["precio"]));
                    table.AddCell(string.Format("{0:C}", row["subtotal"]));
                    total += Convert.ToDecimal(row["subtotal"]);
                }

                doc.Add(table);

                // Total general
                doc.Add(new iTextSharp.text.Paragraph($"\nTOTAL: {total:C}",
                    new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 12, iTextSharp.text.Font.BOLD)));

                doc.Close();
            }

            MessageBox.Show("Factura generada correctamente.");
        }


        // Eventos sin implementación

        private void btnVolver_Click(object sender, EventArgs e) { this.Close(); }

        // Eventos de filtros (vacíos)
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbMedioPago_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbComp_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpDesde_ValueChanged(object sender, EventArgs e) { }
        private void dtpHasta_ValueChanged(object sender, EventArgs e) { }
        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvDetalleVenta_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalGeneral_Click(object sender, EventArgs e)
        {

        }
    }
}