namespace FitZona_Vladimir_Corielan;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        // Eventos conectados por código (el -= evita que se ejecuten dos veces)
        foreach (var r in grpPlan.Controls.OfType<RadioButton>())
        {
            r.CheckedChanged -= rbPlan_CheckedChanged;
            r.CheckedChanged += rbPlan_CheckedChanged;
        }
        btnCalcular.Click -= btnCalcular_Click; btnCalcular.Click += btnCalcular_Click;
        btnLimpiar.Click -= btnLimpiar_Click; btnLimpiar.Click += btnLimpiar_Click;
        btnSalir.Click -= btnSalir_Click; btnSalir.Click += btnSalir_Click;

        nudEdad.Minimum = 14;
        nudEdad.Maximum = 80;
        Reiniciar();
    }

    private void Form1_Load(object sender, EventArgs e) { }

    // Los servicios solo se habilitan cuando hay un plan elegido
    private void rbPlan_CheckedChanged(object sender, EventArgs e) =>
        grpServicios.Enabled = grpPlan.Controls.OfType<RadioButton>().Any(r => r.Checked);

    private void btnCalcular_Click(object sender, EventArgs e)
    {
        string error =
            string.IsNullOrWhiteSpace(txtNombre.Text) ? "Ingrese el nombre completo." :
            string.IsNullOrWhiteSpace(txtTelefono.Text) ? "Ingrese el teléfono." :
            !grpPlan.Controls.OfType<RadioButton>().Any(r => r.Checked) ? "Seleccione un plan." :
            !grpPago.Controls.OfType<RadioButton>().Any(r => r.Checked) ? "Seleccione una forma de pago." : "";

        if (error != "")
        {
            pnlResumen.Visible = false;
            MessageBox.Show(error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal subtotal = (rbBasico.Checked ? 1200 : rbEstandar.Checked ? 1800 : 2500)
                         + (chkEntrenador.Checked ? 1000 : 0)
                         + (chkCasillero.Checked ? 300 : 0)
                         + (chkSpinning.Checked ? 500 : 0);
        decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0;
        decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0;

        lblSubtotal.Text = $"Subtotal:   RD$ {subtotal:N2}";
        lblDescuento.Text = $"Descuento:   RD$ {descuento:N2}";
        lblRecargo.Text = $"Recargo:   RD$ {recargo:N2}";
        lblTotal.Text = $"TOTAL A PAGAR: RD$ {subtotal - descuento + recargo:N2}";
        pnlResumen.Visible = true;
    }

    private void btnLimpiar_Click(object sender, EventArgs e) => Reiniciar();

    private void btnSalir_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("¿Desea salir de la aplicación?", "Salir",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            Close();
    }

    private void Reiniciar()
    {
        txtNombre.Clear();
        txtTelefono.Clear();
        nudEdad.Value = nudEdad.Minimum;
        foreach (var r in grpPlan.Controls.OfType<RadioButton>()) r.Checked = false;
        foreach (var r in grpPago.Controls.OfType<RadioButton>()) r.Checked = false;
        foreach (var c in grpServicios.Controls.OfType<CheckBox>()) c.Checked = false;
        grpServicios.Enabled = false;
        pnlResumen.Visible = false;
        txtNombre.Focus();
    }
}