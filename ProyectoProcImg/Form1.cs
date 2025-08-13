using System;

namespace ProyectoProcImg
{
    public partial class Form1 : Form
    {
        //Campos
        private Button botonactual;
        private Form formActivo;

        public Form1()
        {
            InitializeComponent();
        }

        private Color SeleccionarColorBoton()
        {
            string color = "LimeGreen";
            return ColorTranslator.FromHtml(color);
        }

        private void ActivarBoton(object btnSender)
        {
            if (btnSender != null)
            {
                if (botonactual != (Button)btnSender)
                {
                    DeshabilitarBoton();
                    Color color = SeleccionarColorBoton();
                    botonactual = (Button)btnSender;
                    botonactual.BackColor = color;
                    botonactual.Font = new Font("Microsoft YaHei UI", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
                }
            }
        }

        private void DeshabilitarBoton()
        {
            foreach (Control boton in panelMenu.Controls)
            {
                if (boton.GetType() == typeof(Button))
                {
                    boton.BackColor = Color.DarkGreen;
                    boton.ForeColor = Color.FromArgb(255, 255, 255);
                    boton.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
                }
            }
        }

        private void AbrirFormHijo(Form FormHijo, object btnSender)
        {
            if (formActivo != null)
            {
                formActivo.Close();
            }
            ActivarBoton(btnSender);
            formActivo = FormHijo;
            FormHijo.TopLevel = false;
            FormHijo.FormBorderStyle = FormBorderStyle.None;
            FormHijo.Dock = DockStyle.Fill;
            this.panelMostrar.Controls.Add(FormHijo);
            this.panelMostrar.Tag = FormHijo;
            FormHijo.BringToFront();
            FormHijo.Show();
            labelTitulo.Text = FormHijo.Text;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(new Forms.Modo_Foto(), sender);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(new Forms.Modo_Video(), sender);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            AbrirFormHijo(new Forms.Modo_Cámara(), sender);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            ActivarBoton(sender);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            ActivarBoton(sender);
            Application.Exit();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panelMostrar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
