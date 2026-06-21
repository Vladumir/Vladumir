using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoservisApp.Data;
using AutoservisApp.Models;

namespace AutoservisApp
{
    public partial class AddUserForm : Form
    {
        private TextBox txtFullName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Button btnSave;
        private Button btnCancel;

        public AddUserForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Добавление пользователя";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int labelWidth = 120;
            int controlWidth = 200;
            int controlLeft = 140;

            Label lblFullName = new Label() { Text = "ФИО:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtFullName = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25) };
            y += 40;

            Label lblUsername = new Label() { Text = "Логин:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtUsername = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25) };
            y += 40;

            Label lblPassword = new Label() { Text = "Пароль:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtPassword = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), PasswordChar = '*' };
            y += 40;

            Label lblRole = new Label() { Text = "Роль:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            cmbRole = new ComboBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Мастер-приёмщик", "Мастер по ремонту" });
            cmbRole.SelectedIndex = 0;
            y += 50;

            btnSave = new Button() { Text = "Добавить", Location = new Point(100, y), Size = new Size(90, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button() { Text = "Отмена", Location = new Point(210, y), Size = new Size(90, 35), BackColor = Color.LightCoral };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblFullName, txtFullName, lblUsername, txtUsername,
                lblPassword, txtPassword, lblRole, cmbRole, btnSave, btnCancel });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existingUsers = DatabaseHelper.GetAllUsers();
            if (existingUsers.Any(u => u.Username == txtUsername.Text))
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserRole role = cmbRole.SelectedItem.ToString() == "Мастер-приёмщик" ? UserRole.Receiver : UserRole.RepairMaster;

            var newUser = new User
            {
                FullName = txtFullName.Text,
                Username = txtUsername.Text,
                Password = txtPassword.Text,
                Role = role
            };

            DatabaseHelper.AddUser(newUser);
            MessageBox.Show($"Пользователь {txtFullName.Text} успешно добавлен!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}