using System;
using System.Drawing;
using System.Windows.Forms;

namespace NEXUS
{
    internal sealed record InfoRealidad(int Numero, string Nombre, Image Mapa);

    /// <summary>Datos de las tres realidades. Cambia aquí los nombres si quieres otros.</summary>
    internal static class Realidades
    {
        public static InfoRealidad Obtener(int n)
        {
            switch (n)
            {
                case 2:  return new InfoRealidad(2, "LABORATORIO SELLADO", Properties.Resources.fondoLab);
                case 3:  return new InfoRealidad(3, "CEMENTERIO OLVIDADO", Properties.Resources.fondoCem);
                default: return new InfoRealidad(1, "CIUDAD EN RUINAS", Properties.Resources.fondou);
            }
        }

        /// <summary>Crea el formulario de juego (FrmGame) de la realidad indicada.</summary>
        public static Form CrearNivel(int n)
        {
            switch (n)
            {
                case 2:  return new nivelDos();
                case 3:  return new nivelTres();
                default: return new Game();
            }
        }
    }

    /// <summary>Navegación entre pantallas: abre la nueva y cierra la anterior.
    /// La aplicación termina cuando ya no queda ninguna ventana abierta.</summary>
    internal static class Nav
    {
        public static void Abrir(Form nuevo, Form? cerrar = null)
        {
            nuevo.FormClosed += (s, e) =>
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (f != s && !f.IsDisposed) return;
                }
                Application.Exit();
            };

            nuevo.Show();
            cerrar?.Close();
        }
    }

    /// <summary>Punto único por el que terminan las partidas (victoria, derrota o desconexión).</summary>
    internal static class Flujo
    {
        public static void Terminar(Form nivel, int realidad, string resultado, int kills)
        {
            ResultadoPartida res;
            Explorador? antes = Sesion.Actual;

            try
            {
                if (antes != null)
                {
                    res = Db.RegistrarPartida(antes, realidad, resultado, kills);
                }
                else
                {
                    res = new ResultadoPartida(realidad, resultado, kills,
                        new Explorador(0, "Invitado", 0, 3, kills, 0), false);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar la partida en la base de datos:\n" + ex.Message,
                                "NEXUS", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                res = new ResultadoPartida(realidad, resultado, kills,
                    antes ?? new Explorador(0, "Invitado", 0, 3, kills, 0), false);
            }

            Nav.Abrir(new FrmResultados(res), nivel);
        }
    }
}
