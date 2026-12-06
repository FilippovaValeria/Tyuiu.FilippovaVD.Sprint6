using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task3.V5.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task3.V5
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridViewResult;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 3 | Вариант 5 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(640, 100);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Дан массив 5 на 5. Выполнить сортировку по возрастанию в третьем столбце.\nРезультат вывести в DataGridView.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupOutput = new GroupBox();
            groupOutput.Text = "Вывод данных";
            groupOutput.Location = new System.Drawing.Point(20, 130);
            groupOutput.Size = new System.Drawing.Size(500, 300);
            this.Controls.Add(groupOutput);

            dataGridViewResult = new DataGridView();
            dataGridViewResult.Location = new System.Drawing.Point(15, 25);
            dataGridViewResult.Size = new System.Drawing.Size(460, 250);

            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AllowUserToDeleteRows = false;
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = false; 
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            for (int i = 0; i < 5; i++)
            {
                dataGridViewResult.Columns.Add($"Col{i}", $"Колонка {i + 1}");
            }

            groupOutput.Controls.Add(dataGridViewResult);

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

            int[,] matrix = {
                { 30, -20,   7,  -8,   9 },
                { 32,  17, -14,  -7,  33 },
                { 19, -19, -13,  14, -20 },
                { 11,  30,  -1,  26,   6 },
                { 30, -15, -20,  -5,  15 }
            };

            int[,] result = ds.Calculate(matrix);

            dataGridViewResult.Rows.Clear();

            for (int i = 0; i < 5; i++)
            {
                object[] row = new object[5];
                for (int j = 0; j < 5; j++)
                {
                    row[j] = result[i, j];
                }
                dataGridViewResult.Rows.Add(row);
            }
        }
    }
}
