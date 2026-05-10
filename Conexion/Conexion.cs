using System.Data.SqlClient;

namespace Registro_Asistencia.Conexion
{
    internal class ConexionDB
    {
        public static SqlConnection conectar = new SqlConnection(
            "SERVER=RWNP414H34-S;DATABASE=RegistroDeAsistencia;Integrated Security=true"
        );
    }
}
