using System;
using System.Drawing;
using System.Windows.Forms;
using AutoservisApp.Data;
using AutoservisApp.Models;

namespace AutoservisApp
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtCaptcha;
        private Button btnLogin;
        private Button btnExit;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblCaptcha;
        private Label lblCaptchaCode;
        private Button btnRefreshCaptcha;
        private string _currentCaptcha;
        private int _failedAttempts = 0;
        private Timer captchaTimer;

        public LoginForm()
        {
            InitializeComponent();
            GenerateCaptcha();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtCaptcha = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblCaptcha = new Label();
            this.lblCaptchaCode = new Label();
            this.btnRefreshCaptcha = new Button();
            this.captchaTimer = new Timer();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            this.lblTitle.Location = new Point(80, 20);
            this.lblTitle.Size = new Size(240, 29);
            this.lblTitle.Text = "Автосервис";
            this.lblTitle.ForeColor = Color.DarkBlue;
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new Font("Microsoft Sans Serif", 10F);
            this.lblUsername.Location = new Point(50, 70);
            this.lblUsername.Size = new Size(95, 17);
            this.lblUsername.Text = "Пользователь:";

            this.txtUsername.Font = new Font("Microsoft Sans Serif", 10F);
            this.txtUsername.Location = new Point(50, 90);
            this.txtUsername.Size = new Size(300, 23);

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new Font("Microsoft Sans Serif", 10F);
            this.lblPassword.Location = new Point(50, 125);
            this.lblPassword.Size = new Size(61, 17);
            this.lblPassword.Text = "Пароль:";

            this.txtPassword.Font = new Font("Microsoft Sans Serif", 10F);
            this.txtPassword.Location = new Point(50, 145);
            this.txtPassword.Size = new Size(300, 23);
            this.txtPassword.PasswordChar = '*';
            this.lblCaptchaCode.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold);
            this.lblCaptchaCode.Location = new Point(50, 200);
            this.lblCaptchaCode.Size = new Size(150, 40);
            this.lblCaptchaCode.BackColor = Color.LightGray;
            this.lblCaptchaCode.TextAlign = ContentAlignment.MiddleCenter;
            this.lblCaptchaCode.BorderStyle = BorderStyle.FixedSingle;
            this.lblCaptchaCode.ForeColor = Color.DarkRed;

            this.btnRefreshCaptcha.Text = "🔄";
            this.btnRefreshCaptcha.Font = new Font("Microsoft Sans Serif", 12F);
            this.btnRefreshCaptcha.Location = new Point(210, 200);
            this.btnRefreshCaptcha.Size = new Size(40, 40);
            this.btnRefreshCaptcha.BackColor = Color.LightGray;
            this.btnRefreshCaptcha.Click += (s, e) => GenerateCaptcha();

            this.txtCaptcha.Font = new Font("Microsoft Sans Serif", 10F);
            this.txtCaptcha.Location = new Point(260, 207);
            this.txtCaptcha.Size = new Size(90, 23);

            // btnLogin
            this.btnLogin.Font = new Font("Microsoft Sans Serif", 10F);
            this.btnLogin.Location = new Point(100, 260);
            this.btnLogin.Size = new Size(100, 35);
            this.btnLogin.Text = "Вход";
            this.btnLogin.BackColor = Color.LightGreen;
            this.btnLogin.Click += BtnLogin_Click;

            this.btnExit.Font = new Font("Microsoft Sans Serif", 10F);
            this.btnExit.Location = new Point(210, 260);
            this.btnExit.Size = new Size(100, 35);
            this.btnExit.Text = "Выход";
            this.btnExit.BackColor = Color.LightCoral;
            this.btnExit.Click += (s, e) => Application.Exit();

            this.ClientSize = new Size(400, 330);
            this.Controls.AddRange(new Control[] {
                lblTitle, lblUsername, txtUsername, lblPassword, txtPassword,
                lblCaptcha, lblCaptchaCode, btnRefreshCaptcha, txtCaptcha, btnLogin, btnExit
            });
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Text = "Авторизация - Автосервис";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void GenerateCaptcha()
        {
            Random random = new Random();
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ0123456789";
            char[] captchaArray = new char[6];

            for (int i = 0; i < captchaArray.Length; i++)
            {
                captchaArray[i] = chars[random.Next(chars.Length)];
            }

            _currentCaptcha = new string(captchaArray);

            string displayCaptcha = "";
            foreach (char c in _currentCaptcha)
            {
                if (random.Next(2) == 0)
                    displayCaptcha += char.ToLower(c);
                else
                    displayCaptcha += c;
            }

            lblCaptchaCode.Text = displayCaptcha;
            txtCaptcha.Clear();
            txtCaptcha.Focus();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string captchaInput = txtCaptcha.Text.Trim().ToUpper();

            if (captchaInput != _currentCaptcha.ToUpper())
            {
                _failedAttempts++;
                MessageBox.Show("Неверный код капчи! Попробуйте снова.", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                GenerateCaptcha();

                if (_failedAttempts >= 3)
                {
                    btnLogin.Enabled = false;
                    btnRefreshCaptcha.Enabled = false;
                    MessageBox.Show("Слишком много неудачных попыток! Подождите 30 секунд.",
                        "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    captchaTimer.Interval = 30000;
                    captchaTimer.Tick += (s, args) =>
                    {
                        btnLogin.Enabled = true;
                        btnRefreshCaptcha.Enabled = true;
                        _failedAttempts = 0;
                        captchaTimer.Stop();
                    };
                    captchaTimer.Start();
                }
                return;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DatabaseHelper.Authenticate(username, password);

            if (user == null)
            {
                _failedAttempts++;
                MessageBox.Show("Неверное имя пользователя или пароль!", "Ошибка авторизации",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();

                if (_failedAttempts >= 3)
                {
                    GenerateCaptcha();
                    MessageBox.Show("Для продолжения введите капчу.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            _failedAttempts = 0;
            this.Hide();

            Form mainForm = null;
            switch (user.Role)
            {
                case UserRole.Administrator:
                    mainForm = new AdminForm(user);
                    break;
                case UserRole.Receiver:
                    mainForm = new ReceiverForm(user);
                    break;
                case UserRole.RepairMaster:
                    mainForm = new RepairMasterForm(user);
                    break;
            }

            if (mainForm != null)
            {
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
            }
        }
    }
}