using Microsoft.Data.Sqlite;

namespace PhoneBook.Services
{
    public static class DatabaseInitializer
    {
        private const string DatabaseFileName = "PhoneBookDB_Shaposhnikov.db";
        private const string ConnectionString = $"Data Source={DatabaseFileName}";

        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            // Создание таблицы
            var createTable = connection.CreateCommand();
            createTable.CommandText = @"
                CREATE TABLE IF NOT EXISTS Contacts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Phone TEXT NOT NULL
                );
            ";
            createTable.ExecuteNonQuery();

            // Проверка наличия данных
            var checkCount = connection.CreateCommand();
            checkCount.CommandText = "SELECT COUNT(*) FROM Contacts";
            var count = (long)checkCount.ExecuteScalar();

            // Добавление тестовых данных
            if (count == 0)
            {
                var insertData = connection.CreateCommand();
                insertData.CommandText = @"
                    INSERT INTO Contacts (Name, Phone) VALUES 
                        ('Иванов Иван', '+7 (999) 123-45-67'),
                        ('Петрова Мария', '+7 (999) 765-43-21'),
                        ('Сидоров Алексей', '+7 (999) 555-88-99'),
                        ('Кузнецова Анна', '+7 (916) 123-45-67'),
                        ('Смирнов Дмитрий', '+7 (903) 987-65-43');
                ";
                insertData.ExecuteNonQuery();
            }
        }

        public static string GetConnectionString() => ConnectionString;
    }
}