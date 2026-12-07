using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task5.V25.Lib;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Tyuiu.FilippovaVD.Sprint6.Task5.V25
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridViewResult;
        private PictureBox pictureBoxChart;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 5 | Вариант 25 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(790, 80);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Прочитать данные из файла InPutFileTask5V25.txt. Вывести в DataGridView числа, не равные 0.\nПостроить диаграмму по этим значениям.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupData = new GroupBox();
            groupData.Text = "Данные";
            groupData.Location = new System.Drawing.Point(20, 110);
            groupData.Size = new System.Drawing.Size(200, 350);
            this.Controls.Add(groupData);

            dataGridViewResult = new DataGridView();
            dataGridViewResult.Location = new System.Drawing.Point(15, 25);
            dataGridViewResult.Size = new System.Drawing.Size(170, 310);
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult.Columns.Add("Value", "Значение");
            groupData.Controls.Add(dataGridViewResult);

            pictureBoxChart = new PictureBox();
            pictureBoxChart.Location = new System.Drawing.Point(240, 110);
            pictureBoxChart.Size = new System.Drawing.Size(570, 350);
            pictureBoxChart.BackColor = Color.White;
            pictureBoxChart.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(pictureBoxChart);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new System.Drawing.Point(20, 480);
            buttonDone.Size = new System.Drawing.Size(120, 40);
            buttonDone.Click += buttonDone_Click;
            this.Controls.Add(buttonDone);
        }

        private void buttonDone_Click(object? sender, EventArgs e)
        {
            DataService ds = new DataService();

            string pathToDisk = Path.Combine(@"C:\DataSprint6", "InPutDataFileTask5V25.txt");
            string pathToTemp = Path.Combine(Path.GetTempPath(), "InPutDataFileTask5V25.txt");
            string currentPath = File.Exists(pathToDisk) ? pathToDisk : pathToTemp;

            if (!File.Exists(currentPath))
            {
                MessageBox.Show("Файл не найден! Создайте файл InPutDataFileTask5V25.txt в папке C:\\DataSprint6 или во временной папке.", "Ошибка");
                return;
            }

            double[] result = ds.LoadFromDataFile(currentPath);

            dataGridViewResult.Rows.Clear();
            foreach (double val in result)
            {
                dataGridViewResult.Rows.Add(val.ToString("F3"));
            }

            DrawBarChart(result);
        }

        private void DrawBarChart(double[] values)
        {
            if (values.Length == 0) return;

            Bitmap bmp = new Bitmap(pictureBoxChart.Width, pictureBoxChart.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                int width = bmp.Width;
                int height = bmp.Height;
                int padding = 40;
                int graphWidth = width - 2 * padding;
                int graphHeight = height - 2 * padding;

                int zeroY = padding + graphHeight / 2;
                g.DrawLine(Pens.Black, padding, zeroY, width - padding, zeroY);

                double maxAbs = 0;
                foreach (double v in values) if (Math.Abs(v) > maxAbs) maxAbs = Math.Abs(v);
                if (maxAbs == 0) maxAbs = 1;

                float barWidth = (float)graphWidth / values.Length;

                for (int i = 0; i < values.Length; i++)
                {
                    float barHeight = (float)(Math.Abs(values[i]) / maxAbs) * (graphHeight / 2);

                    float x = padding + i * barWidth;
                    float y = values[i] >= 0 ? zeroY - barHeight : zeroY;

                    Brush brush = values[i] >= 0 ? Brushes.CornflowerBlue : Brushes.IndianRed;

                    g.FillRectangle(brush, x, y, barWidth - 2, barHeight);
                    g.DrawRectangle(Pens.Black, x, y, barWidth - 2, barHeight);
                }
            }
            pictureBoxChart.Image = bmp;
        }
    }
}
