using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NEXUS
{
    /// <summary>Menú principal de NEXUS.</summary>
    internal sealed class FrmMenu : PantallaNexus
    {
        private readonly Label lblTitulo;
        private readonly Label lblSubtitulo;
        private readonly Label lblSesion;
        private readonly Label lblControles;
        private readonly List<Label> opciones = new List<Label>();

        public FrmMenu() : base(Properties.Resources.fondoLab, 150)
        {
            lblTitulo = Tema.Etiqueta("NEXUS", 96F, Color.White, "Impact", FontStyle.Bold);
            lblSubtitulo = Tema.Etiqueta("AÑO 2297  ·  SISTEMA DE ENTRENAMIENTO", 16F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblControles = Tema.Etiqueta("W / S = mover        D / ENTER = seleccionar", 14F, Tema.Gris, "Consolas");
            lblSesion = Tema.Etiqueta("", 14F, Tema.Lime, "Consolas", FontStyle.Bold);

            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblControles);
            Controls.Add(lblSesion);

            bool conSesion = Sesion.Actual != null;
            var items = new List<(Label, Action, Color?)>();

            if (conSesion)
            {
                lblSesion.Text = "EXPLORADOR: " + Sesion.Actual!.Nombre.ToUpper();
                items.Add((NuevaOpcion("JUGAR"), () => Nav.Abrir(new FrmRealidades(), this), null));
            }
            else
            {
                items.Add((NuevaOpcion("INICIAR SESIÓN"), () => Nav.Abrir(new FrmLogin(), this), null));
            }

            items.Add((NuevaOpcion("REGISTRAR EXPLORADOR"), () => Nav.Abrir(new FrmRegistro(), this), null));

            items.Add((NuevaOpcion("PROGRESO"), () =>
            {
                if (Sesion.Actual != null)
                    Nav.Abrir(new FrmProgreso(), this);
                else
                    Nav.Abrir(new FrmLogin(() => new FrmProgreso()), this);
            }, null));

            items.Add((NuevaOpcion("INSTRUCCIONES"), () => Nav.Abrir(new FrmInstrucciones(), this), null));

            if (conSesion)
            {
                items.Add((NuevaOpcion("CERRAR SESIÓN"), () =>
                {
                    Sesion.Actual = null;
                    Nav.Abrir(new FrmMenu(), this);
                }, null));
            }

            items.Add((NuevaOpcion("SALIR"), () => Application.Exit(), Tema.Rojo));

            new MenuTeclado(this, items);
        }

        private Label NuevaOpcion(string texto)
        {
            Label l = Tema.Etiqueta(texto, 28F, Color.White);
            opciones.Add(l);
            Controls.Add(l);
            return l;
        }

        protected override void Distribuir()
        {
            Centrar(lblTitulo, Alto(0.07));
            Centrar(lblSubtitulo, lblTitulo.Bottom);

            int inicio = Alto(0.38);
            int paso = Math.Min(72, (Alto(0.90) - inicio) / Math.Max(1, opciones.Count));

            for (int i = 0; i < opciones.Count; i++)
                Centrar(opciones[i], inicio + i * paso);

            Centrar(lblControles, ClientSize.Height - lblControles.Height - 24);

            lblSesion.Left = ClientSize.Width - lblSesion.Width - 30;
            lblSesion.Top = 22;
        }
    }
}
