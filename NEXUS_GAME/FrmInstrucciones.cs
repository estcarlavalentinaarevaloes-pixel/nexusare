using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NEXUS
{
    /// <summary>Explica la historia, los controles y las reglas.</summary>
    internal sealed class FrmInstrucciones : PantallaNexus
    {
        private readonly Label lblTitulo, lblTexto, lblVolver;

        private const string Texto =
@"HISTORIA
Año 2297. NEXUS es el sistema de entrenamiento que reconstruye realidades colapsadas.
IRIS, su inteligencia artificial, te guiará y emitirá alertas durante la simulación.
Estabiliza las tres realidades en orden: cada una se desbloquea al completar la anterior.

CONTROLES
FLECHAS ........ Mover al explorador
ESPACIO ........ Disparar  (Realidad 03: mantén presionado para ráfaga)
ESC ............ Desconectarte de la simulación

INDICADORES
ENERGÍA ........ Disparos disponibles. Recoge núcleos de energía cuando se agote.
VIDA ........... Tu integridad. Los botiquines la restauran.
ESTABILIDAD ... Estado de la realidad: baja con más zombies, el jefe activo o poca vida.
IRIS ........... Mensajes de alerta en la parte inferior de la pantalla.

REGLAS
- Elimina zombies hasta que aparezca la anomalía mayor (el jefe) y derrótala.
- Los power-ups aumentan tu velocidad por un tiempo limitado.
- Si tu vida llega a cero, la simulación falla y cuenta como partida fallida.
- Al terminar o desconectarte, tu progreso se guarda automáticamente.";

        public FrmInstrucciones() : base(Properties.Resources.fondoLab, 195)
        {
            lblTitulo = Tema.Etiqueta("INSTRUCCIONES", 44F, Color.White, "Impact", FontStyle.Bold);
            lblTexto = Tema.Etiqueta(Texto.Replace("\r\n", "\n"), 14F, Color.White, "Consolas");
            lblVolver = Tema.Etiqueta("VOLVER", 26F, Color.White);

            Controls.Add(lblTitulo);
            Controls.Add(lblTexto);
            Controls.Add(lblVolver);

            new MenuTeclado(this, new List<(Label, Action, Color?)>
            {
                (lblVolver, () => Nav.Abrir(new FrmMenu(), this), null)
            });
        }

        protected override void Atras() => Nav.Abrir(new FrmMenu(), this);

        protected override void Distribuir()
        {
            Centrar(lblTitulo, Alto(0.04));
            Centrar(lblTexto, lblTitulo.Bottom + 15);
            Centrar(lblVolver, ClientSize.Height - lblVolver.Height - 22);
        }
    }
}
