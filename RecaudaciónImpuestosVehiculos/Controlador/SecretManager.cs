using System;
using System.IO;
using System.Text.Json;

namespace RecaudaciónImpuestosVehiculos.Controlador
{
    internal static class SecretManager
    {
        private static readonly string SecretsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "secrets.json");
        private static Secrets _secrets;

        static SecretManager()
        {
            if (File.Exists(SecretsFilePath))
            {
                string json = File.ReadAllText(SecretsFilePath);
                _secrets = JsonSerializer.Deserialize<Secrets>(json);
            }
            else
            {
                _secrets = new Secrets();
            }
        }

        public static string ObtenerConnectionString() => _secrets.ConnectionString ?? string.Empty;
        public static string ObtenerEmailRemitente() => _secrets.EmailRemitente ?? string.Empty;
        public static string ObtenerPasswordEmail() => _secrets.PasswordEmail ?? string.Empty;

        private class Secrets
        {
            public string ConnectionString { get; set; }
            public string EmailRemitente { get; set; }
            public string PasswordEmail { get; set; }
        }
    }
}
