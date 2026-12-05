using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace NEXUS
{
    /// <summary>Selección de realidad: tres tarjetas con los mapas del juego.</summary>
    internal sealed class FrmRealidades : PantallaNexus
    {
        private readonly Label lblTitulo, lblExplorador, lblIris, lblAyuda;
        private readonly TarjetaRealidad[] tarjetas = new TarjetaRealidad[3];
        private readonly Timer timerIris = new Timer { Interval = 3500 };
        private int seleccion;

        public FrmRealidades() : base(Properties.Resources.fondoLab, 200)
        {
            Explorador? exp = Sesion.Actual;
            int nivel = exp?.NivelDesbloqueado ?? 1;

            List<ProgresoRealidad> progreso = new List<ProgresoRealidad>();
            try
            {
                if (exp != null) progreso = Db.ObtenerProgreso(exp.Id);
            }
            catch
            {
                // si falla la base de datos solo usamos el nivel desbloqueado
            }

            lblTitulo = Tema.Etiqueta("SELECCIÓN DE REALIDAD", 44F, Color.White, "Impact", FontStyle.Bold);
            lblExplorador = Tema.Etiqueta(
                exp != null
                    ? "EXPLORADOR: " + exp.Nombre.ToUpper() + "   ·   REALIDAD DESBLOQUEADA: " + nivel.ToString("00")
                    : "MODO INVITADO",
                14F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblIris = new Label
            {
                AutoSize = false,
                Size = new Size(820, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Tema.Panel,
                ForeColor = Tema.Cian,
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };
            lblAyuda = Tema.Etiqueta("A / D  o  ← / →  = elegir        ENTER  = entrar        ESC  = volver al menú",
                                     13F, Tema.Gris, "Consolas");

            Controls.Add(lblTitulo);
            Controls.Add(lblExplorador);
            Controls.Add(lblIris);
            Controls.Add(lblAyuda);

            for (int i = 0; i < 3; i++)
            {
                int n = i + 1;
                int indice = i;
                ProgresoRealidad? p = progreso.Find(x => x.Realidad == n);

                string estado = p?.Estado ?? (n <= nivel ? "Disponible" : "Bloqueada");
                bool bloqueada = n > nivel || estado == "Bloqueada";

                TarjetaRealidad t = new TarjetaRealidad(Realidades.Obtener(n))
                {
                    Bloqueada = bloqueada,
                    Estado = bloqueada ? "Bloqueada" : estado
                };

                t.MouseEnter += (s, e) => Seleccionar(indice);
                t.Click += (s, e) => { Seleccionar(indice); Entrar(); };

                tarjetas[i] = t;
                Controls.Add(t);
            }

            // empezar sobre la realidad más avanzada disponible
            seleccion = Math.Clamp(nivel, 1, 3) - 1;
            Seleccionar(seleccion);

            timerIris.Tick += (s, e) => { timerIris.Stop(); lblIris.Visible = false; };
            FormClosed += (s, e) => timerIris.Dispose();

            KeyDown += OnTecla;
        }

        private void OnTecla(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.A:
                case Keys.Left:
                    Seleccionar(Math.Max(0, seleccion - 1));
                    e.Handled = true;
                    break;

                case Keys.D:
                case Keys.Right:
                    Seleccionar(Math.Min(2, seleccion + 1));
                    e.Handled = true;
                    break;

                case Keys.Enter:
                case Keys.Space:
                    e.Handled = true;
                    Entrar();
                    break;
            }
        }

        private void Seleccionar(int i)
        {
            seleccion = i;
            for (int k = 0; k < 3; k++)
            {
                tarjetas[k].Seleccionada = (k == i);
                tarjetas[k].Invalidate();
            }
        }

        private void Entrar()
        {
            TarjetaRealidad t = tarjetas[seleccion];

            if (t.Bloqueada)
            {
                int previa = t.Info.Numero - 1;
                lblIris.Text = "IRIS › Realidad bloqueada. Estabiliza primero la Realidad " + previa.ToString("00") + ".";
                lblIris.Visible = true;
                lblIris.BringToFront();
                timerIris.Stop();
                timerIris.Start();
                return;
            }

            Nav.Abrir(new FrmCarga(t.Info.Numero), this);
        }

        protected override void Atras() => Nav.Abrir(new FrmMenu(), this);

        protected override void Distribuir()
        {
            Centrar(lblTitulo, Alto(0.05));
            Centrar(lblExplorador, lblTitulo.Bottom + 2);

            int espacio = 40;
            int w = Math.Min(520, (ClientSize.Width - 4 * espacio) / 3);
            int h = Math.Min(Alto(0.55), (int)(w * 1.15));
            int total = 3 * w + 2 * espacio;
            int x0 = (ClientSize.Width - total) / 2;
            int y = Math.Max(lblExplorador.Bottom + 30, Alto(0.22));

            for (int i = 0; i < 3; i++)
            {
                tarjetas[i].Size = new Size(w, h);
                tarjetas[i].Location = new Point(x0 + i * (w + espacio), y);
            }

            Centrar(lblIris, y + h + 25);
            Centrar(lblAyuda, ClientSize.Height - lblAyuda.Height - 22);
        }
    }
}
