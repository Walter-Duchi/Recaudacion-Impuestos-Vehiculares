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
    public partial class frmGeneracionInformes : Form
    {
        public frmMenuPrincipal FormularioPrincipal { get; set; } = null!;

        public frmGeneracionInformes()
        {
            InitializeComponent();
            this.FormClosing += GeneracionInformes_FormClosing;
        }

        private void btnRegresar_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            if (FormularioPrincipal != null)
            {
                FormularioPrincipal.Show();
            }
        }

        private void GeneracionInformes_FormClosing(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            if (FormularioPrincipal != null)
            {
                FormularioPrincipal.Show();
            }
        }

        private void cmbTipoInforme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoInforme.SelectedItem == null) return;
            string opcionSeleccionada = cmbTipoInforme.SelectedItem.ToString();

            switch (opcionSeleccionada)
            {
                case "Todos":
                    CargarTodosLosDatos();
                    break;
                case "Pagos Realizados":
                    CargarPagosRealizados();
                    break;
                case "Pagos Atrasados":
                    CargarPagosAtrasados();
                    break;
                default:
                    break;
            }
        }

        private void CargarTodosLosDatos()
        {
            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection connection = conexionSQL.AbrirConexion())
                using (SqlCommand command = new SqlCommand(
                    "SELECT Pago.id AS Pago_ID, Pago.Tipo AS Tipo_Pago, Pago.Fecha_pago AS Fecha_Pago, " +
                    "Persona.Nombres AS Nombre_Persona, Persona.Apellidos AS Apellido_Persona, Persona.DNI AS DNI_Persona, " +
                    "Deuda.Fecha_Convocatoria AS Fecha_Convocatoria, Deuda.Fecha_pago AS Fecha_Pago_Deuda, " +
                    "Deuda.Impuesto AS Impuesto_Deuda, Deuda.Recargo AS Recargo_Deuda, Deuda.Total AS Total_Deuda " +
                    "FROM Pago RIGHT JOIN Deuda ON Pago.id_deuda = Deuda.id " +
                    "JOIN Persona ON Deuda.id_persona = Persona.id", connection))
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                {
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);
                    dgvDatosInforme.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPagosRealizados()
        {
            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection connection = conexionSQL.AbrirConexion())
                using (SqlCommand command = new SqlCommand(
                    "SELECT Pago.id AS Pago_ID, Pago.Tipo AS Tipo_Pago, Pago.Fecha_pago AS Fecha_Pago, " +
                    "Persona.Nombres AS Nombre_Persona, Persona.Apellidos AS Apellido_Persona, Persona.DNI AS DNI_Persona, " +
                    "Deuda.Fecha_Convocatoria AS Fecha_Convocatoria, Deuda.Fecha_pago AS Fecha_Pago_Deuda, " +
                    "Deuda.Impuesto AS Impuesto_Deuda, Deuda.Recargo AS Recargo_Deuda, Deuda.Total AS Total_Deuda " +
                    "FROM Pago JOIN Deuda ON Pago.id_deuda = Deuda.id " +
                    "JOIN Persona ON Deuda.id_persona = Persona.id", connection))
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                {
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);
                    dgvDatosInforme.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarPagosAtrasados()
        {
            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection connection = conexionSQL.AbrirConexion())
                using (SqlCommand command = new SqlCommand(
                    "SELECT Deuda.id AS Deuda_ID, Deuda.Fecha_Convocatoria, Deuda.Fecha_pago AS Fecha_Pago_Deuda, " +
                    "Deuda.Impuesto, Deuda.Recargo, Deuda.Total, " +
                    "Persona.Nombres AS Nombre_Persona, Persona.Apellidos AS Apellido_Persona, Persona.DNI AS DNI_Persona " +
                    "FROM Deuda JOIN Persona ON Deuda.id_persona = Persona.id " +
                    "LEFT JOIN Pago ON Deuda.id = Pago.id_deuda WHERE Pago.id IS NULL", connection))
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(command))
                {
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);
                    dgvDatosInforme.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener los datos: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGenerarInforme_Click(object sender, EventArgs e)
        {
            if (dgvDatosInforme.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar. Seleccione un tipo de informe válido.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tipoInforme = cmbTipoInforme.SelectedItem != null
                    ? cmbTipoInforme.SelectedItem.ToString()
                    : "General";

                string rutaPdf = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Informe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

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

                            doc.Add(new Paragraph("Informe de " + tipoInforme)
                                .SetFont(fuenteTitulo)
                                .SetFontSize(13)
                                .SetTextAlignment(TextAlignment.CENTER));

                            doc.Add(new Paragraph("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"))
                                .SetFont(fuenteNormal)
                                .SetFontSize(9)
                                .SetTextAlignment(TextAlignment.RIGHT));

                            doc.Add(new Paragraph(" ").SetFont(fuenteNormal).SetFontSize(9));

                            int totalColumnas = dgvDatosInforme.Columns.Count;
                            Table tabla = new Table(totalColumnas).UseAllAvailableWidth();

                            foreach (DataGridViewColumn col in dgvDatosInforme.Columns)
                            {
                                Cell celdaEncabezado = new Cell()
                                    .Add(new Paragraph(col.HeaderText)
                                        .SetFont(fuenteTitulo)
                                        .SetFontSize(8))
                                    .SetTextAlignment(TextAlignment.CENTER);
                                tabla.AddHeaderCell(celdaEncabezado);
                            }

                            foreach (DataGridViewRow fila in dgvDatosInforme.Rows)
                            {
                                if (fila.IsNewRow) continue;
                                foreach (DataGridViewCell celdaGrid in fila.Cells)
                                {
                                    string texto = celdaGrid.Value != null ? celdaGrid.Value.ToString() : "";
                                    Cell celda = new Cell()
                                        .Add(new Paragraph(texto)
                                            .SetFont(fuenteNormal)
                                            .SetFontSize(7));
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

                MessageBox.Show("Informe generado en: " + rutaPdf, "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaPdf,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar el PDF: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDatosInforme_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
