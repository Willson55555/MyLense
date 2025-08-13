namespace ProyectoProcImg.Forms
{
    partial class Modo_Foto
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
            comboBox1 = new ComboBox();
            label1 = new Label();
            button1 = new Button();
            panel1 = new Panel();
            button4 = new Button();
            button3 = new Button();
            panel2 = new Panel();
            button2 = new Button();
            button6 = new Button();
            button5 = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            trackBar1 = new TrackBar();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.None;
            comboBox1.BackColor = Color.MediumSeaGreen;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.ForeColor = SystemColors.Menu;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Filtro de inversión de colores", "Filtro de bordes", "Filtro de pixelado", "Filtro de saturación", "Filtro de reducción de ruido", "Filtro de desenfoque gaussiano", "Filtro de enfoque", "Filtro de brillo", "Filtro de desaturación selectiva", "Filtro infrarrojo" });
            comboBox1.Location = new Point(406, 202);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(162, 28);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(406, 168);
            label1.Name = "label1";
            label1.Size = new Size(74, 27);
            label1.TabIndex = 1;
            label1.Text = "Filtros";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.ForestGreen;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(426, 420);
            button1.Name = "button1";
            button1.Size = new Size(133, 65);
            button1.TabIndex = 2;
            button1.Text = "Aplicar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.AutoSize = true;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(975, 0);
            panel1.TabIndex = 4;
            // 
            // button4
            // 
            button4.Dock = DockStyle.Left;
            button4.Location = new Point(128, 0);
            button4.Name = "button4";
            button4.Size = new Size(141, 0);
            button4.TabIndex = 1;
            button4.Text = "Guardar Imagen";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Left;
            button3.Location = new Point(0, 0);
            button3.Name = "button3";
            button3.Size = new Size(128, 0);
            button3.TabIndex = 0;
            button3.Text = "Cargar Imagen";
            button3.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(29, 29, 29);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(975, 40);
            panel2.TabIndex = 5;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkGreen;
            button2.Dock = DockStyle.Left;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            button2.ForeColor = Color.Snow;
            button2.Location = new Point(186, 0);
            button2.Name = "button2";
            button2.Size = new Size(186, 38);
            button2.TabIndex = 3;
            button2.Text = "Histograma";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.DarkGreen;
            button6.Dock = DockStyle.Right;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            button6.ForeColor = Color.Snow;
            button6.Location = new Point(776, 0);
            button6.Name = "button6";
            button6.Size = new Size(197, 38);
            button6.TabIndex = 1;
            button6.Text = "Guardar Imagen";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkGreen;
            button5.Dock = DockStyle.Left;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            button5.ForeColor = Color.Snow;
            button5.Location = new Point(0, 0);
            button5.Name = "button5";
            button5.Size = new Size(186, 38);
            button5.TabIndex = 0;
            button5.Text = "Cargar Imagen";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(602, 168);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(330, 317);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Anchor = AnchorStyles.None;
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(42, 168);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(330, 317);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // trackBar1
            // 
            trackBar1.Anchor = AnchorStyles.None;
            trackBar1.Location = new Point(602, 520);
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(330, 56);
            trackBar1.TabIndex = 6;
            trackBar1.Value = 1;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(456, 520);
            label2.Name = "label2";
            label2.Size = new Size(155, 23);
            label2.TabIndex = 7;
            label2.Text = "Nivel de pixelado";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(938, 520);
            label3.Name = "label3";
            label3.Size = new Size(20, 23);
            label3.TabIndex = 8;
            label3.Text = "1";
            label3.Click += label3_Click;
            // 
            // Modo_Foto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(29, 29, 29);
            ClientSize = new Size(975, 631);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Controls.Add(trackBar1);
            Controls.Add(pictureBox1);
            Controls.Add(comboBox1);
            Controls.Add(panel2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(button1);
            MinimumSize = new Size(990, 500);
            Name = "Modo_Foto";
            Text = "Imagen";
            Load += Modo_Foto_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Label label1;
        private Button button1;
        private Panel panel1;
        private Button button4;
        private Button button3;
        private Panel panel2;
        private Button button5;
        private Button button6;
        private Button button2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private TrackBar trackBar1;
        private Label label2;
        private Label label3;
    }
}