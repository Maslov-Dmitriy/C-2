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
    public partial class StatisticsForm : Form
    {
        private ComboBox cbMonthYear;
        private ComboBox cbTypeFilter;
        private TextBox tbSearch;
        private Button btnRefresh;
        private DataGridView dgvStatistics;
        private Label lblMonth;
        private Label lblSearch;
        private Label lblType;

        DB db = new DB();
        public StatisticsForm()
        {
            InitializeComponents();
            this.Text = "Статистика бюджета";
            this.Load += StatisticsForm_Load;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        private void StatisticsForm_Load(object sender, EventArgs e)
        {
            LoadMonthYear();
            LoadStatistics();
        }
        private void InitializeComponents()
        {
            lblMonth = new Label();
            lblMonth.Text = "Месяц:";
            lblMonth.Location = new Point(20, 20);
            lblMonth.Size = new Size(100, 25);

            cbMonthYear = new ComboBox();
            cbMonthYear.Location = new Point(125, 20);
            cbMonthYear.Size = new Size(120, 30);
            cbMonthYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMonthYear.SelectedIndexChanged += (s, e) => LoadStatistics();

            lblType = new Label();
            lblType.Text = "Тип:";
            lblType.Location = new Point(265, 20);
            lblType.Size = new Size(40, 25);

            cbTypeFilter = new ComboBox();
            cbTypeFilter.Location = new Point(310, 20);
            cbTypeFilter.Size = new Size(100, 30);
            cbTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTypeFilter.Items.AddRange(new string[] { "Все", "Доход", "Расход" });
            cbTypeFilter.SelectedIndex = 0;
            cbTypeFilter.SelectedIndexChanged += (s, e) => LoadStatistics();

            lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.Location = new Point(420, 20);
            lblSearch.Size = new Size(50, 25);

            tbSearch = new TextBox();
            tbSearch.Location = new Point(500, 20);
            tbSearch.Size = new Size(150, 30);
            tbSearch.TextChanged += (s, e) => LoadStatistics();

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(300, 60);
            btnRefresh.Size = new Size(90, 30);
            btnRefresh.Click += (s, e) => LoadStatistics();

            dgvStatistics = new DataGridView();
            dgvStatistics.Location = new Point(20, 100);
            dgvStatistics.Size = new Size(660, 350);
            dgvStatistics.ReadOnly = true;
            dgvStatistics.AllowUserToAddRows = false;
            dgvStatistics.AllowUserToDeleteRows = false;
            dgvStatistics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(lblMonth);
            this.Controls.Add(cbMonthYear);
            this.Controls.Add(lblType);
            this.Controls.Add(cbTypeFilter);
            this.Controls.Add(lblSearch);
            this.Controls.Add(tbSearch);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvStatistics);
            this.Size = new Size(720, 480);
        }

        private void LoadMonthYear()
        {
            cbMonthYear.Items.Clear();

            DateTime now = DateTime.Now;
            cbMonthYear.Items.Add(now.AddMonths(-1).ToString("yyyy-MM"));
            cbMonthYear.Items.Add(now.ToString("yyyy-MM"));
            cbMonthYear.Items.Add(now.AddMonths(1).ToString("yyyy-MM"));

            cbMonthYear.SelectedIndex = 1; // текущий месяц
        }

        private void LoadStatistics()
        {
            if (cbMonthYear.SelectedItem == null)
                return;

            string selectedMonth = cbMonthYear.SelectedItem.ToString();
            string selectedType = cbTypeFilter.SelectedItem.ToString();
            string searchText = tbSearch.Text.Trim();

            try
            {
                db.openConnection();

                string query = @"
                    SELECT 
                        k.nazvanie AS Категория,
                        k.tip AS Тип,
                        SUM(pb.plana) AS Сумма
                    FROM plan_byudzheta pb
                    JOIN kategorii k ON pb.id_kategorii = k.id
                    WHERE pb.mesyats_god = @monthYear
                ";

                if (selectedType != "Все")
                {
                    query += " AND k.tip = @type ";
                }
                if (!string.IsNullOrEmpty(searchText))
                {
                    query += " AND k.nazvanie LIKE @search ";
                }

                query += " GROUP BY k.nazvanie, k.tip ORDER BY k.tip, k.nazvanie";

                MySqlCommand cmd = new MySqlCommand(query, db.getConnection());
                cmd.Parameters.AddWithValue("@monthYear", selectedMonth);

                if (selectedType != "Все")
                {
                    cmd.Parameters.AddWithValue("@type", selectedType);
                }
                if (!string.IsNullOrEmpty(searchText))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                }

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvStatistics.DataSource = table;

                db.closeConnection();
            }
            catch (Exception ex)
            {
                db.closeConnection();
                MessageBox.Show("Ошибка при загрузке статистики: " + ex.Message);
            }
        }
    }
}

