namespace AppDataBase
{
    partial class Autos_agregar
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
            autoTableAdapter1 = new AppDataBase.DataSet1TableAdapters.AUTOTableAdapter();
            dataSet11 = new DataSet1();
            groupBox1 = new GroupBox();
            btnSalir = new Button();
            btnGuardar = new Button();
            groupBox2 = new GroupBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            cmbPropietario = new ComboBox();
            textBox3 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataSet11).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // autoTableAdapter1
            // 
            autoTableAdapter1.ClearBeforeFill = true;
            // 
            // dataSet11
            // 
            dataSet11.DataSetName = "DataSet1";
            dataSet11.Namespace = "http://tempuri.org/DataSet1.xsd";
            dataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSalir);
            groupBox1.Controls.Add(btnGuardar);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(62, 330);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(451, 87);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acciones:";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(360, 22);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir (x)";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(15, 22);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(textBox3);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(textBox1);
            groupBox2.Controls.Add(cmbPropietario);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox2.Location = new Point(62, 70);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(451, 254);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Agregar...";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(26, 98);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "MODELO";
            textBox2.Size = new Size(225, 23);
            textBox2.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(26, 46);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "MARCA";
            textBox1.Size = new Size(225, 23);
            textBox1.TabIndex = 1;
            // 
            // cmbPropietario
            // 
            cmbPropietario.FormattingEnabled = true;
            cmbPropietario.Location = new Point(26, 214);
            cmbPropietario.Name = "cmbPropietario";
            cmbPropietario.Size = new Size(409, 23);
            cmbPropietario.TabIndex = 0;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(26, 185);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(259, 23);
            textBox3.TabIndex = 3;
            // 
            // Autos_agregar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(602, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Autos_agregar";
            Text = "Autos_agregar";
            Load += Autos_agregar_Load;
            ((System.ComponentModel.ISupportInitialize)dataSet11).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataSet1TableAdapters.AUTOTableAdapter autoTableAdapter1;
        private DataSet1 dataSet11;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox cmbPropietario;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnGuardar;
        private Button btnSalir;
        private TextBox textBox3;
    }
}