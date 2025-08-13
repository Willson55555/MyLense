using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using static ProyectoProcImg.Forms.Filtros;

namespace ProyectoProcImg.Forms
{
    class FiltrosVideo
    {
        public FiltrosVideo()
        {
        }

        public enum ColoresConservados
        {
            Rojo,
            Verde,
            Azul
        }

        public void InvertirColores(Mat frame)
        {
            Cv2.BitwiseNot(frame, frame);
        }

        public static Mat DetectarBordes(Mat imagen)
        {
            Mat imagenResultado = new Mat();

            // Aplicar filtro de detección de bordes directamente a la imagen original en color
            Mat bordesX = new Mat();
            Cv2.Sobel(imagen, bordesX, MatType.CV_16S, 1, 0); // Aplicar filtro Sobel en el eje X

            Mat bordesY = new Mat();
            Cv2.Sobel(imagen, bordesY, MatType.CV_16S, 0, 1); // Aplicar filtro Sobel en el eje Y

            // Combinar bordes X e Y
            Mat bordes = new Mat();
            Cv2.ConvertScaleAbs(bordesX, bordesX); // Convierte a tipo de datos CV_8U
            Cv2.ConvertScaleAbs(bordesY, bordesY); // Convierte a tipo de datos CV_8U
            Cv2.AddWeighted(bordesX, 0.5, bordesY, 0.5, 0, bordes); // Combinar bordes X e Y

            return bordes;
        }

        public static Mat Pixelar(Mat imagen, int tamañoPixel)
        {
            Mat imagenResultado = imagen.Clone();

            for (int x = 0; x < imagen.Cols; x += tamañoPixel)
            {
                for (int y = 0; y < imagen.Rows; y += tamañoPixel)
                {
                    Vec3b pixelColor = imagen.At<Vec3b>(y, x); // Obtener el color del primer píxel en el bloque

                    // Establecer el mismo color para todos los píxeles en el bloque
                    for (int i = x; i < x + tamañoPixel && i < imagen.Cols; i++)
                    {
                        for (int j = y; j < y + tamañoPixel && j < imagen.Rows; j++)
                        {
                            imagenResultado.Set(j, i, pixelColor);
                        }
                    }
                }
            }

            return imagenResultado;
        }

        public static Mat AplicarSaturacion(Mat imagen, int factorSaturacion)
        {
            // Convertir la imagen a espacio de color HSV
            Mat hsvImage = new Mat();
            Cv2.CvtColor(imagen, hsvImage, ColorConversionCodes.BGR2HSV);

            // Separar los canales HSV
            Mat[] canales = Cv2.Split(hsvImage);

            // Ajustar la saturación del canal S (índice 1)
            canales[1] += factorSaturacion;

            // Asegurarse de que la saturación esté en el rango [0, 255]
            Cv2.Min(canales[1], 255, canales[1]);
            Cv2.Max(canales[1], 0, canales[1]);

            // Combinar los canales HSV ajustados
            Cv2.Merge(canales, hsvImage);

            // Convertir la imagen de nuevo a BGR
            Mat imagenResultado = new Mat();
            Cv2.CvtColor(hsvImage, imagenResultado, ColorConversionCodes.HSV2BGR);

            return imagenResultado;
        }

        public static Mat ReduccionRuido(Mat frame, int tamañoMascara)
        {
            // Asegúrate de que el tamaño de la máscara sea siempre impar y mayor que 0
            if (tamañoMascara % 2 == 0)
            {
                tamañoMascara += 1; // Si es par, hazlo impar agregándole 1
            }

            Mat imagenResultado = new Mat();

            // Aplica el filtro de reducción de ruido
            Cv2.GaussianBlur(frame, imagenResultado, new OpenCvSharp.Size(tamañoMascara, tamañoMascara), 0);

            return imagenResultado;
        }

        public static Mat DesenfoqueGaussiano(Mat frame, double sigma)
        {
            // Aplica el filtro de desenfoque gaussiano
            Cv2.GaussianBlur(frame, frame, new OpenCvSharp.Size(0, 0), sigma);

            return frame;
        }

        public static Mat Enfoque(Mat frame, double intensidad)
        {
            // Aplicar un filtro de desenfoque gaussiano
            Mat frameDesenfocado = new Mat();
            Cv2.GaussianBlur(frame, frameDesenfocado, new OpenCvSharp.Size(0, 0), 2.0);

            // Calcular la máscara de enfoque restando la imagen desenfocada de la original
            Mat mascaraEnfoque = new Mat();
            Cv2.Subtract(frame, frameDesenfocado, mascaraEnfoque);

            // Combinar la máscara de enfoque con la imagen original
            Mat imagenEnfocada = new Mat();
            Cv2.AddWeighted(frame, 1.0 + intensidad, mascaraEnfoque, -intensidad, 0, imagenEnfocada);

            return imagenEnfocada;
        }

        public static Mat AplicarBrillo(Mat frame, int nivelBrillo)
        {
            // Ajustar el brillo de cada píxel en el frame
            frame.ConvertTo(frame, -1, 1, nivelBrillo); // Ajusta el brillo según el nivel dado

            return frame;
        }

        public static Mat AplicarDesaturacionSelectiva(Mat frame, ColoresConservados colorTrackBar)
        {
            var hslFrame = new Mat();
            Cv2.CvtColor(frame, hslFrame, ColorConversionCodes.BGR2HSV);

            for (int y = 0; y < hslFrame.Rows; y++)
            {
                for (int x = 0; x < hslFrame.Cols; x++)
                {
                    var pixelColor = hslFrame.Get<Vec3b>(y, x);
                    var h = pixelColor.Item0;
                    var s = pixelColor.Item1;
                    var l = pixelColor.Item2;

                    switch (colorTrackBar)
                    {
                        case ColoresConservados.Rojo: // Rojo
                            if (!((h >= 0 && h <= 30) || (h >= 150 && h <= 180)) || s <= 0.2)
                                s = 0; // Desaturar
                            break;
                        case ColoresConservados.Verde: // Verde
                            if (!((h >= 40 && h <= 70)) || s <= 0.2)
                                s = 0; // Desaturar
                            break;
                        case ColoresConservados.Azul: // Azul
                            if (!((h >= 100 && h <= 140)) || s <= 0.2)
                                s = 0; // Desaturar
                            break;
                    }

                    hslFrame.Set(y, x, new Vec3b(h, s, l));
                }
            }

            var bgrFrame = new Mat();
            Cv2.CvtColor(hslFrame, bgrFrame, ColorConversionCodes.HSV2BGR);

            return bgrFrame;
        }

        public static Mat AplicarFiltroInfrarrojo(Mat frame)
        {
            var infrarrojoFrame = new Mat(frame.Size(), MatType.CV_8UC3);

            for (int y = 0; y < frame.Rows; y++)
            {
                for (int x = 0; x < frame.Cols; x++)
                {
                    var pixelColor = frame.At<Vec3b>(y, x);

                    // Simulación del aspecto infrarrojo con tono rojizo
                    int promedio = (pixelColor.Item0 + pixelColor.Item1 + pixelColor.Item2) / 3;
                    Vec3b nuevoColor = new Vec3b((byte)(promedio / 2), (byte)(promedio / 2), (byte)(promedio));
                    
                    infrarrojoFrame.Set(y, x, nuevoColor);
                }
            }

            return infrarrojoFrame;
        }

        //FUNCIONES AUXILIARES
        public static void BgrToHsl(Color bgr, out float h, out float s, out float l)
        {
            var max = Math.Max(Math.Max(bgr.R, bgr.G), bgr.B);
            var min = Math.Min(Math.Min(bgr.R, bgr.G), bgr.B);
            var delta = max - min;

            // Hue calculation
            if (delta == 0)
                h = 0;
            else if (max == bgr.R)
                h = 60 * (((bgr.G - bgr.B) / (float)delta) % 6);
            else if (max == bgr.G)
                h = 60 * (((bgr.B - bgr.R) / (float)delta) + 2);
            else
                h = 60 * (((bgr.R - bgr.G) / (float)delta) + 4);

            // Saturation calculation
            s = delta == 0 ? 0 : delta / (float)(255 - Math.Abs(max + min - 255));

            // Lightness calculation
            l = (max + min) / 2f;
        }



    }
}

