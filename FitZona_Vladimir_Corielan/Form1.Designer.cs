namespace FitZona_Vladimir_Corielan
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel(); lblTitulo = new Label(); lblSubtitulo = new Label();
            grpCliente = new GroupBox(); lblNombre = new Label(); txtNombre = new TextBox();
            lblTelefono = new Label(); txtTelefono = new TextBox(); lblEdad = new Label(); nudEdad = new NumericUpDown();
            grpPlan = new GroupBox(); rbBasico = new RadioButton(); rbEstandar = new RadioButton(); rbPremium = new RadioButton();
            grpServicios = new GroupBox(); chkEntrenador = new CheckBox(); chkCasillero = new CheckBox(); chkSpinning = new CheckBox();
            grpPago = new GroupBox(); rbEfectivo = new RadioButton(); rbTarjeta = new RadioButton(); rbTransferencia = new RadioButton();
            pnlResumen = new Panel(); lblSubtotal = new Label(); lblDescuento = new Label(); lblRecargo = new Label(); lblTotal = new Label();
            pnlBotones = new Panel(); btnCalcular = new Button(); btnLimpiar = new Button(); btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            SuspendLayout();

            // pnlEncabezado (azul claro, letras en negrita)
            pnlEncabezado.BackColor = Color.FromArgb(150, 190, 230);
            pnlEncabezado.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo });
            pnlEncabezado.Location = new Point(12, 12);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(740, 80);
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(20, 40, 80);
            lblTitulo.Location = new Point(0, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(740, 36);
            lblTitulo.Text = "GIMNASIO FITZONA";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSubtitulo.ForeColor = Color.FromArgb(20, 40, 80);
            lblSubtitulo.Location = new Point(0, 48);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(740, 24);
            lblSubtitulo.Text = "Formulario de inscripción mensual";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            // grpCliente
            grpCliente.Controls.AddRange(new Control[] { lblNombre, txtNombre, lblTelefono, txtTelefono, lblEdad, nudEdad });
            grpCliente.Location = new Point(12, 102);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(740, 125);
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            lblNombre.AutoSize = true; lblNombre.Location = new Point(15, 36); lblNombre.Name = "lblNombre"; lblNombre.Text = "Nombre completo:";
            txtNombre.Location = new Point(150, 33); txtNombre.Name = "txtNombre"; txtNombre.Size = new Size(570, 27);
            lblTelefono.AutoSize = true; lblTelefono.Location = new Point(15, 82); lblTelefono.Name = "lblTelefono"; lblTelefono.Text = "Teléfono:";
            txtTelefono.Location = new Point(150, 79); txtTelefono.Name = "txtTelefono"; txtTelefono.Size = new Size(200, 27);
            lblEdad.AutoSize = true; lblEdad.Location = new Point(440, 82); lblEdad.Name = "lblEdad"; lblEdad.Text = "Edad:";
            nudEdad.Location = new Point(500, 79); nudEdad.Name = "nudEdad"; nudEdad.Size = new Size(90, 27);
            nudEdad.Minimum = 14; nudEdad.Maximum = 80; nudEdad.Value = 14;

            // grpPlan
            grpPlan.Controls.AddRange(new Control[] { rbBasico, rbEstandar, rbPremium });
            grpPlan.Location = new Point(12, 237); grpPlan.Name = "grpPlan"; grpPlan.Size = new Size(235, 125);
            grpPlan.TabStop = false; grpPlan.Text = "Plan";
            rbBasico.AutoSize = true; rbBasico.Location = new Point(15, 30); rbBasico.Name = "rbBasico"; rbBasico.Text = "Básico";
            rbEstandar.AutoSize = true; rbEstandar.Location = new Point(15, 60); rbEstandar.Name = "rbEstandar"; rbEstandar.Text = "Estándar";
            rbPremium.AutoSize = true; rbPremium.Location = new Point(15, 90); rbPremium.Name = "rbPremium"; rbPremium.Text = "Premium";

            // grpServicios
            grpServicios.Controls.AddRange(new Control[] { chkEntrenador, chkCasillero, chkSpinning });
            grpServicios.Enabled = false;
            grpServicios.Location = new Point(257, 237); grpServicios.Name = "grpServicios"; grpServicios.Size = new Size(240, 125);
            grpServicios.TabStop = false; grpServicios.Text = "Servicios";
            chkEntrenador.AutoSize = true; chkEntrenador.Location = new Point(15, 30); chkEntrenador.Name = "chkEntrenador"; chkEntrenador.Text = "Entrenador personal";
            chkCasillero.AutoSize = true; chkCasillero.Location = new Point(15, 60); chkCasillero.Name = "chkCasillero"; chkCasillero.Text = "Casillero";
            chkSpinning.AutoSize = true; chkSpinning.Location = new Point(15, 90); chkSpinning.Name = "chkSpinning"; chkSpinning.Text = "Clases de spinning";

            // grpPago
            grpPago.Controls.AddRange(new Control[] { rbEfectivo, rbTarjeta, rbTransferencia });
            grpPago.Location = new Point(507, 237); grpPago.Name = "grpPago"; grpPago.Size = new Size(245, 125);
            grpPago.TabStop = false; grpPago.Text = "Forma de pago";
            rbEfectivo.AutoSize = true; rbEfectivo.Location = new Point(15, 30); rbEfectivo.Name = "rbEfectivo"; rbEfectivo.Text = "Efectivo";
            rbTarjeta.AutoSize = true; rbTarjeta.Location = new Point(15, 60); rbTarjeta.Name = "rbTarjeta"; rbTarjeta.Text = "Tarjeta";
            rbTransferencia.AutoSize = true; rbTransferencia.Location = new Point(15, 90); rbTransferencia.Name = "rbTransferencia"; rbTransferencia.Text = "Transferencia";

            // pnlResumen (amarillo claro, letras en negrita)
            pnlResumen.BackColor = Color.FromArgb(255, 250, 205);
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.AddRange(new Control[] { lblSubtotal, lblDescuento, lblRecargo, lblTotal });
            pnlResumen.Location = new Point(12, 372); pnlResumen.Name = "pnlResumen"; pnlResumen.Size = new Size(740, 120);
            pnlResumen.Visible = false;
            lblSubtotal.AutoSize = true; lblSubtotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblSubtotal.Location = new Point(20, 10); lblSubtotal.Name = "lblSubtotal"; lblSubtotal.Text = "Subtotal:   RD$ 0.00";
            lblDescuento.AutoSize = true; lblDescuento.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblDescuento.Location = new Point(20, 36); lblDescuento.Name = "lblDescuento"; lblDescuento.Text = "Descuento:   RD$ 0.00";
            lblRecargo.AutoSize = true; lblRecargo.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblRecargo.Location = new Point(20, 62); lblRecargo.Name = "lblRecargo"; lblRecargo.Text = "Recargo:   RD$ 0.00";
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(20, 40, 80);
            lblTotal.Location = new Point(20, 84); lblTotal.Name = "lblTotal"; lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            // pnlBotones
            pnlBotones.BackColor = Color.FromArgb(221, 228, 238);
            pnlBotones.Controls.AddRange(new Control[] { btnCalcular, btnLimpiar, btnSalir });
            pnlBotones.Location = new Point(12, 502); pnlBotones.Name = "pnlBotones"; pnlBotones.Size = new Size(740, 55);
            btnCalcular.Location = new Point(120, 10); btnCalcular.Name = "btnCalcular"; btnCalcular.Size = new Size(130, 34); btnCalcular.Text = "Calcular";
            btnLimpiar.Location = new Point(290, 10); btnLimpiar.Name = "btnLimpiar"; btnLimpiar.Size = new Size(130, 34); btnLimpiar.Text = "Limpiar";
            btnSalir.Location = new Point(460, 10); btnSalir.Name = "btnSalir"; btnSalir.Size = new Size(130, 34); btnSalir.Text = "Salir";

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 570);
            Controls.AddRange(new Control[] { pnlEncabezado, grpCliente, grpPlan, grpServicios, grpPago, pnlResumen, pnlBotones });
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FitZona - Inscripción";
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlEncabezado; private Label lblTitulo, lblSubtitulo;
        private GroupBox grpCliente; private Label lblNombre, lblTelefono, lblEdad;
        private TextBox txtNombre, txtTelefono; private NumericUpDown nudEdad;
        private GroupBox grpPlan; private RadioButton rbBasico, rbEstandar, rbPremium;
        private GroupBox grpServicios; private CheckBox chkEntrenador, chkCasillero, chkSpinning;
        private GroupBox grpPago; private RadioButton rbEfectivo, rbTarjeta, rbTransferencia;
        private Panel pnlResumen; private Label lblSubtotal, lblDescuento, lblRecargo, lblTotal;
        private Panel pnlBotones; private Button btnCalcular, btnLimpiar, btnSalir;
    }
}