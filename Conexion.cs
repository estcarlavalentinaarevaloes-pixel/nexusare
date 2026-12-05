using System;
using Microsoft.Data.SqlClient;

namespace NEXUS
{
    /// <summary>
    /// Única clase que conoce el servidor SQL Server.
    /// Cambia aquí la cadena de conexión según tu instalación:
    ///   SQL Server Express : Server=.\SQLEXPRESS;...
    ///   LocalDB (Visual Studio): Server=(localdb)\MSSQLLocalDB;...
    ///   SQL Server por defecto: Server=localhost;...
    ///   Con usuario y clave: Server=...;Database=NEXUS;User Id=sa;Password=TU_CLAVE;TrustServerCertificate=True;
    /// </summary>
    internal static class Conexion
    {
        public const string Cadena =
            @"Server=FABICITA;Database=NEXUS;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

        public static SqlConnection Abrir()
        {
            SqlConnection c = new SqlConnection(Cadena);
            c.Open();
            return c;
        }
    }
}
