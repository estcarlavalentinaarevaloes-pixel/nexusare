using System;
using System.Drawing;
using System.Windows.Forms;

namespace NEXUS
{
    /// <summary>Inicio de sesión (autorización de NEXUS).</summary>
    internal sealed class FrmLogin : PantallaNexus
    {
        private readonly Func<Form>? siguiente;
        private readonly Label lblTitulo, lblSub, lblNombre, lblPass, lblError;
        private readonly TextBox txtNombre, txtPass;
        private readonly Button btnEntrar, btnVolver;

        /// <param name="siguiente">Pantalla a abrir tras iniciar sesión (por defecto, la selección de realidad).</param>
        public FrmLogin(Func<Form>? siguiente = null) : base(Properties.Resources.fondoLab, 185)
        {
            this.siguiente = siguiente;

            lblTitulo = Tema.Etiqueta("AUTORIZACIÓN NEXUS", 44F, Color.White, "Impact", FontStyle.Bold);
            lblSub = Tema.Etiqueta("Identifícate, explorador.", 14F, Tema.Gris, "Consolas");
            lblNombre = Tema.Etiqueta("NOMBRE", 13F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblPass = Tema.Etiqueta("CONTRASEÑA", 13F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblError = Tema.Etiqueta("", 13F, Tema.Rojo, "Consolas", FontStyle.Bold);

            txtNombre = Tema.Campo(false, 20);
            txtPass = Tema.Campo(true, 30);

            btnEntrar = Tema.Boton("ENTRAR");
            btnVolver = Tema.Boton("VOLVER");

            btnEntrar.Click += (s, e) => Entrar();
            btnVolver.Click += (s, e) => Atras();
            AcceptButton = btnEntrar;

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblSub, lblNombre, txtNombre, lblPass, txtPass, lblError, btnEntrar, btnVolver
            });

            Shown += (s, e) => txtNombre.Focus();
        }

        private void Entrar()
        {
            string nombre = txtNombre.Text.Trim();

            if (nombre.Length == 0 || txtPass.Text.Length == 0)
            {
                lblError.Text = "Escribe tu nombre y tu contraseña.";
                Distribuir();
                return;
            }

            try
            {
                Explorador? exp = Db.Login(nombre, txtPass.Text);

                if (exp == null)
                {
                    lblError.Text = "Credenciales incorrectas. NEXUS denegó el acceso.";
                    Distribuir();
                    return;
                }

                Sesion.Actual = exp;
                Form destino = siguiente != null ? siguiente() : new FrmRealidades();
                Nav.Abrir(destino, this);
            }
            catch (Exception ex)
            {
                lblError.Text = "Error de base de datos: " + ex.Message;
                Distribuir();
            }
        }

        protected override void Atras() => Nav.Abrir(new FrmMenu(), this);

        protected override void Distribuir()
        {
            Centrar(lblTitulo, Alto(0.10));
            Centrar(lblSub, lblTitulo.Bottom);

            int y = Math.Max(lblSub.Bottom + 50, Alto(0.36));
            int paso = 95;

            lblNombre.Left = (ClientSize.Width - txtNombre.Width) / 2;
            lblNombre.Top = y;
            txtNombre.Left = lblNombre.Left;
            txtNombre.Top = y + lblNombre.Height + 2;

            y += paso;

            lblPass.Left = lblNombre.Left;
            lblPass.Top = y;
            txtPass.Left = lblNombre.Left;
            txtPass.Top = y + lblPass.Height + 2;

            y += paso;

            Centrar(lblError, y - 6);

            int yb = y + 45;
            int total = btnEntrar.Width + btnVolver.Width + 30;
            btnEntrar.Left = (ClientSize.Width - total) / 2;
            btnEntrar.Top = yb;
            btnVolver.Left = btnEntrar.Right + 30;
            btnVolver.Top = yb;
        }
    }
}
