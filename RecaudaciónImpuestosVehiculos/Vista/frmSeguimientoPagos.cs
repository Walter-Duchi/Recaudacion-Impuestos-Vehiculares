using RecaudaciónImpuestosVehiculos.Controlador;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace RecaudaciónImpuestosVehiculos
{
    public partial class frmSeguimientoPagos : Form
    {
        public frmMenuPrincipal FormularioPrincipal { get; set; } = null!;

        public frmSeguimientoPagos()
        {
            InitializeComponent();
            this.FormClosing += SeguimientoPagos_FormClosing;
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (FormularioPrincipal != null)
            {
                FormularioPrincipal.Show();
            }
        }

        private void SeguimientoPagos_FormClosing(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            if (FormularioPrincipal != null)
            {
                FormularioPrincipal.Show();
            }
        }

        private void btnConsultarPagos_Click(object sender, EventArgs e)
        {
            if (!ConeccionSQL.HayConexionInternet())
            {
                MessageBox.Show("No hay conexión a internet.", "Sin conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTipoPago.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un tipo de búsqueda.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string criterio = cmbTipoPago.SelectedItem.ToString();
            string valor = txtNombrePropietario.Text.Trim();

            if (string.IsNullOrWhiteSpace(valor))
            {
                MessageBox.Show("Ingrese un valor para buscar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection connection = conexionSQL.AbrirConexion())
                {
                    string consulta;
                    if (criterio == "DNI")
                    {
                        consulta = "SELECT COALESCE(CONVERT(VARCHAR, P.Fecha_pago, 103), '') AS Fecha_Pago, " +
                                   "Per.DNI, V.Placa AS Matricula, Per.Nombres AS Nombre, Per.Apellidos, " +
                                   "D.Impuesto, D.Recargo, D.Total " +
                                   "FROM Persona Per " +
                                   "LEFT JOIN Deuda D ON Per.id = D.id_persona " +
                                   "LEFT JOIN Vehiculo V ON D.id_vehiculo = V.id " +
                                   "LEFT JOIN Pago P ON D.id = P.id_deuda " +
                                   "WHERE Per.DNI LIKE @v ORDER BY COALESCE(P.Fecha_pago, '99991231')";
                    }
                    else if (criterio == "Matrícula")
                    {
                        consulta = "SELECT COALESCE(CONVERT(VARCHAR, P.Fecha_pago, 103), '') AS Fecha_Pago, " +
                                   "Per.DNI, V.Placa AS Matricula, Per.Nombres AS Nombre, Per.Apellidos, " +
                                   "D.Impuesto, D.Recargo, D.Total " +
                                   "FROM Vehiculo V " +
                                   "LEFT JOIN Deuda D ON V.id = D.id_vehiculo " +
                                   "LEFT JOIN Persona Per ON D.id_persona = Per.id " +
                                   "LEFT JOIN Pago P ON D.id = P.id_deuda " +
                                   "WHERE V.Placa LIKE @v ORDER BY COALESCE(P.Fecha_pago, '99991231')";
                    }
                    else
                    {
                        consulta = "SELECT COALESCE(CONVERT(VARCHAR, P.Fecha_pago, 103), '') AS Fecha_Pago, " +
                                   "Per.DNI, V.Placa AS Matricula, Per.Nombres AS Nombre, Per.Apellidos, " +
                                   "D.Impuesto, D.Recargo, D.Total " +
                                   "FROM Persona Per " +
                                   "LEFT JOIN Deuda D ON Per.id = D.id_persona " +
                                   "LEFT JOIN Vehiculo V ON D.id_vehiculo = V.id " +
                                   "LEFT JOIN Pago P ON D.id = P.id_deuda " +
                                   "WHERE Per.Nombres LIKE @v OR Per.Apellidos LIKE @v " +
                                   "ORDER BY COALESCE(P.Fecha_pago, '99991231')";
                    }

                    using (SqlCommand command = new SqlCommand(consulta, connection))
                    {
                        command.Parameters.AddWithValue("@v", "%" + valor + "%");
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                DatosInforme.DataSource = null;
                                MessageBox.Show("No se encontraron resultados para el criterio ingresado.",
                                    "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            DatosInforme.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarPDF_Click(object sender, EventArgs e)
        {
            if (DatosInforme.Rows.Count == 0)
            {
                MessageBox.Show("Primero realice una consulta con datos antes de guardar el PDF.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string rutaPdf = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "SeguimientoPagos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                using (PdfWriter writer = new PdfWriter(rutaPdf))
                {
                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        using (Document doc = new Document(pdf))
                        {
                            PdfFont fuenteTitulo = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                            PdfFont fuenteNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                            doc.Add(new Paragraph("COBROS S.A.")
                                .SetFont(fuenteTitulo)
                                .SetFontSize(18)
                                .SetTextAlignment(TextAlignment.CENTER));

                            doc.Add(new Paragraph("Reporte de Seguimiento de Pagos")
                                .SetFont(fuenteTitulo)
                                .SetFontSize(13)
                                .SetTextAlignment(TextAlignment.CENTER));

                            doc.Add(new Paragraph("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                .SetFont(fuenteNormal)
                                .SetFontSize(9)
                                .SetTextAlignment(TextAlignment.RIGHT));

                            doc.Add(new Paragraph(" ").SetFont(fuenteNormal).SetFontSize(9));

                            int totalColumnas = DatosInforme.Columns.Count;
                            Table tabla = new Table(totalColumnas).UseAllAvailableWidth();

                            foreach (DataGridViewColumn col in DatosInforme.Columns)
                            {
                                Cell celdaEncabezado = new Cell()
                                    .Add(new Paragraph(col.HeaderText)
                                        .SetFont(fuenteTitulo)
                                        .SetFontSize(9))
                                    .SetTextAlignment(TextAlignment.CENTER);
                                tabla.AddHeaderCell(celdaEncabezado);
                            }

                            foreach (DataGridViewRow fila in DatosInforme.Rows)
                            {
                                if (fila.IsNewRow) continue;
                                foreach (DataGridViewCell celdaGrid in fila.Cells)
                                {
                                    string texto = celdaGrid.Value != null ? celdaGrid.Value.ToString() : "";
                                    Cell celda = new Cell()
                                        .Add(new Paragraph(texto)
                                            .SetFont(fuenteNormal)
                                            .SetFontSize(8));
                                    tabla.AddCell(celda);
                                }
                            }

                            doc.Add(tabla);

                            doc.Add(new Paragraph(" ").SetFont(fuenteNormal).SetFontSize(9));
                            doc.Add(new Paragraph("Documento generado automáticamente por el sistema de recaudación de COBROS S.A.")
                                .SetFont(fuenteNormal)
                                .SetFontSize(8)
                                .SetTextAlignment(TextAlignment.CENTER));
                        }
                    }
                }

                MessageBox.Show("PDF guardado en: " + rutaPdf, "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaPdf,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
