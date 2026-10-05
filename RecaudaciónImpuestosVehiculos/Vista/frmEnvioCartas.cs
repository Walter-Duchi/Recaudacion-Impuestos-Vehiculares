using RecaudaciónImpuestosVehiculos.Controlador;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace RecaudaciónImpuestosVehiculos
{
    public partial class frmNotificacionDeuda : Form
    {
        public frmMenuPrincipal FormularioPrincipal { get; set; } = null!;

        public frmNotificacionDeuda()
        {
            InitializeComponent();
            this.FormClosing += NotificacionDeuda_FormClosing;
        }

        private void NotificacionDeuda_FormClosing(object? sender, FormClosingEventArgs e)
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

        private void btnBuscar_Click(object sender, EventArgs e)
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
                MessageBox.Show("Ingrese un número de cédula o un nombre para consultar.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            richTextBox.Clear();

            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection conexion = conexionSQL.AbrirConexion())
                {
                    string sql = "SELECT Per.Nombres, Per.Apellidos, Per.DNI, V.Placa, V.Modelo, " +
                                 "D.id AS id_deuda, D.Impuesto, D.Recargo, D.Total " +
                                 "FROM Persona Per " +
                                 "INNER JOIN Deuda D ON D.id_persona = Per.id " +
                                 "LEFT JOIN Vehiculo V ON V.id = D.id_vehiculo " +
                                 "LEFT JOIN Pago P ON P.id_deuda = D.id " +
                                 "WHERE (Per.DNI = @busqueda OR Per.Nombres LIKE @like OR Per.Apellidos LIKE @like) " +
                                 "AND P.id IS NULL " +
                                 "ORDER BY D.id";

                    using (SqlCommand cmd = new SqlCommand(sql, conexion))
                    {
                        cmd.Parameters.AddWithValue("@busqueda", busqueda);
                        cmd.Parameters.AddWithValue("@like", "%" + busqueda + "%");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            bool hayDatos = false;
                            decimal totalGeneral = 0m;

                            while (reader.Read())
                            {
                                hayDatos = true;
                                string nombreCompleto = reader["Nombres"] + " " + reader["Apellidos"];
                                richTextBox.AppendText("Estimado(a) " + nombreCompleto + "\n");
                                richTextBox.AppendText("DNI: " + reader["DNI"] + "\n");
                                richTextBox.AppendText("Vehículo: " + (reader["Placa"] ?? "-") + " / " + (reader["Modelo"] ?? "-") + "\n");
                                richTextBox.AppendText("Deuda #" + reader["id_deuda"] + "\n");
                                richTextBox.AppendText("  Impuesto: " + Convert.ToDecimal(reader["Impuesto"]).ToString("N2") + "\n");
                                richTextBox.AppendText("  Recargo:  " + Convert.ToDecimal(reader["Recargo"]).ToString("N2") + "\n");
                                richTextBox.AppendText("  Total:    " + Convert.ToDecimal(reader["Total"]).ToString("N2") + "\n");
                                richTextBox.AppendText("--------------------------------------------------\n");
                                totalGeneral += Convert.ToDecimal(reader["Total"]);
                            }

                            if (!hayDatos)
                            {
                                richTextBox.AppendText("No se encontró ninguna persona con ese DNI o nombre, " +
                                    "o la persona no tiene deudas pendientes en este momento.\n");
                            }
                            else
                            {
                                richTextBox.AppendText("TOTAL PENDIENTE: " + totalGeneral.ToString("N2") + "\n");
                                richTextBox.AppendText("Gracias por confiar en COBROS S.A.\n");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar la deuda: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(richTextBox.Text))
            {
                MessageBox.Show("Primero realice una consulta antes de imprimir.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PrintDocument printDocument = new PrintDocument();
                printDocument.PrintPage += PrintDocument_PrintPage;

                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            string contenido = richTextBox.Text;
            Font fuenteTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fuenteContenido = new Font("Arial", 11);

            e.Graphics.DrawString("COBROS S.A. - Notificación de Deuda", fuenteTitulo, Brushes.Black, new PointF(10, 10));
            e.Graphics.DrawString(contenido, fuenteContenido, Brushes.Black, new RectangleF(10, 50, e.PageBounds.Width - 20, e.PageBounds.Height - 60));
        }

        private void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(richTextBox.Text))
            {
                MessageBox.Show("Primero realice una consulta antes de enviar la notificación.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ConeccionSQL.HayConexionInternet())
            {
                MessageBox.Show("No hay conexión a internet.", "Sin conexión",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string busqueda = txtBusqueda.Text.Trim();
            if (string.IsNullOrWhiteSpace(busqueda))
            {
                MessageBox.Show("Primero ingrese el DNI o nombre del cliente.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string correo = ObtenerCorreoPersona(busqueda);
                if (string.IsNullOrWhiteSpace(correo))
                {
                    MessageBox.Show("No se encontró correo electrónico para esa persona.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string remitente = SecretManager.ObtenerEmailRemitente();
                string contrasenia = SecretManager.ObtenerPasswordEmail();

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(remitente, contrasenia);
                    smtp.EnableSsl = true;
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.UseDefaultCredentials = false;

                    using (MailMessage msg = new MailMessage())
                    {
                        msg.From = new MailAddress(remitente, "COBROS S.A.");
                        msg.To.Add(correo);
                        msg.Subject = "Notificación de Deuda Pendiente";
                        msg.Body = richTextBox.Text;
                        smtp.Send(msg);
                    }
                }

                MessageBox.Show("Notificación enviada por correo.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo enviar la notificación: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string ObtenerCorreoPersona(string busqueda)
        {
            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                using (SqlConnection conexion = conexionSQL.AbrirConexion())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 Correo_Electronico FROM Persona WHERE DNI = @b OR Nombres LIKE @l OR Apellidos LIKE @l",
                    conexion))
                {
                    cmd.Parameters.AddWithValue("@b", busqueda);
                    cmd.Parameters.AddWithValue("@l", "%" + busqueda + "%");
                    object resultado = cmd.ExecuteScalar();
                    return resultado != null ? resultado.ToString() : string.Empty;
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}
