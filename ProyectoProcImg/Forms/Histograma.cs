using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProyectoProcImg.Forms
{
    public partial class Histograma : Form
    {
        private int[] histogramaR;
        private int[] histogramaG;
        private int[] histogramaB;

        public Histograma()
        {
            InitializeComponent();
        }

        public Histograma(int[] histogramaR, int[] histogramaG, int[] histogramaB)
        {
            InitializeComponent();
            this.histogramaR = histogramaR;
            this.histogramaG = histogramaG;
            this.histogramaB = histogramaB;

            // Configurar el gráfico para los tres canales de color
            ConfigurarChart(chart1, histogramaR, Color.Red, "Rojo");
            ConfigurarChart(chart1, histogramaG, Color.Green, "Verde");
            ConfigurarChart(chart1, histogramaB, Color.Blue, "Azul");
        }

        private void ConfigurarChart(Chart chart, int[] histograma, Color color, string seriesName)
        {
            // Si no hay áreas de gráfico, agrégalas
            if (chart.ChartAreas.Count == 0)
            {
                ChartArea chartArea = new ChartArea();
                chart.ChartAreas.Add(chartArea);
            }

            // Crear y configurar la serie de datos
            Series serie = new Series
            {
                ChartType = SeriesChartType.Column,
                Color = color,
                Name = seriesName
            };
            chart.Series.Add(serie);

            // Agregar datos al gráfico
            for (int i = 0; i < histograma.Length; i++)
            {
                serie.Points.AddXY(i, histograma[i]);
            }

            // Opcional: Configurar el ancho de las columnas
            chart.Series[seriesName]["PointWidth"] = "1"; // Anchura de cada columna
        }

        //private int[] histograma;

        //public Histograma()
        //{
        //    InitializeComponent();
        //}

        //public Histograma(int[] histograma)
        //{
        //    InitializeComponent();
        //    this.histograma = histograma;
        //    chart1.Series[0]["PointWidth"] = "1"; // Anchura de cada columna
        //    chart1.Series[0].Points.DataBindY(this.histograma);
        //}

        private void Histograma_Load(object sender, EventArgs e)
        {

        }
    }
}
