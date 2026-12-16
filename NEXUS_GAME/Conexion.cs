using System;
using Microsoft.Data.SqlClient;

namespace NEXUS
{
    internal static class Conexion
    {
        public const string Cadena =
            @"Server=KERSO;Database=NEXUS;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

        public static SqlConnection Abrir()
        {
            SqlConnection c = new SqlConnection(Cadena);
            c.Open();
            return c;
        }
    }
}
