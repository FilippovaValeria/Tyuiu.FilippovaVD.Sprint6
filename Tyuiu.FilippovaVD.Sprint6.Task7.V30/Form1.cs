using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task7.V30.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task7.V30
{
    public partial class Form1 : Form
    {
        private DataGridView dataGridViewIn;
        private DataGridView dataGridViewOut;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;
        private int[,] currentMatrix;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 7 | Вариант 30 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(840, 80);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Загрузить файл через OpenFileDialog. Изменить в первом столбце значения не равные 4 на 8.\nВывести результат в dataGridViewOut и сохранить в файл через SaveFileDialog.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupIn = new GroupBox();
            groupIn.Text = "Входные данные (In)";
            groupIn.Location = new System.Drawing.Point(20, 110);
            groupIn.Size = new System.Drawing.Size(400, 350);
            this.Controls.Add(groupIn);

            dataGridViewIn = new DataGridView();
            dataGridViewIn.Location = new System.Drawing.Point(15, 25);
            dataGridViewIn.Size = new System.Drawing.Size(370, 310);
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.ReadOnly = true;
            dataGridViewIn.RowHeadersVisible = false;
            dataGridViewIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupIn.Controls.Add(dataGridViewIn);

            GroupBox groupOut = new GroupBox();
            groupOut.Text = "Выходные данные (Out)";
            groupOut.Location = new System.Drawing.Point(440, 110);
            groupOut.Size = new System.Drawing.Size(420, 350);
            this.Controls.Add(groupOut);

            dataGridViewOut = new DataGridView();
            dataGridViewOut.Location = new System.Drawing.Point(15, 25);
            dataGridViewOut.Size = new System.Drawing.Size(390, 310);
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.ReadOnly = true;
            dataGridViewOut.RowHeadersVisible = false;
            dataGridViewOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            groupOut.Controls.Add(dataGridViewOut);

            openFileDialog = new OpenFileDialog() { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" };
            saveFileDialog = new SaveFileDialog() { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" };

            Button buttonLoad = new Button();
            buttonLoad.Text = "Загрузить и обработать";
            buttonLoad.Location = new System.Drawing.Point(20, 480);
            buttonLoad.Size = new System.Drawing.Size(180, 40);
            buttonLoad.Click += buttonLoad_Click;
            this.Controls.Add(buttonLoad);

            Button buttonSave = new Button();
            buttonSave.Text = "Сохранить результат";
            buttonSave.Location = new System.Drawing.Point(210, 480);
            buttonSave.Size = new System.Drawing.Size(180, 40);
            buttonSave.Click += buttonSave_Click;
            this.Controls.Add(buttonSave);
        }

        private void buttonLoad_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                DataService ds = new DataService();

                currentMatrix = ds.GetMatrix(openFileDialog.FileName);

                FillGrid(dataGridViewIn, currentMatrix);
                FillGrid(dataGridViewOut, currentMatrix);
            }
        }

        private void buttonSave_Click(object? sender, EventArgs e)
        {
            if (currentMatrix == null)
            {
                MessageBox.Show("Сначала загрузите данные!", "Ошибка");
                return;
            }

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                DataService ds = new DataService();
                ds.SaveMatrix(currentMatrix, saveFileDialog.FileName);
                MessageBox.Show("Файл успешно сохранен!", "Успех");
            }
        }

        private void FillGrid(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                grid.Columns.Add($"col{j}", $"Столбец {j + 1}");
            }

            for (int i = 0; i < rows; i++)
            {
                object[] rowData = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowData[j] = matrix[i, j];
                }
                grid.Rows.Add(rowData);
            }
        }
    }
}
