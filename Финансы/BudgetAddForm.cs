using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Финансы
{
    public partial class BudgetAddForm : Form
    {
        private ComboBox cbCategories;
        private TextBox txtAmount;
        private ComboBox cbMonthYear;
        private Button btnSave;
        private DB db = new DB();
        public BudgetAddForm()
        {
            InitializeComponent();
            InitializeUI();
        }
        public class Category
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Type { get; set; } // Тип категории (Доход/Расход)

            public override string ToString()
            {
                return $"{Name} ({Type})"; // Отображаем название и тип категории
            }
        }
        private void InitializeUI()
        {
            this.Text = "Добавить новый бюджет";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Комбо-бокс для категорий
            cbCategories = new ComboBox()
            {
                Location = new System.Drawing.Point(20, 20),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Заполняем комбо-бокс категориями
            LoadCategories();

            // Текстовое поле для ввода суммы
            txtAmount = new TextBox()
            {
                Location = new System.Drawing.Point(20, 70),
                Width = 200,
            };
            SetPlaceholderText(txtAmount, "Введите сумму");

            // Комбо-бокс для выбора месяца/года
            cbMonthYear = new ComboBox()
            {
                Location = new System.Drawing.Point(20, 120),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Добавляем возможные значения для месяца/года
            cbMonthYear.Items.Add("2025-04");
            cbMonthYear.Items.Add("2025-05");
            cbMonthYear.Items.Add("2025-06");
            cbMonthYear.SelectedIndex = 0;

            // Кнопка для сохранения бюджета
            btnSave = new Button()
            {
                Text = "Сохранить",
                Location = new System.Drawing.Point(20, 170),
                Width = 200,
                BackColor = System.Drawing.Color.Green,
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            this.Controls.Add(cbCategories);
            this.Controls.Add(txtAmount);
            this.Controls.Add(cbMonthYear);
            this.Controls.Add(btnSave);
        }

        // Устанавливаем текст плейсхолдера
        private void SetPlaceholderText(TextBox textBox, string placeholder)
        {
            textBox.Text = placeholder;
            textBox.ForeColor = System.Drawing.Color.Gray;

            textBox.Enter += (sender, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = System.Drawing.Color.Black;
                }
            };

            textBox.Leave += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }

        // Метод для загрузки категорий
        private void LoadCategories()
        {
            string query = "SELECT id, nazvanie, tip FROM kategorii"; // Подгружаем тип категории
            try
            {
                db.openConnection();
                MySqlCommand cmd = new MySqlCommand(query, db.getConnection());
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // Создаём экземпляр класса Category и добавляем его в ComboBox
                    Category category = new Category()
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Name = reader["nazvanie"].ToString(),
                        Type = reader["tip"].ToString() // Добавляем тип категории
                    };
                    cbCategories.Items.Add(category);
                }
                db.closeConnection();

                if (cbCategories.Items.Count > 0)
                {
                    cbCategories.SelectedIndex = 0; // Выбираем первую категорию по умолчанию
                }
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при загрузке категорий: " + ex.Message);
            }
        }



        // Метод для сохранения бюджета в базу данных
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cbCategories.SelectedIndex == -1 || string.IsNullOrEmpty(txtAmount.Text) || txtAmount.Text == "Введите сумму")
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            // Получаем выбранную категорию
            Category selectedCategory = (Category)cbCategories.SelectedItem;
            int selectedCategoryId = selectedCategory.Id; // Получаем ID категории
            string categoryType = selectedCategory.Type; // Получаем тип категории (Доход/Расход)
            decimal amount = Convert.ToDecimal(txtAmount.Text);
            string monthYear = cbMonthYear.SelectedItem.ToString();

            string query = "INSERT INTO plan_byudzheta (id_kategorii, plana, mesyats_god) VALUES (@categoryId, @amount, @monthYear)";

            try
            {
                db.openConnection();
                MySqlCommand cmd = new MySqlCommand(query, db.getConnection());
                cmd.Parameters.AddWithValue("@categoryId", selectedCategoryId);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@monthYear", monthYear);

                cmd.ExecuteNonQuery();
                db.closeConnection();

                MessageBox.Show("Бюджет успешно добавлен!");
                this.Close(); // Закрываем форму после сохранения
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при добавлении бюджета: " + ex.Message);
            }
        }

    }
}