using System;
using System.IO;
using System.Drawing; 
using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task4.V20.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task4.V20
{
    public partial class Form1 : Form
    {
        private TextBox textBoxResult;
        private PictureBox pictureBoxGraph; 

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 4 | Вариант 20 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(740, 100);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Вывести таблицу значений функции:\nF(x) = (sin(x) - 2x) / (3x - 1) + sin(x) - 3x + 2\nна диапазоне [-5; 5] с шагом 1.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupOutput = new GroupBox();
            groupOutput.Text = "Вывод данных";
            groupOutput.Location = new System.Drawing.Point(20, 130);
            groupOutput.Size = new System.Drawing.Size(250, 350);
            this.Controls.Add(groupOutput);

            textBoxResult = new TextBox();
            textBoxResult.Location = new System.Drawing.Point(15, 25);
            textBoxResult.Size = new System.Drawing.Size(220, 310);
            textBoxResult.Multiline = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.ReadOnly = true;
            textBoxResult.Font = new System.Drawing.Font("Consolas", 9F);
            groupOutput.Controls.Add(textBoxResult);

            pictureBoxGraph = new PictureBox();
            pictureBoxGraph.Location = new System.Drawing.Point(290, 130);
            pictureBoxGraph.Size = new System.Drawing.Size(470, 350);
            pictureBoxGraph.BackColor = Color.White; // Белый фон для графика
            pictureBoxGraph.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(pictureBoxGraph);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new System.Drawing.Point(20, 500);
            buttonDone.Size = new System.Drawing.Size(120, 40);
            buttonDone.Click += buttonDone_Click;
            this.Controls.Add(buttonDone);

            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить в файл";
            buttonSave.Location = new System.Drawing.Point(150, 500);
            buttonSave.Size = new System.Drawing.Size(120, 40);
            buttonSave.Click += buttonSave_Click;
            this.Controls.Add(buttonSave);
        }

        private void buttonDone_Click(object? sender, EventArgs e)
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            double[] result = ds.GetMassFunction(start, stop);

            string output = "  X    |   F(X)   \r\n";
            output += "-------+----------\r\n";

            int currentX = start;
            foreach (double val in result)
            {
                output += $"{currentX,4}   |  {val,6:F2}  \r\n";
                currentX++;
            }
            textBoxResult.Text = output;

            DrawGraph(result);
        }
        private void DrawGraph(double[] values)
        {
            Bitmap bmp = new Bitmap(pictureBoxGraph.Width, pictureBoxGraph.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                int width = bmp.Width;
                int height = bmp.Height;
                int centerY = height / 2;
                int centerX = width / 2;

                Pen axisPen = new Pen(Color.Black, 1);
                g.DrawLine(axisPen, 0, centerY, width, centerY); 
                g.DrawLine(axisPen, centerX, 0, centerX, height); 

                double maxVal = 1;
                foreach (double v in values) if (Math.Abs(v) > maxVal) maxVal = Math.Abs(v);

                float scaleX = (float)width / (values.Length - 1);
                float scaleY = (float)(centerY - 20) / (float)maxVal;

                Pen graphPen = new Pen(Color.Blue, 2);
                for (int i = 0; i < values.Length - 1; i++)
                {
                    float x1 = i * scaleX;
                    float y1 = centerY - (float)(values[i] * scaleY);
                    float x2 = (i + 1) * scaleX;
                    float y2 = centerY - (float)(values[i + 1] * scaleY);

                    g.DrawLine(graphPen, x1, y1, x2, y2);
                }
            }
            pictureBoxGraph.Image = bmp;
        }

        private void buttonSave_Click(object? sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V20.txt");
                File.WriteAllText(path, textBoxResult.Text);
                MessageBox.Show($"Файл успешно сохранен по пути:\n{path}", "Сохранение");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка");
            }
        }
    }
}