namespace AppDataBase
{
    partial class MDI_Home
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MDI_Home));
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            toolTip = new ToolTip(components);
            button1 = new Button();
            button2 = new Button();
            panel1 = new Panel();
            toolStrip1 = new ToolStrip();
            toolStripSeparator1 = new ToolStripSeparator();
            tsLblFecha = new ToolStripLabel();
            panel2 = new Panel();
            lblTotalVehiculosProp = new Label();
            label4 = new Label();
            label2 = new Label();
            lblTotalVehiculos = new Label();
            label3 = new Label();
            lblTotalPersonas = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            statusStrip.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new Point(200, 501);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(537, 22);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(39, 17);
            toolStripStatusLabel.Text = "Status";
            // 
            // button1
            // 
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(85, 69);
            button1.TabIndex = 0;
            button1.Text = "Salir(X)";
            button1.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(button1, "Salir de la Aplicación");
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(104, 3);
            button2.Name = "button2";
            button2.Size = new Size(85, 69);
            button2.TabIndex = 1;
            button2.TextAlign = ContentAlignment.BottomCenter;
            toolTip.SetToolTip(button2, "Agregar Personas");
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(0, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(1537, 75);
            panel1.TabIndex = 4;
            // 
            // toolStrip1
            // 
            toolStrip1.Location = new Point(200, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(537, 25);
            toolStrip1.TabIndex = 5;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 25);
            // 
            // tsLblFecha
            // 
            tsLblFecha.Name = "tsLblFecha";
            tsLblFecha.Size = new Size(67, 22);
            tsLblFecha.Text = "Fecha:Hora";
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(lblTotalVehiculosProp);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblTotalVehiculos);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(lblTotalPersonas);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 523);
            panel2.TabIndex = 7;
            // 
            // lblTotalVehiculosProp
            // 
            lblTotalVehiculosProp.AutoSize = true;
            lblTotalVehiculosProp.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVehiculosProp.ForeColor = Color.Blue;
            lblTotalVehiculosProp.Location = new Point(79, 313);
            lblTotalVehiculosProp.Name = "lblTotalVehiculosProp";
            lblTotalVehiculosProp.Size = new Size(110, 45);
            lblTotalVehiculosProp.TabIndex = 9;
            lblTotalVehiculosProp.Text = "label5";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 358);
            label4.Name = "label4";
            label4.Size = new Size(141, 15);
            label4.TabIndex = 10;
            label4.Text = "Vehiculos con Propietario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 279);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 9;
            label2.Text = "Autos Registradas";
            // 
            // lblTotalVehiculos
            // 
            lblTotalVehiculos.AutoSize = true;
            lblTotalVehiculos.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalVehiculos.ForeColor = Color.FromArgb(0, 192, 0);
            lblTotalVehiculos.Location = new Point(79, 234);
            lblTotalVehiculos.Name = "lblTotalVehiculos";
            lblTotalVehiculos.Size = new Size(110, 45);
            lblTotalVehiculos.TabIndex = 8;
            lblTotalVehiculos.Text = "label3";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 200);
            label3.Name = "label3";
            label3.Size = new Size(117, 15);
            label3.TabIndex = 8;
            label3.Text = "Personas Registradas";
            // 
            // lblTotalPersonas
            // 
            lblTotalPersonas.AutoSize = true;
            lblTotalPersonas.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPersonas.ForeColor = Color.FromArgb(255, 128, 0);
            lblTotalPersonas.Location = new Point(79, 155);
            lblTotalPersonas.Name = "lblTotalPersonas";
            lblTotalPersonas.Size = new Size(110, 45);
            lblTotalPersonas.TabIndex = 8;
            lblTotalPersonas.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(4, 106);
            label1.Name = "label1";
            label1.Size = new Size(185, 37);
            label1.TabIndex = 8;
            label1.Text = ":.Dashboard.:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 150);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(75, 47);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(13, 234);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(75, 47);
            pictureBox2.TabIndex = 11;
            pictureBox2.TabStop = false;
            // 
            // MDI_Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(737, 523);
            Controls.Add(toolStrip1);
            Controls.Add(panel1);
            Controls.Add(statusStrip);
            Controls.Add(panel2);
            IsMdiContainer = true;
            Margin = new Padding(4, 3, 4, 3);
            Name = "MDI_Home";
            Text = "MDI_Home";
            WindowState = FormWindowState.Maximized;
            Load += MDI_Home_Load;
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private Panel panel1;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripLabel tsLblFecha;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private Label label3;
        private Label lblTotalPersonas;
        private Label label1;
        private Label lblTotalVehiculos;
        private Label label2;
        private Label lblTotalVehiculosProp;
        private Label label4;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
    }
}



