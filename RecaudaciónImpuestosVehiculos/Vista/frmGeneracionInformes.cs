using RecaudaciónImpuestosVehiculos.Controlador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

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

                List<string> encabezados = new List<string>();
                foreach (DataGridViewColumn columna in dgvDatosInforme.Columns)
                {
                    encabezados.Add(columna.HeaderText);
                }

                List<string[]> filas = new List<string[]>();
                foreach (DataGridViewRow filaGrid in dgvDatosInforme.Rows)
                {
                    if (filaGrid.IsNewRow) continue;
                    string[] valores = new string[dgvDatosInforme.Columns.Count];
                    for (int i = 0; i < dgvDatosInforme.Columns.Count; i++)
                    {
                        object valor = filaGrid.Cells[i].Value;
                        valores[i] = valor != null ? valor.ToString() : string.Empty;
                    }
                    filas.Add(valores);
                }

                string rutaPdf = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Informe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                bool generado = GeneradorPdf.GuardarTabla(
                    "COBROS S.A. - Informe de " + tipoInforme,
                    encabezados,
                    filas,
                    rutaPdf);

                if (!generado)
                {
                    MessageBox.Show("No se pudo generar el informe en PDF. Verifique que la impresora 'Microsoft Print to PDF' esté instalada en el sistema.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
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
                MessageBox.Show("Error al generar el informe: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDatosInforme_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
