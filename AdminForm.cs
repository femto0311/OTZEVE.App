using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ОТЗЫВЫ.App
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            Database.Initialize();
            LoadReviews();
            LoadStatistics();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadReviews();
        }
        private void LoadReviews()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                        SELECT
                            Id,
                            UserName,
                            Category,
                            ReviewText,
                            Rating,
                            ReviewDate
                        FROM Reviews
                        ORDER BY Id DESC";

                    using (var adapter = new SQLiteDataAdapter(sql, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvReviews.DataSource = null;
                        dgvReviews.Columns.Clear();
                        dgvReviews.AutoGenerateColumns = true;
                        dgvReviews.DataSource = dt;

                        dgvReviews.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;

                        dgvReviews.ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки отзывов: " + ex.Message);
            }
        }
        
        
        private void C(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "database1DataSet.Reviews". При необходимости она может быть перемещена или удалена.
            Database.Initialize();
            LoadReviews();

        }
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
        private void LoadStatistics()
        {
            try
            {
                using (var connection = Database.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                SELECT
                    COUNT(*) AS Total,
                    IFNULL(AVG(Rating), 0) AS Average,
                    SUM(CASE WHEN Rating <= 2 THEN 1 ELSE 0 END) AS Critical
                FROM Reviews;";

                    using (var command = new SQLiteCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotal.Text = "Всего отзывов: " + reader["Total"].ToString();

                            lblAverage.Text = "Средняя оценка: " +
                                Convert.ToDouble(reader["Average"]).ToString("0.0");

                            lblCritical.Text = "Критичесgit --versionких отзывов: " +
                                reader["Critical"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка статистики: " + ex.Message);
            }
        }
    }
}
