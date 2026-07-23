using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppDataBase
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {


            this.LlenarTabla();

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Persona_agregar frm = new Persona_agregar();
            frm.ShowDialog();

        }

        private void LlenarTabla()
        {
            personasTableAdapter1.Connection.ConnectionString =
               @"Data Source = (localdb)\MSSQLLocalDB; 
            Initial Catalog = ConectarDB; 
            Integrated Security = True; 
            Connect Timeout = 30; 
            Encrypt = false;";

            dataGridView1.AutoGenerateColumns = true;

            personasTableAdapter1.Fill(dataSet11.PERSONAS);

            dataGridView1.DataSource = dataSet11.PERSONAS;

        }

        private void btn_Actualizar_Click(object sender, EventArgs e)
        {
            this.LlenarTabla();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Persona_agregar frm = new Persona_agregar();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                personasTableAdapter1.Fill(dataSet11.PERSONAS);

            }

            //frm.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
