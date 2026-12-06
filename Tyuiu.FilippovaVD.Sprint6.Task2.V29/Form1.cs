using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task2.V29.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task2.V29
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridViewResult;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 2 | Вариант 29 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(640, 120);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Вывести таблицу значений функции:\nF(x) = (2cos(x) + 2) / (2x - 1) + cos(x) - 5x + 3\nна диапазоне [-5; 5] с шагом 1.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupOutput = new GroupBox();
            groupOutput.Text = "Вывод данных";
            groupOutput.Location = new System.Drawing.Point(20, 150);
            groupOutput.Size = new System.Drawing.Size(400, 300);
            this.Controls.Add(groupOutput);

            dataGridViewResult = new DataGridView();
            dataGridViewResult.Location = new System.Drawing.Point(15, 25);
            dataGridViewResult.Size = new System.Drawing.Size(360, 250);

            dataGridViewResult.AllowUserToAddRows = false; 
            dataGridViewResult.AllowUserToDeleteRows = false; 
            dataGridViewResult.ReadOnly = true; 
            dataGridViewResult.RowHeadersVisible = false; 
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewResult.Columns.Add("X", "X");
            dataGridViewResult.Columns.Add("F", "F(X)");

            groupOutput.Controls.Add(dataGridViewResult);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new System.Drawing.Point(440, 250);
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

            dataGridViewResult.Rows.Clear();

            int currentX = start;
            foreach (double val in result)
            {
                dataGridViewResult.Rows.Add(currentX, val.ToString("F2"));
                currentX++;
            }
        }
    }
}
