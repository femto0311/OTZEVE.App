using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ОТЗЫВЫ.App
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            txtPassword.PasswordChar = '*';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = "газява";
            string password = "657";

            if (txtLogin.Text == login &&
                txtPassword.Text == password)
            {
                MessageBox.Show("Приветики админ!!!!!!!!!!");

                this.Hide();

                using (AdminForm admin = new AdminForm())
                {
                    admin.ShowDialog();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Неверный логин или пароль!",
                    "Ошибка авторизации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

