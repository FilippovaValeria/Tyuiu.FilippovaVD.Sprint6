using System;
using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task0.V24.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task0.V24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 0 | Вариант 24 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(640, 150);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Вычислить выражение по формуле";
            labelCondition.Location = new System.Drawing.Point(15, 30);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            Label labelFormula = new Label();
            labelFormula.Text = "y = (x - 1)^(3x + 1)";
            labelFormula.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            labelFormula.Location = new System.Drawing.Point(400, 80);
            labelFormula.AutoSize = true;
            groupCondition.Controls.Add(labelFormula);

            GroupBox groupInput = new GroupBox();
            groupInput.Text = "Ввод данных";
            groupInput.Location = new System.Drawing.Point(20, 190);
            groupInput.Size = new System.Drawing.Size(350, 100);
            this.Controls.Add(groupInput);

            Label labelX = new Label();
            labelX.Text = "Переменная X:";
            labelX.Location = new System.Drawing.Point(15, 30);
            labelX.AutoSize = true;
            groupInput.Controls.Add(labelX);

            TextBox textBoxX = new TextBox();
            textBoxX.Text = "3";
            textBoxX.Location = new System.Drawing.Point(15, 55);
            textBoxX.Size = new System.Drawing.Size(100, 22);
            textBoxX.Name = "textBoxX";
            groupInput.Controls.Add(textBoxX);

            GroupBox groupOutput = new GroupBox();
            groupOutput.Text = "Вывод данных";
            groupOutput.Location = new System.Drawing.Point(390, 190);
            groupOutput.Size = new System.Drawing.Size(270, 100);
            this.Controls.Add(groupOutput);

            Label labelResult = new Label();
            labelResult.Text = "Результат:";
            labelResult.Location = new System.Drawing.Point(15, 30);
            labelResult.AutoSize = true;
            groupOutput.Controls.Add(labelResult);

            TextBox textBoxResult = new TextBox();
            textBoxResult.Location = new System.Drawing.Point(15, 55);
            textBoxResult.Size = new System.Drawing.Size(150, 22);
            textBoxResult.ReadOnly = true;
            textBoxResult.Name = "textBoxResult";
            groupOutput.Controls.Add(textBoxResult);

            Button buttonInfo = new Button();
            buttonInfo.Text = "?";
            buttonInfo.Location = new System.Drawing.Point(490, 320);
            buttonInfo.Size = new System.Drawing.Size(50, 35);
            this.Controls.Add(buttonInfo);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new System.Drawing.Point(550, 320);
            buttonDone.Size = new System.Drawing.Size(110, 35);
            buttonDone.Click += buttonDone_Click;
            this.Controls.Add(buttonDone);
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int x = Convert.ToInt32(this.Controls.Find("textBoxX", true)[0].Text);

                DataService ds = new DataService();
                double result = ds.Calculate(x);

                this.Controls.Find("textBoxResult", true)[0].Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Введите корректное число!", "Ошибка");
            }
        }
    }
}

