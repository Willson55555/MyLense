using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoProcImg.Forms
{
    public class Filtros
    {
        public Filtros()
        {
        }

        public enum ColoresConservados
        {
            Rojo,
            Verde,
            Azul
        }

        //METODOS DE FILTROS
        public static Bitmap InvertirColores(Bitmap imagen)
        {
            Bitmap imagenResultado = new Bitmap(imagen.Width, imagen.Height);

            for (int i = 0; i < imagen.Width; i++)
            {
                for (int j = 0; j < imagen.Height; j++)
                {
                    // Obtiene el color del píxel en la posición (i, j)
                    Color pixelColor = imagen.GetPixel(i, j);

                    // Invierte los componentes de color (RGB)
                    int r = 255 - pixelColor.R;
                    int g = 255 - pixelColor.G;
                    int b = 255 - pixelColor.B;

                    // Crea un nuevo color invertido
                    Color nuevoColor = Color.FromArgb(r, g, b);

                    // Establece el nuevo color en la imagen resultado
                    imagenResultado.SetPixel(i, j, nuevoColor);
                }
            }

            return imagenResultado;
        }

        public static Bitmap DetectarBordes(Bitmap imagen)
        {
            Bitmap imagenResultado = new Bitmap(imagen.Width, imagen.Height);
            int[,] mascaraX = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
            int[,] mascaraY = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };

            for (int x = 1; x < imagen.Width - 1; x++)
            {
                for (int y = 1; y < imagen.Height - 1; y++)
                {
                    int valorX = 0;
                    int valorY = 0;

                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            Color pixelColor = imagen.GetPixel(x + i, y + j);
                            int gris = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11); // Convertir a escala de grises
                            valorX += mascaraX[i + 1, j + 1] * gris;
                            valorY += mascaraY[i + 1, j + 1] * gris;
                        }
                    }

                    int valor = (int)Math.Sqrt(valorX * valorX + valorY * valorY);
                    valor = Math.Min(valor, 255); // Asegura que el valor esté dentro del rango de 0 a 255
                    valor = Math.Max(valor, 0);

                    Color nuevoColor = Color.FromArgb(valor, valor, valor);
                    imagenResultado.SetPixel(x, y, nuevoColor);
                }
            }

            return imagenResultado;
        }

        public static Bitmap Pixelar(Bitmap imagen, int tamañoPixel)
        {
            Bitmap imagenResultado = new Bitmap(imagen.Width, imagen.Height);

            for (int x = 0; x < imagen.Width; x += tamañoPixel)
            {
                for (int y = 0; y < imagen.Height; y += tamañoPixel)
                {
                    int promedioRojo = 0, promedioVerde = 0, promedioAzul = 0;
                    int contador = 0;

                    // Calcular el promedio de color en el área del pixel
                    for (int i = x; i < x + tamañoPixel && i < imagen.Width; i++)
                    {
                        for (int j = y; j < y + tamañoPixel && j < imagen.Height; j++)
                        {
                            Color pixelColor = imagen.GetPixel(i, j);
                            promedioRojo += pixelColor.R;
                            promedioVerde += pixelColor.G;
                            promedioAzul += pixelColor.B;
                            contador++;
                        }
                    }

                    promedioRojo /= contador;
                    promedioVerde /= contador;
                    promedioAzul /= contador;

                    // Establecer el mismo color promedio para todos los píxeles en el área
                    for (int i = x; i < x + tamañoPixel && i < imagen.Width; i++)
                    {
                        for (int j = y; j < y + tamañoPixel && j < imagen.Height; j++)
                        {
                            Color nuevoColor = Color.FromArgb(promedioRojo, promedioVerde, promedioAzul);
                            imagenResultado.SetPixel(i, j, nuevoColor);
                        }
                    }
                }
            }

            return imagenResultado;
        }

        public static Bitmap AplicarSaturacion(Bitmap imagen, float factorSaturacion)
        {
            Bitmap imagenResultado = new Bitmap(imagen.Width, imagen.Height);

            // Recorremos cada píxel de la imagen
            for (int x = 0; x < imagen.Width; x++)
            {
                for (int y = 0; y < imagen.Height; y++)
                {
                    // Obtenemos el color del píxel actual
                    Color pixelColor = imagen.GetPixel(x, y);

                    // Convertimos el color a HSL (Tono, Saturación, Luminosidad)
                    float h, s, l;
                    ColorToHSL(pixelColor, out h, out s, out l);

                    // Aplicamos la saturación
                    s *= factorSaturacion;

                    // Ajustamos el valor de la saturación dentro del rango [0, 1]
                    s = Math.Max(0, Math.Min(1, s));

                    // Convertimos de nuevo a RGB y establecemos el nuevo color en la imagen resultado
                    Color nuevoColor = HSLToColor(h, s, l);
                    imagenResultado.SetPixel(x, y, nuevoColor);
                }
            }

            return imagenResultado;
        }

        public static Bitmap ReduccionRuido(Bitmap imagen, int tamañoMascara)
        {
            Bitmap imagenResultado = new Bitmap(imagen.Width, imagen.Height);

            // Itera sobre cada píxel de la imagen
            for (int x = 0; x < imagen.Width; x++)
            {
                for (int y = 0; y < imagen.Height; y++)
                {
                    // Obtiene el promedio de los valores de los canales de color en una vecindad de tamañoMascara x tamañoMascara
                    Color nuevoColor = PromedioColor(imagen, x, y, tamañoMascara);

                    // Establece el nuevo color en la imagen resultado
                    imagenResultado.SetPixel(x, y, nuevoColor);
                }
            }

            return imagenResultado;
        }

        public static Bitmap DesenfoqueGaussiano(Bitmap imagen, double sigma)
        {
            Bitmap imagenFiltrada = new Bitmap(imagen.Width, imagen.Height);

            // Genera la máscara gaussiana
            double[,] mascara = GenerarMascaraGaussiana(sigma);

            // Aplica la máscara gaussiana a cada píxel de la imagen
            for (int x = 0; x < imagen.Width; x++)
            {
                for (int y = 0; y < imagen.Height; y++)
                {
                    double r = 0, g = 0, b = 0;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            int pixelX = Math.Min(Math.Max(x + i, 0), imagen.Width - 1);
                            int pixelY = Math.Min(Math.Max(y + j, 0), imagen.Height - 1);

                            Color pixelColor = imagen.GetPixel(pixelX, pixelY);
                            double peso = mascara[i + 1, j + 1];

                            r += pixelColor.R * peso;
                            g += pixelColor.G * peso;
                            b += pixelColor.B * peso;
                        }
                    }

                    r = Math.Min(Math.Max(r, 0), 255);
                    g = Math.Min(Math.Max(g, 0), 255);
                    b = Math.Min(Math.Max(b, 0), 255);

                    imagenFiltrada.SetPixel(x, y, Color.FromArgb((int)r, (int)g, (int)b));
                }
            }

            return imagenFiltrada;
        }

        public static Bitmap Enfoque(Bitmap imagen, double intensidad)
        {
            // Aplica un filtro de desenfoque a la imagen original
            Bitmap imagenDesenfocada = DesenfoqueGaussiano(imagen, 2.0);

            // Calcula la máscara de enfoque restando la imagen desenfocada de la imagen original
            Bitmap mascaraEnfoque = RestarImagenes(imagen, imagenDesenfocada);

            // Combina la máscara de enfoque con la imagen original
            Bitmap imagenEnfocada = SumarImagenes(imagen, mascaraEnfoque, intensidad);

            return imagenEnfocada;
        }

        public static Bitmap AplicarBrillo(Bitmap imagen, int nivelBrillo)
        {
            Bitmap imagenBrillante = new Bitmap(imagen.Width, imagen.Height);

            for (int x = 0; x < imagen.Width; x++)
            {
                for (int y = 0; y < imagen.Height; y++)
                {
                    Color pixelColor = imagen.GetPixel(x, y);

                    // Obtener los componentes de color RGB
                    int r = pixelColor.R + nivelBrillo;
                    int g = pixelColor.G + nivelBrillo;
                    int b = pixelColor.B + nivelBrillo;

                    // Limitar los valores de color dentro del rango válido (0 a 255)
                    r = Math.Max(0, Math.Min(255, r));
                    g = Math.Max(0, Math.Min(255, g));
                    b = Math.Max(0, Math.Min(255, b));

                    // Crear un nuevo color con los componentes ajustados
                    Color nuevoColor = Color.FromArgb(r, g, b);
                    imagenBrillante.SetPixel(x, y, nuevoColor);
                }
            }

            return imagenBrillante;
        }

        public static Bitmap DesaturacionSelectiva(Bitmap imagen, ColoresConservados colorSeleccionado)
        {
            Bitmap imagenDesaturada = new Bitmap(imagen.Width, imagen.Height);

            // Convertir la imagen a HSL
            float[][] matrizColor = { new float[] { 1, 0, 0, 0, 0 }, new float[] { 0, 1, 0, 0, 0 }, new float[] { 0, 0, 1, 0, 0 }, new float[] { 0, 0, 0, 1, 0 }, new float[] { 0, 0, 0, 0, 1 } };
            using (ImageAttributes atributos = new ImageAttributes())
            {
                atributos.SetColorMatrix(new ColorMatrix(matrizColor));
                using (Graphics g = Graphics.FromImage(imagenDesaturada))
                {
                    g.DrawImage(imagen, new Rectangle(0, 0, imagen.Width, imagen.Height), 0, 0, imagen.Width, imagen.Height, GraphicsUnit.Pixel, atributos);
                }
            }

            // Desaturar los colores no seleccionados
            for (int x = 0; x < imagenDesaturada.Width; x++)
            {
                for (int y = 0; y < imagenDesaturada.Height; y++)
                {
                    Color pixelColor = imagenDesaturada.GetPixel(x, y);
                    float h, s, l;
                    ColorToHSL(pixelColor, out h, out s, out l);

                    switch (colorSeleccionado)
                    {
                        //case ColoresConservados.Rojo:
                        //    if ((h < 30 || h > 330) && s > 0.2) // Rango ampliado de tonos de rojo
                        //        s = 0; // Desaturar
                        //    break;
                        //case ColoresConservados.Verde:
                        //    if ((h >= 60 && h <= 180) && s > 0.2) // Rango ampliado de tonos de verde
                        //        s = 0; // Desaturar
                        //    break;
                        //case ColoresConservados.Azul:
                        //    if ((h >= 180 && h <= 300) && s > 0.2) // Rango ampliado de tonos de azul
                        //        s = 0; // Desaturar
                        //    break;
                        case ColoresConservados.Rojo:
                            if ((h >= 60 && h <= 180) || (h >= 180 && h <= 300) && s > 0.2) // Rango ampliado de tonos de rojo
                                s = 0; // Desaturar
                            break;
                        case ColoresConservados.Verde:
                            if ((h < 30 || h > 330) || (h >= 180 && h <= 300) && s > 0.2) // Rango ampliado de tonos de verde
                                s = 0; // Desaturar
                            break;
                        case ColoresConservados.Azul:
                            if ((h >= 60 && h <= 180) || (h < 30 || h > 330) && s > 0.2) // Rango ampliado de tonos de azul
                                s = 0; // Desaturar
                            break;
                    }

                    imagenDesaturada.SetPixel(x, y, HSLToColor(h, s, l));
                }
            }

            return imagenDesaturada;
        }

        public static Bitmap AplicarFiltroInfrarrojo(Bitmap imagen)
        {
            Bitmap imagenInfrarroja = new Bitmap(imagen.Width, imagen.Height);

            for (int x = 0; x < imagen.Width; x++)
            {
                for (int y = 0; y < imagen.Height; y++)
                {
                    Color pixelColor = imagen.GetPixel(x, y);

                    // Simulación del aspecto infrarrojo
                    int promedio = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;
                    Color nuevoColor = Color.FromArgb(promedio, promedio / 2, promedio / 2);

                    imagenInfrarroja.SetPixel(x, y, nuevoColor);
                }
            }

            return imagenInfrarroja;
        }


        //METODOS AUXILIARES
        // Función auxiliar para convertir un color RGB a HSL
        private static void ColorToHSL(Color color, out float hue, out float saturation, out float luminance)
        {
            float r = (float)color.R / 255;
            float g = (float)color.G / 255;
            float b = (float)color.B / 255;

            float max = Math.Max(r, Math.Max(g, b));
            float min = Math.Min(r, Math.Min(g, b));

            // Hue calculation
            hue = 0;
            if (max == r && g >= b)
                hue = 60 * ((g - b) / (max - min));
            else if (max == r && g < b)
                hue = 60 * ((g - b) / (max - min)) + 360;
            else if (max == g)
                hue = 60 * ((b - r) / (max - min)) + 120;
            else if (max == b)
                hue = 60 * ((r - g) / (max - min)) + 240;

            // Luminance calculation
            luminance = (max + min) / 2;

            // Saturation calculation
            if (max == min)
                saturation = 0;
            else if (luminance <= 0.5)
                saturation = (max - min) / (max + min);
            else
                saturation = (max - min) / (2 - max - min);
        }

        // Función auxiliar para convertir un color HSL a RGB
        private static Color HSLToColor(float hue, float saturation, float luminance)
        {
            float q;

            if (luminance < 0.5f)
                q = luminance * (1 + saturation);
            else
                q = luminance + saturation - (luminance * saturation);

            float p = 2 * luminance - q;

            float hk = hue / 360;

            float[] tc = new float[3];
            tc[0] = hk + (1.0f / 3.0f);    // Tr
            tc[1] = hk;                     // Tb
            tc[2] = hk - (1.0f / 3.0f);    // Tg

            for (int i = 0; i < 3; i++)
            {
                if (tc[i] < 0) tc[i] += 1.0f;
                if (tc[i] > 1) tc[i] -= 1.0f;

                if (tc[i] < (1.0f / 6.0f))
                    tc[i] = p + ((q - p) * 6 * tc[i]);
                else if (tc[i] < 0.5f)
                    tc[i] = q;
                else if (tc[i] < (2.0f / 3.0f))
                    tc[i] = p + ((q - p) * 6 * ((2.0f / 3.0f) - tc[i]));
                else
                    tc[i] = p;
            }

            return Color.FromArgb((int)(tc[0] * 255), (int)(tc[1] * 255), (int)(tc[2] * 255));
        }

        private static Color PromedioColor(Bitmap imagen, int x, int y, int tamañoMascara)
        {
            int sumR = 0, sumG = 0, sumB = 0;
            int count = 0;

            // Itera sobre los píxeles vecinos dentro de la máscara
            for (int i = x - tamañoMascara / 2; i <= x + tamañoMascara / 2; i++)
            {
                for (int j = y - tamañoMascara / 2; j <= y + tamañoMascara / 2; j++)
                {
                    // Verifica si el píxel vecino está dentro de los límites de la imagen
                    if (i >= 0 && i < imagen.Width && j >= 0 && j < imagen.Height)
                    {
                        Color pixelColor = imagen.GetPixel(i, j);
                        sumR += pixelColor.R;
                        sumG += pixelColor.G;
                        sumB += pixelColor.B;
                        count++;
                    }
                }
            }

            // Calcula el promedio de los valores de los canales de color
            int avgR = sumR / count;
            int avgG = sumG / count;
            int avgB = sumB / count;

            return Color.FromArgb(avgR, avgG, avgB);
        }

        private static double[,] GenerarMascaraGaussiana(double sigma)
        {
            // Tamaño de la máscara gaussiana
            int tamaño = 3;

            // Calcula los pesos de la máscara gaussiana
            double[,] mascara = new double[tamaño, tamaño];
            double coeficiente = 1.0 / (2 * Math.PI * sigma * sigma);
            double total = 0;
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    double peso = coeficiente * Math.Exp(-(x * x + y * y) / (2 * sigma * sigma));
                    mascara[x + 1, y + 1] = peso;
                    total += peso;
                }
            }

            // Normaliza los pesos de la máscara
            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    mascara[i, j] /= total;
                }
            }

            return mascara;
        }

        private static Bitmap RestarImagenes(Bitmap imagen1, Bitmap imagen2)
        {
            Bitmap resultado = new Bitmap(imagen1.Width, imagen1.Height);

            for (int x = 0; x < imagen1.Width; x++)
            {
                for (int y = 0; y < imagen1.Height; y++)
                {
                    Color pixel1 = imagen1.GetPixel(x, y);
                    Color pixel2 = imagen2.GetPixel(x, y);

                    int nuevoRojo = Math.Max(pixel1.R - pixel2.R, 0);
                    int nuevoVerde = Math.Max(pixel1.G - pixel2.G, 0);
                    int nuevoAzul = Math.Max(pixel1.B - pixel2.B, 0);

                    resultado.SetPixel(x, y, Color.FromArgb(nuevoRojo, nuevoVerde, nuevoAzul));
                }
            }

            return resultado;
        }

        private static Bitmap SumarImagenes(Bitmap imagen1, Bitmap imagen2, double intensidad)
        {
            Bitmap resultado = new Bitmap(imagen1.Width, imagen1.Height);

            for (int x = 0; x < imagen1.Width; x++)
            {
                for (int y = 0; y < imagen1.Height; y++)
                {
                    Color pixel1 = imagen1.GetPixel(x, y);
                    Color pixel2 = imagen2.GetPixel(x, y);

                    int nuevoRojo = Math.Min(pixel1.R + (int)(intensidad * pixel2.R), 255);
                    int nuevoVerde = Math.Min(pixel1.G + (int)(intensidad * pixel2.G), 255);
                    int nuevoAzul = Math.Min(pixel1.B + (int)(intensidad * pixel2.B), 255);

                    resultado.SetPixel(x, y, Color.FromArgb(nuevoRojo, nuevoVerde, nuevoAzul));
                }
            }

            return resultado;
        }

        private static bool CoincideColor(float matiz, ColoresConservados color)
        {
            switch (color)
            {
                case ColoresConservados.Rojo:
                    return (matiz >= 0 && matiz <= 30) || (matiz >= 330 && matiz <= 360);
                case ColoresConservados.Verde:
                    return (matiz >= 60 && matiz <= 150);
                case ColoresConservados.Azul:
                    return (matiz >= 180 && matiz <= 270);
                default:
                    return false;
            }
        }
    }

}
