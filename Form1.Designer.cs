namespace AppDataBase
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataSet11 = new DataSet1();
            dataGridView1 = new DataGridView();
            dNIDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nOMBRESDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            aPELLIDOSDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fECHANACDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gENERODataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tELEFONODataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pERSONASBindingSource = new BindingSource(components);
            personasTableAdapter1 = new AppDataBase.DataSet1TableAdapters.PERSONASTableAdapter();
            groupBox1 = new GroupBox();
            button3 = new Button();
            btn_Actualizar = new Button();
            button2 = new Button();
            groupBox2 = new GroupBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataSet11).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pERSONASBindingSource).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dataSet11
            // 
            dataSet11.DataSetName = "DataSet1";
            dataSet11.Namespace = "http://tempuri.org/DataSet1.xsd";
            dataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dNIDataGridViewTextBoxColumn, nOMBRESDataGridViewTextBoxColumn, aPELLIDOSDataGridViewTextBoxColumn, fECHANACDataGridViewTextBoxColumn, gENERODataGridViewTextBoxColumn, tELEFONODataGridViewTextBoxColumn });
            dataGridView1.DataSource = pERSONASBindingSource;
            dataGridView1.Location = new Point(6, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(779, 263);
            dataGridView1.TabIndex = 0;
            // 
            // dNIDataGridViewTextBoxColumn
            // 
            dNIDataGridViewTextBoxColumn.DataPropertyName = "DNI";
            dNIDataGridViewTextBoxColumn.HeaderText = "DNI";
            dNIDataGridViewTextBoxColumn.Name = "dNIDataGridViewTextBoxColumn";
            // 
            // nOMBRESDataGridViewTextBoxColumn
            // 
            nOMBRESDataGridViewTextBoxColumn.DataPropertyName = "NOMBRES";
            nOMBRESDataGridViewTextBoxColumn.HeaderText = "NOMBRES";
            nOMBRESDataGridViewTextBoxColumn.Name = "nOMBRESDataGridViewTextBoxColumn";
            // 
            // aPELLIDOSDataGridViewTextBoxColumn
            // 
            aPELLIDOSDataGridViewTextBoxColumn.DataPropertyName = "APELLIDOS";
            aPELLIDOSDataGridViewTextBoxColumn.HeaderText = "APELLIDOS";
            aPELLIDOSDataGridViewTextBoxColumn.Name = "aPELLIDOSDataGridViewTextBoxColumn";
            // 
            // fECHANACDataGridViewTextBoxColumn
            // 
            fECHANACDataGridViewTextBoxColumn.DataPropertyName = "FECHA_NAC";
            fECHANACDataGridViewTextBoxColumn.HeaderText = "FECHA_NAC";
            fECHANACDataGridViewTextBoxColumn.Name = "fECHANACDataGridViewTextBoxColumn";
            // 
            // gENERODataGridViewTextBoxColumn
            // 
            gENERODataGridViewTextBoxColumn.DataPropertyName = "GENERO";
            gENERODataGridViewTextBoxColumn.HeaderText = "GENERO";
            gENERODataGridViewTextBoxColumn.Name = "gENERODataGridViewTextBoxColumn";
            // 
            // tELEFONODataGridViewTextBoxColumn
            // 
            tELEFONODataGridViewTextBoxColumn.DataPropertyName = "TELEFONO";
            tELEFONODataGridViewTextBoxColumn.HeaderText = "TELEFONO";
            tELEFONODataGridViewTextBoxColumn.Name = "tELEFONODataGridViewTextBoxColumn";
            // 
            // pERSONASBindingSource
            // 
            pERSONASBindingSource.DataMember = "PERSONAS";
            pERSONASBindingSource.DataSource = typeof(DataSet1);
            // 
            // personasTableAdapter1
            // 
            personasTableAdapter1.ClearBeforeFill = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(btn_Actualizar);
            groupBox1.Controls.Add(button2);
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 63);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 62);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acciones:";
            // 
            // button3
            // 
            button3.Location = new Point(512, 22);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 7;
            button3.Text = "+ Nuevo";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btn_Actualizar
            // 
            btn_Actualizar.Location = new Point(603, 22);
            btn_Actualizar.Name = "btn_Actualizar";
            btn_Actualizar.Size = new Size(75, 23);
            btn_Actualizar.TabIndex = 6;
            btn_Actualizar.Text = "Actuailzar";
            btn_Actualizar.UseVisualStyleBackColor = true;
            btn_Actualizar.Click += btn_Actualizar_Click;
            // 
            // button2
            // 
            button2.Location = new Point(6, 22);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 5;
            button2.Text = "Volver";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(12, 131);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(776, 299);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registros:";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(192, 192, 0);
            label1.Location = new Point(18, 35);
            label1.Name = "label1";
            label1.Size = new Size(283, 25);
            label1.TabIndex = 3;
            label1.Text = "TEST Conectar a Base de Datos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(805, 440);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Conexion DB";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataSet11).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pERSONASBindingSource).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataSet1 dataSet11;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn dNIDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nOMBRESDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn aPELLIDOSDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fECHANACDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn gENERODataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tELEFONODataGridViewTextBoxColumn;
        private BindingSource pERSONASBindingSource;
        private DataSet1TableAdapters.PERSONASTableAdapter personasTableAdapter1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private Button button2;
        private Button button1;
        private Button btn_Actualizar;
        private Button button3;
    }
}
