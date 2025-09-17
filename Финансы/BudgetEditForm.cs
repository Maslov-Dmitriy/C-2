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
    public partial class BudgetEditForm : Form
    {
        private ComboBox cbCategory;
        private ComboBox cbMonthYear;
        private TextBox tbBudgetAmount;
        private Button btnSave;
        private Label lblCategory;
        private Label lblMonthYear;
        private Label lblBudgetAmount;
        private CheckBox cbZakryt;

        DB db = new DB();
        public BudgetEditForm()
        {
            InitializeComponents();
            this.Text = "Редактирование бюджета";
            this.Load += BudgetEditForm_Load;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }
        private void BudgetEditForm_Load(object sender, EventArgs e)
        {
            // Загрузим все категории и месяцы для редактирования
            LoadCategories();
            LoadMonthYear();
        }
        private void LoadCategories()
        {
            try
            {
                db.openConnection();
                string query = "SELECT id, nazvanie, tip FROM kategorii"; // Получаем ещё и тип
                MySqlCommand cmd = new MySqlCommand(query, db.getConnection());
                MySqlDataReader reader = cmd.ExecuteReader();

                cbCategory.Items.Clear();

                while (reader.Read())
                {
                    string name = reader["nazvanie"].ToString();
                    string type = reader["tip"].ToString(); // Доход или Расход
                    cbCategory.Items.Add($"{name} ({type})");
                }

                db.closeConnection();
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при загрузке категорий: " + ex.Message);
            }
        }


        private void LoadMonthYear()
        {
            cbMonthYear.Items.Clear();

            DateTime now = DateTime.Now;

            // Прошлый месяц
            DateTime previousMonth = now.AddMonths(-1);
            cbMonthYear.Items.Add(previousMonth.ToString("yyyy-MM"));

            // Текущий месяц
            cbMonthYear.Items.Add(now.ToString("yyyy-MM"));

            // Следующий месяц
            DateTime nextMonth = now.AddMonths(1);
            cbMonthYear.Items.Add(nextMonth.ToString("yyyy-MM"));

            cbMonthYear.SelectedIndex = 1; // По умолчанию выбираем текущий месяц
        }


        // Сохраняем изменения после выбора категории и редактирования
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cbCategory.SelectedItem == null || cbMonthYear.SelectedItem == null || string.IsNullOrEmpty(tbBudgetAmount.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.");
                return;
            }

            // Разделим "название (тип)" на просто "название"
            string selectedCategory = cbCategory.SelectedItem.ToString();
            string cleanCategoryName = selectedCategory.Split('(')[0].Trim();

            string selectedMonthYear = cbMonthYear.SelectedItem.ToString();
            string newAmount = tbBudgetAmount.Text;

            try
            {
                db.openConnection();

                // Проверка существования категории в базе данных
                string checkCategoryQuery = "SELECT COUNT(*) FROM kategorii WHERE nazvanie = @category";
                MySqlCommand checkCmd = new MySqlCommand(checkCategoryQuery, db.getConnection());
                checkCmd.Parameters.AddWithValue("@category", cleanCategoryName);
                int categoryCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (categoryCount == 0)
                {
                    MessageBox.Show("Выбранная категория не существует в базе данных.");
                    db.closeConnection();
                    return;
                }
                // Получаем ID категории по названию
                string getCategoryIdQuery = "SELECT id FROM kategorii WHERE nazvanie = @category LIMIT 1";
                MySqlCommand getCategoryIdCmd = new MySqlCommand(getCategoryIdQuery, db.getConnection());
                getCategoryIdCmd.Parameters.AddWithValue("@category", cleanCategoryName);
                int categoryId = Convert.ToInt32(getCategoryIdCmd.ExecuteScalar());

                // Обновляем план бюджета
                string updateQuery = @"
    UPDATE plan_byudzheta 
    SET plana = @newAmount, zakryt = @zakryt
    WHERE id_kategorii = @categoryId
    AND mesyats_god = @monthYear";

                MySqlCommand cmd = new MySqlCommand(updateQuery, db.getConnection());
                cmd.Parameters.AddWithValue("@newAmount", newAmount);
                cmd.Parameters.AddWithValue("@categoryId", categoryId); // Используем ID категории
                cmd.Parameters.AddWithValue("@monthYear", selectedMonthYear);
                cmd.Parameters.AddWithValue("@zakryt", cbZakryt.Checked);


                int rowsAffected = cmd.ExecuteNonQuery();
                db.closeConnection();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Данные успешно обновлены.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при обновлении данных.");
                }
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при сохранении изменений: " + ex.Message);
            }
        }



        private void InitializeComponents()
        {
            this.cbCategory = new ComboBox();
            this.cbMonthYear = new ComboBox();
            this.tbBudgetAmount = new TextBox();
            this.btnSave = new Button();
            this.lblCategory = new Label();
            this.lblMonthYear = new Label();
            this.lblBudgetAmount = new Label();

            // Настройки метки для категории
            lblCategory.Location = new Point(20, 20);
            lblCategory.Text = "Введите категорию:";
            lblCategory.AutoSize = true;

            // Настройки ComboBox для категорий
            cbCategory.Location = new Point(20, 40);
            cbCategory.Width = 200;
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            // Настройки метки для месяца/года
            lblMonthYear.Location = new Point(20, 80);
            lblMonthYear.Text = "Введите месяц/год:";
            lblMonthYear.AutoSize = true;

            // Настройки ComboBox для месяцев/годов
            cbMonthYear.Location = new Point(20, 100);
            cbMonthYear.Width = 200;
            cbMonthYear.DropDownStyle = ComboBoxStyle.DropDownList;

            // Настройки метки для суммы бюджета
            lblBudgetAmount.Location = new Point(20, 140);
            lblBudgetAmount.Text = "Введите планируемую сумму:";
            lblBudgetAmount.AutoSize = true;

            // Настройки TextBox для суммы
            tbBudgetAmount.Location = new Point(20, 160);
            tbBudgetAmount.Width = 200;

            // Настройки кнопки сохранения
            btnSave.Location = new Point(20, 230);
            btnSave.Text = "Сохранить изменения";
            btnSave.Click += btnSave_Click;
            // Чекбокс "Бюджет закрыт"
            cbZakryt = new CheckBox();
            cbZakryt.Text = "Бюджет закрыт";
            cbZakryt.Location = new Point(20, 190);
            cbZakryt.AutoSize = true;
            this.Controls.Add(cbZakryt);


            // Добавляем элементы на форму
            this.Controls.Add(lblCategory);
            this.Controls.Add(cbCategory);
            this.Controls.Add(lblMonthYear);
            this.Controls.Add(cbMonthYear);
            this.Controls.Add(lblBudgetAmount);
            this.Controls.Add(tbBudgetAmount);
            this.Controls.Add(btnSave);
        }
    }
}