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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReview_Click(object sender, EventArgs e)
        {
            ReviewForm form = new ReviewForm();
            form.ShowDialog();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.ShowDialog();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Database.Initialize();
            SQLiteConnection.CreateFile("database.db");

            using (SQLiteConnection connection =
                   new SQLiteConnection("Data Source=database.db;Version=3;"))
            {
                connection.Open();

                MessageBox.Show("База данных подключена!");
            }
        }
    }
}
