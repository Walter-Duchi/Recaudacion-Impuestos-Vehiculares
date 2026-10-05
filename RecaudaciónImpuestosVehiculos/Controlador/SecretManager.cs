using System;
using System.IO;
using System.Text.Json;

namespace RecaudaciónImpuestosVehiculos.Controlador
{
    internal static class SecretManager
    {
        private static readonly string RutaAbsolutaSecrets = @"C:\Users\waltd\Escritorio\Produccion\RecaudacionImpuestosVehiculos\RecaudaciónImpuestosVehiculos\secrets.json";
        private static Secrets _secrets;

        static SecretManager()
        {
            try
            {
                string ruta = RutaAbsolutaSecrets;
                if (!File.Exists(ruta))
                {
                    ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "secrets.json");
                }
                if (File.Exists(ruta))
                {
                    string json = File.ReadAllText(ruta);
                    _secrets = JsonSerializer.Deserialize<Secrets>(json) ?? new Secrets();
                }
                else
                {
                    _secrets = new Secrets();
                }
            }
            catch
            {
                _secrets = new Secrets();
            }
        }

        public static string ObtenerConnectionString() => _secrets?.ConnectionString ?? string.Empty;
        public static string ObtenerEmailRemitente() => _secrets?.EmailRemitente ?? string.Empty;
        public static string ObtenerPasswordEmail() => _secrets?.PasswordEmail ?? string.Empty;

        private class Secrets
        {
            public string ConnectionString { get; set; }
            public string EmailRemitente { get; set; }
            public string PasswordEmail { get; set; }
        }
    }
}
