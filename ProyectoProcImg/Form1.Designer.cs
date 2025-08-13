namespace ProyectoProcImg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panelMenu = new Panel();
            button5 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panelLogo = new Panel();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            panel_Inicio = new Panel();
            labelTitulo = new Label();
            panelMostrar = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel_Inicio.SuspendLayout();
            panelMostrar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.DarkGreen;
            panelMenu.Controls.Add(button5);
            panelMenu.Controls.Add(button3);
            panelMenu.Controls.Add(button2);
            panelMenu.Controls.Add(button1);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(269, 753);
            panelMenu.TabIndex = 0;
            // 
            // button5
            // 
            button5.BackColor = Color.DarkGreen;
            button5.Dock = DockStyle.Top;
            button5.FlatAppearance.BorderColor = Color.Snow;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.Snow;
            button5.Location = new Point(0, 305);
            button5.Name = "button5";
            button5.Size = new Size(269, 60);
            button5.TabIndex = 5;
            button5.Text = "Salir";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.FlatAppearance.BorderColor = Color.Snow;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Snow;
            button3.Location = new Point(0, 245);
            button3.Name = "button3";
            button3.Size = new Size(269, 60);
            button3.TabIndex = 3;
            button3.Text = "Cámara";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Dock = DockStyle.Top;
            button2.FlatAppearance.BorderColor = Color.Snow;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Snow;
            button2.Location = new Point(0, 185);
            button2.Name = "button2";
            button2.Size = new Size(269, 60);
            button2.TabIndex = 2;
            button2.Text = "Videos";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Dock = DockStyle.Top;
            button1.FlatAppearance.BorderColor = Color.Snow;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(0, 125);
            button1.Name = "button1";
            button1.Size = new Size(269, 60);
            button1.TabIndex = 1;
            button1.Text = "Imagenes";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.Green;
            panelLogo.Controls.Add(label3);
            panelLogo.Controls.Add(pictureBox2);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(269, 125);
            panelLogo.TabIndex = 0;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Snow;
            label3.Location = new Point(113, 44);
            label3.Name = "label3";
            label3.Size = new Size(141, 37);
            label3.TabIndex = 1;
            label3.Text = "MyLense";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(23, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(106, 116);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // panel_Inicio
            // 
            panel_Inicio.BackColor = Color.ForestGreen;
            panel_Inicio.Controls.Add(labelTitulo);
            panel_Inicio.Dock = DockStyle.Top;
            panel_Inicio.Location = new Point(269, 0);
            panel_Inicio.Name = "panel_Inicio";
            panel_Inicio.Size = new Size(1113, 125);
            panel_Inicio.TabIndex = 1;
            // 
            // labelTitulo
            // 
            labelTitulo.AutoSize = true;
            labelTitulo.Font = new Font("Microsoft YaHei UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitulo.ForeColor = Color.Snow;
            labelTitulo.Location = new Point(509, 44);
            labelTitulo.Name = "labelTitulo";
            labelTitulo.Size = new Size(92, 37);
            labelTitulo.TabIndex = 1;
            labelTitulo.Text = "Inicio";
            // 
            // panelMostrar
            // 
            panelMostrar.BackColor = Color.FromArgb(29, 29, 29);
            panelMostrar.Controls.Add(label1);
            panelMostrar.Controls.Add(pictureBox1);
            panelMostrar.Dock = DockStyle.Fill;
            panelMostrar.Location = new Point(269, 125);
            panelMostrar.Name = "panelMostrar";
            panelMostrar.Size = new Size(1113, 628);
            panelMostrar.TabIndex = 2;
            panelMostrar.Paint += panelMostrar_Paint;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Bold);
            label1.ForeColor = Color.LawnGreen;
            label1.Location = new Point(467, 555);
            label1.Name = "label1";
            label1.Size = new Size(200, 52);
            label1.TabIndex = 3;
            label1.Text = "MyLense";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(29, 29, 29);
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1113, 628);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(29, 29, 29);
            ClientSize = new Size(1382, 753);
            Controls.Add(panelMostrar);
            Controls.Add(panel_Inicio);
            Controls.Add(panelMenu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1400, 800);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MyLense";
            Load += Form1_Load;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel_Inicio.ResumeLayout(false);
            panel_Inicio.PerformLayout();
            panelMostrar.ResumeLayout(false);
            panelMostrar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Panel panelLogo;
        private Button button1;
        private Button button5;
        private Button button3;
        private Button button2;
        private Panel panel_Inicio;
        private Label label3;
        private Label labelTitulo;
        private Panel panelMostrar;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label1;
    }
}
