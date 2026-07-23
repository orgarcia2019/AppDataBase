using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AppDataBase
{
    public partial class MDI_Home : Form
    {
        private int childFormNumber = 0;

        public MDI_Home()
        {
            InitializeComponent();


        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void MDI_Home_Load(object sender, EventArgs e)
        {
            this.tsLblFecha.Text = DateTime.Now.ToString();
            //this.toolStripLabel1.Text = "Usuario-Clase";

            CargarDashboard();

        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form1 frm = new Form1();
            frm.MdiParent = this;
            frm.Show();

        }

        private void CargarDashboard()
        {
            string cadena =
                @"Data Source=(localdb)\MSSQLLocalDB;
          Initial Catalog=ConectarDB;
          Integrated Security=True;
          Encrypt=False;";

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                cn.Open();

                // Total de personas
                string sqlPersonas = "SELECT COUNT(*) FROM dbo.PERSONAS";

                using (SqlCommand cmdPersonas = new SqlCommand(sqlPersonas, cn))
                {
                    int totalPersonas = Convert.ToInt32(cmdPersonas.ExecuteScalar());
                    lblTotalPersonas.Text = totalPersonas.ToString();
                }

                // Total de vehículos
                string sqlVehiculos = "SELECT COUNT(*) FROM dbo.AUTO";

                using (SqlCommand cmdVehiculos = new SqlCommand(sqlVehiculos, cn))
                {
                    int totalVehiculos = Convert.ToInt32(cmdVehiculos.ExecuteScalar());
                    lblTotalVehiculos.Text = totalVehiculos.ToString();
                }

                // Total de propietarios con vehículo
                string sqlVehiculosProp =
                      @"SELECT COUNT(DISTINCT DNI_PROPIETARIO)
                        FROM dbo.AUTO";

                using (SqlCommand cmdVehiculosProp = new SqlCommand(sqlVehiculosProp, cn))
                {
                    int totalVehiculos = Convert.ToInt32(cmdVehiculosProp.ExecuteScalar());

                    lblTotalVehiculosProp.Text = totalVehiculos.ToString();
                }


            }
        }

    }
}
