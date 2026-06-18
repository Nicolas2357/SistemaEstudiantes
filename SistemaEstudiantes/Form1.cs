using System.Windows.Forms;
using SistemaEstudiantes.Entidades;

namespace SistemaEstudiantes.Presentacion
{
    public partial class Form1 : Form
    {
        private List<Estudiante> estudiantes;

        public Form1()
        {
            InitializeComponent();
            estudiantes = new List<Estudiante>();
        }

        private void btnAgregarEstudiante_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string textoEdad = txtEdad.Text.Trim();

            if (string.IsNullOrEmpty(matricula) || string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(textoEdad))
            {
                MessageBox.Show("Completa todos los campos.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int edad;
            bool edadValida = int.TryParse(textoEdad, out edad);

            if (!edadValida)
            {
                MessageBox.Show("La edad debe ser un numero valido.", "Dato invalido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Estudiante estudiante = new Estudiante(matricula, nombre, edad);
            estudiantes.Add(estudiante);

            MessageBox.Show("Estudiante agregado correctamente.", "Exito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtMatricula.Clear();
            txtNombre.Clear();
            txtEdad.Clear();
        }

        private void btnMostrarEstudiantes_Click(object sender, EventArgs e)
        {
            lstEstudiantes.Items.Clear();

            foreach (Estudiante estudiante in estudiantes)
            {
                lstEstudiantes.Items.Add(estudiante.MostrarInformacion());
            }
        }
    }
}