using System;
using System.Data.SQLite;

public class Database
{
    private static string connectionString = "Data Source=reviews.db;Version=3;";

    public static SQLiteConnection GetConnection()
    {
        return new SQLiteConnection(connectionString);
    }

    // Создание таблицы
    public static void Initialize()
    {
        using (var connection = GetConnection())
        {
            connection.Open();

            string sql = @"
CREATE TABLE IF NOT EXISTS Reviews (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserName TEXT NOT NULL,
    Category TEXT NOT NULL,
    ReviewText TEXT NOT NULL,
    Rating INTEGER NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    ReviewDate TEXT DEFAULT CURRENT_TIMESTAMP
);";

            using (var command = new SQLiteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }

    // Сохранение отзыва
    public static void SaveReview(
        string userName,
        string category,
        string reviewText,
        int rating)
    {
        using (var connection = GetConnection())
        {
            connection.Open();

            string sql = @"
                INSERT INTO Reviews
                (UserName, Category, ReviewText, Rating)
                VALUES
                (@UserName, @Category, @ReviewText, @Rating);";

            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@UserName", userName);
                command.Parameters.AddWithValue("@Category", category);
                command.Parameters.AddWithValue("@ReviewText", reviewText);
                command.Parameters.AddWithValue("@Rating", rating);

                command.ExecuteNonQuery();
            }
        }
    }
}