using OpenCvSharp;
using OpenCvSharp.Extensions;
using AForge.Video;
using AForge.Video.DirectShow;
//using Emgu.CV;
//using Emgu.CV.CvEnum;
//using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoProcImg.Forms
{
    public partial class Modo_Cámara : Form
    {
        private string path = @"C:\\Users\\eddy0\\OneDrive\\Escritorio\\UNI\\10° SEMESTRE\\Procesamiento de imagenes\\ProyectoProcImg\\ProyectoProcImg\\Forms\";
        private bool HayDispositivos;
        private FilterInfoCollection MisDispositivos;
        private VideoCaptureDevice MiWebCam;

        private VideoCapture capture;
        private CascadeClassifier detectorRostros;

        struct FaceTrackingInfo
        {
            public int FaceId; // Identificador único de la cara
            public Rect FaceRegion; // Región de la cara en el fotograma
                                    // Otros datos de seguimiento que desees almacenar
        }

        // Lista para almacenar las caras detectadas en fotogramas anteriores
        List<FaceTrackingInfo> trackedFaces = new List<FaceTrackingInfo>();
        int nextFaceId = 1; // Variable para generar identificadores únicos para nuevas caras
        private double threshold = 1;


        public Modo_Cámara()
        {
            InitializeComponent();
        }

        private void Modo_Cámara_Load(object sender, EventArgs e)
        {
            CargarDispositivos();

            detectorRostros = new CascadeClassifier("C:\\Users\\eddy0\\OneDrive\\Escritorio\\UNI\\10° SEMESTRE\\Procesamiento de imagenes\\ProyectoProcImg\\ProyectoProcImg\\haarcascade_frontalface_alt(1).xml");
        }
        // > <
        public void CargarDispositivos()
        {
            MisDispositivos = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (MisDispositivos.Count > 0)
            {
                HayDispositivos = true;
                for (int i = 0; i < MisDispositivos.Count; i++)
                {
                    comboBox1.Items.Add(MisDispositivos[i].Name.ToString());
                    comboBox1.Text = MisDispositivos[0].ToString();
                }
            }
            else
            {
                HayDispositivos = false;
            }
        }

        //private void Capturando(object sender, NewFrameEventArgs eventArgs)
        //{
        //    Bitmap Imagen = (Bitmap)eventArgs.Frame.Clone();
        //    pictureBox1.Image = Imagen;
        //}

        //ACTIVAR CAMARA
        private void button1_Click(object sender, EventArgs e)
        {
            int i = comboBox1.SelectedIndex;
            if (i == -1)
            {
                MessageBox.Show("Selecciona un dispositivo");
            }
            else
            {
                string nombreVideo = MisDispositivos[i].MonikerString;
                MiWebCam = new VideoCaptureDevice(nombreVideo);
                MiWebCam.NewFrame += new NewFrameEventHandler(Captura_caras);
                MiWebCam.Start();
            }
        }

        private void CerrarWebCam()
        {
            if (MiWebCam != null && MiWebCam.IsRunning)
            {
                MiWebCam.SignalToStop();
                MiWebCam = null;
            }
        }

        private void Modo_Cámara_FormClosing(object sender, FormClosingEventArgs e)
        {
            CerrarWebCam();
        }

        private int contadorPersonas = 0;

        private void Captura_caras(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap Imagen = (Bitmap)eventArgs.Frame.Clone();

            // Convertir el bitmap a Mat de OpenCV
            OpenCvSharp.Mat imagenMat = BitmapConverter.ToMat(Imagen);

            // Convertir a escala de grises (requisito para la detección de rostros)
            OpenCvSharp.Mat imagenGris = new OpenCvSharp.Mat();
            Cv2.CvtColor(imagenMat, imagenGris, ColorConversionCodes.BGR2GRAY);

            // Detectar rostros
            Rect[] rostros = detectorRostros.DetectMultiScale(imagenGris);

            // Dibujar rectángulos alrededor de los rostros detectados
            for (int i = 0; i < rostros.Length; i++)
            {
                // Generar un color aleatorio para el marco
                Scalar colorMarco = Scalar.Red;

                // Dibujar el rectángulo alrededor del rostro
                Cv2.Rectangle(imagenMat, rostros[i], colorMarco, 2);

                // Mostrar el número de persona encima del marco
                string etiquetaPersona = "Rostro"; //+ (++contadorPersonas);
                OpenCvSharp.Point puntoEtiqueta = new OpenCvSharp.Point(rostros[i].X, rostros[i].Y - 10);
                Cv2.PutText(imagenMat, etiquetaPersona, puntoEtiqueta, HersheyFonts.HersheySimplex, 0.5, colorMarco, 1);
            }

            // Mostrar la imagen con los rectángulos dibujados en el PictureBox
            pictureBox1.Image = imagenMat.ToBitmap();
        }

        // Método para realizar el seguimiento de caras en cada fotograma
        private void TrackFaces(Rect[] detectedFaces)
        {
            // Asociar las caras detectadas con las caras en fotogramas anteriores
            foreach (var detectedFace in detectedFaces)
            {
                // Buscar una cara existente cercana a la cara detectada actual
                bool faceFound = false;
                for (int i = 0; i < trackedFaces.Count; i++)
                {
                    var trackedFace = trackedFaces[i];
                    // Calcular la distancia entre las caras detectadas y las caras en seguimiento
                    double distance = CalculateDistance(CalculateCenter(detectedFace), CalculateCenter(trackedFace.FaceRegion));

                    // Si la distancia es menor que un umbral, asociar las caras
                    if (distance < threshold)
                    {
                        // Actualizar la información de seguimiento de la cara existente
                        trackedFace.FaceRegion = detectedFace;
                        trackedFaces[i] = trackedFace;
                        faceFound = true;
                        break;
                    }
                }

                // Si no se encuentra una cara existente cercana, agregar una nueva cara a seguimiento
                if (!faceFound)
                {
                    int newFaceId = GetNextFaceId(); // Obtener un nuevo identificador único
                    trackedFaces.Add(new FaceTrackingInfo { FaceId = newFaceId, FaceRegion = detectedFace });
                }
            }

            // Actualizar el seguimiento eliminando caras que ya no están presentes
            RemoveExpiredFaces(detectedFaces);
        }
        // Método para calcular la distancia entre dos puntos
        private double CalculateDistance(OpenCvSharp.Point p1, OpenCvSharp.Point p2)
        {
            return Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        }

        // Método para eliminar caras que ya no están presentes en el fotograma actual
        private void RemoveExpiredFaces(Rect[] detectedFaces)
        {
            // Lista temporal para almacenar las caras que permanecen en el fotograma actual
            List<FaceTrackingInfo> remainingFaces = new List<FaceTrackingInfo>();

            // Verificar cada cara en seguimiento
            foreach (var trackedFace in trackedFaces)
            {
                bool faceStillPresent = false;
                foreach (var detectedFace in detectedFaces)
                {
                    // Verificar si la cara en seguimiento coincide con una cara detectada en el fotograma actual
                    if (CalculateDistance(CalculateCenter(trackedFace.FaceRegion), CalculateCenter(detectedFace)) < threshold)
                    {
                        faceStillPresent = true;
                        break;
                    }
                }

                // Si la cara en seguimiento no se encuentra en el fotograma actual, eliminarla
                if (faceStillPresent)
                {
                    remainingFaces.Add(trackedFace);
                }
            }

            // Actualizar la lista de caras en seguimiento
            trackedFaces = remainingFaces;
        }
        // Método para obtener un identificador único para una nueva cara
        private int GetNextFaceId()
        {
            // Implementa la lógica para generar un identificador único
            // Puede ser un número incremental o cualquier otro esquema
            return nextFaceId++;
        }

        // Método para calcular el centro de un rectángulo
        private OpenCvSharp.Point CalculateCenter(Rect rect)
        {
            return new OpenCvSharp.Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
        }

    }
}
