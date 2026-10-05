using RecaudaciónImpuestosVehiculos.Controlador;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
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
                string titulo = cmbTipoInforme.SelectedItem != null
                    ? "Informe - " + cmbTipoInforme.SelectedItem.ToString()
                    : "Informe";

                string rutaPdf = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Informe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                using (PdfWriter writer = new PdfWriter(rutaPdf))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document doc = new Document(pdf))
                {
                    doc.Add(new Paragraph(titulo).SetBold().SetFontSize(16));
                    doc.Add(new Paragraph("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
                    doc.Add(new Paragraph(" "));

                    Table tabla = new Table(dgvDatosInforme.Columns.Count).UseAllAvailableWidth();

                    foreach (DataGridViewColumn col in dgvDatosInforme.Columns)
                    {
                        tabla.AddHeaderCell(new Cell().Add(new Paragraph(col.HeaderText).SetBold()));
                    }

                    foreach (DataGridViewRow fila in dgvDatosInforme.Rows)
                    {
                        if (fila.IsNewRow) continue;
                        foreach (DataGridViewCell celda in fila.Cells)
                        {
                            tabla.AddCell(new Cell().Add(new Paragraph(celda.Value != null ? celda.Value.ToString() : "")));
                        }
                    }

                    doc.Add(tabla);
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
