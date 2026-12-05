using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NEXUS
{
    /// <summary>Resultados al terminar una partida: victoria, derrota o desconexión.</summary>
    internal sealed class FrmResultados : PantallaNexus
    {
        private readonly Label lblTitulo, lblRealidad, lblIris, lblEstadisticas, lblNueva;
        private readonly List<Label> opciones = new List<Label>();

        public FrmResultados(ResultadoPartida r) : base(Realidades.Obtener(r.Realidad).Mapa, 195)
        {
            InfoRealidad info = Realidades.Obtener(r.Realidad);

            string titulo;
            string mensaje;
            Color color;

            switch (r.Resultado)
            {
                case "Victoria":
                    titulo = "VICTORIA";
                    mensaje = "Realidad estabilizada. Excelente trabajo, explorador.";
                    color = Tema.Lime;
                    break;
                case "Derrota":
                    titulo = "DERROTA";
                    mensaje = "Simulación fallida. Tu señal se perdió en la realidad.";
                    color = Tema.Rojo;
                    break;
                default:
                    titulo = "DESCONEXIÓN";
                    mensaje = "Te desconectaste de la simulación. Tu progreso fue guardado.";
                    color = Tema.Naranja;
                    break;
            }

            lblTitulo = Tema.Etiqueta(titulo, 80F, color, "Impact", FontStyle.Bold);
            lblRealidad = Tema.Etiqueta("REALIDAD " + r.Realidad.ToString("00") + "  ·  " + info.Nombre,
                                        18F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblIris = Tema.Etiqueta("IRIS › " + mensaje, 15F, Color.White, "Consolas");

            lblEstadisticas = Tema.Etiqueta(
                "ZOMBIES ELIMINADOS (PARTIDA)".PadRight(34) + r.Kills + "\n" +
                "ZOMBIES ELIMINADOS (TOTAL)".PadRight(34) + r.Total.ZombiesEliminados + "\n" +
                "PARTIDAS FALLIDAS".PadRight(34) + r.Total.PartidasFallidas + "\n" +
                "REALIDAD DESBLOQUEADA".PadRight(34) + r.Total.NivelDesbloqueado.ToString("00"),
                15F, Color.White, "Consolas", FontStyle.Bold);

            lblNueva = Tema.Etiqueta(
                r.NuevaRealidad ? "★ NUEVA REALIDAD DESBLOQUEADA: REALIDAD " + r.Total.NivelDesbloqueado.ToString("00") + " ★" : "",
                16F, Tema.Lime, "Consolas", FontStyle.Bold);

            Controls.Add(lblTitulo);
            Controls.Add(lblRealidad);
            Controls.Add(lblIris);
            Controls.Add(lblEstadisticas);
            Controls.Add(lblNueva);

            var items = new List<(Label, Action, Color?)>();

            if (r.Resultado == "Victoria" && r.Realidad < 3)
            {
                int siguiente = r.Realidad + 1;
                items.Add((NuevaOpcion("SIGUIENTE REALIDAD"), () => Nav.Abrir(new FrmCarga(siguiente), this), null));
            }

            items.Add((NuevaOpcion(r.Resultado == "Victoria" ? "JUGAR DE NUEVO" : "REINTENTAR"),
                       () => Nav.Abrir(new FrmCarga(r.Realidad), this), null));
            items.Add((NuevaOpcion("SELECCIÓN DE REALIDAD"), () => Nav.Abrir(new FrmRealidades(), this), null));
            items.Add((NuevaOpcion("MENÚ PRINCIPAL"), () => Nav.Abrir(new FrmMenu(), this), null));

            new MenuTeclado(this, items);
        }

        private Label NuevaOpcion(string texto)
        {
            Label l = Tema.Etiqueta(texto, 26F, Color.White);
            opciones.Add(l);
            Controls.Add(l);
            return l;
        }

        protected override void Atras() => Nav.Abrir(new FrmMenu(), this);

        protected override void Distribuir()
        {
            int y = Alto(0.06);
            Centrar(lblTitulo, y);
            Centrar(lblRealidad, lblTitulo.Bottom - 5);
            Centrar(lblIris, lblRealidad.Bottom + 18);
            Centrar(lblEstadisticas, lblIris.Bottom + 28);
            Centrar(lblNueva, lblEstadisticas.Bottom + 18);

            int inicio = Math.Max(lblNueva.Bottom + 30, Alto(0.62));
            int paso = Math.Min(62, (Alto(0.97) - inicio) / Math.Max(1, opciones.Count));

            for (int i = 0; i < opciones.Count; i++)
                Centrar(opciones[i], inicio + i * paso);
        }
    }
}
