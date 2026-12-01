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
    public partial class FrmInformacionPersonal : Form
    {
        public FrmInformacionPersonal()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            // Cerramos el formulario de información personal.
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Guardamos el nombre que escribió el usuario.
            string nombre = txtNombre.Text;

            // Guardamos el apellido.
            string apellido = txtApellido.Text;

            // Guardamos la dirección.
            string direccion = txtDireccion.Text;

            // Guardamos la ciudad.
            string ciudad = txtCiudad.Text;

            // Guardamos la fecha de nacimiento.
            string fecha = dtpFechaNacimiento.Text;

            // Obtenemos el estado civil seleccionado.
            string estadoCivil = cmbEstadoCivil.Text;

            // Revisamos qué opción de género seleccionó.
            string genero = "";

            if (rdbHombre.Checked == true)
            {
                genero = "Hombre";
            }
            else if (rdbMujer.Checked == true)
            {
                genero = "Mujer";
            }

            // Mostramos los datos capturados en una ventana.
            MessageBox.Show(
                "Datos personales guardados correctamente.\n\n" +
                "Nombre: " + nombre + "\n" +
                "Apellido: " + apellido + "\n" +
                "Dirección: " + direccion + "\n" +
                "Ciudad: " + ciudad + "\n" +
                "Fecha de nacimiento: " + fecha + "\n" +
                "Estado civil: " + estadoCivil + "\n" +
                "Género: " + genero
            );
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // Guardamos el nombre que escribió el usuario.
            string nombre = txtNombre.Text;

            // Guardamos el apellido.
            string apellido = txtApellido.Text;

            // Guardamos la dirección.
            string direccion = txtDireccion.Text;

            // Guardamos la ciudad.
            string ciudad = txtCiudad.Text;

            // Guardamos la fecha de nacimiento.
            string fecha = dtpFechaNacimiento.Text;

            // Obtenemos el estado civil seleccionado.
            string estadoCivil = cmbEstadoCivil.Text;

            // Revisamos qué opción de género seleccionó.
            string genero = "";

            if (rdbHombre.Checked == true)
            {
                genero = "Hombre";
            }
            else if (rdbMujer.Checked == true)
            {
                genero = "Mujer";
            }

            // Mostramos los datos capturados en una ventana.
            MessageBox.Show(
                "Datos personales guardados correctamente.\n\n" +
                "Nombre: " + nombre + "\n" +
                "Apellido: " + apellido + "\n" +
                "Dirección: " + direccion + "\n" +
                "Ciudad: " + ciudad + "\n" +
                "Fecha de nacimiento: " + fecha + "\n" +
                "Estado civil: " + estadoCivil + "\n" +
                "Género: " + genero
                );
        }

        private void btnGuardarClinicos_Click(object sender, EventArgs e)
        {
            // Guardamos las respuestas de las preguntas clínicas.

            string enfermedad = rdbEnfermedadSi.Checked ? "Sí" : "No";
            string alergias = rdbAlergiaSi.Checked ? "Sí" : "No";
            string operaciones = rdbOperacionSi.Checked ? "Sí" : "No";
            string ejercicio = rdbEjercicioSi.Checked ? "Sí" : "No";
            string depresion = rdbDepresionSi.Checked ? "Sí" : "No";

            // Obtenemos las opciones seleccionadas en los ComboBox.
            string tipoEnfermedad = cmbEnfermedad.Text;
            string tipoAlergia = cmbAlergias.Text;
            string tipoOperacion = cmbOperaciones.Text;
            string tipoEjercicio = cmbEjercicio.Text;

            // Mostramos todas las respuestas en una ventana.
            MessageBox.Show(
                "Datos personales y clínicos registrados.\n\n" +
                "Enfermedad: " + enfermedad + " - " + tipoEnfermedad + "\n" +
                "Alergias: " + alergias + " - " + tipoAlergia + "\n" +
                "Operaciones: " + operaciones + " - " + tipoOperacion + "\n" +
                "Ejercicio: " + ejercicio + " - " + tipoEjercicio + "\n" +
                "Depresión: " + depresion,
                "Información registrada"
            );

        }
    }
}
