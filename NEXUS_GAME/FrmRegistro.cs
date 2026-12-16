using System;
using System.Drawing;
using System.Windows.Forms;

namespace NEXUS
{
    /// <summary>Registro de nuevos exploradores.</summary>
    internal sealed class FrmRegistro : PantallaNexus
    {
        private readonly Label lblTitulo, lblNombre, lblEdad, lblPass, lblPass2, lblError;
        private readonly TextBox txtNombre, txtEdad, txtPass, txtPass2;
        private readonly Button btnRegistrar, btnVolver;

        public FrmRegistro() : base(Properties.Resources.fondoLab, 185)
        {
            lblTitulo = Tema.Etiqueta("REGISTRO DE EXPLORADOR", 44F, Color.White, "Impact", FontStyle.Bold);
            lblNombre = Tema.Etiqueta("NOMBRE", 13F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblEdad = Tema.Etiqueta("EDAD", 13F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblPass = Tema.Etiqueta("CONTRASEÑA", 13F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblPass2 = Tema.Etiqueta("CONFIRMAR CONTRASEÑA", 13F, Tema.Cian, "Consolas", FontStyle.Bold);
            lblError = Tema.Etiqueta("", 13F, Tema.Rojo, "Consolas", FontStyle.Bold);

            txtNombre = Tema.Campo(false, 20);
            txtEdad = Tema.Campo(false, 2);
            txtPass = Tema.Campo(true, 30);
            txtPass2 = Tema.Campo(true, 30);

            btnRegistrar = Tema.Boton("REGISTRAR");
            btnVolver = Tema.Boton("VOLVER");

            btnRegistrar.Click += (s, e) => Registrar();
            btnVolver.Click += (s, e) => Atras();
            AcceptButton = btnRegistrar;

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblNombre, txtNombre, lblEdad, txtEdad,
                lblPass, txtPass, lblPass2, txtPass2, lblError, btnRegistrar, btnVolver
            });

            Shown += (s, e) => txtNombre.Focus();
        }

        private void Error(string mensaje)
        {
            lblError.Text = mensaje;
            Distribuir();
        }

        private void Registrar()
        {
            string nombre = txtNombre.Text.Trim();

            if (nombre.Length < 3 || nombre.Length > 20)
            {
                Error("El nombre debe tener entre 3 y 20 caracteres.");
                return;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out int edad) || edad < 5 || edad > 99)
            {
                Error("Ingresa una edad válida (entre 5 y 99).");
                return;
            }

            if (txtPass.Text.Length < 4)
            {
                Error("La contraseña debe tener al menos 4 caracteres.");
                return;
            }

            if (txtPass.Text != txtPass2.Text)
            {
                Error("Las contraseñas no coinciden.");
                return;
            }

            try
            {
                var (ok, mensaje) = Db.Registrar(nombre, edad, txtPass.Text);

                if (!ok)
                {
                    Error(mensaje);
                    return;
                }

                Sesion.Actual = Db.Login(nombre, txtPass.Text);
                Nav.Abrir(new FrmRealidades(), this);
            }
            catch (Exception ex)
            {
                Error("Error de base de datos: " + ex.Message);
            }
        }

        protected override void Atras() => Nav.Abrir(new FrmMenu(), this);

        protected override void Distribuir()
        {
            Centrar(lblTitulo, Alto(0.05));

            int y = Math.Max(lblTitulo.Bottom + 25, Alto(0.20));
            int paso = Math.Min(92, (Alto(0.80) - y) / 4);

            Control[][] filas =
            {
                new Control[] { lblNombre, txtNombre },
                new Control[] { lblEdad, txtEdad },
                new Control[] { lblPass, txtPass },
                new Control[] { lblPass2, txtPass2 },
            };

            foreach (Control[] fila in filas)
            {
                fila[0].Left = (ClientSize.Width - fila[1].Width) / 2;
                fila[0].Top = y;
                fila[1].Left = fila[0].Left;
                fila[1].Top = y + fila[0].Height + 2;
                y += paso;
            }

            Centrar(lblError, y - 6);

            int yb = Math.Min(y + 40, ClientSize.Height - btnRegistrar.Height - 20);
            int total = btnRegistrar.Width + btnVolver.Width + 30;
            btnRegistrar.Left = (ClientSize.Width - total) / 2;
            btnRegistrar.Top = yb;
            btnVolver.Left = btnRegistrar.Right + 30;
            btnVolver.Top = yb;
        }
    }
}
