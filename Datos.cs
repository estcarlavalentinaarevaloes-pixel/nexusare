using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace NEXUS
{
    // ===================== MODELOS =====================

    internal sealed record Explorador(
        int Id, string Nombre, int Edad,
        int NivelDesbloqueado, int ZombiesEliminados, int PartidasFallidas);

    internal sealed record ProgresoRealidad(int Realidad, string Estado, int MejorKills, int Intentos);

    internal sealed record PartidaInfo(DateTime Fecha, int Realidad, string Resultado, int Kills);

    internal sealed record ResultadoPartida(
        int Realidad, string Resultado, int Kills, Explorador Total, bool NuevaRealidad);

    /// <summary>Explorador que tiene la sesión iniciada.</summary>
    internal static class Sesion
    {
        public static Explorador? Actual;
    }

    // ===================== ACCESO A DATOS (solo procedimientos almacenados) =====================
    // Resultado de partida: "Victoria", "Derrota" o "Desconexion".
    // Estado de realidad:   "Bloqueada", "Disponible", "En progreso", "Completada".

    internal static class Db
    {
        private static SqlCommand Sp(SqlConnection c, string procedimiento, params (string Nombre, object Valor)[] ps)
        {
            SqlCommand cmd = new SqlCommand(procedimiento, c) { CommandType = CommandType.StoredProcedure };
            foreach (var p in ps)
                cmd.Parameters.AddWithValue(p.Nombre, p.Valor);
            return cmd;
        }

        private static Explorador Leer(SqlDataReader r) =>
            new Explorador(r.GetInt32(0), r.GetString(1), r.GetInt32(2),
                           r.GetInt32(3), r.GetInt32(4), r.GetInt32(5));

        /// <summary>Comprueba que se pueda llegar a la base de datos NEXUS (lanza excepción si no).</summary>
        public static void ProbarConexion()
        {
            using SqlConnection c = Conexion.Abrir();
        }

        // ---------- contraseñas ----------

        private static byte[] Hash(string pass, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(pass, salt, 100_000, HashAlgorithmName.SHA256, 32);

        // ---------- CREATE / READ explorador ----------

        public static (bool Ok, string Mensaje) Registrar(string nombre, int edad, string pass)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Hash(pass, salt);

            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Explorador_Registrar",
                ("@Nombre", nombre), ("@Edad", edad),
                ("@PasswordHash", Convert.ToBase64String(hash)),
                ("@Salt", Convert.ToBase64String(salt)));
            using SqlDataReader r = cmd.ExecuteReader();

            r.Read();
            return r.GetBoolean(0)
                ? (true, "")
                : (false, "Ese nombre de explorador ya está registrado.");
        }

        public static Explorador? Login(string nombre, string pass)
        {
            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Explorador_ObtenerCredenciales", ("@Nombre", nombre));
            using SqlDataReader r = cmd.ExecuteReader();

            if (!r.Read()) return null;

            byte[] esperado = Convert.FromBase64String(r.GetString(6));
            byte[] salt = Convert.FromBase64String(r.GetString(7));

            if (!CryptographicOperations.FixedTimeEquals(Hash(pass, salt), esperado))
                return null;

            return Leer(r);
        }

        public static Explorador? ObtenerPorId(int id)
        {
            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Explorador_Obtener", ("@Id", id));
            using SqlDataReader r = cmd.ExecuteReader();
            return r.Read() ? Leer(r) : null;
        }

        public static List<Explorador> ListarExploradores()
        {
            List<Explorador> lista = new List<Explorador>();

            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Explorador_Listar");
            using SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
                lista.Add(Leer(r));

            return lista;
        }

        // ---------- UPDATE / DELETE explorador ----------

        public static void ActualizarEdad(int id, int edad)
        {
            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Explorador_Actualizar", ("@Id", id), ("@Edad", edad));
            cmd.ExecuteNonQuery();
        }

        public static void EliminarExplorador(int id)
        {
            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Explorador_Eliminar", ("@Id", id));
            cmd.ExecuteNonQuery();
        }

        // ---------- partidas y progreso ----------

        public static ResultadoPartida RegistrarPartida(Explorador antes, int realidad, string resultado, int kills)
        {
            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Partida_Registrar",
                ("@ExploradorId", antes.Id), ("@Realidad", realidad),
                ("@Resultado", resultado), ("@Kills", kills));
            using SqlDataReader r = cmd.ExecuteReader();

            r.Read();
            Explorador total = Leer(r);

            Sesion.Actual = total;
            return new ResultadoPartida(realidad, resultado, kills, total,
                                        total.NivelDesbloqueado > antes.NivelDesbloqueado);
        }

        public static List<ProgresoRealidad> ObtenerProgreso(int exploradorId)
        {
            List<ProgresoRealidad> lista = new List<ProgresoRealidad>();

            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Progreso_Listar", ("@ExploradorId", exploradorId));
            using SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
                lista.Add(new ProgresoRealidad(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetInt32(3)));

            return lista;
        }

        public static List<PartidaInfo> UltimasPartidas(int exploradorId, int cantidad)
        {
            List<PartidaInfo> lista = new List<PartidaInfo>();

            using SqlConnection c = Conexion.Abrir();
            using SqlCommand cmd = Sp(c, "usp_Partida_Ultimas",
                ("@ExploradorId", exploradorId), ("@Cantidad", cantidad));
            using SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
                lista.Add(new PartidaInfo(r.GetDateTime(0), r.GetInt32(1), r.GetString(2), r.GetInt32(3)));

            return lista;
        }
    }
}
