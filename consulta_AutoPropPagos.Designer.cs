namespace AppDataBase
{
    partial class consulta_AutoPropPagos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            button2 = new Button();
            button1 = new Button();
            comboBox1 = new ComboBox();
            txtBuscar = new TextBox();
            groupBox2 = new GroupBox();
            dgvDetalleAutos = new DataGridView();
            dNIDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            nOMBRESDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            aPELLIDOSDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tELEFONODataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            gENERODataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            iDPLACADataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mARCADataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mODELODataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            tOTALPDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            mULTADataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dataSet11 = new DataSet1();
            label1 = new Label();
            view_apmTableAdapter1 = new AppDataBase.DataSet1TableAdapters.view_APMTableAdapter();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleAutos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataSet11).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(txtBuscar);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            groupBox1.Location = new Point(12, 50);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(815, 103);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtros";
            // 
            // button2
            // 
            button2.Location = new Point(539, 74);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 3;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(708, 74);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Text = "Salir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(539, 24);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(244, 29);
            comboBox1.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBuscar.Location = new Point(16, 24);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(492, 29);
            txtBuscar.TabIndex = 0;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvDetalleAutos);
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            groupBox2.Location = new Point(12, 168);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(815, 332);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registros";
            // 
            // dgvDetalleAutos
            // 
            dgvDetalleAutos.AutoGenerateColumns = false;
            dgvDetalleAutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleAutos.Columns.AddRange(new DataGridViewColumn[] { dNIDataGridViewTextBoxColumn, nOMBRESDataGridViewTextBoxColumn, aPELLIDOSDataGridViewTextBoxColumn, tELEFONODataGridViewTextBoxColumn, gENERODataGridViewTextBoxColumn, iDPLACADataGridViewTextBoxColumn, mARCADataGridViewTextBoxColumn, mODELODataGridViewTextBoxColumn, tOTALPDataGridViewTextBoxColumn, mULTADataGridViewTextBoxColumn });
            dgvDetalleAutos.DataMember = "view_APM";
            dgvDetalleAutos.DataSource = dataSet11;
            dgvDetalleAutos.Location = new Point(6, 24);
            dgvDetalleAutos.Name = "dgvDetalleAutos";
            dgvDetalleAutos.Size = new Size(803, 294);
            dgvDetalleAutos.TabIndex = 0;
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
            // tELEFONODataGridViewTextBoxColumn
            // 
            tELEFONODataGridViewTextBoxColumn.DataPropertyName = "TELEFONO";
            tELEFONODataGridViewTextBoxColumn.HeaderText = "TELEFONO";
            tELEFONODataGridViewTextBoxColumn.Name = "tELEFONODataGridViewTextBoxColumn";
            // 
            // gENERODataGridViewTextBoxColumn
            // 
            gENERODataGridViewTextBoxColumn.DataPropertyName = "GENERO";
            gENERODataGridViewTextBoxColumn.HeaderText = "GENERO";
            gENERODataGridViewTextBoxColumn.Name = "gENERODataGridViewTextBoxColumn";
            // 
            // iDPLACADataGridViewTextBoxColumn
            // 
            iDPLACADataGridViewTextBoxColumn.DataPropertyName = "ID_PLACA";
            iDPLACADataGridViewTextBoxColumn.HeaderText = "ID_PLACA";
            iDPLACADataGridViewTextBoxColumn.Name = "iDPLACADataGridViewTextBoxColumn";
            // 
            // mARCADataGridViewTextBoxColumn
            // 
            mARCADataGridViewTextBoxColumn.DataPropertyName = "MARCA";
            mARCADataGridViewTextBoxColumn.HeaderText = "MARCA";
            mARCADataGridViewTextBoxColumn.Name = "mARCADataGridViewTextBoxColumn";
            // 
            // mODELODataGridViewTextBoxColumn
            // 
            mODELODataGridViewTextBoxColumn.DataPropertyName = "MODELO";
            mODELODataGridViewTextBoxColumn.HeaderText = "MODELO";
            mODELODataGridViewTextBoxColumn.Name = "mODELODataGridViewTextBoxColumn";
            // 
            // tOTALPDataGridViewTextBoxColumn
            // 
            tOTALPDataGridViewTextBoxColumn.DataPropertyName = "TOTAL_P";
            tOTALPDataGridViewTextBoxColumn.HeaderText = "TOTAL_P";
            tOTALPDataGridViewTextBoxColumn.Name = "tOTALPDataGridViewTextBoxColumn";
            // 
            // mULTADataGridViewTextBoxColumn
            // 
            mULTADataGridViewTextBoxColumn.DataPropertyName = "MULTA";
            mULTADataGridViewTextBoxColumn.HeaderText = "MULTA";
            mULTADataGridViewTextBoxColumn.Name = "mULTADataGridViewTextBoxColumn";
            // 
            // dataSet11
            // 
            dataSet11.DataSetName = "DataSet1";
            dataSet11.Namespace = "http://tempuri.org/DataSet1.xsd";
            dataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGoldenrod;
            label1.Location = new Point(65, 22);
            label1.Name = "label1";
            label1.Size = new Size(322, 25);
            label1.TabIndex = 2;
            label1.Text = "BUSCAR POR: Autos, Propietario ...";
            // 
            // view_apmTableAdapter1
            // 
            view_apmTableAdapter1.ClearBeforeFill = true;
            // 
            // consulta_AutoPropPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(842, 520);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "consulta_AutoPropPagos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Consulta 1";
            Load += consulta_AutoPropPagos_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalleAutos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataSet11).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button button2;
        private Button button1;
        private ComboBox comboBox1;
        private TextBox txtBuscar;
        private GroupBox groupBox2;
        private DataGridView dgvDetalleAutos;
        private Label label1;
        private DataSet1 dataSet11;
        private DataSet1TableAdapters.view_APMTableAdapter view_apmTableAdapter1;
        private DataGridViewTextBoxColumn dNIDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nOMBRESDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn aPELLIDOSDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tELEFONODataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn gENERODataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDPLACADataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mARCADataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mODELODataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tOTALPDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mULTADataGridViewTextBoxColumn;
    }
}