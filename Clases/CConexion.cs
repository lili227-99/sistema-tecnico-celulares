using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRUEBA.Clases
{
    internal class CConexion
    {
        private string cadenaConexion =
           "Server=localhost;" +
           "Port=3306;" +
           "Database=servicio_tecnico;" +
           "Uid=root;" +
           "Pwd=;";

        public MySqlConnection EstablecerConexion()
        {
            return new MySqlConnection(cadenaConexion);
        }
    }
}
    

