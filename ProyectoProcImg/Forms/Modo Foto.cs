using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms.DataVisualization.Charting;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoProcImg.Forms
{
    public partial class Modo_Foto : Form
    {
        private Bitmap imagenOriginal;

        public Modo_Foto()
        {
            InitializeComponent();
        }

        private void Modo_Foto_Load(object sender, EventArgs e)
        {
            label2.Visible = false;
            trackBar1.Visible = false;
            label3.Visible = false;
        }

        private void Modo_Foto_Load_1(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        //ABRIR IMAGEN
        private void button5_Click(object sender, EventArgs e)
        {
            // Crea un OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Establece los filtros de archivo permitidos (opcional)
            openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png";

            // Muestra el cuadro de diálogo para abrir archivos
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Obtiene la ruta de la imagen seleccionada
                    string rutaImagen = openFileDialog.FileName;

                    // Carga la imagen como un objeto Bitmap
                    imagenOriginal = new Bitmap(rutaImagen);
                    //imagenOriginal = Image.FromFile(rutaImagen);

                    // Carga la imagen en el PictureBox
                    //pictureBox2.Image = Image.FromFile(rutaImagen);
                    pictureBox2.Image = imagenOriginal;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al abrir la imagen: " + ex.Message);
                }
            }
        }

        //BOTON APLICAR
        private void button1_Click(object sender, EventArgs e)
        {
            if (imagenOriginal != null)
            {
                Filtros Filtros = new Filtros();
                // Aplica el filtro seleccionado
                switch (comboBox1.SelectedIndex)
                {
                    case 0: // Filtro de inversión de colores
                        pictureBox1.Image = Filtros.InvertirColores(imagenOriginal);
                        break;
                    case 1: // Filtro de bordes
                        pictureBox1.Image = Filtros.DetectarBordes(imagenOriginal);
                        break;
                    case 2: // Filtro de pixelado
                        pictureBox1.Image = Filtros.Pixelar(imagenOriginal, trackBar1.Value);
                        break;
                    case 3: // Filtro de saturacion
                        float factorSaturacion = (float)trackBar1.Value / 50.0f; // Suponiendo que usas un TrackBar para ajustar la saturación
                        pictureBox1.Image = Filtros.AplicarSaturacion(imagenOriginal, factorSaturacion);
                        break;
                    case 4: // Filtro de reduccion de ruido
                        pictureBox1.Image = Filtros.ReduccionRuido(imagenOriginal, trackBar1.Value);
                        break;
                    case 5: // Filtro de desenfoque gaussiano
                        double valor = (double)trackBar1.Value / 100;
                        pictureBox1.Image = Filtros.DesenfoqueGaussiano(imagenOriginal, valor);
                        break;
                    case 6: // Filtro de enfoque
                        double intensidad = (double)trackBar1.Value / 100;
                        pictureBox1.Image = Filtros.Enfoque(imagenOriginal, intensidad);
                        break;
                    case 7: // Filtro de brillo
                        pictureBox1.Image = Filtros.Enfoque(imagenOriginal, trackBar1.Value);
                        break;
                    case 8: // Filtro de desaturacion selectiva
                        int colorTrackBar = trackBar1.Value;
                        Filtros.ColoresConservados colorSeleccionado = Filtros.ColoresConservados.Azul;

                        switch (colorTrackBar)
                        {
                            case 1:
                                colorSeleccionado = Filtros.ColoresConservados.Rojo;
                                break;
                            case 2:
                                colorSeleccionado = Filtros.ColoresConservados.Verde;
                                break;
                            case 3:
                                colorSeleccionado = Filtros.ColoresConservados.Azul;
                                break;
                        }

                        pictureBox1.Image = Filtros.DesaturacionSelectiva(imagenOriginal, colorSeleccionado);
                        break;
                    case 9: // Filtro infrarrojo
                        pictureBox1.Image = Filtros.AplicarFiltroInfrarrojo(imagenOriginal);
                        break;
                    // Agrega más casos para los demás filtros
                    default:
                        MessageBox.Show("No se ha seleccionado ningun filtro");
                        break;
                }
            }
            else
            {
                MessageBox.Show("No se ha cargado ninguna imagen.");
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 5:
                    double valor = (double)trackBar1.Value / 100;
                    label3.Text = valor.ToString();
                    break;
                case 6:
                    double intensidad = (double)trackBar1.Value / 100;
                    label3.Text = intensidad.ToString();
                    break;
                case 8:
                    int colorTrackBar = trackBar1.Value;

                    switch (colorTrackBar)
                    {
                        case 1:
                            label3.Text = "Rojo";
                            break;
                        case 2:
                            label3.Text = "Verde";
                            break;
                        case 3:
                            label3.Text = "Azul";
                            break;
                    }
                    break;
                default:
                    label3.Text = trackBar1.Value.ToString();
                    break;
            }
        }

        //CAMBIAR TRACKBAR
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 2: // Filtro de pixelado
                    label2.Text = "Nivel de pixelado";
                    label2.Visible = true;
                    label2.Location = new Point(523, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 10;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 3: // Filtro de saturacion
                    label2.Text = "Nivel de saturacion";
                    label2.Visible = true;
                    label2.Location = new Point(512, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 100;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 4: // Filtro de reduccion de ruido
                    label2.Text = "Tamaño de la máscara";
                    label2.Visible = true;
                    label2.Location = new Point(488, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 20;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 5: // Filtro de desenfoque gaussiano
                    label2.Text = "Tamaño de la máscara";
                    label2.Visible = true;
                    label2.Location = new Point(488, 520);
                    trackBar1.TickFrequency = 10;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 2000;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 6: // Filtro de enfoque
                    label2.Text = "Intensidad";
                    label2.Visible = true;
                    label2.Location = new Point(583, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 200;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 7: // Filtro de brillo
                    label2.Text = "Nivel de brillo";
                    label2.Visible = true;
                    label2.Location = new Point(550, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 10;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 8: // Filtro de desaturacion selectiva
                    label2.Text = "Color";
                    label2.Visible = true;
                    label2.Location = new Point(623, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 3;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                //case 9: // Filtro infrarrojo
                //    label2.Text = "Color";
                //    label2.Visible = true;
                //    label2.Location = new Point(623, 520);
                //    trackBar1.TickFrequency = 1;
                //    trackBar1.Minimum = 1;
                //    trackBar1.Maximum = 3;
                //    trackBar1.Visible = true;
                //    label3.Visible = true;
                //    break;
                default:
                    label2.Visible = false;
                    trackBar1.Visible = false;
                    label3.Visible = false;
                    break;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        //GUARDAR IMAGEN
        private void button6_Click(object sender, EventArgs e)
        {
            // Verificar si hay una imagen en el PictureBox2
            if (pictureBox1.Image != null)
            {
                // Mostrar un cuadro de diálogo para que el usuario seleccione la ubicación y el nombre del archivo
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Archivos de imagen (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";
                saveFileDialog.Title = "Guardar imagen";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Obtener la ruta de archivo seleccionada por el usuario
                    string rutaArchivo = saveFileDialog.FileName;

                    // Obtener el formato de imagen basado en la extensión del archivo
                    ImageFormat formatoImagen = ImageFormat.Jpeg; // Predeterminado JPEG
                    string extension = Path.GetExtension(rutaArchivo);
                    switch (extension.ToLower())
                    {
                        case ".png":
                            formatoImagen = ImageFormat.Png;
                            break;
                        case ".bmp":
                            formatoImagen = ImageFormat.Bmp;
                            break;
                            // Agrega más casos si lo deseas para otros formatos de imagen
                    }

                    // Guardar la imagen en el formato seleccionado
                    pictureBox1.Image.Save(rutaArchivo, formatoImagen);
                }
            }
            else
            {
                MessageBox.Show("No hay ninguna imagen para guardar en el PictureBox2.", "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //GENERAR HISTOGRAMA
        private void button2_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                // Generar los histogramas de cada canal de color
                var (histogramaR, histogramaG, histogramaB) = CalcularHistograma((Bitmap)pictureBox1.Image);

                // Mostrar la ventana hija con los histogramas
                Histograma ventanaHija = new Histograma(histogramaR, histogramaG, histogramaB);
                ventanaHija.ShowDialog();
            }
            else
            {
                MessageBox.Show("No hay ninguna imagen de la cual generar el histograma.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static (int[] histogramaR, int[] histogramaG, int[] histogramaB) CalcularHistograma(Bitmap imagen)
        {
            int[] histogramaR = new int[256]; // Histograma para el canal rojo
            int[] histogramaG = new int[256]; // Histograma para el canal verde
            int[] histogramaB = new int[256]; // Histograma para el canal azul

            // Iterar sobre todos los píxeles de la imagen y contar las ocurrencias de cada nivel de intensidad
            for (int x = 0; x < imagen.Width; x++)
            {
                for (int y = 0; y < imagen.Height; y++)
                {
                    Color color = imagen.GetPixel(x, y);
                    histogramaR[color.R]++;
                    histogramaG[color.G]++;
                    histogramaB[color.B]++;
                }
            }

            return (histogramaR, histogramaG, histogramaB);
        }
        //private void button2_Click(object sender, EventArgs e)
        //{
        //    if (pictureBox1.Image != null)
        //    {
        //        //Chart histogramaChart = GenerarHistograma((Bitmap)pictureBox1.Image);
        //        // Generar el histograma
        //        int[] histograma = CalcularHistograma((Bitmap)pictureBox1.Image);
        //        //histogramaChart.Dock = DockStyle.Fill;

        //        Histograma ventanaHija = new Histograma();

        //        // Mostrar la ventana hija
        //        ventanaHija.ShowDialog();
        //        //ventanaHija.Controls.Add(histogramaChart);

        //    }
        //    else
        //    {
        //        MessageBox.Show("No hay ninguna imagen de la cual generar el histograma.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //public static Chart GenerarHistograma(Bitmap imagen)
        //{
        //    // Crear un nuevo gráfico de barras
        //    Chart histogramaChart = new Chart();
        //    histogramaChart.Size = new Size(300, 200);
        //    histogramaChart.BackColor = Color.Transparent;

        //    // Crear un área de gráfico y agregarla al gráfico
        //    ChartArea chartArea = new ChartArea();
        //    histogramaChart.ChartAreas.Add(chartArea);

        //    // Crear una serie de datos para el histograma
        //    Series serie = new Series();
        //    serie.ChartType = SeriesChartType.Column;
        //    histogramaChart.Series.Add(serie);

        //    // Crear un histograma de la imagen
        //    int[] histograma = CalcularHistograma(imagen);

        //    // Agregar datos al histograma
        //    for (int i = 0; i < histograma.Length; i++)
        //    {
        //        serie.Points.AddXY(i, histograma[i]);
        //    }

        //    return histogramaChart;
        //}

        //private static int[] CalcularHistograma(Bitmap imagen)
        //{
        //    int[] histograma = new int[256]; // Histograma de 256 valores (0 a 255)

        //    // Iterar sobre todos los píxeles de la imagen y contar las ocurrencias de cada nivel de intensidad
        //    for (int x = 0; x < imagen.Width; x++)
        //    {
        //        for (int y = 0; y < imagen.Height; y++)
        //        {
        //            Color color = imagen.GetPixel(x, y);
        //            int gris = (color.R + color.G + color.B) / 3; // Convertir a escala de grises

        //            histograma[gris]++;
        //        }
        //    }

        //    return histograma;
        //}
    }
}
