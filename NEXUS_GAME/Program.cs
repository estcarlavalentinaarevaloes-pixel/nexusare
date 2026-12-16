namespace NEXUS
{
    internal static class Program
    {
        /// <summary>
        ///  Punto de entrada de NEXUS.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Db.ProbarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos NEXUS en SQL Server.\n\n" +
                                "1) Ejecuta el script NEXUS_BaseDeDatos.sql en SQL Server Management Studio.\n" +
                                "2) Revisa la cadena de conexión en Conexion.cs.\n\n" + ex.Message,
                                "NEXUS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Nav.Abrir(new FrmMenu());
            Application.Run(new ApplicationContext());
        }
    }
}
