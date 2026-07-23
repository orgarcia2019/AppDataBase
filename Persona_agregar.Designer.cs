namespace AppDataBase
{
    partial class Persona_agregar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Persona_agregar));
            groupBox1 = new GroupBox();
            label2 = new Label();
            label1 = new Label();
            txtTELEFONO = new TextBox();
            cmbGenero = new ComboBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtAPELLIDOS = new TextBox();
            txtNOMBRES = new TextBox();
            txtDNI = new TextBox();
            groupBox2 = new GroupBox();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            dataSet11 = new DataSet1();
            personasTableAdapter1 = new AppDataBase.DataSet1TableAdapters.PERSONASTableAdapter();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataSet11).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtTELEFONO);
            groupBox1.Controls.Add(cmbGenero);
            groupBox1.Controls.Add(dtpFechaNacimiento);
            groupBox1.Controls.Add(txtAPELLIDOS);
            groupBox1.Controls.Add(txtNOMBRES);
            groupBox1.Controls.Add(txtDNI);
            groupBox1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(64, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(496, 309);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Agregar:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(190, 175);
            label2.Name = "label2";
            label2.Size = new Size(52, 17);
            label2.TabIndex = 7;
            label2.Text = "Género";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 174);
            label1.Name = "label1";
            label1.Size = new Size(116, 17);
            label1.TabIndex = 6;
            label1.Text = "Fecha Nacimiento";
            // 
            // txtTELEFONO
            // 
            txtTELEFONO.Location = new Point(16, 248);
            txtTELEFONO.Name = "txtTELEFONO";
            txtTELEFONO.PlaceholderText = "N. TELEFONO";
            txtTELEFONO.Size = new Size(141, 25);
            txtTELEFONO.TabIndex = 5;
            // 
            // cmbGenero
            // 
            cmbGenero.FormattingEnabled = true;
            cmbGenero.Items.AddRange(new object[] { "FEMENINO", "MASCULINO" });
            cmbGenero.Location = new Point(190, 197);
            cmbGenero.Name = "cmbGenero";
            cmbGenero.Size = new Size(156, 25);
            cmbGenero.TabIndex = 4;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            dtpFechaNacimiento.Location = new Point(16, 194);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(146, 25);
            dtpFechaNacimiento.TabIndex = 3;
            // 
            // txtAPELLIDOS
            // 
            txtAPELLIDOS.CharacterCasing = CharacterCasing.Upper;
            txtAPELLIDOS.Location = new Point(16, 124);
            txtAPELLIDOS.Name = "txtAPELLIDOS";
            txtAPELLIDOS.PlaceholderText = "APELLIDOS";
            txtAPELLIDOS.Size = new Size(330, 25);
            txtAPELLIDOS.TabIndex = 2;
            // 
            // txtNOMBRES
            // 
            txtNOMBRES.CharacterCasing = CharacterCasing.Upper;
            txtNOMBRES.Location = new Point(16, 82);
            txtNOMBRES.Name = "txtNOMBRES";
            txtNOMBRES.PlaceholderText = "NOMBRES";
            txtNOMBRES.Size = new Size(330, 25);
            txtNOMBRES.TabIndex = 1;
            // 
            // txtDNI
            // 
            txtDNI.Location = new Point(16, 41);
            txtDNI.MaxLength = 13;
            txtDNI.Name = "txtDNI";
            txtDNI.PlaceholderText = "DNI";
            txtDNI.Size = new Size(220, 25);
            txtDNI.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(64, 372);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(496, 96);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Acciones:";
            // 
            // button3
            // 
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(87, 19);
            button3.Name = "button3";
            button3.Size = new Size(70, 71);
            button3.TabIndex = 2;
            button3.Text = "Actualizar";
            button3.TextAlign = ContentAlignment.BottomCenter;
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(6, 19);
            button2.Name = "button2";
            button2.Size = new Size(64, 71);
            button2.TabIndex = 1;
            button2.Text = "Guardar";
            button2.TextAlign = ContentAlignment.BottomCenter;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(404, 17);
            button1.Name = "button1";
            button1.Size = new Size(75, 73);
            button1.TabIndex = 0;
            button1.Text = "<- Volver";
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataSet11
            // 
            dataSet11.DataSetName = "DataSet1";
            dataSet11.Namespace = "http://tempuri.org/DataSet1.xsd";
            dataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // personasTableAdapter1
            // 
            personasTableAdapter1.ClearBeforeFill = true;
            // 
            // Persona_agregar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(612, 480);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Persona_agregar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Persona agregar";
            Load += Persona_agregar_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataSet11).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox txtTELEFONO;
        private ComboBox cmbGenero;
        private DateTimePicker dtpFechaNacimiento;
        private TextBox txtAPELLIDOS;
        private TextBox txtNOMBRES;
        private TextBox txtDNI;
        private Label label2;
        private Label label1;
        private DataSet1 dataSet11;
        private DataSet1TableAdapters.PERSONASTableAdapter personasTableAdapter1;
    }
}