using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Microsoft.SqlServer;

namespace CapaDatos
{
    public class Conexion
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["ConexionSQL"].ConnectionString;
        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }

    }
}
