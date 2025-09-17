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
    public partial class CategoryForm : Form
    {
        private Label labelName, labelType;
        private TextBox textName;
        private ComboBox comboType;
        private Button btnSave;

        DB db = new DB();
        public CategoryForm()
        {
            InitializeComponents();
        }
        private void InitializeComponents()
        {
            this.Text = "Добавить категорию";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            labelName = CreateLabel("Название категории:", 30, 30);
            textName = new TextBox() { Location = new Point(180, 30), Width = 150 };

            labelType = CreateLabel("Тип категории:", 30, 80);
            comboType = new ComboBox()
            {
                Location = new Point(180, 80),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboType.Items.AddRange(new string[] { "Доход", "Расход" });
            comboType.SelectedIndex = 0;

            btnSave = new Button()
            {
                Text = "Сохранить",
                Location = new Point(140, 140),
                Size = new Size(100, 35)
            };
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[]
            {
                labelName, textName, labelType, comboType, btnSave
            });
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label()
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string name = textName.Text.Trim();
            string type = comboType.SelectedItem.ToString();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название категории.");
                return;
            }

            string query = $"INSERT INTO kategorii (nazvanie, tip) VALUES ('{name.Replace("'", "''")}', '{type}')";

            db.openConnection();
            db.executeNonQuery(query);
            db.closeConnection();

            MessageBox.Show("Категория добавлена.");
            this.Close();
        }
    }
}
