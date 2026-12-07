using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.FilippovaVD.Sprint6.Task6.V29.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task6.V29
{
    public partial class Form1 : Form
    {
        private TextBox textBoxIn;
        private TextBox textBoxOut;
        private OpenFileDialog openFileDialog;

        private string defaultFilePath = @"C:\DataSprint6\InPutDataFileTask6V29.txt";

        public Form1()
        {
            InitializeComponent();

            this.Text = "Спринт 6 | Таск 6 | Вариант 29 | Филиппова В. Д.";
            this.Size = new System.Drawing.Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new System.Drawing.Font("Tahoma", 9F);

            GroupBox groupCondition = new GroupBox();
            groupCondition.Text = "Условие";
            groupCondition.Location = new System.Drawing.Point(20, 20);
            groupCondition.Size = new System.Drawing.Size(740, 80);
            this.Controls.Add(groupCondition);

            Label labelCondition = new Label();
            labelCondition.Text = "Дан файл. Загрузить файл в textBoxIn через OpenFileDialog.\nВывести слова, в которых встречается 'i' в textBoxOut.";
            labelCondition.Location = new System.Drawing.Point(15, 20);
            labelCondition.AutoSize = true;
            groupCondition.Controls.Add(labelCondition);

            GroupBox groupInput = new GroupBox();
            groupInput.Text = "Входные данные";
            groupInput.Location = new System.Drawing.Point(20, 110);
            groupInput.Size = new System.Drawing.Size(360, 250);
            this.Controls.Add(groupInput);

            textBoxIn = new TextBox();
            textBoxIn.Location = new System.Drawing.Point(15, 25);
            textBoxIn.Size = new System.Drawing.Size(330, 210);
            textBoxIn.Multiline = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.ReadOnly = true;
            groupInput.Controls.Add(textBoxIn);

            GroupBox groupOutput = new GroupBox();
            groupOutput.Text = "Выходные данные";
            groupOutput.Location = new System.Drawing.Point(400, 110);
            groupOutput.Size = new System.Drawing.Size(360, 250);
            this.Controls.Add(groupOutput);

            textBoxOut = new TextBox();
            textBoxOut.Location = new System.Drawing.Point(15, 25);
            textBoxOut.Size = new System.Drawing.Size(330, 210);
            textBoxOut.Multiline = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.ReadOnly = true;
            groupOutput.Controls.Add(textBoxOut);

            openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            Button buttonLoad = new Button();
            buttonLoad.Text = "Загрузить файл";
            buttonLoad.Location = new System.Drawing.Point(20, 380);
            buttonLoad.Size = new System.Drawing.Size(120, 40);
            buttonLoad.Click += buttonLoad_Click;
            this.Controls.Add(buttonLoad);

            Button buttonDone = new Button();
            buttonDone.Text = "Выполнить";
            buttonDone.Location = new System.Drawing.Point(150, 380);
            buttonDone.Size = new System.Drawing.Size(120, 40);
            buttonDone.Click += buttonDone_Click;
            this.Controls.Add(buttonDone);

            if (File.Exists(defaultFilePath))
            {
                openFileDialog.FileName = defaultFilePath;
                textBoxIn.Text = File.ReadAllText(defaultFilePath);
            }
            else
            {
                textBoxIn.Text = "Файл не найден по пути C:\\DataSprint6\\InPutDataFileTask6V29.txt. Нажмите 'Загрузить файл'.";
            }
        }

        private void buttonLoad_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                textBoxIn.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        private void buttonDone_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(openFileDialog.FileName) || !File.Exists(openFileDialog.FileName))
            {
                MessageBox.Show("Файл не выбран или не существует!", "Ошибка");
                return;
            }

            DataService ds = new DataService();
            string result = ds.CollectTextFromFile(openFileDialog.FileName);
            textBoxOut.Text = result;
        }
    }
}