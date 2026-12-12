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
    public partial class ReviewForm : Form
    {
        public ReviewForm()
        {
            InitializeComponent();

            Database.Initialize();

            numRating.Minimum = 1;
            numRating.Maximum = 5;

            btnSubmit.Click += btnSubmit_Click;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите ФИО или никнейм!");
                txtName.Focus();
                return;
            }

            // Проверка категории
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            // Проверка текста отзыва
            if (string.IsNullOrWhiteSpace(txtReview.Text))
            {
                MessageBox.Show("Введите текст отзыва!");
                txtReview.Focus();
                return;
            }

            try
            {
                // Сохранение только в SQLite
                Database.SaveReview(
                    txtName.Text.Trim(),
                    cmbCategory.Text,
                    txtReview.Text.Trim(),
                    (int)numRating.Value
                );

                MessageBox.Show(
                    "Ваш отзыв успешно сохранён!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Очистка полей
                txtName.Clear();
                txtReview.Clear();
                cmbCategory.SelectedIndex = -1;
                numRating.Value = 5;

                txtName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void ReviewForm_Load(object sender, EventArgs e)
        {

        }
       
    }
}
