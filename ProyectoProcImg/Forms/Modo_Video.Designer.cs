namespace ProyectoProcImg.Forms
{
    partial class Modo_Video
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Modo_Video));
            button5 = new Button();
            panel2 = new Panel();
            button2 = new Button();
            button6 = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            button1 = new Button();
            axWindowsMediaPlayer2 = new AxWMPLib.AxWindowsMediaPlayer();
            axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            label2 = new Label();
            label3 = new Label();
            trackBar1 = new TrackBar();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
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
            button5.Text = "Cargar Video";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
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
            panel2.TabIndex = 9;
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
            button2.TabIndex = 4;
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
            button6.Text = "Guardar Video";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.None;
            comboBox1.BackColor = Color.MediumSeaGreen;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.ForeColor = SystemColors.Menu;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Filtro de inversión de colores", "Filtro de bordes", "Filtro de pixelado", "Filtro de saturación", "Filtro de reducción de ruido", "Filtro de desenfoque gaussiano", "Filtro de enfoque", "Filtro de brillo", "Filtro de desaturación selectiva", "Filtro infrarrojo" });
            comboBox1.Location = new Point(409, 202);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(162, 28);
            comboBox1.TabIndex = 6;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(409, 168);
            label1.Name = "label1";
            label1.Size = new Size(74, 27);
            label1.TabIndex = 7;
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
            button1.Location = new Point(429, 420);
            button1.Name = "button1";
            button1.Size = new Size(133, 65);
            button1.TabIndex = 8;
            button1.Text = "Aplicar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // axWindowsMediaPlayer2
            // 
            axWindowsMediaPlayer2.Anchor = AnchorStyles.None;
            axWindowsMediaPlayer2.Enabled = true;
            axWindowsMediaPlayer2.Location = new Point(605, 183);
            axWindowsMediaPlayer2.Name = "axWindowsMediaPlayer2";
            axWindowsMediaPlayer2.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer2.OcxState");
            axWindowsMediaPlayer2.Size = new Size(326, 317);
            axWindowsMediaPlayer2.TabIndex = 11;
            // 
            // axWindowsMediaPlayer1
            // 
            axWindowsMediaPlayer1.Anchor = AnchorStyles.None;
            axWindowsMediaPlayer1.Enabled = true;
            axWindowsMediaPlayer1.Location = new Point(43, 183);
            axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            axWindowsMediaPlayer1.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer1.OcxState");
            axWindowsMediaPlayer1.Size = new Size(326, 317);
            axWindowsMediaPlayer1.TabIndex = 10;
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
            label2.TabIndex = 13;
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
            label3.TabIndex = 14;
            label3.Text = "1";
            // 
            // trackBar1
            // 
            trackBar1.Anchor = AnchorStyles.None;
            trackBar1.Location = new Point(602, 520);
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(330, 56);
            trackBar1.TabIndex = 12;
            trackBar1.Value = 1;
            trackBar1.Scroll += trackBar1_Scroll_1;
            // 
            // Modo_Video
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 26);
            ClientSize = new Size(975, 631);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(trackBar1);
            Controls.Add(axWindowsMediaPlayer2);
            Controls.Add(axWindowsMediaPlayer1);
            Controls.Add(panel2);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            MinimumSize = new Size(960, 500);
            Name = "Modo_Video";
            Text = "Video";
            Load += Modo_Video_Load;
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer2).EndInit();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button5;
        private Panel panel2;
        private Button button6;
        private ComboBox comboBox1;
        private Label label1;
        private Button button1;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer2;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private Button button2;
        private Label label2;
        private Label label3;
        private TrackBar trackBar1;
    }
}