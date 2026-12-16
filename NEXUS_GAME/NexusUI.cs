using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace NEXUS
{
    // ===================== TEMA =====================

    internal static class Tema
    {
        public static readonly Color Cian = Color.FromArgb(0, 229, 255);
        public static readonly Color Lime = Color.Lime;
        public static readonly Color Naranja = Color.FromArgb(255, 150, 40);
        public static readonly Color Rojo = Color.FromArgb(255, 70, 70);
        public static readonly Color Gris = Color.FromArgb(150, 160, 170);
        public static readonly Color Panel = Color.FromArgb(12, 24, 32);

        public static Image Oscurecer(Image origen, int alpha)
        {
            Bitmap bmp = new Bitmap(origen.Width, origen.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.DrawImage(origen, 0, 0, origen.Width, origen.Height);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, 0, 8, 16)))
                    g.FillRectangle(b, 0, 0, bmp.Width, bmp.Height);
            }
            return bmp;
        }

        public static Label Etiqueta(string texto, float tam, Color color,
                                     string fuente = "Impact", FontStyle estilo = FontStyle.Regular)
        {
            return new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = color,
                Font = new Font(fuente, tam, estilo),
                Text = texto
            };
        }

        public static TextBox Campo(bool password = false, int maxLength = 30)
        {
            return new TextBox
            {
                Font = new Font("Consolas", 18F),
                Width = 420,
                BackColor = Color.FromArgb(10, 20, 30),
                ForeColor = Lime,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = password,
                MaxLength = maxLength
            };
        }

        public static Button Boton(string texto)
        {
            Button b = new Button
            {
                Text = texto,
                Size = new Size(260, 52),
                Font = new Font("Impact", 16F),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(10, 25, 35),
                ForeColor = Cian,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderColor = Cian;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 70, 85);
            return b;
        }
    }

    // ===================== PANTALLA BASE =====================

    /// <summary>Formulario a pantalla completa con fondo oscurecido. Todas las pantallas de NEXUS heredan de aquí.</summary>
    internal abstract class PantallaNexus : Form
    {
        protected PantallaNexus(Image fondo, int alpha = 165)
        {
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;
            KeyPreview = true;
            BackColor = Color.Black;
            BackgroundImage = Tema.Oscurecer(fondo, alpha);
            BackgroundImageLayout = ImageLayout.Stretch;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NEXUS";
            WindowState = FormWindowState.Maximized;

            Resize += (s, e) => Distribuir();
            Load += (s, e) => Distribuir();

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    e.Handled = true;
                    Atras();
                }
            };

            FormClosed += (s, e) =>
            {
                Image? bg = BackgroundImage;
                BackgroundImage = null;
                bg?.Dispose();
            };
        }

        /// <summary>Coloca los controles según el tamaño actual de la ventana.</summary>
        protected abstract void Distribuir();

        /// <summary>Acción de la tecla ESC.</summary>
        protected virtual void Atras() { }

        protected void Centrar(Control c, int top)
        {
            c.Left = (ClientSize.Width - c.Width) / 2;
            c.Top = top;
        }

        protected int Alto(double fraccion) => (int)(ClientSize.Height * fraccion);
    }

    // ===================== MENÚ CON TECLADO Y MOUSE =====================

    internal sealed class MenuTeclado
    {
        private readonly List<Label> etiquetas = new List<Label>();
        private readonly List<Action> acciones = new List<Action>();
        private readonly List<Color> colores = new List<Color>();
        private int indice;

        public MenuTeclado(Form formulario, IEnumerable<(Label Etiqueta, Action Accion, Color? Color)> opciones)
        {
            foreach (var op in opciones)
            {
                int i = etiquetas.Count;
                etiquetas.Add(op.Etiqueta);
                acciones.Add(op.Accion);
                colores.Add(op.Color ?? Tema.Lime);

                op.Etiqueta.Cursor = Cursors.Hand;
                op.Etiqueta.MouseEnter += (s, e) => { indice = i; Pintar(); };
                op.Etiqueta.Click += (s, e) => acciones[i]();
            }

            formulario.KeyDown += OnKeyDown;
            Pintar();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            int n = etiquetas.Count;
            if (n == 0) return;

            switch (e.KeyCode)
            {
                case Keys.W:
                case Keys.Up:
                    indice = (indice - 1 + n) % n;
                    Pintar();
                    e.Handled = true;
                    break;

                case Keys.S:
                case Keys.Down:
                    indice = (indice + 1) % n;
                    Pintar();
                    e.Handled = true;
                    break;

                case Keys.D:
                case Keys.Right:
                case Keys.Enter:
                case Keys.Space:
                    e.Handled = true;
                    acciones[indice]();
                    break;
            }
        }

        private void Pintar()
        {
            for (int i = 0; i < etiquetas.Count; i++)
                etiquetas[i].ForeColor = (i == indice) ? colores[i] : Color.White;
        }
    }

    // ===================== BARRA =====================

    internal sealed class BarraNexus : Control
    {
        private int valor;
        private int maximo = 100;

        public Color? ColorFijo { get; set; }
        public bool MostrarPorcentaje { get; set; } = true;

        public int Valor
        {
            get => valor;
            set
            {
                int v = Math.Clamp(value, 0, maximo);
                if (v != valor)
                {
                    valor = v;
                    Invalidate();
                }
            }
        }

        public BarraNexus()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            Size = new Size(200, 26);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);

            using (SolidBrush fondo = new SolidBrush(Color.FromArgb(14, 20, 28)))
                g.FillRectangle(fondo, r);

            float ratio = maximo == 0 ? 0 : (float)valor / maximo;
            Color color = ColorFijo ?? (ratio > 0.6f ? Tema.Lime : ratio > 0.3f ? Tema.Naranja : Tema.Rojo);

            int ancho = (int)((Width - 5) * ratio);
            if (ancho > 0)
            {
                using (SolidBrush relleno = new SolidBrush(color))
                    g.FillRectangle(relleno, 2, 2, ancho, Height - 5);
            }

            using (Pen borde = new Pen(Tema.Cian, 1))
                g.DrawRectangle(borde, r);

            if (MostrarPorcentaje)
            {
                using (Font f = new Font("Consolas", 9F, FontStyle.Bold))
                {
                    string t = valor + "%";
                    SizeF tam = g.MeasureString(t, f);
                    g.DrawString(t, f, Brushes.White, (Width - tam.Width) / 2, (Height - tam.Height) / 2);
                }
            }
        }
    }

    // ===================== TARJETA DE REALIDAD =====================

    internal sealed class TarjetaRealidad : Control
    {
        public InfoRealidad Info { get; }
        public bool Bloqueada { get; set; }
        public bool Seleccionada { get; set; }
        public string Estado { get; set; } = "";

        public TarjetaRealidad(InfoRealidad info)
        {
            Info = info;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = ClientRectangle;
            Image img = Info.Mapa;

            // imagen rellenando toda la tarjeta (sin deformarse)
            float escala = Math.Max((float)r.Width / img.Width, (float)r.Height / img.Height);
            float w = img.Width * escala;
            float h = img.Height * escala;
            g.DrawImage(img, (r.Width - w) / 2f, (r.Height - h) / 2f, w, h);

            // degradado inferior para el texto
            Rectangle franja = new Rectangle(0, r.Height - 120, r.Width, 120);
            using (LinearGradientBrush lg = new LinearGradientBrush(
                franja, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(235, 0, 0, 0), 90f))
                g.FillRectangle(lg, franja);

            if (Bloqueada)
            {
                using (SolidBrush velo = new SolidBrush(Color.FromArgb(185, 0, 0, 0)))
                    g.FillRectangle(velo, r);

                using (Font f = new Font("Impact", 26F))
                {
                    string t = "BLOQUEADA";
                    SizeF tam = g.MeasureString(t, f);
                    g.DrawString(t, f, Brushes.Gray, (r.Width - tam.Width) / 2, (r.Height - tam.Height) / 2 - 30);
                }
            }

            using (Font f1 = new Font("Impact", 24F))
            using (Font f2 = new Font("Consolas", 13F, FontStyle.Bold))
            using (Font f3 = new Font("Consolas", 11F, FontStyle.Bold))
            using (SolidBrush cian = new SolidBrush(Tema.Cian))
            {
                g.DrawString("REALIDAD " + Info.Numero.ToString("00"), f1, Brushes.White, 16, r.Height - 98);
                g.DrawString(Info.Nombre, f2, cian, 18, r.Height - 56);
                g.DrawString(Estado.ToUpper(), f3, Brushes.LightGray, 18, r.Height - 30);
            }

            Color colorBorde = Seleccionada ? Tema.Lime : Color.FromArgb(90, 255, 255, 255);
            float grosor = Seleccionada ? 5f : 2f;
            using (Pen p = new Pen(colorBorde, grosor))
                g.DrawRectangle(p, grosor / 2, grosor / 2, r.Width - grosor, r.Height - grosor);
        }
    }

    // ===================== HUD DE LA PARTIDA (energía, estabilidad, IRIS) =====================

    /// <summary>Se añade a cada nivel. Muestra la realidad, la barra de estabilidad y las alertas de IRIS.</summary>
    internal sealed class HudNexus
    {
        private readonly Form form;
        private readonly Label lblRealidad;
        private readonly Label lblEstabilidad;
        private readonly BarraNexus barEstabilidad;
        private readonly Label lblIris;
        private readonly Timer timerIris;

        private bool inicio, aAgotada, aBaja, aVida50, aVida25, aBoss, aEstabilidad, aVelocidad;

        public HudNexus(Form form, int realidad)
        {
            this.form = form;
            InfoRealidad info = Realidades.Obtener(realidad);

            lblRealidad = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Tema.Cian,
                Font = new Font("Consolas", 12F, FontStyle.Bold),
                Text = "REALIDAD " + realidad.ToString("00") + " · " + info.Nombre
            };

            lblEstabilidad = new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Nirmala Text", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Text = "Estabilidad:"
            };

            barEstabilidad = new BarraNexus { Size = new Size(170, 29), Valor = 100 };

            lblIris = new Label
            {
                AutoSize = false,
                Size = new Size(760, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(12, 24, 32),
                ForeColor = Tema.Cian,
                Font = new Font("Consolas", 14F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false
            };

            timerIris = new Timer { Interval = 3500 };
            timerIris.Tick += (s, e) =>
            {
                timerIris.Stop();
                lblIris.Visible = false;
            };

            form.Controls.Add(lblRealidad);
            form.Controls.Add(lblEstabilidad);
            form.Controls.Add(barEstabilidad);
            form.Controls.Add(lblIris);

            form.Resize += (s, e) => Distribuir();
            form.Disposed += (s, e) => timerIris.Dispose();

            Distribuir();
        }

        private void Distribuir()
        {
            lblRealidad.Location = new Point(380, 28);

            int x = Math.Min(1095, Math.Max(0, form.ClientSize.Width - 330));
            lblEstabilidad.Location = new Point(x, 26);
            barEstabilidad.Location = new Point(x + lblEstabilidad.Width + 6, 23);

            lblIris.Left = (form.ClientSize.Width - lblIris.Width) / 2;
            lblIris.Top = form.ClientSize.Height - lblIris.Height - 40;
        }

        public void Mostrar(string mensaje)
        {
            lblIris.Text = "IRIS › " + mensaje;
            lblIris.Visible = true;
            lblIris.BringToFront();
            timerIris.Stop();
            timerIris.Start();
        }

        /// <summary>Se llama en cada tick del juego. No cambia la jugabilidad: solo muestra información.</summary>
        public void Actualizar(int balas, int vida, int zombies, bool bossActivo, bool velocidadActiva)
        {
            // La estabilidad baja cuando hay muchos zombies, el jefe está activo o la vida es baja.
            int presion = Math.Min(60, zombies * 5) + (bossActivo ? 25 : 0);
            int vidaFalta = 100 - Math.Clamp(vida, 0, 100);
            int estabilidad = Math.Clamp(100 - presion - vidaFalta / 4, 0, 100);
            barEstabilidad.Valor = estabilidad;

            if (!inicio)
            {
                inicio = true;
                Mostrar("Realidad sincronizada. Elimina las anomalías.");
            }

            if (balas <= 0)
            {
                if (!aAgotada) { aAgotada = true; Mostrar("Energía agotada. Busca un núcleo de energía."); }
            }
            else aAgotada = false;

            if (balas > 0 && balas <= 3)
            {
                if (!aBaja) { aBaja = true; Mostrar("Energía baja."); }
            }
            else aBaja = false;

            if (vida <= 50)
            {
                if (!aVida50) { aVida50 = true; Mostrar("Integridad comprometida. Busca un botiquín."); }
            }
            else aVida50 = false;

            if (vida <= 25)
            {
                if (!aVida25) { aVida25 = true; Mostrar("¡Integridad crítica!"); }
            }
            else aVida25 = false;

            if (bossActivo)
            {
                if (!aBoss) { aBoss = true; Mostrar("Anomalía mayor detectada."); }
            }
            else aBoss = false;

            if (estabilidad <= 30)
            {
                if (!aEstabilidad) { aEstabilidad = true; Mostrar("Estabilidad crítica."); }
            }
            else if (estabilidad > 45) aEstabilidad = false;

            if (velocidadActiva)
            {
                if (!aVelocidad) { aVelocidad = true; Mostrar("Aceleración temporal activada."); }
            }
            else aVelocidad = false;
        }
    }
}
