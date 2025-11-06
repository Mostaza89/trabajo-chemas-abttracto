using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using trabajo_chemas_abttracto.Clases;

namespace trabajo_chemas_abttracto
{
    public partial class Form1 : Form
    {
        List<Vehiculo> vehiculos = new List<Vehiculo>();

        public Form1()
        {
            InitializeComponent();

            cmbTipoVehiculo.Items.Add("Auto");
            cmbTipoVehiculo.Items.Add("Camion");
            cmbTipoVehiculo.Items.Add("Moto");

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            string tipo = cmbTipoVehiculo.Text;
            string marca = txtMarca.Text;
            string modelo = txtModelo.Text;
            int anio = Convert.ToInt32(txtAnio.Text);
            double km = Convert.ToDouble(txtKmRecorridos.Text);

            Vehiculo vehiculo = null;

            if (tipo == "Auto")
            {
                Auto a = new Auto(marca, modelo, anio);
                a.km_recorridos = km;
                vehiculo = a;
                lblPesoCarga.Text = ""; 
            }
            else if (tipo == "Camion")
            {
                if (string.IsNullOrWhiteSpace(txtPesoCarga.Text))
                {
                    MessageBox.Show("Ingrese el peso de carga para el camión.");
                    return;
                }

                Camion c = new Camion(marca, modelo, anio);
                c.km_recorridos = km;
                c.peso_carga = Convert.ToDouble(txtPesoCarga.Text);
                vehiculo = c;

                lblPesoCarga.Text = "Peso de carga: " + c.peso_carga.ToString("F2") + " kg";
            }
            else if (tipo == "Moto")
            {
                Moto m = new Moto(marca, modelo, anio);
                m.km_recorridos = km;
                vehiculo = m;
                lblPesoCarga.Text = ""; 
            }

            lblMarca.Text = vehiculo.marca;
            lblModelo.Text = vehiculo.modelo;
            lblAnio.Text = vehiculo.anio.ToString();
            lblCosto.Text = vehiculo.calcular_costo_mantenimiento().ToString("F2");

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtKmRecorridos_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblMarca_Click(object sender, EventArgs e)
        {

        }

        private void lblModelo_Click(object sender, EventArgs e)
        {

        }

        private void lblAnio_Click(object sender, EventArgs e)
        {

        }

        private void lblCosto_Click(object sender, EventArgs e)
        {

        }

        private void txtPesoCarga_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMarca_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAnio_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTipoVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoVehiculo.Text == "Camion")
            {
                lblPesoCarga.Visible = true;
                txtPesoCarga.Visible = true;
                label4.Visible = true;
            }
            else
            {
                label4.Visible = false;
                lblPesoCarga.Visible = false;
                txtPesoCarga.Visible = false;
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblPesoCarga_Click(object sender, EventArgs e)
        {

        }
    }
}
