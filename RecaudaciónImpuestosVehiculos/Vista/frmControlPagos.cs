using RecaudaciónImpuestosVehiculos.Controlador;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace RecaudaciónImpuestosVehiculos
{
    public partial class frmControlPagos : Form
    {
        public frmMenuPrincipal FormularioPrincipal { get; set; } = null!;
        private int idPersonaSeleccionada = -1;
        private decimal montoTotalPendiente = 0m;

        public frmControlPagos()
        {
            InitializeComponent();
            this.FormClosing += RegistrarPago_FormClosing;
        }

        private void RegistrarPago_FormClosing(object? sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            if (FormularioPrincipal != null)
            {
                FormularioPrincipal.Show();
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (FormularioPrincipal != null)
            {
                FormularioPrincipal.Show();
            }
        }

        private void btnBuscarPersona_Click(object sender, EventArgs e)
        {
            if (!ConeccionSQL.HayConexionInternet())
            {
                MessageBox.Show("No hay conexión a internet. La aplicación requiere internet para operar.",
                    "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string busqueda = txtBusqueda.Text.Trim();
            if (string.IsNullOrWhiteSpace(busqueda))
            {
                MessageBox.Show("Ingrese un número de cédula o un nombre para buscar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            idPersonaSeleccionada = -1;
            montoTotalPendiente = 0m;
            txtInformacion.Clear();

            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection conexion = conexionSQL.AbrirConexion())
                {
                    string sql = "SELECT Per.id AS id_persona, Per.Nombres, Per.Apellidos, Per.DNI, " +
                                 "D.id AS id_deuda, D.Impuesto, D.Recargo, D.Total " +
                                 "FROM Persona Per " +
                                 "INNER JOIN Deuda D ON D.id_persona = Per.id " +
                                 "LEFT JOIN Pago P ON P.id_deuda = D.id " +
                                 "WHERE (Per.DNI = @busqueda OR Per.Nombres LIKE @like OR Per.Apellidos LIKE @like) " +
                                 "AND P.id IS NULL " +
                                 "ORDER BY D.id";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@busqueda", busqueda);
                        cmd.Parameters.AddWithValue("@like", "%" + busqueda + "%");

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }

                        if (dt.Rows.Count == 0)
                        {
                            txtInformacion.Text = "No se encontró ninguna persona con ese DNI o nombre, " +
                                                  "o la persona no tiene deudas pendientes.";
                            return;
                        }

                        StringBuilder sb = new StringBuilder();
                        decimal total = 0m;

                        foreach (DataRow row in dt.Rows)
                        {
                            if (idPersonaSeleccionada < 0)
                            {
                                idPersonaSeleccionada = Convert.ToInt32(row["id_persona"]);
                                sb.AppendLine("Nombre: " + row["Nombres"] + " " + row["Apellidos"]);
                                sb.AppendLine("DNI: " + row["DNI"]);
                                sb.AppendLine("--------------------------------------------------");
                            }

                            sb.AppendLine("Deuda #" + row["id_deuda"]);
                            sb.AppendLine("  Impuesto: " + Convert.ToDecimal(row["Impuesto"]).ToString("N2"));
                            sb.AppendLine("  Recargo:  " + Convert.ToDecimal(row["Recargo"]).ToString("N2"));
                            sb.AppendLine("  Total:    " + Convert.ToDecimal(row["Total"]).ToString("N2"));
                            total += Convert.ToDecimal(row["Total"]);
                        }

                        sb.AppendLine("==================================================");
                        sb.AppendLine("TOTAL A PAGAR: " + total.ToString("N2"));
                        txtInformacion.Text = sb.ToString();
                        montoTotalPendiente = total;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar persona: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (!ConeccionSQL.HayConexionInternet())
            {
                MessageBox.Show("No hay conexión a internet. La aplicación requiere internet para operar.",
                    "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTipoPago.SelectedItem == null)
            {
                MessageBox.Show("Seleccione el tipo de pago.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (idPersonaSeleccionada < 0)
            {
                MessageBox.Show("Primero realice una búsqueda por DNI o nombre.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tipoPago = cmbTipoPago.SelectedItem.ToString() == "Efectivo" ? 1 : 2;

            try
            {
                List<int> idsDeudas = new List<int>();

                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection conexion = conexionSQL.AbrirConexion())
                {
                    string sqlDeudas = "SELECT D.id FROM Deuda D " +
                                       "LEFT JOIN Pago P ON P.id_deuda = D.id " +
                                       "WHERE D.id_persona = @idPersona AND P.id IS NULL";
                    using (SqlCommand cmdDeudas = new SqlCommand(sqlDeudas, conexion))
                    {
                        cmdDeudas.Parameters.AddWithValue("@idPersona", idPersonaSeleccionada);
                        using (SqlDataReader reader = cmdDeudas.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                idsDeudas.Add(reader.GetInt32(0));
                            }
                        }
                    }

                    foreach (int idDeuda in idsDeudas)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT INTO Pago (id_deuda, Tipo, Fecha_Pago) VALUES (@idDeuda, @Tipo, GETDATE())",
                            conexion))
                        {
                            cmd.Parameters.AddWithValue("@idDeuda", idDeuda);
                            cmd.Parameters.AddWithValue("@Tipo", tipoPago);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Pago registrado exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                EnviarCorreoFactura(idPersonaSeleccionada, tipoPago, idsDeudas);
                GenerarComprobantePdf(idPersonaSeleccionada, tipoPago, idsDeudas);

                txtInformacion.Clear();
                txtBusqueda.Clear();
                idPersonaSeleccionada = -1;
                montoTotalPendiente = 0m;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar el pago: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ObtenerTextoFormaPago(int tipo)
        {
            return tipo == 1 ? "Efectivo" : "Transferencia";
        }

        private void EnviarCorreoFactura(int idPersona, int tipoPago, List<int> idsDeudas)
        {
            try
            {
                string destinatario = string.Empty;
                string nombreCompleto = string.Empty;
                StringBuilder detalle = new StringBuilder();
                decimal totalGeneral = 0m;

                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection conexion = conexionSQL.AbrirConexion())
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT Nombres, Apellidos, Correo_Electronico FROM Persona WHERE id = @id", conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", idPersona);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nombreCompleto = reader["Nombres"] + " " + reader["Apellidos"];
                                destinatario = reader["Correo_Electronico"]?.ToString() ?? string.Empty;
                            }
                        }
                    }

                    foreach (int idDeuda in idsDeudas)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT D.id, D.Impuesto, D.Recargo, D.Total FROM Deuda D WHERE D.id = @id", conexion))
                        {
                            cmd.Parameters.AddWithValue("@id", idDeuda);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    decimal total = Convert.ToDecimal(reader["Total"]);
                                    detalle.AppendLine("Deuda #" + reader["id"]);
                                    detalle.AppendLine("  Impuesto: " + Convert.ToDecimal(reader["Impuesto"]).ToString("N2"));
                                    detalle.AppendLine("  Recargo:  " + Convert.ToDecimal(reader["Recargo"]).ToString("N2"));
                                    detalle.AppendLine("  Total:    " + total.ToString("N2"));
                                    detalle.AppendLine();
                                    totalGeneral += total;
                                }
                            }
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(destinatario))
                {
                    MessageBox.Show("No se encontró correo del propietario. No se enviará la factura.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string remitente = SecretManager.ObtenerEmailRemitente();
                string contrasenia = SecretManager.ObtenerPasswordEmail();

                StringBuilder cuerpo = new StringBuilder();
                cuerpo.AppendLine("Estimado(a) " + nombreCompleto);
                cuerpo.AppendLine();
                cuerpo.AppendLine("Su pago ha sido registrado con éxito.");
                cuerpo.AppendLine("Fecha de pago: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                cuerpo.AppendLine("Forma de pago: " + ObtenerTextoFormaPago(tipoPago));
                cuerpo.AppendLine();
                cuerpo.AppendLine(detalle.ToString());
                cuerpo.AppendLine("TOTAL PAGADO: " + totalGeneral.ToString("N2"));
                cuerpo.AppendLine();
                cuerpo.AppendLine("Gracias por utilizar nuestro servicio.");
                cuerpo.AppendLine("Atentamente, COBROS S.A.");

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(remitente, contrasenia);
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;

                    using (MailMessage msg = new MailMessage())
                    {
                        msg.From = new MailAddress(remitente, "COBROS S.A.");
                        msg.To.Add(destinatario);
                        msg.Subject = "Factura de Pago";
                        msg.Body = cuerpo.ToString();
                        smtp.Send(msg);
                    }
                }

                MessageBox.Show("Factura enviada al correo del cliente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo enviar el correo de la factura: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GenerarComprobantePdf(int idPersona, int tipoPago, List<int> idsDeudas)
        {
            try
            {
                string nombreCompleto = string.Empty;
                string dni = string.Empty;
                StringBuilder detalle = new StringBuilder();
                decimal totalGeneral = 0m;

                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection conexion = conexionSQL.AbrirConexion())
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT Nombres, Apellidos, DNI FROM Persona WHERE id = @id", conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", idPersona);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nombreCompleto = reader["Nombres"] + " " + reader["Apellidos"];
                                dni = reader["DNI"].ToString();
                            }
                        }
                    }

                    foreach (int idDeuda in idsDeudas)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT D.id, D.Impuesto, D.Recargo, D.Total FROM Deuda D WHERE D.id = @id", conexion))
                        {
                            cmd.Parameters.AddWithValue("@id", idDeuda);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    decimal total = Convert.ToDecimal(reader["Total"]);
                                    detalle.AppendLine("Deuda #" + reader["id"]);
                                    detalle.AppendLine("  Impuesto: " + Convert.ToDecimal(reader["Impuesto"]).ToString("N2"));
                                    detalle.AppendLine("  Recargo:  " + Convert.ToDecimal(reader["Recargo"]).ToString("N2"));
                                    detalle.AppendLine("  Total:    " + total.ToString("N2"));
                                    detalle.AppendLine();
                                    totalGeneral += total;
                                }
                            }
                        }
                    }
                }

                StringBuilder contenido = new StringBuilder();
                contenido.AppendLine("Comprobante de Pago");
                contenido.AppendLine();
                contenido.AppendLine("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                contenido.AppendLine("Cliente: " + nombreCompleto);
                contenido.AppendLine("DNI: " + dni);
                contenido.AppendLine("Forma de pago: " + ObtenerTextoFormaPago(tipoPago));
                contenido.AppendLine();
                contenido.AppendLine(detalle.ToString());
                contenido.AppendLine("TOTAL PAGADO: " + totalGeneral.ToString("N2"));

                string rutaPdf = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "ComprobantePago_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf");

                bool generado = GeneradorPdf.GuardarTexto("COBROS S.A.", contenido.ToString(), rutaPdf);

                if (!generado)
                {
                    MessageBox.Show("No se pudo generar el comprobante en PDF. Verifique que la impresora 'Microsoft Print to PDF' esté instalada en el sistema.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = rutaPdf,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo generar el comprobante en PDF: " + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
