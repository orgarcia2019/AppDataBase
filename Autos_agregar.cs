using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace AppDataBase
{
    public partial class Autos_agregar : Form
    {
        public Autos_agregar()
        {
            InitializeComponent();
        }

        private void Autos_agregar_Load(object sender, EventArgs e)
        {
            CargarPersonas();

        }

        private void CargarPersonas()
        {
            string cadena =
                @"Data Source=(localdb)\MSSQLLocalDB;
          Initial Catalog=ConectarDB;
          Integrated Security=True;
          Encrypt=False;";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();

                string sql = @"
            SELECT
                DNI,
                DNI + ' - ' + NOMBRES + ' ' + APELLIDOS AS PERSONA
            FROM PERSONAS
            ORDER BY NOMBRES";

                SqlDataAdapter da = new SqlDataAdapter(sql, cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPropietario.DataSource = dt;
                cmbPropietario.DisplayMember = "PERSONA";
                cmbPropietario.ValueMember = "DNI";

                cmbPropietario.SelectedIndex = -1;
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
