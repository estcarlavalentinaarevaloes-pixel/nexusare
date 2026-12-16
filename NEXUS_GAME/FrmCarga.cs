using System;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace NEXUS
{
    /// <summary>Pantalla de carga entre la selección de realidad y la partida.</summary>
    internal sealed class FrmCarga : PantallaNexus
    {
        private static readonly string[] Mensajes =
        {
            "Conectando con NEXUS...",
            "Reconstruyendo la realidad...",
            "Materializando anomalías...",
            "IRIS calibrando estabilidad...",
            "Realidad lista."
        };

        private readonly int realidad;
        private readonly Label lblTitulo, lblNombre, lblEstado;
        private readonly BarraNexus barra;
        private readonly Timer timer = new Timer { Interval = 30 };
        private double progreso;
        private bool terminado;

        public FrmCarga(int realidad) : base(Realidades.Obtener(realidad).Mapa, 175)
        {
            this.realidad = realidad;
            InfoRealidad info = Realidades.Obtener(realidad);

            lblTitulo = Tema.Etiqueta("SINCRONIZANDO REALIDAD " + realidad.ToString("00"), 40F, Color.White, "Impact", FontStyle.Bold);
            lblNombre = Tema.Etiqueta(info.Nombre, 18F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblEstado = Tema.Etiqueta(Mensajes[0], 15F, Tema.Gris, "Consolas");
            barra = new BarraNexus { Size = new Size(700, 34), ColorFijo = Tema.Cian };

            Controls.Add(lblTitulo);
            Controls.Add(lblNombre);
            Controls.Add(barra);
            Controls.Add(lblEstado);

            timer.Tick += (s, e) => Avanzar();
            Shown += (s, e) => timer.Start();
            FormClosed += (s, e) => timer.Dispose();
        }

        private void Avanzar()
        {
            if (terminado) return;

            progreso += 1.3; // ~2.3 segundos en total
            int p = (int)Math.Min(100, progreso);
            barra.Valor = p;

            int idx = Math.Min(Mensajes.Length - 1, p / 25);
            lblEstado.Text = Mensajes[idx];
            Distribuir();

            if (progreso >= 100)
            {
                terminado = true;
                timer.Stop();
                Nav.Abrir(Realidades.CrearNivel(realidad), this);
            }
        }

        protected override void Distribuir()
        {
            int y = Alto(0.38);
            Centrar(lblTitulo, y);
            Centrar(lblNombre, lblTitulo.Bottom + 4);
            Centrar(barra, lblNombre.Bottom + 40);
            Centrar(lblEstado, barra.Bottom + 16);
        }
    }
}
