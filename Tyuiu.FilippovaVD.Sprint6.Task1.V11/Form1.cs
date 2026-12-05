using System;
using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task1.V11.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task1.V11
{
    public partial class Form1 : Form
    {
        private TextBox textBoxResult;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 1 | Вариант 11 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(700, 500); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(640, 100);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Вывести таблицу значений функции:\nF(x) = (5x + 2.5) / (sin(x) + 3) + 2x + cos(x)\nна диапазоне [-5; 5] с шагом 1.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupOutput = new GroupBox();
            groupOutput.Text = "Вывод данных";
            groupOutput.Location = new System.Drawing.Point(20, 130);
            groupOutput.Size = new System.Drawing.Size(500, 300);
            this.Controls.Add(groupOutput);

            textBoxResult = new TextBox();
            textBoxResult.Location = new System.Drawing.Point(15, 25);
            textBoxResult.Size = new System.Drawing.Size(350, 250);
            textBoxResult.Multiline = true;

            textBoxResult.WordWrap = false;
            textBoxResult.ScrollBars = ScrollBars.Both;

            textBoxResult.ReadOnly = true;
            textBoxResult.Font = new System.Drawing.Font("Consolas", 9F);
            groupOutput.Controls.Add(textBoxResult);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new System.Drawing.Point(540, 250);
            buttonDone.Size = new System.Drawing.Size(120, 40);
            buttonDone.Click += buttonDone_Click;
            this.Controls.Add(buttonDone);
        }

        private void buttonDone_Click(object? sender, EventArgs e)
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            double[] result = ds.GetMassFunction(start, stop);

            string output = string.Format("{0,5} | {1,10}\r\n", "X", "F(X)");
            output += "------+-----------\r\n";

            int currentX = start;
            foreach (double val in result)
            {
                output += string.Format("{0,5} | {1,10:F2}\r\n", currentX, val);
                currentX++;
            }

            textBoxResult.Text = output;
        }
    }
}
