using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kiosco
{
    public partial class FormReporteCompras : Form
    {
        public FormReporteCompras()
        {
            InitializeComponent();
            this.Load += FormReporteCompras_Load;
            btnBuscar.Click += btnBuscar_Click;
            dgvCompras.CellClick += dgvCompras_CellClick;
            
            btnVolver.Click += btnVolver_Click;
        }

        private void CargarProveedores()
        {
            cmbProveedor.Items.Clear();
            cmbProveedor.Items.Add(new ComboBoxItem("Todos", 0));

            string query = "SELECT idpersona, nombre FROM persona WHERE proveedor = 1 ORDER BY nombre";
            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            using (MySqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                    cmbProveedor.Items.Add(new ComboBoxItem(dr["nombre"].ToString(), Convert.ToInt32(dr["idpersona"])));
            }
            cmbProveedor.SelectedIndex = 0;
        }

        private void CargarCompras()
        {

            string query = @"
                SELECT 
                    c.idcompras,
                    c.fecha,
                    p.nombre AS proveedor,
                    COALESCE(SUM(dc.cantidad * dc.precio_compra), 0) AS total_compra
                FROM compras c
                JOIN persona p ON c.idpersona = p.idpersona
                LEFT JOIN detalle_compra dc ON dc.idcompra = c.idcompras
                WHERE c.fecha BETWEEN @desde AND @hasta
                  AND (@idpersona = 0 OR c.idpersona = @idpersona)
                GROUP BY c.idcompras, c.fecha, p.nombre
                ORDER BY c.fecha DESC;";

            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

            int idProv = 0;
            if (cmbProveedor.SelectedItem != null)
                idProv = ((ComboBoxItem)cmbProveedor.SelectedItem).Value;

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@desde", desde);
                cmd.Parameters.AddWithValue("@hasta", hasta);
                cmd.Parameters.AddWithValue("@idpersona", idProv);

                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvCompras.DataSource = dt;

                    // Calcular total general
                    decimal totalGeneral = 0;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["total_compra"] != DBNull.Value)
                            totalGeneral += Convert.ToDecimal(row["total_compra"]);
                    }

                    // Mostrar en el label
                    lblTotalCompras.Text = $"${totalGeneral:N2}";

                    // Ajustes visuales
                    if (dgvCompras.Columns.Contains("fecha"))
                        dgvCompras.Columns["fecha"].HeaderText = "Fecha";
                    if (dgvCompras.Columns.Contains("proveedor"))
                        dgvCompras.Columns["proveedor"].HeaderText = "Proveedor";
                    if (dgvCompras.Columns.Contains("total_compra"))
                        dgvCompras.Columns["total_compra"].HeaderText = "Total";

                    // Ocultar ID
                    if (dgvCompras.Columns.Contains("idcompras"))
                        dgvCompras.Columns["idcompras"].Visible = false;
                }
            }

            // Limpiar detalle
            dgvDetalleCompra.DataSource = null;
        }


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DateTime desde = dtpDesde.Value.Date;
            DateTime hasta = dtpHasta.Value.Date;

            if (desde > hasta)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                                "Error en el rango",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; // Evita ejecutar la carga
            }
            CargarCompras();
        }

        private void dgvCompras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            object val = dgvCompras.Rows[e.RowIndex].Cells["idcompras"].Value;
            if (val == null || val == DBNull.Value) return;
            int idCompra = Convert.ToInt32(val);

            CargarDetalleCompra(idCompra);
        }
        private void CargarDetalleCompra(int idCompra)
        {
            string query = @"
                            SELECT 
                              pr.nombre AS producto,
                              dc.cantidad,
                              dc.precio_compra,
                              (dc.cantidad * dc.precio_compra) AS subtotal
                            FROM detalle_compra dc
                            JOIN productos pr ON dc.idproducto = pr.idproductos
                            WHERE dc.idcompra = @idcompra;";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idcompra", idCompra);

                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDetalleCompra.DataSource = dt;

                    // Encabezados
                    if (dgvDetalleCompra.Columns.Contains("producto")) dgvDetalleCompra.Columns["producto"].HeaderText = "Producto";
                    if (dgvDetalleCompra.Columns.Contains("cantidad")) dgvDetalleCompra.Columns["cantidad"].HeaderText = "Cant.";
                    if (dgvDetalleCompra.Columns.Contains("precio_compra")) dgvDetalleCompra.Columns["precio_compra"].HeaderText = "Precio Compra";
                    if (dgvDetalleCompra.Columns.Contains("subtotal")) dgvDetalleCompra.Columns["subtotal"].HeaderText = "Subtotal";
                }
            }
        }

        private void FormReporteCompras_Load(object sender, EventArgs e)
        {
            // Inicializar filtros
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;

            CargarProveedores();
            CargarCompras(); // carga inicial
        }


        // EXPORTAR A EXCEL (usa ClosedXML)
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvCompras.DataSource == null || ((DataTable)dgvCompras.DataSource).Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "Reporte_Compras.xlsx";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // convertir a DataTable
                DataTable dt = (DataTable)dgvCompras.DataSource;

                // Necesitas instalar ClosedXML desde NuGet
                using (var wb = new ClosedXML.Excel.XLWorkbook())
                {
                    wb.Worksheets.Add(dt, "Compras");
                    wb.SaveAs(sfd.FileName);
                }
                MessageBox.Show("Exportado a Excel correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exportando a Excel: " + ex.Message);
            }
        }


        // EXPORTAR A PDF (usa iTextSharp)
        private void btnExportarPDF_Click(object sender, EventArgs e)
        {
            if (dgvCompras.DataSource == null || ((DataTable)dgvCompras.DataSource).Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF|*.pdf";
            sfd.FileName = "Reporte_Compras.pdf";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                DataTable dt = (DataTable)dgvCompras.DataSource;

                using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    // Requiere instalar iTextSharp (o iText7). Ejemplo con iTextSharp.text.pdf
                    var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
                    var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    // Título
                    doc.Add(new iTextSharp.text.Paragraph("Reporte de Compras"));

                    // Tabla
                    var table = new iTextSharp.text.pdf.PdfPTable(dt.Columns.Count);
                    table.WidthPercentage = 100;

                    // headers
                    foreach (DataColumn col in dt.Columns)
                    {
                        var cel = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(col.ColumnName));
                        cel.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        table.AddCell(cel);
                    }

                    // rows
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

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVerFactura_Click(object sender, EventArgs e)
        {
            if (dgvCompras.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una compra.");
                return;
            }

            int idCompra = Convert.ToInt32(dgvCompras.CurrentRow.Cells["idcompras"].Value);

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF|*.pdf";
            sfd.FileName = $"Compra_{idCompra}.pdf";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            DataTable dt = new DataTable();

            string query = @"
                            SELECT 
                              c.idcompras,
                              c.fecha,
                              p.nombre AS proveedor,
                              p.direccion,
                              p.telefono,
                              p.email,
                              pr.nombre AS producto,
                              dc.cantidad,
                              dc.precio_compra,
                              (dc.cantidad * dc.precio_compra) AS subtotal
                            FROM compras c
                            JOIN persona p ON c.idpersona = p.idpersona
                            JOIN detalle_compra dc ON dc.idcompra = c.idcompras
                            JOIN productos pr ON dc.idproducto = pr.idproductos
                            WHERE c.idcompras = @idcompra;";

            using (MySqlConnection conn = Conexion.ObtenerConexion())
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idcompra", idCompra);
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            if (dt.Rows.Count == 0) { MessageBox.Show("No se encontró la compra."); return; }

            // Crear PDF con iTextSharp
            using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 20f, 20f, 20f, 20f);
                var writer = iTextSharp.text.pdf.PdfWriter.GetInstance(doc, fs);
                doc.Open();

                // Título
                doc.Add(new iTextSharp.text.Paragraph("Factura de Compra", new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 16, iTextSharp.text.Font.BOLD)));
                doc.Add(new iTextSharp.text.Paragraph("\n"));

                // Datos de proveedor
                DataRow first = dt.Rows[0];
                doc.Add(new iTextSharp.text.Paragraph($"Compra N°: {first["idcompras"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Fecha: {Convert.ToDateTime(first["fecha"]).ToString("dd/MM/yyyy")}"));
                doc.Add(new iTextSharp.text.Paragraph($"Proveedor: {first["proveedor"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Dirección: {first["direccion"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Teléfono: {first["telefono"]}"));
                doc.Add(new iTextSharp.text.Paragraph($"Email: {first["email"]}"));
                doc.Add(new iTextSharp.text.Paragraph("\n"));

                // Tabla detalle
                var table = new iTextSharp.text.pdf.PdfPTable(5);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 40, 15, 15, 15, 15 });

                // Encabezados
                string[] headers = { "Producto", "Cantidad", "Precio Compra", "Precio Venta", "Subtotal" };
                foreach (string h in headers)
                {
                    var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(h));
                    cell.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    table.AddCell(cell);
                }

                decimal total = 0;

                foreach (DataRow row in dt.Rows)
                {
                    table.AddCell(row["producto"].ToString());
                    table.AddCell(row["cantidad"].ToString());
                    table.AddCell(row["precio_compra"].ToString());

                    table.AddCell(row["subtotal"].ToString());
                    total += Convert.ToDecimal(row["subtotal"]);
                }

                doc.Add(table);

                // Total
                doc.Add(new iTextSharp.text.Paragraph($"\nTOTAL: {total:C}"));

                doc.Close();
            }

            MessageBox.Show("Factura generada correctamente.");
        }

        private void cmbProveedor_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvDetalleCompra_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTotalCompras_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
