using clases;
using System;
namespace ConsolaFront
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Vehiculo vehiculo = new Vehiculo();
            vehiculo.Marca = textBox1.Text;
            vehiculo.Modelo = textBox2.Text;
            vehiculo.Anio = int.Parse(textBox3.Text);
            clases.Repositorios.VehiculoRepository repositorio = new clases.Repositorios.VehiculoRepository();
            repositorio.AgregarVehiculo(vehiculo);
            MessageBox.Show("Vehiculo agregado");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = new clases.Repositorios.VehiculoRepository().ObtenerVehiculos();
        }
    }
}
