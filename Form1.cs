
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Pedidos_en_la_pizzería_La_Toscana
{
    public partial class Form1 : Form
    {
        private const decimal PRECIO_PERSONAL = 250m;
        private const decimal PRECIO_MEDIANA = 450m;
        private const decimal PRECIO_FAMILIAR = 700m;

        // Precios de ingredientes extra (por pizza)
        private const decimal PRECIO_QUESO = 80m;
        private const decimal PRECIO_PEPPERONI = 100m;
        private const decimal PRECIO_VEGETALES = 60m;

        // Reglas de entrega
        private const decimal DESCUENTO_LLEVAR = 0.05m;   // 5 %
        private const decimal RECARGO_DOMICILIO = 150m;

        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;
        public Form1()
        {
            InitializeComponent();
            CrearEtiquetasResumen();

           

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;

            // Eventos (no los enlaces también desde el diseñador para evitar duplicados)
            rbPersonal.CheckedChanged += Tamaño_CheckedChanged;
            rbMediana.CheckedChanged += Tamaño_CheckedChanged;
            rbFamiliar.CheckedChanged += Tamaño_CheckedChanged;

            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            EstadoInicial();
        }
        private void CrearEtiquetasResumen()
        {
            // Alinea los valores a la derecha de los títulos
            lblSubtotal.Left = 130;
            lblDescuento.Left = 130;
            lblRecargo.Left = 130;

            AgregarTitulo("lblTituloSubtotal", "Subtotal:", lblSubtotal);
            AgregarTitulo("lblTituloDescuento", "Descuento:", lblDescuento);
            AgregarTitulo("lblTituloRecargo", "Recargo:", lblRecargo);
        }

        private void AgregarTitulo(string nombre, string texto, Label valor)
        {
            Label titulo = new Label();
            titulo.Name = nombre;
            titulo.Text = texto;
            titulo.AutoSize = true;
            titulo.Font = valor.Font;
            titulo.ForeColor = valor.ForeColor;
            titulo.BackColor = Color.Transparent;
            titulo.Location = new Point(15, valor.Top);
            pnlResumen.Controls.Add(titulo);
        }

        private void EstadoInicial()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            lblSubtotal.Text = string.Empty;
            lblDescuento.Text = string.Empty;
            lblRecargo.Text = string.Empty;
            lblTotal.Text = string.Empty;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void Tamaño_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void grpTamaño_Enter(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarValidacion("Debe ingresar el nombre del cliente.", txtNombre);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MostrarValidacion("Debe ingresar el teléfono del cliente.", txtTelefono);
                return;
            }

            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MostrarValidacion("Debe seleccionar el tamaño de la pizza.", null);
                return;
            }

            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MostrarValidacion("Debe seleccionar el tipo de entrega.", null);
                return;
            }

            // ----- Proceso -----
            decimal precioTamano = 0m;
            if (rbPersonal.Checked) precioTamano = PRECIO_PERSONAL;
            else if (rbMediana.Checked) precioTamano = PRECIO_MEDIANA;
            else if (rbFamiliar.Checked) precioTamano = PRECIO_FAMILIAR;

            decimal extras = 0m;
            if (chkQueso.Checked) extras += PRECIO_QUESO;
            if (chkPepperoni.Checked) extras += PRECIO_PEPPERONI;
            if (chkVegetales.Checked) extras += PRECIO_VEGETALES;

            int cantidad = (int)nudCantidad.Value;

            decimal subtotal = (precioTamano + extras) * cantidad;

            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * DESCUENTO_LLEVAR;
            }
            else if (rbDomicilio.Checked)
            {
                recargo = RECARGO_DOMICILIO;
            }
            // En el local: sin cambio

            decimal total = subtotal - descuento + recargo;

            // ----- Salida (dos decimales) -----
            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2", Cultura);
            lblDescuento.Text = "RD$ " + descuento.ToString("N2", Cultura);
            lblRecargo.Text = "RD$ " + recargo.ToString("N2", Cultura);
            lblTotal.Text = "TOTAL A PAGAR: RD$ " + total.ToString("N2", Cultura);

            pnlResumen.Visible = true;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
               "¿Está seguro de que desea salir?",
               "Confirmar salida",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }

        }
        private void MostrarValidacion(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, "Validación",
               MessageBoxButtons.OK, MessageBoxIcon.Warning);

            if (control != null)
            {
                control.Focus();
            }
        }

        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlResumen_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblSubtotal_Click(object sender, EventArgs e)
        {

        }
    }
}
