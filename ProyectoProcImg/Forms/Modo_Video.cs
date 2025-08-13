using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ProyectoProcImg.Forms
{
    public partial class Modo_Video : Form
    {
        private string videoFilePath;
        private string outputFileName;

        public Modo_Video()
        {
            InitializeComponent();
        }

        private void Modo_Video_Load(object sender, EventArgs e)
        {
            label2.Visible = false;
            trackBar1.Visible = false;
            label3.Visible = false;
        }

        private void axWindowsMediaPlayer2_Enter(object sender, EventArgs e)
        {

        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        //CARGAR VIDEO
        private void button5_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de video (*.mp4; *.avi; *.wmv; *.mov)|*.mp4; *.avi; *.wmv; *.mov|Todos los archivos (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                videoFilePath = openFileDialog.FileName;
                axWindowsMediaPlayer1.URL = videoFilePath;
            }
        }

        //BOTON APLICAR FILTROS
        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(videoFilePath))
            {
                VideoCapture capture = new VideoCapture(videoFilePath);
                string outputFileName = $"output_{DateTime.Now:yyyyMMddHHmmss}.avi"; // Generar un nombre único con timestamp
                VideoWriter writer = new VideoWriter(outputFileName, FourCC.XVID, capture.Fps, new OpenCvSharp.Size(capture.FrameWidth, capture.FrameHeight));

                bool continueReading = true; // Bandera para controlar si se debe seguir leyendo cuadros del video

                FiltrosVideo Filtros = new FiltrosVideo();
                while (continueReading)
                {
                    Mat frame = new Mat();
                    capture.Read(frame);

                    if (frame.Empty())
                        break;

                    // Aplica el filtro seleccionado
                    switch (comboBox1.SelectedIndex)
                    {
                        // Filtro de inversión de colores
                        case 0:
                            Filtros.InvertirColores(frame);
                            break;
                        // Filtro de inversión de colores
                        case 1:
                            frame = FiltrosVideo.DetectarBordes(frame);
                            break;
                        case 2: // Filtro de pixelado
                            frame = FiltrosVideo.Pixelar(frame, trackBar1.Value);
                            break;
                        case 3: // Filtro de saturacion
                            int factorSaturacion = trackBar1.Value; // Obtener el valor del trackbar
                            frame = FiltrosVideo.AplicarSaturacion(frame, factorSaturacion);
                            break;
                        case 4: // Filtro de reduccion de ruido
                            frame = FiltrosVideo.ReduccionRuido(frame, trackBar1.Value);
                            break;
                        case 5: // Filtro de desenfoque gaussiano
                            double valor = (double)trackBar1.Value / 100;
                            frame = FiltrosVideo.DesenfoqueGaussiano(frame, valor);
                            break;
                        case 6: // Filtro de enfoque
                            double intensidad = (double)trackBar1.Value / 100.0;
                            frame = FiltrosVideo.Enfoque(frame, intensidad);
                            break;
                        case 7: // Filtro de brillo
                            frame = FiltrosVideo.AplicarBrillo(frame, trackBar1.Value);
                            break;
                        case 8: // Filtro de desaturacion selectiva
                            int colorTrackBar = trackBar1.Value;
                            FiltrosVideo.ColoresConservados colorSeleccionado;

                            switch (colorTrackBar)
                            {
                                case 1:
                                    colorSeleccionado = FiltrosVideo.ColoresConservados.Rojo;
                                    break;
                                case 2:
                                    colorSeleccionado = FiltrosVideo.ColoresConservados.Verde;
                                    break;
                                case 3:
                                    colorSeleccionado = FiltrosVideo.ColoresConservados.Azul;
                                    break;
                                default:
                                    colorSeleccionado = FiltrosVideo.ColoresConservados.Rojo; // Por defecto, selecciona el rojo
                                    break;
                            }
                            frame = FiltrosVideo.AplicarDesaturacionSelectiva(frame, colorSeleccionado);
                            break;
                        case 9: // Filtro infrarrojo
                            frame = FiltrosVideo.AplicarFiltroInfrarrojo(frame);
                            break;
                        // Agrega más casos para los demás filtros
                        default:
                            MessageBox.Show("No se ha seleccionado ningún filtro");
                            continueReading = false; // Cambia la bandera para salir del bucle
                            break;
                    }

                    writer.Write(frame);

                    Cv2.WaitKey(1);
                }

                capture.Release();
                writer.Release();

                if (continueReading)
                {
                    // Combinar video resultante con audio original usando FFmpeg
                    string ResultadoNombre = $"{outputFileName}_final.avi";
                    string command = $"-i {outputFileName} -i \"{videoFilePath}\" -c:v copy -c:a copy {ResultadoNombre}";
                    ProcessStartInfo ffmpegProcess = new ProcessStartInfo
                    {
                        FileName = @"C:\ffmpeg-2024-05-02-git-71669f2ad5-full_build\bin\ffmpeg.exe", // Asegúrate de tener ffmpeg instalado y en la variable de entorno PATH
                        Arguments = command,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    // Iniciar el proceso FFmpeg en segundo plano
                    Task.Run(() =>
                    {
                        using (var ffmpeg = Process.Start(ffmpegProcess))
                        {
                            ffmpeg.WaitForExit(); // Esperar a que FFmpeg termine de combinar el audio y el video
                        }
                    });

                    axWindowsMediaPlayer2.URL = ResultadoNombre; // Mostrar el video resultante en el WindowsMediaPlayer2
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un video antes de aplicar los filtros.");
            }
        }

        private void trackBar1_Scroll_1(object sender, EventArgs e)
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
        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 2: // Filtro de pixelado
                    label2.Text = "Nivel de pixelado";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(523, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 20;
                    trackBar1.Value = 10;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 3: // Filtro de saturacion
                    label2.Text = "Nivel de saturacion";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(512, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 100;
                    trackBar1.Value = 50;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 4: // Filtro de reduccion de ruido
                    label2.Text = "Tamaño de la máscara";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(488, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 100;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 5: // Filtro de desenfoque gaussiano
                    label2.Text = "Tamaño de la máscara";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(488, 520);
                    trackBar1.TickFrequency = 10;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 1000;
                    trackBar1.Value = 500;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 6: // Filtro de enfoque
                    label2.Text = "Intensidad";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(583, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 100;
                    trackBar1.Value = 1;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 7: // Filtro de brillo
                    label2.Text = "Nivel de brillo";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(550, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 100;
                    trackBar1.Value = 5;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                case 8: // Filtro de desaturacion selectiva
                    label2.Text = "Color";
                    label2.Visible = true;
                    label2.Location = new System.Drawing.Point(623, 520);
                    trackBar1.TickFrequency = 1;
                    trackBar1.Minimum = 1;
                    trackBar1.Maximum = 3;
                    trackBar1.Visible = true;
                    label3.Visible = true;
                    break;
                default:
                    label2.Visible = false;
                    trackBar1.Visible = false;
                    label3.Visible = false;
                    break;
            }
        }

        //GUARDAR VIDEO
        private void button6_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(axWindowsMediaPlayer2.URL)) // Guarda el video solo si hay un video cargado en el WindowsMediaPlayer2
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Archivos de video (*.avi)|*.avi";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string outputPath = saveFileDialog.FileName;
                    // Guarda el video actual en la ruta especificada
                    axWindowsMediaPlayer2.Ctlcontrols.stop(); // Detiene la reproducción antes de copiar el archivo
                    File.Copy(axWindowsMediaPlayer2.URL, outputPath, true);
                    MessageBox.Show("Video guardado correctamente en: " + outputPath);
                }
            }
            else
            {
                MessageBox.Show("No hay un video para guardar.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
