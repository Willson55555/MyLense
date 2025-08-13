namespace ProyectoProcImg.Forms
{
    partial class Modo_Cámara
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
            pictureBox1 = new PictureBox();
            comboBox1 = new ComboBox();
            label1 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(43, 91);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(727, 402);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.None;
            comboBox1.BackColor = Color.MediumSeaGreen;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.ForeColor = SystemColors.Menu;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(43, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(387, 28);
            comboBox1.TabIndex = 16;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(43, 13);
            label1.Name = "label1";
            label1.Size = new Size(189, 24);
            label1.TabIndex = 17;
            label1.Text = "Dispositivo de salida:";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = Color.Firebrick;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
            button1.ForeColor = Color.Snow;
            button1.Location = new Point(621, 40);
            button1.Name = "button1";
            button1.Size = new Size(149, 33);
            button1.TabIndex = 13;
            button1.Text = "Encender";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Modo_Cámara
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 26, 26);
            ClientSize = new Size(822, 533);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            MinimumSize = new Size(840, 580);
            Name = "Modo_Cámara";
            Text = "Cámara";
            FormClosing += Modo_Cámara_FormClosing;
            Load += Modo_Cámara_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pictureBox1;
        private ComboBox comboBox1;
        private Label label1;
        private Button button1;
    }
}