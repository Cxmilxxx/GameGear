using System;
using Microsoft.Data.SqlClient;

namespace GameGear.Core.Data
{
    // Fábrica de conexiones a SQL Server. Guarda la cadena de conexión (que
    // viene de appsettings.json) y entrega una conexión nueva cada vez que
    // un servicio la pide. Cada consulta abre, usa y cierra su conexión.
    public class ConexionBD
    {
        private readonly string cadenaConexion;

        public ConexionBD(string cadenaConexion)
        {
            this.cadenaConexion = cadenaConexion;
        }

        public SqlConnection Crear()
        {
            return new SqlConnection(cadenaConexion);
        }

        // Comprueba si de verdad se puede abrir la base de datos. Se usa al arrancar
        // la web: si SQL Server no está instalado, no está encendido o la base
        // "GameGear" no existe, la aplicación avisa y sigue funcionando con datos
        // en memoria en lugar de mostrar la pantalla de error en cada página.
        // Devuelve true si la conexión funciona; si no, explica el motivo en "motivo".
        public bool PuedeConectar(out string motivo)
        {
            motivo = null;

            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                motivo = "No hay cadena de conexión 'GameGear' en appsettings.json.";
                return false;
            }

            try
            {
                // Se limita la espera a 3 segundos para que el arranque no se quede colgado
                SqlConnectionStringBuilder constructor = new SqlConnectionStringBuilder(cadenaConexion)
                {
                    ConnectTimeout = 3
                };

                using (SqlConnection conexion = new SqlConnection(constructor.ConnectionString))
                {
                    conexion.Open();
                }

                return true;
            }
            catch (Exception ex)
            {
                motivo = ex.Message;
                return false;
            }
        }
    }
}
