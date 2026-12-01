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
    public partial class FrmContrasena : Form
    {
        public FrmContrasena()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Revisamos si la contraseña está vacía.
            if (txtContrasena.Text == "")
            {
                MessageBox.Show("Por favor, ingresa la contraseña.");
            }
            // Revisamos si la contraseña es correcta.
            else if (txtContrasena.Text == "1234")
            {
                MessageBox.Show("¡Bienvenido al sistema!");

                // Abrimos el menú principal.
                FrmMenu menu = new FrmMenu();
                menu.Show();

                // Cerramos el formulario de contraseña.
                this.Hide();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta.");
            }
        }
    }
}
