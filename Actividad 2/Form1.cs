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
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void LblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void btnSaludo_Click(object sender, EventArgs e)
        {

            // Ocultamos el menú principal.
            this.Hide();

            // Creamos el formulario de saludo.
            FrmSaludo ventanaSaludo = new FrmSaludo();

            // Mostramos el formulario de saludo.
            ventanaSaludo.ShowDialog();

            // Cuando se cierre el saludo, mostramos nuevamente el menú.
            this.Show();
        }

        private void btnDatos_Click(object sender, EventArgs e)
        {
            // Ocultamos el menú principal.
            this.Hide();

            // Creamos una ventana de información personal.
            FrmInformacionPersonal ventana = new FrmInformacionPersonal();

            // Abrimos la ventana de información personal.
            ventana.ShowDialog();

            // Cuando se cierre, mostramos nuevamente el menú.
            this.Show();
        }

        private void btnOperaciones_Click(object sender, EventArgs e)
        {
            // Ocultamos el menú principal.
            this.Hide();

            // Creamos la ventana de operaciones básicas.
            FrmOperaciones ventana = new FrmOperaciones();

            // Abrimos la ventana de operaciones.
            ventana.ShowDialog();

            // Cuando se cierre, mostramos nuevamente el menú.
            this.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            // Preguntamos si el usuario desea salir.
            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de que deseas salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Si selecciona Sí, cerramos la aplicación.
            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
