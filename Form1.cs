using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Repaso1
{
    public partial class Form1 : Form
    {
        List<Empleado> empleados = new List<Empleado>();
       

        public Form1()
        {
            InitializeComponent();
        }
        private void Leer()
        {
            string fileName = @"Empleado.txt";

            FileStream stream = new FileStream(@"Empleado.txt", FileMode.Create, FileAccess.Write);
            StreamReader reader = new StreamReader(stream);

            while (reader.Peek() > -1)
            {
                Empleado empleado = new Empleado();
                empleado.NoEmpleado = Convert.ToInt16( reader.ReadLine());
                empleado.Nombre = reader.ReadLine();
                empleado.Apellido = reader.ReadLine();
                empleado.SueldoHora = Convert.ToDecimal ( reader.ReadLine());

                empleados.Add(empleado);

            }
            reader.Close();
        }
        
        private void GuardarEmpleado()
        {
            FileStream stream = new FileStream(@"Empleado.txt", FileMode.Open, FileAccess.Read);
            StreamWriter writer = new StreamWriter(stream);

            foreach (var empleado in empleados)
            {
                writer.WriteLine (empleado.NoEmpleado);
                writer.WriteLine(empleado.Nombre);
                writer.WriteLine(empleado.Apellido);
                writer.WriteLine(empleado.SueldoHora);
            }
            writer.Close();

          
        }
        private void Mostrar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = empleados;

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void buttonIniciar_Click(object sender, EventArgs e)
        {
            Empleado empleado = new Empleado();
            empleado.NoEmpleado = Convert.ToInt16( numericUpDownEmpleado.Value);
            empleado.Nombre = textBoxNombre.Text;
            empleado.Apellido = textBoxApellido.Text;
            empleado.SueldoHora = numericUpDownSueldoHora.Value;

            empleados.Add(empleado);

            GuardarEmpleado();

            Mostrar();
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Leer();
            Mostrar();

            numericUpDownEmpleado.Value =empleados.Count + 1;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
