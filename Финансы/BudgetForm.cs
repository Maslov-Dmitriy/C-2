using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace Финансы
{
    public partial class BudgetForm : Form
    {
        private Label lblMonthYear;
        private ComboBox cbMonthYear;
        private Chart chartBudget;
        private Button btnUpdate;
        private Button btnAddBudget;
        private Button btnEditBudget;
        private string selectedCategoryForEdit = ""; // Категория для редактирования

        DB db = new DB();

        public BudgetForm()
        {
            InitializeComponents();
            this.Load += BudgetForm_Load;
        }
        private void BudgetForm_Load(object sender, EventArgs e)
        {
            LoadBudgetData();
        }

        private void InitializeComponents()
        {
            this.Text = "График бюджета";
            this.Size = new Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            lblMonthYear = new Label()
            {
                Text = "Выберите месяц/год:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            cbMonthYear = new ComboBox()
            {
                Location = new Point(180, 15),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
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

            cbMonthYear.SelectedIndex = 1; // Выбираем текущий месяц по умолчанию

            // Добавляем обработчик выбора месяца
            cbMonthYear.SelectedIndexChanged += (s, e) => LoadBudgetData();

            btnUpdate = new Button()
            {
                Text = "Обновить",
                Location = new Point(350, 15),
                BackColor = Color.Teal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 30,
                Width = 100
            };
            btnUpdate.Click += (s, e) => LoadBudgetData();

            btnAddBudget = new Button()
            {
                Text = "Добавить новый бюджет",
                Location = new Point(460, 15),
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 30,
                Width = 180
            };
            btnAddBudget.Click += (s, e) => OpenBudgetFormForAdd();

            btnEditBudget = new Button()
            {
                Text = "Редактировать бюджет",
                Location = new Point(650, 15),
                BackColor = Color.Orange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Height = 30,
                Width = 150
            };
            btnEditBudget.Click += (s, e) => OpenBudgetFormForEdit();

            chartBudget = new Chart()
            {
                Location = new Point(20, 60),
                Size = new Size(740, 480)
            };
            ChartArea chartArea = new ChartArea("BudgetArea");
            chartBudget.ChartAreas.Add(chartArea);
            chartBudget.Legends.Add(new Legend("Legend"));

            this.Controls.Add(lblMonthYear);
            this.Controls.Add(cbMonthYear);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnAddBudget);
            this.Controls.Add(btnEditBudget);
            this.Controls.Add(chartBudget);
        }

        private void LoadBudgetData()
        {
            if (cbMonthYear.SelectedItem == null)
            {
                MessageBox.Show("Выберите месяц/год.");
                return;
            }

            string selectedMonthYear = cbMonthYear.SelectedItem.ToString();

            string query = @"
    SELECT 
        pb.plana,
        IFNULL(k.nazvanie, 'Без категории') AS Category,
        k.tip AS CategoryType
    FROM plan_byudzheta pb
    LEFT JOIN kategorii k ON pb.id_kategorii = k.id
    WHERE pb.mesyats_god = @monthYear AND pb.zakryt = FALSE";

            try
            {
                db.openConnection();
                MySqlCommand cmd = new MySqlCommand(query, db.getConnection());
                cmd.Parameters.AddWithValue("@monthYear", selectedMonthYear);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                db.closeConnection();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для выбранного месяца/года.");
                    chartBudget.Series.Clear();
                    return;
                }

                // Создание данных для графика
                Series plannedSeries = new Series("План")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.SteelBlue
                };

                Series actualSeries = new Series("Факт")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.Orange
                };

                Series diffSeries = new Series("Разница")
                {
                    ChartType = SeriesChartType.Column,
                    Color = Color.DarkGreen
                };

                foreach (DataRow row in dt.Rows)
                {
                    string rawCategoryName = row["Category"].ToString();
                    string categoryType = row["CategoryType"]?.ToString() ?? "";
                    string categoryName = $"{rawCategoryName} ({categoryType})";

                    decimal planned = Convert.ToDecimal(row["plana"]);
                    decimal actual = 0;

                    // Получаем фактические данные для текущей категории
                    string actualQuery = categoryType == "Доход" ?
                        @"SELECT IFNULL(SUM(summa), 0) FROM dohody d 
                  INNER JOIN kategorii k ON d.id_kategorii = k.id 
                  WHERE k.nazvanie = @catName AND DATE_FORMAT(d.data, '%Y-%m') = @monthYear" :
                        @"SELECT IFNULL(SUM(summa), 0) FROM rashody r 
                  INNER JOIN kategorii k ON r.id_kategorii = k.id 
                  WHERE k.nazvanie = @catName AND DATE_FORMAT(r.data, '%Y-%m') = @monthYear";

                    MySqlCommand actualCmd = new MySqlCommand(actualQuery, db.getConnection());
                    actualCmd.Parameters.AddWithValue("@catName", rawCategoryName); // Используем rawCategoryName без привязки типа
                    actualCmd.Parameters.AddWithValue("@monthYear", selectedMonthYear);

                    db.openConnection();
                    object result = actualCmd.ExecuteScalar();
                    db.closeConnection();

                    actual = result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    decimal diff = planned - actual;

                    plannedSeries.Points.AddXY(categoryName, planned);
                    actualSeries.Points.AddXY(categoryName, actual);
                    diffSeries.Points.AddXY(categoryName, diff);
                }

                chartBudget.Series.Clear();
                chartBudget.Series.Add(plannedSeries);
                chartBudget.Series.Add(actualSeries);
                chartBudget.Series.Add(diffSeries);

                // Добавление меток значений над каждым столбцом
                AddLabelsToSeries(plannedSeries);
                AddLabelsToSeries(actualSeries);
                AddLabelsToSeries(diffSeries);
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при загрузке графика: " + ex.Message);
            }
        }

        private void AddLabelsToSeries(Series series)
        {
            foreach (DataPoint point in series.Points)
            {
                point.IsValueShownAsLabel = true;
                point.Label = point.YValues[0].ToString("0.##"); // Отображаем число с двумя знаками после запятой
                point.LabelForeColor = Color.Black;
                point.LabelBackColor = Color.White;
                point.LabelBorderColor = Color.Black;
                point.LabelBorderWidth = 1;
            }
        }
        private void OpenBudgetFormForAdd()
        {
            // Открытие формы для добавления нового бюджета
            BudgetAddForm budgetEntryForm = new BudgetAddForm();
            budgetEntryForm.FormClosed += (s, e) => LoadBudgetData();
            budgetEntryForm.ShowDialog();
        }
        private void OpenBudgetFormForEdit()
        {
            // Открытие формы редактирования
            BudgetEditForm budgetEntryForm = new BudgetEditForm();
            budgetEntryForm.FormClosed += (s, e) => LoadBudgetData(); // Перезагружаем данные после закрытия
            budgetEntryForm.ShowDialog(); // Показываем форму для редактирования
        }
    }
}