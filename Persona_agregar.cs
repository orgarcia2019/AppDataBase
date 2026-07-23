using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using AppDataBase.DataSet1TableAdapters;

namespace AppDataBase
{
    public partial class Persona_agregar : Form
    {
        public Persona_agregar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();

        }

        private void Persona_agregar_Load(object sender, EventArgs e)
        {

        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(this.txtDNI.Text))
            {

                MessageBox.Show("Ingresar un DNI correcto", "Completar"
                    , MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.txtDNI.Focus();
                return false;

            }


            return true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                personasTableAdapter1.Connection.ConnectionString =
                    @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=ConectarDB;
              Integrated Security=True;
              Encrypt=False;";


                personasTableAdapter1.Insert(
                    Convert.ToInt32(this.txtDNI.Text),
                    this.txtNOMBRES.Text,
                    this.txtAPELLIDOS.Text,
                    this.dtpFechaNacimiento.Value.ToString("dd-MM-yyyy"),
                    cmbGenero.Text,
                    this.txtTELEFONO.Text
                );

                MessageBox.Show(
                    "Registro guardado correctamente.",
                    "PERSONAS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                //LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el registro.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            DialogResult = DialogResult.OK;
            this.Close();


        }
    }
}
