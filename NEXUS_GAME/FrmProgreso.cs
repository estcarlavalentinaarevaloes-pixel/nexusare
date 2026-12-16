using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NEXUS
{
    /// <summary>Estadísticas y progreso del explorador.</summary>
    internal sealed class FrmProgreso : PantallaNexus
    {
        private readonly Label lblTitulo, lblDatos, lblCabecera, lblPartidasTitulo, lblPartidas, lblVolver;
        private readonly Label[] lblReal = new Label[3];

        public FrmProgreso() : base(Properties.Resources.fondoLab, 195)
        {
            Explorador? exp = Sesion.Actual;

            lblTitulo = Tema.Etiqueta("PROGRESO DEL EXPLORADOR", 44F, Color.White, "Impact", FontStyle.Bold);
            lblDatos = Tema.Etiqueta("", 16F, Color.White, "Consolas", FontStyle.Bold);
            lblCabecera = Tema.Etiqueta(
                "REALIDAD".PadRight(14) + "ESTADO".PadRight(16) + "MEJOR".PadRight(10) + "INTENTOS",
                14F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblPartidasTitulo = Tema.Etiqueta("ÚLTIMAS PARTIDAS", 14F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblPartidas = Tema.Etiqueta("", 14F, Color.White, "Consolas");
            lblVolver = Tema.Etiqueta("VOLVER", 26F, Color.White);

            for (int i = 0; i < 3; i++)
                lblReal[i] = Tema.Etiqueta("", 16F, Color.White, "Consolas", FontStyle.Bold);

            Controls.Add(lblTitulo);
            Controls.Add(lblDatos);
            Controls.Add(lblCabecera);
            Controls.Add(lblPartidasTitulo);
            Controls.Add(lblPartidas);
            Controls.Add(lblVolver);
            foreach (Label l in lblReal) Controls.Add(l);

            if (exp == null)
            {
                lblDatos.Text = "No hay ninguna sesión iniciada.";
            }
            else
            {
                lblDatos.Text =
                    "EXPLORADOR".PadRight(26) + exp.Nombre + "\n" +
                    "EDAD".PadRight(26) + exp.Edad + "\n" +
                    "REALIDAD DESBLOQUEADA".PadRight(26) + exp.NivelDesbloqueado.ToString("00") + "\n" +
                    "ZOMBIES ELIMINADOS".PadRight(26) + exp.ZombiesEliminados + "\n" +
                    "PARTIDAS FALLIDAS".PadRight(26) + exp.PartidasFallidas;

                try
                {
                    List<ProgresoRealidad> prog = Db.ObtenerProgreso(exp.Id);

                    for (int i = 0; i < 3; i++)
                    {
                        ProgresoRealidad? p = prog.Find(x => x.Realidad == i + 1);
                        string estado = p?.Estado ?? "Bloqueada";

                        lblReal[i].Text =
                            ("REALIDAD " + (i + 1).ToString("00")).PadRight(14) +
                            estado.ToUpper().PadRight(16) +
                            (p?.MejorKills ?? 0).ToString().PadRight(10) +
                            (p?.Intentos ?? 0);

                        lblReal[i].ForeColor = estado switch
                        {
                            "Completada" => Tema.Lime,
                            "Disponible" => Tema.Cian,
                            "En progreso" => Tema.Naranja,
                            _ => Tema.Gris
                        };
                    }

                    List<PartidaInfo> partidas = Db.UltimasPartidas(exp.Id, 6);
                    StringBuilder sb = new StringBuilder();

                    if (partidas.Count == 0)
                        sb.Append("Aún no has jugado ninguna partida.");

                    foreach (PartidaInfo pi in partidas)
                    {
                        sb.AppendLine(
                            pi.Fecha.ToString("dd/MM/yyyy HH:mm") + "   " +
                            ("R" + pi.Realidad.ToString("00")).PadRight(6) +
                            pi.Resultado.ToUpper().PadRight(13) +
                            pi.Kills + " kills");
                    }

                    lblPartidas.Text = sb.ToString().TrimEnd();
                }
                catch (Exception ex)
                {
                    lblPartidas.Text = "No se pudo leer la base de datos: " + ex.Message;
                }
            }

            new MenuTeclado(this, new List<(Label, Action, Color?)>
            {
                (lblVolver, () => Nav.Abrir(new FrmMenu(), this), null)
            });
        }

        protected override void Atras() => Nav.Abrir(new FrmMenu(), this);

        protected override void Distribuir()
        {
            int y = Alto(0.05);
            Centrar(lblTitulo, y);
            y = lblTitulo.Bottom + 20;

            Centrar(lblDatos, y);
            y = lblDatos.Bottom + 28;

            Centrar(lblCabecera, y);
            y = lblCabecera.Bottom + 6;

            foreach (Label l in lblReal)
            {
                Centrar(l, y);
                l.Left = lblCabecera.Left;
                y = l.Bottom + 2;
            }

            y += 22;
            Centrar(lblPartidasTitulo, y);
            y = lblPartidasTitulo.Bottom + 6;

            Centrar(lblPartidas, y);

            Centrar(lblVolver, ClientSize.Height - lblVolver.Height - 28);
        }
    }
}
