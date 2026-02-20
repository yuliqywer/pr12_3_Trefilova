using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr12
{
    public partial class Form1 : Form
    {
        Sportsman[] sportsmans = new Sportsman[10];
        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();
            for (int i = 0; i < 10; i++)
            {
                sportsmans[i] = new Sportsman();
            }
            UpdateDataGridView();
        }
        private void SetupDataGridView()
        {
            dataGridView1.ColumnCount = 8;
            dataGridView1.Columns[0].Name = "Фамилия";
            dataGridView1.Columns[1].Name = "Имя";
            dataGridView1.Columns[2].Name = "Отчество";
            dataGridView1.Columns[3].Name = "Вид спорта";
            dataGridView1.Columns[4].Name = "Пол (М/Ж)";
            dataGridView1.Columns[5].Name = "Дата рождения";
            dataGridView1.Columns[6].Name = "Рост (см)";
            dataGridView1.Columns[7].Name = "Вес (кг)";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowCount = 10;
        }
        private void UpdateDataGridView()
        {
            for (int i = 0; i < 10; i++)
            {
                dataGridView1.Rows[i].Cells[0].Value = sportsmans[i].lastName;
                dataGridView1.Rows[i].Cells[1].Value = sportsmans[i].firstName;
                dataGridView1.Rows[i].Cells[2].Value = sportsmans[i].patronymic;
                dataGridView1.Rows[i].Cells[3].Value = sportsmans[i].sport;
                dataGridView1.Rows[i].Cells[4].Value = sportsmans[i].gender;
                dataGridView1.Rows[i].Cells[5].Value = sportsmans[i].birthDate.ToShortDateString();
                dataGridView1.Rows[i].Cells[6].Value = sportsmans[i].height;
                dataGridView1.Rows[i].Cells[7].Value = sportsmans[i].weight;
            }
        }
        private void SaveFromDataGridView()
        {
            for (int i = 0; i < 10; i++)
            {
                try
                {
                    sportsmans[i].lastName = dataGridView1.Rows[i].Cells[0].Value?.ToString() ?? "";
                    sportsmans[i].firstName = dataGridView1.Rows[i].Cells[1].Value?.ToString() ?? "";
                    sportsmans[i].patronymic = dataGridView1.Rows[i].Cells[2].Value?.ToString() ?? "";
                    sportsmans[i].sport = dataGridView1.Rows[i].Cells[3].Value?.ToString() ?? "";
                    sportsmans[i].gender = dataGridView1.Rows[i].Cells[4].Value?.ToString() ?? "М";

                    if (DateTime.TryParse(dataGridView1.Rows[i].Cells[5].Value?.ToString(), out DateTime bd))
                        sportsmans[i].birthDate = bd;

                    if (int.TryParse(dataGridView1.Rows[i].Cells[6].Value?.ToString(), out int h))
                        sportsmans[i].height = h;

                    if (double.TryParse(dataGridView1.Rows[i].Cells[7].Value?.ToString(), out double w))
                        sportsmans[i].weight = w;
                }
                catch { }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFromDataGridView();
            listBox1.Items.Clear();
            listBox1.Font = new Font("Courier New", 10); // Моноширинный шрифт для выравнивания

            for (int i = 0; i < 10; i++)
            {
                listBox1.Items.Add($"Спортсмен {i + 1}:");
                listBox1.Items.Add($"ФИО:           {sportsmans[i].lastName} {sportsmans[i].firstName} {sportsmans[i].patronymic}");
                listBox1.Items.Add($"Вид спорта:    {sportsmans[i].sport}");
                listBox1.Items.Add($"Пол:           {sportsmans[i].gender}");
                listBox1.Items.Add($"Дата рождения: {sportsmans[i].birthDate.ToShortDateString()}");
                listBox1.Items.Add($"Возраст:       {sportsmans[i].GetAge()} лет");
                listBox1.Items.Add($"Рост:          {sportsmans[i].height} см");
                listBox1.Items.Add($"Вес:           {sportsmans[i].weight} кг");
                listBox1.Items.Add($"ИМТ:           {sportsmans[i].GetBMI():F2}");
                listBox1.Items.Add($"По Броку:      {sportsmans[i].IdealWeightBrock():F2} кг");
                listBox1.Items.Add($"По Куперу:     {sportsmans[i].IdealWeightCooper():F2} кг");
                listBox1.Items.Add("──────────────────────────────────");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SaveFromDataGridView();

            if (dataGridView1.CurrentRow != null)
            {
                int index = dataGridView1.CurrentRow.Index;
                if (index >= 0 && index < 10)
                {
                    listBox1.Items.Clear();
                    listBox1.Font = new Font("Courier New", 10);

                    listBox1.Items.Add($"Спортсмен {index + 1}:");
                    listBox1.Items.Add($"ФИО:           {sportsmans[index].lastName} {sportsmans[index].firstName} {sportsmans[index].patronymic}");
                    listBox1.Items.Add($"Вид спорта:    {sportsmans[index].sport}");
                    listBox1.Items.Add($"Пол:           {sportsmans[index].gender}");
                    listBox1.Items.Add($"Дата рождения: {sportsmans[index].birthDate.ToShortDateString()}");
                    listBox1.Items.Add($"Возраст:       {sportsmans[index].GetAge()} лет");
                    listBox1.Items.Add($"Рост:          {sportsmans[index].height} см");
                    listBox1.Items.Add($"Вес:           {sportsmans[index].weight} кг");
                    listBox1.Items.Add($"ИМТ:           {sportsmans[index].GetBMI():F2}");
                    listBox1.Items.Add($"По Броку:      {sportsmans[index].IdealWeightBrock():F2} кг");
                    listBox1.Items.Add($"По Куперу:     {sportsmans[index].IdealWeightCooper():F2} кг");
                }
            }
        }
    }
}
