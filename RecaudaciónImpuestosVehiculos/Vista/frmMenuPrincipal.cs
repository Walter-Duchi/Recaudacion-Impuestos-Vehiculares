using RecaudaciónImpuestosVehiculos.Controlador;
using RecaudaciónImpuestosVehiculos.Vista;

namespace RecaudaciónImpuestosVehiculos
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnPagar_Click(object sender, EventArgs e)
        {
            AbrirVentana(new frmControlPagos());
        }

        private void btnEnviarNotificacion_Click(object sender, EventArgs e)
        {
            AbrirVentana(new frmNotificacionDeuda());
        }

        private void btnGenerarInformes_Click(object sender, EventArgs e)
        {
            AbrirVentana(new frmGeneracionInformes());
        }

        private void btnSeguimientoPagos_Click(object sender, EventArgs e)
        {
            AbrirVentana(new frmSeguimientoPagos());
        }

        private bool VerificarConexionBaseDatos()
        {
            try
            {
                using (ConeccionSQL conexionSQL = new ConeccionSQL())
                {
                    using (var conexion = conexionSQL.AbrirConexion())
                    {
                        return conexion != null && conexion.State == System.Data.ConnectionState.Open;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private void AbrirVentana(Form ventana)
        {
            if (!VerificarConexionBaseDatos())
            {
                MessageBox.Show(
                    "No se pudo establecer conexión con la base de datos.\n" +
                    "La aplicación requiere conexión a internet para funcionar correctamente.",
                    "Sin conexión a la base de datos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ventana.Dispose();
                return;
            }

            this.Hide();

            if (ventana is frmNotificacionDeuda envioCartasForm)
            {
                envioCartasForm.FormularioPrincipal = this;
            }

            if (ventana is frmControlPagos controlPagosForm)
            {
                controlPagosForm.FormularioPrincipal = this;
            }

            if (ventana is frmGeneracionInformes generacionInformesForm)
            {
                generacionInformesForm.FormularioPrincipal = this;
            }

            if (ventana is frmSeguimientoPagos seguimientoPagosForm)
            {
                seguimientoPagosForm.FormularioPrincipal = this;
            }
            if (ventana is frmUsuarios usuariosForm)
            {
                usuariosForm.FormularioPrincipal = this;
            }
            if (ventana is FrmVehiculos vehiculosForm)
            {
                vehiculosForm.FormularioPrincipal = this;
            }

            ventana.StartPosition = FormStartPosition.CenterScreen;
            ventana.WindowState = FormWindowState.Maximized;

            ventana.ShowDialog();
        }

        private void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            AbrirVentana(new frmUsuarios());
        }

        private void btnRegistrarVehiculo_Click(object sender, EventArgs e)
        {
            AbrirVentana(new FrmVehiculos());
        }
    }
}
