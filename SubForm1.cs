using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SomeProject
{
    public partial class SubForm1 : Form
    {
        public SubForm1()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtProdName.Text))
                        throw new Exception("Введите имя продукта");

                    if (!int.TryParse(txtProts.Text, out int p) ||
                        !int.TryParse(txtFats.Text, out int f) ||
                        !int.TryParse(txtCarbs.Text, out int c) ||
                        !int.TryParse(txtCalories.Text, out int cal))
                        throw new Exception("БЖУ и калории должны быть числами");

                    DBWorker.AddProduct(
                    Form1.filename,
                        txtProdName.Text,
                        p, f, c, cal);

                    MessageBox.Show("Продукт добавлен");
                    LoadProducts(); // ОБНОВЛЕНИЕ СПИСКА

                    txtProdName.Clear();
                    txtProts.Clear();
                    txtFats.Clear();
                    txtCarbs.Clear();
                    txtCalories.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void LoadProducts()
        {
            using var reader = DBWorker.GetProducts(Form1.filename);

            var table = new DataTable();
            table.Load(reader);        // читаем SQLiteDataReader в DataTable

            dataGridView1.DataSource = table; // показываем в таблице
        }

        
        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            // Проверяем: выбрана ли строка
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукт для удаления");
                return;
            }

            // Берём id из первой ячейки выбранной строки
            int id = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["id"].Value
            );

            // Подтверждение
            if (MessageBox.Show("Удалить продукт?",
                "Подтверждение",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                DBWorker.DeleteProduct(Form1.filename, id);
                LoadProducts(); // обновляем список
            }
        }
    }
}

