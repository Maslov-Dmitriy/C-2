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
    public partial class Form1 : Form
    {
        private Label labelTitle, labelDate, labelIncome, labelExpense, labelBalance;
        private Button btnIncome, btnExpense, btnCategories, btnBudget, btnStats, btnExit;

        DB db = new DB();
        public Form1()
        {
            InitializeComponents();
            LoadSummary();
        }
        private void LoadSummary()
        {
            decimal incomeThisMonth = 0;
            decimal expenseThisMonth = 0;
            decimal totalIncome = 0;
            decimal totalExpense = 0;

            try
            {
                db.openConnection();

                // Получаем доходы и расходы за текущий месяц
                string currentMonth = DateTime.Now.ToString("yyyy-MM");

                // Получаем доходы за текущий месяц
                string queryIncomeThisMonth = @"
            SELECT SUM(summa) 
            FROM dohody
            WHERE DATE_FORMAT(data, '%Y-%m') = @currentMonth";

                MySqlCommand cmdIncome = new MySqlCommand(queryIncomeThisMonth, db.getConnection());
                cmdIncome.Parameters.AddWithValue("@currentMonth", currentMonth);
                object resultIncome = cmdIncome.ExecuteScalar();
                if (resultIncome != DBNull.Value)
                    incomeThisMonth = Convert.ToDecimal(resultIncome);

                // Получаем расходы за текущий месяц
                string queryExpenseThisMonth = @"
            SELECT SUM(summa) 
            FROM rashody
            WHERE DATE_FORMAT(data, '%Y-%m') = @currentMonth";

                MySqlCommand cmdExpense = new MySqlCommand(queryExpenseThisMonth, db.getConnection());
                cmdExpense.Parameters.AddWithValue("@currentMonth", currentMonth);
                object resultExpense = cmdExpense.ExecuteScalar();
                if (resultExpense != DBNull.Value)
                    expenseThisMonth = Convert.ToDecimal(resultExpense);

                // Получаем общий доход за всё время
                string queryTotalIncome = @"
            SELECT SUM(summa) 
            FROM dohody";

                MySqlCommand cmdTotalIncome = new MySqlCommand(queryTotalIncome, db.getConnection());
                object resultTotalIncome = cmdTotalIncome.ExecuteScalar();
                if (resultTotalIncome != DBNull.Value)
                    totalIncome = Convert.ToDecimal(resultTotalIncome);

                // Получаем общий расход за всё время
                string queryTotalExpense = @"
            SELECT SUM(summa) 
            FROM rashody";

                MySqlCommand cmdTotalExpense = new MySqlCommand(queryTotalExpense, db.getConnection());
                object resultTotalExpense = cmdTotalExpense.ExecuteScalar();
                if (resultTotalExpense != DBNull.Value)
                    totalExpense = Convert.ToDecimal(resultTotalExpense);

                db.closeConnection();

                // Расчет баланса
                decimal totalBalance = totalIncome - totalExpense;

                // Обновление меток на форме
                labelIncome.Text = $"Доход (за {DateTime.Now.ToString("MM.yyyy")}): {incomeThisMonth:N0} руб";
                labelExpense.Text = $"Расход (за {DateTime.Now.ToString("MM.yyyy")}): {expenseThisMonth:N0} руб";
                labelBalance.Text = $"Баланс (всё время): {totalBalance:N0} руб";
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при загрузке сводки: " + ex.Message);
            }
        }

        private void InitializeComponents()
        {
            this.Text = "Учет личных финансов";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Заголовок
            labelTitle = new Label()
            {
                Text = "УЧЕТ ЛИЧНЫХ ФИНАНСОВ",
                Font = new Font("Arial", 16, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };
            this.Controls.Add(labelTitle);

            // Текущая дата
            labelDate = new Label()
            {
                Text = "Сегодня: " + DateTime.Now.ToString("dd.MM.yyyy"),
                Location = new Point(20, 60),
                AutoSize = true
            };
            this.Controls.Add(labelDate);

            // Сводка
            labelIncome = new Label() { Text = "Доход: 45 000 руб", Location = new Point(20, 90), AutoSize = true };
            labelExpense = new Label() { Text = "Расход: 32 500 руб", Location = new Point(20, 115), AutoSize = true };
            labelBalance = new Label() { Text = "Баланс: 12 500 руб", Location = new Point(20, 140), AutoSize = true };

            this.Controls.Add(labelIncome);
            this.Controls.Add(labelExpense);
            this.Controls.Add(labelBalance);

            // Кнопки
            btnIncome = CreateButton("Доходы", 50, 200);
            btnIncome.Click += (s, e) => new IncomeForm().ShowDialog();

            btnExpense = CreateButton("Расходы", 260, 200);
            btnExpense.Click += (s, e) => new ExpenseForm().ShowDialog();

            btnCategories = CreateButton("Категории", 50, 260);
            btnCategories.Click += (s, e) => new CategoryForm().ShowDialog();

            btnBudget = CreateButton("Бюджет", 260, 260);
            btnBudget.Click += (s, e) => new BudgetForm().ShowDialog();

            btnStats = CreateButton("Статистика", 50, 320);
            btnStats.Click += (s, e) => new StatisticsForm().ShowDialog();

            btnExit = CreateButton("Выход", 260, 320);
            btnExit.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[]
            {
                btnIncome, btnExpense, btnCategories, btnBudget, btnStats, btnExit
            });
        }
        private Button CreateButton(string text, int x, int y)
        {
            return new Button()
            {
                Text = text,
                Size = new Size(160, 40),
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 10, FontStyle.Regular)
            };
        }
    }
}
