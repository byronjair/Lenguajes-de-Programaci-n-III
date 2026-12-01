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
    public partial class FrmSaludo : Form
    {
        public FrmSaludo()
        {
            InitializeComponent();
        }

        private void btnSaludar_Click(object sender, EventArgs e)
        {

            // Guardamos el nombre que escribió el usuario.
            string nombre = txtNombre.Text;

            // Revisamos que el usuario haya escrito su nombre.
            if (nombre == "")
            {
                // Mostramos un aviso si no escribió nada.
                MessageBox.Show("Por favor, escribe tu nombre.");
            }
            else
            {
                // Mostramos un saludo utilizando el nombre ingresado.
                MessageBox.Show("Hola " + nombre + ", ¿Qué tal va tu día?");
            }

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Cerramos el formulario de saludo.
            this.Close();
        }
    }
}
