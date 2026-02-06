using System;
using System.Windows.Forms;
using System.Data.SQLite;

namespace SomeProject
{
    public partial class Form1 : Form
    {
        public static string filename = "TESTProd.db";// Имя БД

        private SubForm1 subform1; // переменная для формы"добавить продукты"
        private SubForm2 subform2; // перем. для ф. "список продуктов

        public Form1()
        {
            InitializeComponent(); // создает элиментв интерфейса(кнопки, панели и тд)

            // Создаём БД при запуске
            DBWorker.InitDB(filename);
        }

        // Кнопка "Добавить продукт"
        private void button1_Click(object sender, EventArgs e)
        {
            // если форма еще не создана или была закрыта
            if (subform1 == null || subform1.IsDisposed)
                subform1 = new SubForm1(); // создаем новую форму 

            ShowSubForm(subform1);
        }

        // Кнопка "Список продуктов"
        private void button2_Click(object sender, EventArgs e)
        {
            // если форма еще не создана или была закрыта
            if (subform2 == null || subform2.IsDisposed)
                subform2 = new SubForm2();  // создаем новую форму 

            ShowSubForm(subform2); // показываем форму внутри главного окна
        }

        // Универсальный метод отображения подформ
        private void ShowSubForm(Form f)
        {
            MainPanel.Controls.Clear(); // Удаляем всё из центральной панели
            f.TopLevel = false;   // Говорим форме, что она НЕ отдельное окно
            f.FormBorderStyle = FormBorderStyle.None;  // Убираем рамку окна
            f.Dock = DockStyle.Fill; // Растягиваем форму на всю панель
            MainPanel.Controls.Add(f); // Добавляем форму в панель
            f.Show();   // Показываем форму
        }
    }
}


