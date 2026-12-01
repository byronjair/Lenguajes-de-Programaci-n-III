using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class FrmOperaciones : Form
    {
        public FrmOperaciones()
        {
            InitializeComponent();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            // Revisamos que los seis espacios tengan información.
            if (string.IsNullOrWhiteSpace(txtNumero1.Text) ||
                string.IsNullOrWhiteSpace(txtNumero2.Text) ||
                string.IsNullOrWhiteSpace(txtNumero3.Text) ||
                string.IsNullOrWhiteSpace(txtNumero4.Text) ||
                string.IsNullOrWhiteSpace(txtNumero5.Text) ||
                string.IsNullOrWhiteSpace(txtNumero6.Text))
            {
                MessageBox.Show("Por favor, ingresa los seis números.");
                return;
            }

            // Convertimos los datos a números.
            double numero1, numero2, numero3;
            double numero4, numero5, numero6;

            if (double.TryParse(txtNumero1.Text, out numero1) &&
                double.TryParse(txtNumero2.Text, out numero2) &&
                double.TryParse(txtNumero3.Text, out numero3) &&
                double.TryParse(txtNumero4.Text, out numero4) &&
                double.TryParse(txtNumero5.Text, out numero5) &&
                double.TryParse(txtNumero6.Text, out numero6))
            {
                // Realizamos la suma de los seis números.
                double resultado = numero1 + numero2 + numero3 +
                                   numero4 + numero5 + numero6;

                // Mostramos el resultado.
                txtResultado.Text = resultado.ToString();
            }
            else
            {
                MessageBox.Show("Ingresa solamente números.");
            }
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {

            // Revisamos que los seis espacios tengan información.
            if (string.IsNullOrWhiteSpace(txtNumero1.Text) ||
                string.IsNullOrWhiteSpace(txtNumero2.Text) ||
                string.IsNullOrWhiteSpace(txtNumero3.Text) ||
                string.IsNullOrWhiteSpace(txtNumero4.Text) ||
                string.IsNullOrWhiteSpace(txtNumero5.Text) ||
                string.IsNullOrWhiteSpace(txtNumero6.Text))
            {
                MessageBox.Show("Por favor, ingresa los seis números.");
                return;
            }

            // Convertimos los datos a números.
            double numero1, numero2, numero3;
            double numero4, numero5, numero6;

            if (double.TryParse(txtNumero1.Text, out numero1) &&
                double.TryParse(txtNumero2.Text, out numero2) &&
                double.TryParse(txtNumero3.Text, out numero3) &&
                double.TryParse(txtNumero4.Text, out numero4) &&
                double.TryParse(txtNumero5.Text, out numero5) &&
                double.TryParse(txtNumero6.Text, out numero6))
            {
                // Realizamos la resta de los seis números.
                double resultado = numero1 - numero2 - numero3 -
                                   numero4 - numero5 - numero6;

                // Mostramos el resultado.
                txtResultado.Text = resultado.ToString();
            }
            else
            {
                MessageBox.Show("Ingresa solamente números.");
            }
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            // Revisamos que los seis espacios tengan información.
            if (string.IsNullOrWhiteSpace(txtNumero1.Text) ||
                string.IsNullOrWhiteSpace(txtNumero2.Text) ||
                string.IsNullOrWhiteSpace(txtNumero3.Text) ||
                string.IsNullOrWhiteSpace(txtNumero4.Text) ||
                string.IsNullOrWhiteSpace(txtNumero5.Text) ||
                string.IsNullOrWhiteSpace(txtNumero6.Text))
            {
                MessageBox.Show("Por favor, ingresa los seis números.");
                return;
            }

            // Convertimos los datos a números.
            double numero1, numero2, numero3;
            double numero4, numero5, numero6;

            if (double.TryParse(txtNumero1.Text, out numero1) &&
                double.TryParse(txtNumero2.Text, out numero2) &&
                double.TryParse(txtNumero3.Text, out numero3) &&
                double.TryParse(txtNumero4.Text, out numero4) &&
                double.TryParse(txtNumero5.Text, out numero5) &&
                double.TryParse(txtNumero6.Text, out numero6))
            {
                // Multiplicamos los seis números.
                double resultado = numero1 * numero2 * numero3 *
                                   numero4 * numero5 * numero6;

                // Mostramos el resultado.
                txtResultado.Text = resultado.ToString();
            }
            else
            {
                MessageBox.Show("Ingresa solamente números.");
            }
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {

            // Revisamos que los seis espacios tengan información.
            if (string.IsNullOrWhiteSpace(txtNumero1.Text) ||
                string.IsNullOrWhiteSpace(txtNumero2.Text) ||
                string.IsNullOrWhiteSpace(txtNumero3.Text) ||
                string.IsNullOrWhiteSpace(txtNumero4.Text) ||
                string.IsNullOrWhiteSpace(txtNumero5.Text) ||
                string.IsNullOrWhiteSpace(txtNumero6.Text))
            {
                MessageBox.Show("Por favor, ingresa los seis números.");
                return;
            }

            // Convertimos los datos a números.
            double numero1, numero2, numero3;
            double numero4, numero5, numero6;

            if (double.TryParse(txtNumero1.Text, out numero1) &&
                double.TryParse(txtNumero2.Text, out numero2) &&
                double.TryParse(txtNumero3.Text, out numero3) &&
                double.TryParse(txtNumero4.Text, out numero4) &&
                double.TryParse(txtNumero5.Text, out numero5) &&
                double.TryParse(txtNumero6.Text, out numero6))
            {
                // Revisamos que ningún número sea cero.
                if (numero2 == 0 || numero3 == 0 || numero4 == 0 ||
                    numero5 == 0 || numero6 == 0)
                {
                    MessageBox.Show("No se puede dividir entre cero.");
                    return;
                }

                // Dividimos los seis números en orden.
                double resultado = numero1 / numero2 / numero3 /
                                   numero4 / numero5 / numero6;

                // Mostramos el resultado.
                txtResultado.Text = resultado.ToString();
            }
            else
            {
                MessageBox.Show("Ingresa solamente números.");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Borramos los seis números ingresados.
            txtNumero1.Clear();
            txtNumero2.Clear();
            txtNumero3.Clear();
            txtNumero4.Clear();
            txtNumero5.Clear();
            txtNumero6.Clear();

            // Borramos el resultado.
            txtResultado.Clear();

            // Colocamos el cursor en el primer número.
            txtNumero1.Focus();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Cerramos la ventana de operaciones.
            this.Close();

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
