using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms;
using AppDataBase.DataSet1TableAdapters;


namespace AppDataBase
{
    public partial class consulta_AutoPropPagos : Form
    {
        public consulta_AutoPropPagos()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void consulta_AutoPropPagos_Load(object sender, EventArgs e)
        {
            CargarVista();

        }

        private void CargarVista()
        {

            view_apmTableAdapter1.Connection.ConnectionString =
              @"Data Source = (localdb)\MSSQLLocalDB; 
            Initial Catalog = ConectarDB; 
            Integrated Security = True; 
            Connect Timeout = 30; 
            Encrypt = false;";

            dgvDetalleAutos.AutoGenerateColumns = true;

            view_apmTableAdapter1.Fill(dataSet11.view_APM);

            dgvDetalleAutos.DataSource = dataSet11.view_APM;

        }

        private void Buscando()
        {
            string filtro = txtBuscar.Text.Trim()
       .Replace("'", "''");

            DataView vista = dataSet11.view_APM.DefaultView;

            if (string.IsNullOrWhiteSpace(filtro))
            {
                vista.RowFilter = "";
            }
            else
            {
                vista.RowFilter =
                    $"CONVERT(DNI, 'System.String') LIKE '%{filtro}%' OR " +
                    $"NOMBRES LIKE '%{filtro}%' OR " +
                    $"APELLIDOS LIKE '%{filtro}%' OR " +
                    $"CONVERT(ID_PLACA, 'System.String') LIKE '%{filtro}%' OR " +
                    $"MARCA LIKE '%{filtro}%' OR " +
                    $"MODELO LIKE '%{filtro}%'";
            }

            dgvDetalleAutos.DataSource = vista;

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Buscando();

        }
    }
}
