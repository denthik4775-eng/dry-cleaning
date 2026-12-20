using System;
using System.Drawing;
using System.Windows.Forms;
using DryCleaningSystem.Data;
using DryCleaningSystem.UI;

namespace DryCleaningSystem.Forms
{
    internal sealed class LoginForm : Form
    {
        private readonly Repository _repository = new Repository();
        private TextBox _loginTextBox;
        private TextBox _passwordTextBox;
        private Label _errorLabel;
        private Button _loginButton;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Вход в систему";
            ClientSize = new Size(460, 470);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = Theme.BaseFont;

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 128,
                BackColor = Theme.Accent
            };

            var titleLabel = new Label
            {
                Text = "ХИМЧИСТКА",
                Font = new Font("Segoe UI Semibold", 23F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(36, 30),
                BackColor = Color.Transparent
            };

            var subtitleLabel = new Label
            {
                Text = "Информационная система учёта заказов",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(214, 234, 241),
                AutoSize = true,
                Location = new Point(38, 82),
                BackColor = Color.Transparent
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(subtitleLabel);

            var loginLabel = new Label
            {
                Text = "Логин",
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(40, 162)
            };

            _loginTextBox = new TextBox
            {
                Location = new Point(40, 185),
                Size = new Size(380, 27),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            var passwordLabel = new Label
            {
                Text = "Пароль",
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(40, 228)
            };

            _passwordTextBox = new TextBox
            {
                Location = new Point(40, 251),
                Size = new Size(380, 27),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            _errorLabel = new Label
            {
                ForeColor = Theme.Danger,
                Location = new Point(40, 290),
                Size = new Size(380, 40),
                Text = string.Empty
            };

            _loginButton = new Button
            {
                Text = "Войти в систему",
                Location = new Point(40, 334),
                Size = new Size(380, 40),
                BackColor = Theme.Accent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10.5F),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            _loginButton.FlatAppearance.BorderSize = 0;
            _loginButton.FlatAppearance.MouseOverBackColor = Theme.AccentDark;
            _loginButton.Click += LoginButtonClick;

           

            var footerLabel = new Label
            {
                Text = "СПб «Колледж Туризма и прикладных технологий» 2026",
                ForeColor = Color.FromArgb(160, 172, 178),
                Font = new Font("Segoe UI", 8F),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 438),
                Size = new Size(460, 20)
            };

            Controls.Add(header);
            Controls.Add(loginLabel);
            Controls.Add(_loginTextBox);
            Controls.Add(passwordLabel);
            Controls.Add(_passwordTextBox);
            Controls.Add(_errorLabel);
            Controls.Add(_loginButton);
            Controls.Add(footerLabel);

            AcceptButton = _loginButton;
            Shown += delegate { _loginTextBox.Focus(); };

            ResumeLayout(false);
        }

        private void LoginButtonClick(object sender, EventArgs e)
        {
            var login = _loginTextBox.Text.Trim();
            var password = _passwordTextBox.Text;

            if (login.Length == 0 || password.Length == 0)
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            _loginButton.Enabled = false;
            try
            {
                var user = _repository.Authenticate(login, password);
                if (user == null)
                {
                    ShowError("Неверный логин или пароль, либо учётная запись отключена.");
                    _passwordTextBox.SelectAll();
                    _passwordTextBox.Focus();
                    return;
                }

                AppSession.User = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                ShowError("Не удалось подключиться к базе данных DryCleaningDB.\r\n" +
                          "Проверьте, что сервер SQL Server запущен.\r\n\r\n" + exception.Message);
            }
            finally
            {
                _loginButton.Enabled = true;
            }
        }

        private void ShowError(string message)
        {
            _errorLabel.Text = message;
        }
    }
}
