using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Финансы
{
    public partial class ExpenseForm : Form
    {
        private Label lblAmount, lblCategory, lblDate, lblDescription;
        private TextBox txtAmount, txtDescription;
        private ComboBox cbCategory;
        private DateTimePicker dpDate;
        private Button btnSave, btnAddCategory;

        DB db = new DB();
        public ExpenseForm()
        {
            InitializeComponents();
            LoadCategories();
        }
        private void InitializeComponents()
        {
            this.Text = "Добавить расход";
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            var title = new Label()
            {
                Text = "Добавление расхода",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(150, 10),
                AutoSize = true
            };
            this.Controls.Add(title);

            // Сумма расхода
            lblAmount = new Label() { Text = "Сумма:", Location = new Point(20, 50), AutoSize = true };
            txtAmount = new TextBox() { Location = new Point(100, 50), Width = 250 };

            // Категория
            lblCategory = new Label() { Text = "Категория:", Location = new Point(20, 80), AutoSize = true };
            cbCategory = new ComboBox() { Location = new Point(100, 80), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };

            // Дата
            lblDate = new Label() { Text = "Дата:", Location = new Point(20, 110), AutoSize = true };
            dpDate = new DateTimePicker() { Location = new Point(100, 110), Width = 250, Format = DateTimePickerFormat.Short };

            // Описание
            lblDescription = new Label() { Text = "Описание:", Location = new Point(20, 140), AutoSize = true };
            txtDescription = new TextBox() { Location = new Point(100, 140), Width = 250, Multiline = true, Height = 60 };

            // Кнопка "Сохранить"
            btnSave = new Button()
            {
                Text = "Сохранить",
                Location = new Point(200, 250),
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 35,
                Width = 100
            };
            btnSave.Click += BtnSave_Click;

            // Кнопка "Добавить категорию"
            btnAddCategory = new Button()
            {
                Text = "Добавить категорию",
                Location = new Point(350, 80),
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Height = 30,
                Width = 130
            };
            btnAddCategory.Click += BtnAddCategory_Click;

            // Добавляем элементы на форму
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(lblCategory);
            this.Controls.Add(cbCategory);
            this.Controls.Add(lblDate);
            this.Controls.Add(dpDate);
            this.Controls.Add(lblDescription);
            this.Controls.Add(txtDescription);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnAddCategory);
        }

        private void LoadCategories()
        {
            // Загрузка категорий из базы данных, фильтруя только расходы
            string query = "SELECT id, nazvanie FROM kategorii WHERE tip = 'Расход'";

            db.openConnection();
            DataTable dt = db.executeQuery(query);
            db.closeConnection();

            // Заполнение ComboBox
            cbCategory.DataSource = dt;
            cbCategory.DisplayMember = "nazvanie";
            cbCategory.ValueMember = "id";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму.");
                return;
            }

            int categoryId = (int)cbCategory.SelectedValue;
            DateTime date = dpDate.Value;
            string description = txtDescription.Text.Trim();

            // Сохранение в базу данных
            string query = $"INSERT INTO rashody (summa, id_kategorii, data, opisanie) " +
                           $"VALUES ({amount}, {categoryId}, '{date.ToString("yyyy-MM-dd")}', '{description.Replace("'", "''")}')";

            db.openConnection();
            db.executeNonQuery(query);
            db.closeConnection();

            MessageBox.Show("Расход добавлен.");
            this.Close();
        }

        private void BtnAddCategory_Click(object sender, EventArgs e)
        {
            // Открытие формы для добавления категории
            CategoryForm categoryForm = new CategoryForm();
            categoryForm.ShowDialog();

            // После того как форма закрыта, обновим категории
            LoadCategories();
        }
    }
}
