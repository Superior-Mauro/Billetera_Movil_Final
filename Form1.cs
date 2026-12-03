#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BilleteraDigital.Entidades;
using BilleteraDigital.Estructuras;

namespace BilleteraDigital
{
    public partial class Form1 : Form
    {
        private ColaTransacciones cola;
        private PilaReversiones pila;
        private ListaHistorial historial;
        private ArbolBusquedaOperaciones arbol;
        private GrafoRedAgencias grafo;
        private Dictionary<string, CuentaBancaria> cuentasRegistradas;
        private HashSet<string> codigosRegistrados;
        private Random rng = new Random();

        private string rolActual; // "VENTANILLA" o "PLATAFORMA"

        // Paleta Institucional
        private readonly Color ColorPrimario = Color.FromArgb(15, 41, 66);
        private readonly Color ColorAcento = Color.FromArgb(217, 37, 37);
        private readonly Color ColorFondo = Color.FromArgb(244, 246, 249);
        private readonly Color ColorExito = Color.FromArgb(22, 163, 74);
        private readonly Color ColorTexto = Color.FromArgb(30, 41, 59);

        // Controles Principales
        private TabControl tabPrincipal;
        private Label lblSaldosVivos, lblKpiTotal;

        // Tab 1: Cola FIFO
        private ComboBox cmbCuentaOrigen, cmbCuentaDestino, cmbAgenciaOrigen;
        private TextBox txtMonto;
        private Label lblEstadoCola;
        private ProgressBar pbCapacidadCola;
        private DataGridView dgvCola;

        // Tab 2: Pila LIFO
        private DataGridView dgvPila;
        private Label lblUltimoMovimiento;

        // Tab 3: Árbol BST e Historial
        private TextBox txtBuscarCodigo;
        private Label lblResultadoBusqueda, lblMetricasArbol;
        private DataGridView dgvHistorial;

        // Tab 4: Grafo Dijkstra
        private ComboBox cmbRutaInicio, cmbRutaFin;
        private Label lblResultadoGrafo;

        // Tab 5: Saldos
        private DataGridView dgvCuentas;

        // Tab 6: Crear Cuenta (Solo Plataforma)
        private TextBox txtNuevoDni, txtNuevoNombre, txtNuevoTelefono, txtNuevaResidencia, txtNuevaOcupacion, txtNuevoMonto;
        private Label lblCuentaGeneradaPreview;

        public Form1(string rol = "VENTANILLA", string agenciaInicial = "Agencia Avelino (QR)")
        {
            rolActual = rol.ToUpper();
            InitializeComponent();
            InicializarEstructuras();
            ConfigurarInterfazConMenus();

            if (cmbAgenciaOrigen.Items.Contains(agenciaInicial))
                cmbAgenciaOrigen.SelectedItem = agenciaInicial;

            this.Text = $"BilleteraDigital - Caja Arequipa | Rol Activo: {rolActual} | Agencia: {agenciaInicial}";

            // Precarga inicial de ejemplo en cola
            cola.Encolar(new Operacion(GenerarCodigoUnico("CCE"), "CTA-1001", "CTA-1002", 450.00m, "Transferencia CCE", agenciaInicial));
            cola.Encolar(new Operacion(GenerarCodigoUnico("CCE"), "CTA-1002", "CTA-1003", 300.00m, "Transferencia CCE", agenciaInicial));

            ActualizarVistas();
        }

        private void InicializarEstructuras()
        {
            cola = new ColaTransacciones(capacidadMaxima: 15);
            pila = new PilaReversiones();
            historial = new ListaHistorial();
            arbol = new ArbolBusquedaOperaciones();
            grafo = new GrafoRedAgencias();
            codigosRegistrados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            cuentasRegistradas = new Dictionary<string, CuentaBancaria>
            {
                { "CTA-1001", new CuentaBancaria("CTA-1001", "72489103", "Carlos Mendoza Quispe", "958412367", "Cayma, Arequipa", "Ingeniero Civil", 5000.00m) },
                { "CTA-1002", new CuentaBancaria("CTA-1002", "45891234", "Lucía Paredes Mamani", "987654321", "Yanahuara, Arequipa", "Comerciante", 2500.00m) },
                { "CTA-1003", new CuentaBancaria("CTA-1003", "70123456", "Jorge Huamán Condori", "945123789", "Chivay, Caylloma", "Agricultor", 1200.00m) },
                { "CTA-1004", new CuentaBancaria("CTA-1004", "20458963", "Bodega El Avelino S.A.C.", "951753852", "J.L. Bustamante, AQP", "Comercio Minorista", 10000.00m) }
            };

            grafo.ConectarAgencias("Agencia Chivay (Rural)", "Nodo Intermedio Yura", 45);
            grafo.ConectarAgencias("Nodo Intermedio Yura", "Core Central AQP", 15);
            grafo.ConectarAgencias("Agencia Chivay (Rural)", "Agencia Camaná", 110);
            grafo.ConectarAgencias("Agencia Camaná", "Core Central AQP", 35);
            grafo.ConectarAgencias("Agencia Avelino", "Core Central AQP", 8);
            grafo.ConectarAgencias("Agencia Pedregal", "Agencia Camaná", 40);
            grafo.ConectarAgencias("Agencia Pedregal", "Nodo Intermedio Yura", 55);
        }

        private string GenerarCodigoUnico(string prefijo = "OP")
        {
            string codigo;
            do
            {
                codigo = $"{prefijo}-{rng.Next(1000, 9999)}";
            }
            while (codigosRegistrados.Contains(codigo) || arbol.ExisteCodigo(codigo));

            codigosRegistrados.Add(codigo);
            return codigo;
        }

        private string GenerarNumeroCuentaAutomatico()
        {
            string numCuenta;
            do
            {
                numCuenta = $"CTA-{rng.Next(2000, 9999)}";
            }
            while (cuentasRegistradas.ContainsKey(numCuenta));
            return numCuenta;
        }

        private bool EjecutarMovimientoContable(Operacion op)
        {
            if (cuentasRegistradas[op.CuentaOrigen].Saldo >= op.Monto)
            {
                cuentasRegistradas[op.CuentaOrigen].Saldo -= op.Monto;
                cuentasRegistradas[op.CuentaDestino].Saldo += op.Monto;
                op.Estado = EstadoTransaccion.PROCESADO;
                return true;
            }
            op.Estado = EstadoTransaccion.RECHAZADO_SALDO;
            return false;
        }

        private void ConfigurarInterfazConMenus()
        {
            this.Size = new Size(1120, 690);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorFondo;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.MinimumSize = new Size(1020, 630);

            // CABECERA SUPERIOR
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
                BackColor = ColorPrimario
            };

            Label lblTitulo = new Label
            {
                Text = $"BILLETERA DIGITAL CAJA AREQUIPA | MODO {rolActual}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            };

            lblKpiTotal = new Label
            {
                Text = "Bitácora: 0",
                ForeColor = Color.White,
                BackColor = ColorExito,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(8, 5, 8, 5),
                Location = new Point(860, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Button btnCerrarSesion = new Button
            {
                Text = "Cerrar Sesión",
                BackColor = ColorAcento,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Size = new Size(115, 30),
                Location = new Point(975, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.Click += (s, e) =>
            {
                FormPortalInicio login = new FormPortalInicio();
                this.Hide();
                login.FormClosed += (s2, args) => this.Close();
                login.Show();
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblKpiTotal, btnCerrarSesion });
            this.Controls.Add(pnlHeader);

            // CONTROL DE PESTAÑAS
            tabPrincipal = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Point(12, 6)
            };

            TabPage tabCola = new TabPage("1. Ingesta y Cola (FIFO)");
            TabPage tabPila = new TabPage("2. Motor y Reversas (LIFO)");
            TabPage tabArbol = new TabPage("3. Auditoría y Árbol BST");
            TabPage tabGrafo = new TabPage("4. Red Agencias (Grafo)");
            TabPage tabCuentas = new TabPage("5. Cuentas y Saldos");

            ConstruirTabCola(tabCola);
            ConstruirTabPila(tabPila);
            ConstruirTabArbol(tabArbol);
            ConstruirTabGrafo(tabGrafo);
            ConstruirTabCuentas(tabCuentas);

            tabPrincipal.TabPages.AddRange(new TabPage[] { tabCola, tabPila, tabArbol, tabGrafo, tabCuentas });

            // DESBLOQUEAR PESTAÑA EXCLUSIVA SI EL ROL ES PLATAFORMA
            if (rolActual == "PLATAFORMA")
            {
                TabPage tabCrearCuenta = new TabPage("6. Crear Cuenta (Plataforma)");
                ConstruirTabCrearCuenta(tabCrearCuenta);
                tabPrincipal.TabPages.Add(tabCrearCuenta);
                tabPrincipal.SelectedTab = tabCrearCuenta; // Inicia en Crear Cuenta para comodidad de Plataforma
            }

            this.Controls.Add(tabPrincipal);
            tabPrincipal.BringToFront();
        }

        // ==========================================
        // PESTAÑA 1: INGESTA Y COLA FIFO
        // ==========================================
        private void ConstruirTabCola(TabPage tab)
        {
            tab.BackColor = ColorFondo;
            tab.Padding = new Padding(20);

            Panel cardForm = new Panel { Dock = DockStyle.Top, Height = 165, BackColor = Color.White, Padding = new Padding(15) };

            Label lblCtaO = new Label { Text = "Cuenta Origen:", Location = new Point(20, 18), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbCuentaOrigen = new ComboBox { Location = new Point(20, 42), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };

            Label lblCtaD = new Label { Text = "Cuenta Destino:", Location = new Point(245, 18), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbCuentaDestino = new ComboBox { Location = new Point(245, 42), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };

            RecargarCombosCuentas();

            Label lblAg = new Label { Text = "Canal / Agencia:", Location = new Point(470, 18), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbAgenciaOrigen = new ComboBox { Location = new Point(470, 42), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };
            cmbAgenciaOrigen.Items.AddRange(new object[] { "Agencia Avelino (QR)", "Agencia Chivay (Rural)", "Agencia Camaná", "Agencia Pedregal", "App Móvil Billetera" });
            cmbAgenciaOrigen.SelectedIndex = 0;

            Label lblM = new Label { Text = "Monto (S/):", Location = new Point(755, 18), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtMonto = new TextBox { Location = new Point(755, 42), Width = 180, Text = "250.00", Font = new Font("Segoe UI", 9.5F) };

            Button btnEncolar = CrearBoton("Encolar Operación (FIFO)", ColorPrimario, new Point(20, 92), new Size(210, 36));
            btnEncolar.Click += BtnEncolar_Click;

            Button btnSimularPico = CrearBoton("Simular Ráfaga Pico (20 TX)", ColorAcento, new Point(245, 92), new Size(220, 36));
            btnSimularPico.Click += BtnSimularPico_Click;

            Button btnIrProcesar = CrearBoton("Ir a Procesar Cola →", ColorExito, new Point(735, 92), new Size(200, 36));
            btnIrProcesar.Click += (s, e) => tabPrincipal.SelectedIndex = 1;

            cardForm.Controls.AddRange(new Control[] { lblCtaO, cmbCuentaOrigen, lblCtaD, cmbCuentaDestino, lblAg, cmbAgenciaOrigen, lblM, txtMonto, btnEncolar, btnSimularPico, btnIrProcesar });

            Panel pnlEstado = new Panel { Dock = DockStyle.Top, Height = 45, BackColor = ColorFondo };
            lblEstadoCola = new Label { Text = "Capacidad Cola: 0 / 15", Location = new Point(5, 12), AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            pbCapacidadCola = new ProgressBar { Location = new Point(360, 12), Width = 620, Height = 18, Maximum = 15 };
            pnlEstado.Controls.AddRange(new Control[] { lblEstadoCola, pbCapacidadCola });

            dgvCola = CrearTablaEstilizada();
            dgvCola.Columns.Add("Codigo", "Código Único");
            dgvCola.Columns.Add("Estado", "Estado");
            dgvCola.Columns.Add("Tipo", "Tipo Operación");
            dgvCola.Columns.Add("Origen", "Cuenta Origen");
            dgvCola.Columns.Add("Destino", "Cuenta Destino");
            dgvCola.Columns.Add("Monto", "Monto (S/)");
            dgvCola.Columns.Add("Agencia", "Agencia / Canal");

            tab.Controls.Add(dgvCola);
            tab.Controls.Add(pnlEstado);
            tab.Controls.Add(cardForm);
        }

        // ==========================================
        // PESTAÑA 2: MOTOR Y PILA LIFO
        // ==========================================
        private void ConstruirTabPila(TabPage tab)
        {
            tab.BackColor = ColorFondo;
            tab.Padding = new Padding(20);

            Panel cardAcciones = new Panel { Dock = DockStyle.Top, Height = 125, BackColor = Color.White, Padding = new Padding(15) };

            Button btnProcesar = CrearBoton("▶ Procesar Siguiente de Cola (Validar Saldo y Abonar)", ColorExito, new Point(20, 20), new Size(410, 42));
            btnProcesar.Click += BtnProcesar_Click;

            Button btnRevertir = CrearBoton("↺ Revertir Último Abono (Pop LIFO y Restaurar Saldo)", ColorAcento, new Point(450, 20), new Size(410, 42));
            btnRevertir.Click += BtnRevertir_Click;

            lblUltimoMovimiento = new Label
            {
                Text = "Listo para procesar operaciones pendientes de la cola FIFO o revertir el tope de la pila.",
                Location = new Point(20, 76),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = ColorTexto
            };

            cardAcciones.Controls.AddRange(new Control[] { btnProcesar, btnRevertir, lblUltimoMovimiento });

            Label lblTituloTabla = new Label
            {
                Text = "Pila de Compensación LIFO (El registro superior es el último abonado y el primero en revertirse):",
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(0, 8, 0, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = ColorPrimario
            };

            dgvPila = CrearTablaEstilizada();
            dgvPila.Columns.Add("Posicion", "Posición Pila");
            dgvPila.Columns.Add("Codigo", "Código Único");
            dgvPila.Columns.Add("Estado", "Estado");
            dgvPila.Columns.Add("Origen", "Cuenta Origen");
            dgvPila.Columns.Add("Destino", "Cuenta Destino");
            dgvPila.Columns.Add("Monto", "Monto (S/)");

            tab.Controls.Add(dgvPila);
            tab.Controls.Add(lblTituloTabla);
            tab.Controls.Add(cardAcciones);
        }

        // ==========================================
        // PESTAÑA 3: ÁRBOL BST E HISTORIAL
        // ==========================================
        private void ConstruirTabArbol(TabPage tab)
        {
            tab.BackColor = ColorFondo;
            tab.Padding = new Padding(20);

            Panel cardBuscador = new Panel { Dock = DockStyle.Top, Height = 135, BackColor = Color.White, Padding = new Padding(15) };

            Label lblCod = new Label { Text = "Buscar Operación por Código Único en Árbol BST:", Location = new Point(20, 16), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtBuscarCodigo = new TextBox { Location = new Point(20, 42), Width = 260, Font = new Font("Segoe UI", 10F) };

            Button btnBuscarArbol = CrearBoton("Buscar en Árbol O(log n)", ColorPrimario, new Point(295, 40), new Size(210, 32));
            btnBuscarArbol.Click += BtnBuscarArbol_Click;

            lblMetricasArbol = new Label
            {
                Text = "Eficiencia BST: 0 comparaciones realizadas.",
                Location = new Point(530, 46),
                AutoSize = true,
                ForeColor = ColorExito,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            lblResultadoBusqueda = new Label
            {
                Text = "Ingrese un código procesado para consultar su estado y ruta contable...",
                Location = new Point(20, 84),
                Size = new Size(940, 34),
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(8),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            cardBuscador.Controls.AddRange(new Control[] { lblCod, txtBuscarCodigo, btnBuscarArbol, lblMetricasArbol, lblResultadoBusqueda });

            Label lblTituloHist = new Label
            {
                Text = "Bitácora General de Auditoría (Lista Enlazada Simple):",
                Dock = DockStyle.Top,
                Height = 32,
                Padding = new Padding(0, 8, 0, 0),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = ColorPrimario
            };

            dgvHistorial = CrearTablaEstilizada();
            dgvHistorial.Columns.Add("Codigo", "Código");
            dgvHistorial.Columns.Add("Estado", "Estado Final");
            dgvHistorial.Columns.Add("Tipo", "Movimiento");
            dgvHistorial.Columns.Add("Origen", "Cuenta Origen");
            dgvHistorial.Columns.Add("Destino", "Cuenta Destino");
            dgvHistorial.Columns.Add("Monto", "Monto (S/)");
            dgvHistorial.Columns.Add("Hora", "Hora");

            tab.Controls.Add(dgvHistorial);
            tab.Controls.Add(lblTituloHist);
            tab.Controls.Add(cardBuscador);
        }

        // ==========================================
        // PESTAÑA 4: GRAFO DE AGENCIAS (DIJKSTRA)
        // ==========================================
        private void ConstruirTabGrafo(TabPage tab)
        {
            tab.BackColor = ColorFondo;
            tab.Padding = new Padding(20);

            Panel cardGrafo = new Panel { Dock = DockStyle.Top, Height = 230, BackColor = Color.White, Padding = new Padding(20) };

            Label lblTituloG = new Label
            {
                Text = "Enrutamiento de Sincronización para Agencias con Conectividad Intermitente (Algoritmo de Dijkstra)",
                Location = new Point(20, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = ColorPrimario
            };

            Label lblOrigenG = new Label { Text = "Agencia Origen:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbRutaInicio = new ComboBox { Location = new Point(20, 84), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };
            cmbRutaInicio.Items.AddRange(new object[] { "Agencia Chivay (Rural)", "Agencia Pedregal", "Agencia Camaná", "Agencia Avelino" });
            cmbRutaInicio.SelectedIndex = 0;

            Label lblDestinoG = new Label { Text = "Nodo Destino:", Location = new Point(330, 60), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            cmbRutaFin = new ComboBox { Location = new Point(330, 84), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };
            cmbRutaFin.Items.AddRange(new object[] { "Core Central AQP", "Agencia Camaná", "Nodo Intermedio Yura" });
            cmbRutaFin.SelectedIndex = 0;

            Button btnCalcularRuta = CrearBoton("Calcular Ruta Mínima (ms)", ColorPrimario, new Point(640, 82), new Size(230, 32));
            btnCalcularRuta.Click += BtnCalcularRuta_Click;

            lblResultadoGrafo = new Label
            {
                Text = "Seleccione una agencia rural y presione Calcular Ruta Mínima.",
                Location = new Point(20, 140),
                Size = new Size(940, 55),
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(14),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = ColorPrimario
            };

            cardGrafo.Controls.AddRange(new Control[] { lblTituloG, lblOrigenG, cmbRutaInicio, lblDestinoG, cmbRutaFin, btnCalcularRuta, lblResultadoGrafo });
            tab.Controls.Add(cardGrafo);
        }

        // ==========================================
        // PESTAÑA 5: CUENTAS Y SALDOS (CON VISIBILIDAD POR ROL)
        // ==========================================
        private void ConstruirTabCuentas(TabPage tab)
        {
            tab.BackColor = ColorFondo;
            tab.Padding = new Padding(20);

            string textoInfo = rolActual == "PLATAFORMA"
                ? "Vista Completa de Plataforma (Incluye datos personales, residencia y ocupación del titular):"
                : "Vista Operativa de Ventanilla (ID de Cuenta, DNI, Titular y Saldo Disponible):";

            Label lblTituloC = new Label
            {
                Text = textoInfo,
                Dock = DockStyle.Top,
                Height = 35,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = ColorPrimario
            };

            dgvCuentas = CrearTablaEstilizada();

            if (rolActual == "PLATAFORMA")
            {
                // Plataforma ve los datos completos
                dgvCuentas.Columns.Add("Cuenta", "ID de Cuenta");
                dgvCuentas.Columns.Add("Dni", "DNI");
                dgvCuentas.Columns.Add("Titular", "Nombres y Apellidos");
                dgvCuentas.Columns.Add("Telefono", "Teléfono");
                dgvCuentas.Columns.Add("Residencia", "Lugar de Residencia");
                dgvCuentas.Columns.Add("Ocupacion", "Ocupación");
                dgvCuentas.Columns.Add("Saldo", "Saldo Disponible (S/)");
            }
            else
            {
                // Ventanilla ve ID Cuenta + DNI + Titular + Saldo
                dgvCuentas.Columns.Add("Cuenta", "ID de Cuenta");
                dgvCuentas.Columns.Add("Dni", "DNI");
                dgvCuentas.Columns.Add("Titular", "Descripción / Titular");
                dgvCuentas.Columns.Add("Saldo", "Saldo Disponible (S/)");
            }

            tab.Controls.Add(dgvCuentas);
            tab.Controls.Add(lblTituloC);
        }

        // ==========================================
        // PESTAÑA 6: CREAR CUENTA (EXCLUSIVA PLATAFORMA)
        // ==========================================
        private void ConstruirTabCrearCuenta(TabPage tab)
        {
            tab.BackColor = ColorFondo;
            tab.Padding = new Padding(20);

            Panel cardCrear = new Panel
            {
                BackColor = Color.White,
                Location = new Point(25, 20),
                Size = new Size(980, 450),
                Padding = new Padding(25)
            };

            Label lblTit = new Label
            {
                Text = "APERTURA DE NUEVA CUENTA BANCARIA ",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = ColorPrimario,
                Location = new Point(25, 22),
                AutoSize = true
            };

            lblCuentaGeneradaPreview = new Label
            {
                Text = "N° de Cuenta: CTA-XXXX",
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = ColorExito,
                BackColor = Color.FromArgb(240, 253, 244),
                Padding = new Padding(8, 5, 8, 5),
                Location = new Point(560, 18),
                AutoSize = true
            };

            // Separador sutil debajo del encabezado
            Panel lineaDivisora = new Panel
            {
                BackColor = Color.FromArgb(226, 232, 240),
                Location = new Point(25, 56),
                Size = new Size(910, 1)
            };

            // Fila 1: DNI, Teléfono y Monto Inicial
            Label lblDni = new Label { Text = "Número de DNI (8 dígitos):", Location = new Point(25, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtNuevoDni = new TextBox { Location = new Point(25, 98), Width = 280, MaxLength = 8, Font = new Font("Segoe UI", 10F) };

            Label lblTel = new Label { Text = "Número de Teléfono (9 dígitos):", Location = new Point(340, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtNuevoTelefono = new TextBox { Location = new Point(340, 98), Width = 280, MaxLength = 9, Font = new Font("Segoe UI", 10F) };

            Label lblMontoIni = new Label { Text = "Monto Inicial de Apertura (S/):", Location = new Point(655, 74), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtNuevoMonto = new TextBox { Location = new Point(655, 98), Width = 280, Font = new Font("Segoe UI", 10F), Text = "1000.00" };

            // Fila 2: Nombres y Apellidos
            Label lblNom = new Label { Text = "Nombres y Apellidos Completos del Titular:", Location = new Point(25, 148), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtNuevoNombre = new TextBox { Location = new Point(25, 172), Width = 910, Font = new Font("Segoe UI", 10F) };

            // Fila 3: Lugar de Residencia y Ocupación
            Label lblRes = new Label { Text = "Lugar de Residencia (Distrito / Provincia):", Location = new Point(25, 222), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtNuevaResidencia = new TextBox { Location = new Point(25, 246), Width = 440, Font = new Font("Segoe UI", 10F) };

            Label lblOcu = new Label { Text = "Ocupación / Actividad Económica:", Location = new Point(495, 222), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtNuevaOcupacion = new TextBox { Location = new Point(495, 246), Width = 440, Font = new Font("Segoe UI", 10F) };

            Button btnRegistrarCuenta = CrearBoton("✔ REGISTRAR Y ACTIVAR CUENTA BANCARIA", ColorExito, new Point(25, 318), new Size(440, 46));
            btnRegistrarCuenta.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarCuenta.Click += BtnRegistrarCuenta_Click;

            Button btnLimpiarCampos = CrearBoton("Limpiar Formulario", Color.Gray, new Point(495, 318), new Size(210, 46));
            btnLimpiarCampos.Click += (s, e) => LimpiarFormularioCuenta();

            cardCrear.Controls.AddRange(new Control[] {
                lblTit, lblCuentaGeneradaPreview, lineaDivisora,
                lblDni, txtNuevoDni, lblTel, txtNuevoTelefono, lblMontoIni, txtNuevoMonto,
                lblNom, txtNuevoNombre, lblRes, txtNuevaResidencia, lblOcu, txtNuevaOcupacion,
                btnRegistrarCuenta, btnLimpiarCampos
            });

            tab.Controls.Add(cardCrear);
        }

        private void BtnRegistrarCuenta_Click(object sender, EventArgs e)
        {
            string dni = txtNuevoDni.Text.Trim();
            string telefono = txtNuevoTelefono.Text.Trim();
            string nombres = txtNuevoNombre.Text.Trim();
            string residencia = txtNuevaResidencia.Text.Trim();
            string ocupacion = txtNuevaOcupacion.Text.Trim();

            if (dni.Length != 8 || !long.TryParse(dni, out _))
            {
                MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos.", "Validación Plataforma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (telefono.Length != 9 || !long.TryParse(telefono, out _))
            {
                MessageBox.Show("El número de teléfono debe tener 9 dígitos.", "Validación Plataforma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(residencia) || string.IsNullOrWhiteSpace(ocupacion))
            {
                MessageBox.Show("Complete todos los campos personales (Nombres, Residencia y Ocupación).", "Validación Plataforma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtNuevoMonto.Text, out decimal montoInicial) || montoInicial < 0)
            {
                MessageBox.Show("Ingrese un monto inicial válido (mayor o igual a S/ 0.00).", "Validación Plataforma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Asignar número de cuenta automáticamente
            string nuevaCuentaId = GenerarNumeroCuentaAutomatico();
            CuentaBancaria nuevaCta = new CuentaBancaria(nuevaCuentaId, dni, nombres, telefono, residencia, ocupacion, montoInicial);
            cuentasRegistradas.Add(nuevaCuentaId, nuevaCta);

            // Actualizar combos de transferencias y vistas
            RecargarCombosCuentas();
            ActualizarVistas();
            lblCuentaGeneradaPreview.Text = $"Última Cuenta Creada: {nuevaCuentaId}";

            MessageBox.Show($"CUENTA CREADA CON ÉXITO\n\n• N° Cuenta Asignado: {nuevaCuentaId}\n• Titular: {nombres} (DNI: {dni})\n• Saldo Inicial: S/ {montoInicial:N2}",
                "Apertura Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarFormularioCuenta();
            tabPrincipal.SelectedIndex = 4; // Lleva a la pestaña 5 (Cuentas y Saldos) para ver el registro completo
        }

        private void LimpiarFormularioCuenta()
        {
            txtNuevoDni.Clear();
            txtNuevoTelefono.Clear();
            txtNuevoNombre.Clear();
            txtNuevaResidencia.Clear();
            txtNuevaOcupacion.Clear();
            txtNuevoMonto.Text = "1000.00";
        }

        private void RecargarCombosCuentas()
        {
            var ids = cuentasRegistradas.Keys.ToArray();
            cmbCuentaOrigen.Items.Clear();
            cmbCuentaDestino.Items.Clear();
            cmbCuentaOrigen.Items.AddRange(ids);
            cmbCuentaDestino.Items.AddRange(ids);

            if (ids.Length > 0) cmbCuentaOrigen.SelectedIndex = 0;
            if (ids.Length > 1) cmbCuentaDestino.SelectedIndex = 1;
        }

        // ==========================================
        // HELPERS DE DISEÑO UI
        // ==========================================
        private DataGridView CrearTablaEstilizada()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorPrimario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 28;
            return dgv;
        }

        private Button CrearBoton(string texto, Color bg, Point loc, Size size)
        {
            return new Button
            {
                Text = texto,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = loc,
                Size = size,
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }

        // ==========================================
        // EVENTOS DE NEGOCIO
        // ==========================================
        private void BtnEncolar_Click(object sender, EventArgs e)
        {
            string origen = cmbCuentaOrigen.SelectedItem.ToString();
            string destino = cmbCuentaDestino.SelectedItem.ToString();

            if (origen == destino)
            {
                MessageBox.Show("La cuenta origen y destino no pueden ser iguales.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (decimal.TryParse(txtMonto.Text, out decimal monto) && monto > 0 && monto <= 100000)
            {
                string codigo = GenerarCodigoUnico("OP");
                string agencia = cmbAgenciaOrigen.SelectedItem.ToString();
                Operacion op = new Operacion(codigo, origen, destino, monto, "Transferencia", agencia);

                if (cola.Encolar(op))
                {
                    txtBuscarCodigo.Text = codigo;
                    ActualizarVistas();
                }
                else
                {
                    MessageBox.Show("¡ALERTA DE BACKPRESSURE (HTTP 429)!\nLa cola alcanzó su límite máximo de 15 operaciones.", "Control de Picos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Ingrese un monto válido entre S/ 0.01 y S/ 100,000.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSimularPico_Click(object sender, EventArgs e)
        {
            var cuentasDisponibles = cuentasRegistradas.Keys.ToList();
            if (cuentasDisponibles.Count < 2)
            {
                MessageBox.Show("Se necesitan al menos 2 cuentas registradas para simular transferencias.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int aceptadas = 0, rechazadas = 0;
            for (int i = 0; i < 20; i++)
            {
                string origen = cuentasDisponibles[rng.Next(cuentasDisponibles.Count)];
                string destino;
                do
                {
                    destino = cuentasDisponibles[rng.Next(cuentasDisponibles.Count)];
                } while (destino == origen);

                string codigo = GenerarCodigoUnico("PK");
                decimal monto = rng.Next(10, 300);

                if (cola.Encolar(new Operacion(codigo, origen, destino, monto, "Ráfaga Pico", "App Móvil Billetera")))
                    aceptadas++;
                else
                    rechazadas++;
            }

            ActualizarVistas();
            MessageBox.Show($"Simulación de Pico Completada:\n• Encoladas: {aceptadas}\n• Rechazadas por Backpressure (429): {rechazadas}", "Prueba de Estrés", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnProcesar_Click(object sender, EventArgs e)
        {
            Operacion op = cola.Desencolar();
            if (op == null)
            {
                MessageBox.Show("La cola de transacciones está vacía.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool exito = EjecutarMovimientoContable(op);
            historial.Registrar(op);
            arbol.Insertar(op);
            txtBuscarCodigo.Text = op.CodigoOperacion;

            if (exito)
            {
                pila.Apilar(op);
                lblUltimoMovimiento.Text = $"✔ Procesada {op.CodigoOperacion}: Se transfirieron S/ {op.Monto:N2} de {op.CuentaOrigen} a {op.CuentaDestino}.";
                lblUltimoMovimiento.ForeColor = ColorExito;
            }
            else
            {
                lblUltimoMovimiento.Text = $"✖ Rechazada {op.CodigoOperacion}: Saldo insuficiente en {op.CuentaOrigen}.";
                lblUltimoMovimiento.ForeColor = ColorAcento;
                MessageBox.Show($"OPERACIÓN RECHAZADA ({op.CodigoOperacion}):\nSaldo insuficiente en {op.CuentaOrigen}.", "Saldo Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ActualizarVistas();
        }

        private void BtnRevertir_Click(object sender, EventArgs e)
        {
            Operacion op = pila.Desapilar();
            if (op == null)
            {
                MessageBox.Show("No hay operaciones procesadas en la pila para revertir.", "Pila Vacía", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cuentasRegistradas[op.CuentaDestino].Saldo < op.Monto)
            {
                pila.Apilar(op);
                MessageBox.Show($"NO SE PUEDE REVERTIR ({op.CodigoOperacion}):\nLa cuenta {op.CuentaDestino} no tiene saldo suficiente para devolver S/ {op.Monto:N2}.", "Fallo de Compensación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cuentasRegistradas[op.CuentaDestino].Saldo -= op.Monto;
            cuentasRegistradas[op.CuentaOrigen].Saldo += op.Monto;
            op.Estado = EstadoTransaccion.REVERTIDO;

            Operacion registroReversa = new Operacion("REV-" + op.CodigoOperacion, op.CuentaDestino, op.CuentaOrigen, op.Monto, "Extorno LIFO", op.AgenciaOrigen)
            {
                Estado = EstadoTransaccion.PROCESADO
            };

            historial.Registrar(registroReversa);
            arbol.Insertar(registroReversa);
            lblUltimoMovimiento.Text = $"↺ Revertida {op.CodigoOperacion}: Se devolvieron S/ {op.Monto:N2} a {op.CuentaOrigen}.";
            lblUltimoMovimiento.ForeColor = ColorAcento;

            ActualizarVistas();
            MessageBox.Show($"REVERSIÓN EXITOSA (LIFO):\nSe devolvieron S/ {op.Monto:N2} a {op.CuentaOrigen}.", "Saldos Restaurados", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBuscarArbol_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscarCodigo.Text.Trim();
            if (string.IsNullOrEmpty(codigo)) return;

            Operacion encontrada = arbol.Buscar(codigo);
            if (encontrada != null)
            {
                lblResultadoBusqueda.Text = $"✔ {encontrada.CodigoOperacion} [{encontrada.Estado}] | S/ {encontrada.Monto:N2} | {encontrada.CuentaOrigen} ➔ {encontrada.CuentaDestino}";
                lblResultadoBusqueda.ForeColor = encontrada.Estado == EstadoTransaccion.REVERTIDO ? ColorAcento : ColorExito;
            }
            else
            {
                lblResultadoBusqueda.Text = $"✖ Código '{codigo}' no encontrado en el árbol BST.";
                lblResultadoBusqueda.ForeColor = ColorAcento;
            }

            lblMetricasArbol.Text = $"Eficiencia BST: {arbol.ComparacionesUltimaBusqueda} comparaciones (vs {historial.Cantidad} en lista lineal O(n)).";
        }

        private void BtnCalcularRuta_Click(object sender, EventArgs e)
        {
            string inicio = cmbRutaInicio.SelectedItem.ToString();
            string fin = cmbRutaFin.SelectedItem.ToString();

            var (ruta, latencia) = grafo.ObtenerRutaOptima(inicio, fin);
            if (latencia >= 0)
            {
                lblResultadoGrafo.Text = $"RUTA ÓPTIMA DIJKSTRA ({latencia} ms):   " + string.Join("  ➔  ", ruta);
                lblResultadoGrafo.ForeColor = ColorPrimario;
            }
            else
            {
                lblResultadoGrafo.Text = "No existe enlace disponible entre los nodos seleccionados.";
                lblResultadoGrafo.ForeColor = ColorAcento;
            }
        }

        private void ActualizarVistas()
        {
            lblKpiTotal.Text = $"Bitácora: {historial.Cantidad}";

            // Tab 1: Cola
            dgvCola.Rows.Clear();
            foreach (var op in cola.ObtenerElementos())
                dgvCola.Rows.Add(op.CodigoOperacion, op.Estado, op.Tipo, op.CuentaOrigen, op.CuentaDestino, $"S/ {op.Monto:N2}", op.AgenciaOrigen);

            pbCapacidadCola.Value = Math.Min(cola.Cantidad, pbCapacidadCola.Maximum);
            lblEstadoCola.Text = $"Capacidad Cola: {cola.Cantidad} / {cola.CapacidadMaxima} " +
                                 (cola.Cantidad >= cola.CapacidadMaxima ? "(SATURADA - 429 ACTIVO)" : "(Operación Nominal)");
            lblEstadoCola.ForeColor = cola.Cantidad >= cola.CapacidadMaxima ? ColorAcento : ColorExito;

            // Tab 2: Pila
            dgvPila.Rows.Clear();
            var elemsPila = pila.ObtenerElementos();
            for (int i = 0; i < elemsPila.Count; i++)
            {
                var op = elemsPila[i];
                dgvPila.Rows.Add(i == 0 ? "TOPE (Siguiente Pop)" : $"Nivel {i + 1}", op.CodigoOperacion, op.Estado, op.CuentaOrigen, op.CuentaDestino, $"S/ {op.Monto:N2}");
            }

            // Tab 3: Historial
            dgvHistorial.Rows.Clear();
            foreach (var op in historial.ObtenerElementos())
                dgvHistorial.Rows.Add(op.CodigoOperacion, op.Estado, op.Tipo, op.CuentaOrigen, op.CuentaDestino, $"S/ {op.Monto:N2}", op.FechaHora.ToString("HH:mm:ss"));

            // Tab 5: Cuentas (Columnas diferenciadas según el rol)
            dgvCuentas.Rows.Clear();
            foreach (var cta in cuentasRegistradas.Values)
            {
                if (rolActual == "PLATAFORMA")
                {
                    dgvCuentas.Rows.Add(cta.NumeroCuenta, cta.Dni, cta.NombresApellidos, cta.Telefono, cta.LugarResidencia, cta.Ocupacion, $"S/ {cta.Saldo:N2}");
                }
                else
                {
                    dgvCuentas.Rows.Add(cta.NumeroCuenta, cta.Dni, cta.NombresApellidos, $"S/ {cta.Saldo:N2}");
                }
            }
        }
    }
}