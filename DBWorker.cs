using System;
using System.Data.SQLite;

namespace SomeProject
{
    internal static class DBWorker
    {
        private static readonly string path =
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); // Получаем путь к папке «Мои документы»Именно там будет храниться файл базы данных

        private static string GetConnectionString(string filename) // Метод для формирования строки подключения к БД Принимает имя файла базы данных
        {
            return $"Data Source={path}\\{filename};"; // строка подключния к бд
        }

        // Создание БД и таблицы
        public static void InitDB(string filename)
        {
            using var conn = new SQLiteConnection(GetConnectionString(filename)); // Создаём соединение с SQLite
            conn.Open(); // Открываем соединение с базой данных

            var cmd = conn.CreateCommand(); // Создаём SQL-команду, связанную с этим соединением
            cmd.CommandText = // текст SQL-запросов
                @"CREATE TABLE IF NOT EXISTS Product(        //SQL-команда создания таблицы Product, если её ещё нет
                    id INTEGER PRIMARY KEY AUTOINCREMENT,    // id — уникальный идентификатор продукта Автоматически увеличивается
                    ProductName TEXT NOT NULL,               // Название продукта, строка, не может быть пустой
                    Proteins INTEGER NOT NULL,               // Белки (целое число)
                    Fats INTEGER NOT NULL,                   // Жиры (целое число)
                    Carbs INTEGER NOT NULL,                  // Углеводы (целое число)
                    Calories INTEGER NOT NULL                // Калории (целое число)
                );";
            cmd.ExecuteNonQuery(); // Выполняем SQL-запрос
        }

        // Добавление продукта в бд
        public static void AddProduct( 
            string filename, // Имя файла базы данных
            string name,     // Название продукта
            int proteins,    // белки
            int fats,        // жиры
            int carbs,       // углеводы
            int calories)    // калории
        { 
            using var conn = new SQLiteConnection(GetConnectionString(filename)); // создаем и автоматически управляем соединением
            conn.Open(); // открываем соединение

            var cmd = conn.CreateCommand(); // создаем sql команду
            cmd.CommandText =               // задаем SQL запрос
                @"INSERT INTO Product       // Команда вставки новой строки в таблицу Product
                  (ProductName, Proteins, Fats, Carbs, Calories) // Указываем столбцы таблицы
                  VALUES (@n, @p, @f, @c, @cal);"; // Значения задаются через параметры (защита от SQL-инъекций)

            cmd.Parameters.AddWithValue("@n", name); // Передаём имя продукта в параметр @n
            cmd.Parameters.AddWithValue("@p", proteins); // Передаём белки
            cmd.Parameters.AddWithValue("@f", fats); //  Передаём жиры
            cmd.Parameters.AddWithValue("@c", carbs); //  Передаём углеводы
            cmd.Parameters.AddWithValue("@cal", calories); // Передаём калории

            cmd.ExecuteNonQuery(); // Выполняем команду добавления
        }

        // Чтение всех продуктов
        public static SQLiteDataReader GetProducts(string filename) // Метод получения всех продуктов Возвращает SQLiteDataReader
        {
            var conn = new SQLiteConnection(GetConnectionString(filename)); // Создаём соединение (без using, т.к. оно закроется позже)
            conn.Open();

            var cmd = conn.CreateCommand(); // Создаём SQL-команду
            cmd.CommandText = "SELECT * FROM Product;"; // SQL-запрос: выбрать все записи из таблицы Product

            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection); // Выполняем запрос и возвращаем результат.Соединение закроется автоматически после закрытия reader
        }


        public static void DeleteProduct(string filename, int id) // Метод удаления продукта по id
        {
            using var conn = new SQLiteConnection(GetConnectionString(filename)); // Создаём соединение
            conn.Open();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Product WHERE id = @id;"; // SQL-команда удаления записи по id
            cmd.Parameters.AddWithValue("@id", id); // Передаём id продукта, который нужно удалить

            cmd.ExecuteNonQuery(); 
        }

    }
}
