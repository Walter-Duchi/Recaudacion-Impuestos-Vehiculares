using RecaudaciónImpuestosVehiculos.Controlador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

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

        private void ConfigurarEncabezados()
        {
            foreach (DataGridViewColumn columna in DatosInforme.Columns)
            {
                switch (columna.Name)
                {
                    case "Fecha_Pago":
                        columna.HeaderText = "Fecha";
                        break;
                    case "DNI":
                        columna.HeaderText = "Cédula";
                        break;
                    case "Matricula":
                        columna.HeaderText = "Placa";
                        break;
                    case "Nombre":
                        columna.HeaderText = "Nombre";
                        break;
                    case "Apellidos":
                        columna.HeaderText = "Apellidos";
                        break;
                    case "Impuesto":
                        columna.HeaderText = "Impuesto";
                        break;
                    case "Recargo":
                        columna.HeaderText = "Recargo";
                        break;
                    case "Total":
                        columna.HeaderText = "Total";
                        break;
                }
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
                            ConfigurarEncabezados();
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
                List<string> encabezados = new List<string>();
                foreach (DataGridViewColumn columna in DatosInforme.Columns)
                {
                    encabezados.Add(columna.HeaderText);
                }

                List<string[]> filas = new List<string[]>();
                foreach (DataGridViewRow filaGrid in DatosInforme.Rows)
                {
                    if (filaGrid.IsNewRow) continue;
                    string[] valores = new string[DatosInforme.Columns.Count];
                    for (int i = 0; i < DatosInforme.Columns.Count; i++)
                    {
                        object valor = filaGrid.Cells[i].Value;
                        valores[i] = valor != null ? valor.ToString() : string.Empty;
                    }
                    filas.Add(valores);
                }

                string rutaPdf = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "SeguimientoPagos_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                bool generado = GeneradorPdf.GuardarTabla(
                    "COBROS S.A. - Reporte de Seguimiento de Pagos",
                    encabezados,
                    filas,
                    rutaPdf);

                if (!generado)
                {
                    MessageBox.Show("No se pudo generar el PDF. Verifique que la impresora 'Microsoft Print to PDF' esté instalada en el sistema.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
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
