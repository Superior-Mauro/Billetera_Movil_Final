#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BilleteraDigital
{
    public partial class FormPortalInicio : Form
    {
        private readonly Color ColorPrimario = Color.FromArgb(15, 41, 66);
        private readonly Color ColorAcento = Color.FromArgb(217, 37, 37);
        private readonly Color ColorFondo = Color.FromArgb(244, 246, 249);
        private readonly Color ColorExito = Color.FromArgb(22, 163, 74);
        private readonly Color ColorTexto = Color.FromArgb(30, 41, 59);

        private TextBox txtUsuario, txtClave;
        private ComboBox cmbAgencia;

        public FormPortalInicio()
        {
            InitializeComponent();
            ConfigurarLogin();
        }

        private void ConfigurarLogin()
        {
            this.Text = "Caja Arequipa - Control de Acceso Operativo";
            this.Size = new Size(480, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorFondo;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // CABECERA
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = ColorPrimario
            };

            Label lblTitulo = new Label
            {
                Text = "CAJA AREQUIPA | INICIO DE SESIÓN",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(28, 16)
            };

            Label lblSub = new Label
            {
                Text = "Sistema Transaccional y Gestión de Cuentas (RBAC)",
                ForeColor = Color.FromArgb(186, 204, 224),
                Font = new Font("Segoe UI", 9.5F),
                AutoSize = true,
                Location = new Point(30, 44)
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblSub });
            this.Controls.Add(pnlHeader);

            // TARJETA DE LOGIN
            Panel cardLogin = new Panel
            {
                BackColor = Color.White,
                Location = new Point(32, 100),
                Size = new Size(400, 360),
                Padding = new Padding(20)
            };

            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = ColorAcento };
            cardLogin.Controls.Add(topBar);

            Label lblUser = new Label { Text = "Usuario Operativo:", Location = new Point(25, 24), AutoSize = true, ForeColor = ColorTexto, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtUsuario = new TextBox { Location = new Point(25, 48), Width = 345, Font = new Font("Segoe UI", 10F), Text = "ventanilla" };

            Label lblPass = new Label { Text = "Contraseña:", Location = new Point(25, 88), AutoSize = true, ForeColor = ColorTexto, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            txtClave = new TextBox { Location = new Point(25, 112), Width = 345, Font = new Font("Segoe UI", 10F), PasswordChar = '●', Text = "1234" };

            Label lblAg = new Label { Text = "Agencia de Turno:", Location = new Point(25, 152), AutoSize = true, ForeColor = ColorTexto, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            cmbAgencia = new ComboBox
            {
                Location = new Point(25, 176),
                Width = 345,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            cmbAgencia.Items.AddRange(new object[] {
                "Agencia Avelino (QR)", "Agencia Chivay (Rural)", "Agencia Camaná", "Agencia Pedregal"
            });
            cmbAgencia.SelectedIndex = 0;

            Button btnIngresar = new Button
            {
                Text = "INGRESAR AL SISTEMA →",
                BackColor = ColorPrimario,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(25, 224),
                Size = new Size(345, 42),
                Cursor = Cursors.Hand
            };
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Click += BtnIngresar_Click;

            // Accesos rápidos de demostración
            Label lblDemo = new Label
            {
                Text = "Credenciales de prueba (Clic para rellenar):",
                Location = new Point(25, 280),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            Button btnPresetVentanilla = new Button
            {
                Text = "Rol: Ventanilla",
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = ColorPrimario,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(25, 304),
                Size = new Size(165, 30),
                Cursor = Cursors.Hand
            };
            btnPresetVentanilla.Click += (s, e) => { txtUsuario.Text = "ventanilla"; txtClave.Text = "1234"; };

            Button btnPresetPlataforma = new Button
            {
                Text = "Rol: Plataforma",
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = ColorAcento,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(205, 304),
                Size = new Size(165, 30),
                Cursor = Cursors.Hand
            };
            btnPresetPlataforma.Click += (s, e) => { txtUsuario.Text = "plataforma"; txtClave.Text = "1234"; };

            cardLogin.Controls.AddRange(new Control[] {
                lblUser, txtUsuario, lblPass, txtClave, lblAg, cmbAgencia,
                btnIngresar, lblDemo, btnPresetVentanilla, btnPresetPlataforma
            });

            this.Controls.Add(cardLogin);
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim().ToLower();
            string pass = txtClave.Text.Trim();
            string agencia = cmbAgencia.SelectedItem.ToString();

            if ((user == "ventanilla" || user == "plataforma") && pass == "1234")
            {
                string rol = user == "plataforma" ? "PLATAFORMA" : "VENTANILLA";
                Form1 monitor = new Form1(rol, agencia);
                this.Hide();
                monitor.FormClosed += (s, args) => this.Close();
                monitor.Show();
            }
            else
            {
                MessageBox.Show("Credenciales incorrectas.\nUse 'ventanilla' o 'plataforma' con clave '1234'.",
                    "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}