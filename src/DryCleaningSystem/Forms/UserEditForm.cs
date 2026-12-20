using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DryCleaningSystem.Data;
using DryCleaningSystem.UI;

namespace DryCleaningSystem.Forms
{
    internal sealed class UserEditForm : Form
    {
        private readonly Repository _repository;
        private readonly DryCleaningSystem.Data.DryCleaningDataSet.UsersRow _user;
        private readonly DryCleaningSystem.Data.DryCleaningDataSet _data;

        private TextBox _loginTextBox;
        private TextBox _fullNameTextBox;
        private ComboBox _roleComboBox;
        private ComboBox _branchComboBox;
        private TextBox _passwordTextBox;
        private CheckBox _activeCheckBox;
        private Label _passwordHint;

        public UserEditForm(Repository repository,
            DryCleaningSystem.Data.DryCleaningDataSet.UsersRow user,
            DryCleaningSystem.Data.DryCleaningDataSet data)
        {
            _repository = repository;
            _user = user;
            _data = data;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = _user == null ? "Новый пользователь" : "Редактирование пользователя";
            ClientSize = new Size(460, 470);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = Theme.BaseFont;

            var title = new Label
            {
                Text = _user == null ? "Учётная запись" : "Учётная запись № " + _user.UserId,
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(22, 18)
            };

            var loginLabel = Theme.FieldLabel("Логин *");
            loginLabel.Location = new Point(22, 60);
            _loginTextBox = CreateTextBox(22, 80, 412);

            var fullNameLabel = Theme.FieldLabel("ФИО сотрудника *");
            fullNameLabel.Location = new Point(22, 118);
            _fullNameTextBox = CreateTextBox(22, 138, 412);

            var roleLabel = Theme.FieldLabel("Роль *");
            roleLabel.Location = new Point(22, 176);
            _roleComboBox = new ComboBox
            {
                Location = new Point(22, 196),
                Size = new Size(196, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.BaseFont
            };
            _roleComboBox.Items.AddRange(new object[] { "Администратор", "Менеджер", "Приёмщик" });
            _roleComboBox.SelectedIndexChanged += delegate { UpdateBranchAvailability(); };

            var branchLabel = Theme.FieldLabel("Филиал");
            branchLabel.Location = new Point(238, 176);
            _branchComboBox = new ComboBox
            {
                Location = new Point(238, 196),
                Size = new Size(196, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.BaseFont
            };
            _branchComboBox.Items.Add(new BranchItem(0, "Все филиалы"));
            foreach (var branch in _data.Branches.Rows.Cast<DryCleaningSystem.Data.DryCleaningDataSet.BranchesRow>()
                .OrderBy(row => row.Name))
            {
                _branchComboBox.Items.Add(new BranchItem(branch.BranchId, branch.Name));
            }

            var passwordLabel = Theme.FieldLabel("Пароль *");
            passwordLabel.Location = new Point(22, 234);
            _passwordTextBox = CreateTextBox(22, 254, 196);
            _passwordTextBox.UseSystemPasswordChar = true;

            _passwordHint = new Label
            {
                Text = "Минимум 5 символов",
                ForeColor = Theme.TextSecondary,
                Font = new Font("Segoe UI", 8F),
                Location = new Point(238, 258),
                Size = new Size(196, 18)
            };

            _activeCheckBox = new CheckBox
            {
                Text = "Учётная запись активна",
                Location = new Point(22, 292),
                Size = new Size(300, 24),
                Checked = true,
                ForeColor = Theme.TextPrimary
            };

            var hint = new Label
            {
                Text = "Пароль хранится в базе данных в виде хеша SHA-256.",
                ForeColor = Theme.TextSecondary,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(22, 326),
                Size = new Size(412, 20)
            };

            var saveButton = Theme.PrimaryButton("Сохранить");
            saveButton.Location = new Point(226, 420);
            saveButton.Size = new Size(100, 32);
            saveButton.Click += SaveButtonClick;

            var cancelButton = Theme.SecondaryButton("Отмена");
            cancelButton.Location = new Point(332, 420);
            cancelButton.Size = new Size(100, 32);
            cancelButton.DialogResult = DialogResult.Cancel;

            if (_user != null)
            {
                _loginTextBox.Text = _user.Login;
                _fullNameTextBox.Text = _user.FullName;
                _roleComboBox.SelectedItem = _user.Role;
                _passwordHint.Text = "Оставьте пустым, чтобы не менять";
                _activeCheckBox.Checked = _user.IsActive;

                if (!_user.IsNull("BranchId"))
                {
                    SelectBranch(_user.BranchId);
                }
            }
            else
            {
                _roleComboBox.SelectedItem = "Приёмщик";
            }

            if (_branchComboBox.SelectedIndex < 0)
            {
                _branchComboBox.SelectedIndex = 0;
            }

            Controls.Add(title);
            Controls.Add(loginLabel);
            Controls.Add(_loginTextBox);
            Controls.Add(fullNameLabel);
            Controls.Add(_fullNameTextBox);
            Controls.Add(roleLabel);
            Controls.Add(_roleComboBox);
            Controls.Add(branchLabel);
            Controls.Add(_branchComboBox);
            Controls.Add(passwordLabel);
            Controls.Add(_passwordTextBox);
            Controls.Add(_passwordHint);
            Controls.Add(_activeCheckBox);
            Controls.Add(hint);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            UpdateBranchAvailability();

            ResumeLayout(false);
        }

        private TextBox CreateTextBox(int left, int top, int width)
        {
            var textBox = Theme.Input();
            textBox.Location = new Point(left, top);
            textBox.Size = new Size(width, 25);
            return textBox;
        }

        private void SelectBranch(int branchId)
        {
            for (var i = 0; i < _branchComboBox.Items.Count; i++)
            {
                var item = _branchComboBox.Items[i] as BranchItem;
                if (item != null && item.Id == branchId)
                {
                    _branchComboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        private void UpdateBranchAvailability()
        {
            var role = _roleComboBox.SelectedItem as string;
            var required = role == "Приёмщик";
            _branchComboBox.Enabled = required || role != null;

            if (required && _branchComboBox.SelectedIndex <= 0 && _branchComboBox.Items.Count > 1)
            {
                _branchComboBox.SelectedIndex = 1;
            }
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            var login = _loginTextBox.Text.Trim();
            var fullName = _fullNameTextBox.Text.Trim();
            var role = _roleComboBox.SelectedItem as string;
            var password = _passwordTextBox.Text;
            var branchItem = _branchComboBox.SelectedItem as BranchItem;
            var branchId = branchItem == null || branchItem.Id == 0 ? (int?)null : branchItem.Id;

            if (login.Length == 0 || fullName.Length == 0 || role == null)
            {
                MessageBox.Show(this, "Заполните логин, ФИО и роль.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((_user == null || _passwordTextBox.Text.Length > 0) && password.Length < 5)
            {
                MessageBox.Show(this, "Пароль должен содержать не менее 5 символов.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (role == "Приёмщик" && !branchId.HasValue)
            {
                MessageBox.Show(this, "Для приёмщика необходимо указать филиал.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hash = password.Length > 0 ? PasswordHasher.ComputeHash(password) : null;

            try
            {
                if (_user == null)
                {
                    _repository.InsertUser(login, hash, role, fullName, branchId, _activeCheckBox.Checked);
                }
                else
                {
                    _repository.UpdateUser(_user.UserId, login, hash, role, fullName, branchId,
                        _activeCheckBox.Checked);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка сохранения",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class BranchItem
        {
            public BranchItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; private set; }

            public string Name { get; private set; }

            public override string ToString()
            {
                return Name;
            }
        }
    }
}
