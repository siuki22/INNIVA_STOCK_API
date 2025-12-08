
using System;
using System.Data;
using System.IO;
using System.Text;
using Npgsql;

namespace InnivaStock.API.Conexion
{
    public class ConexionBD : IDisposable
    {
        private NpgsqlConnection miConexion;

        public NpgsqlConnection GetMiConexion() => miConexion;

        public void Conectar()
        {
            string cadenaConexion = LecturaTXT();
            miConexion = new NpgsqlConnection(cadenaConexion);
            miConexion.Open();
        }

        private string LecturaTXT()
        {
            //string rutaTXT = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", "ContraSecreta.txt");
            string rutaTXT = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "ConfigDB.txt");

            if (!File.Exists(rutaTXT))
                throw new FileNotFoundException("No se encontró el archivo ConfigDB.txt");

            string cadena = File.ReadAllText(rutaTXT).Trim();

            // Simula la transformación/destransformación del profe
            string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(cadena));
            string decodificada = Encoding.UTF8.GetString(Convert.FromBase64String(base64));

            return decodificada;
        }

        public void Dispose()
        {
            if (miConexion != null && miConexion.State != ConnectionState.Closed)
                miConexion.Close();
        }
    }
}
