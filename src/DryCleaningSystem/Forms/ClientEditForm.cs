using System;
using System.Drawing;
using System.Windows.Forms;
using DryCleaningSystem.Data;
using DryCleaningSystem.UI;

namespace DryCleaningSystem.Forms
{
    internal sealed class ClientEditForm : Form
    {
        private readonly Repository _repository;
        private readonly DryCleaningSystem.Data.DryCleaningDataSet.ClientsRow _client;
        private TextBox _lastNameTextBox;
        private TextBox _firstNameTextBox;
        private TextBox _middleNameTextBox;
        private TextBox _phoneTextBox;

        public ClientEditForm(Repository repository, DryCleaningSystem.Data.DryCleaningDataSet.ClientsRow client)
        {
            _repository = repository;
            _client = client;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = _client == null ? "Новый клиент" : "Редактирование клиента";
            ClientSize = new Size(440, 360);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = Theme.BaseFont;

            var title = new Label
            {
                Text = _client == null ? "Карточка клиента" : "Карточка клиента № " + _client.ClientId,
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(22, 18)
            };

            var lastNameLabel = Theme.FieldLabel("Фамилия *");
            lastNameLabel.Location = new Point(22, 62);
            _lastNameTextBox = CreateTextBox(22, 82);

            var firstNameLabel = Theme.FieldLabel("Имя *");
            firstNameLabel.Location = new Point(22, 120);
            _firstNameTextBox = CreateTextBox(22, 140);

            var middleNameLabel = Theme.FieldLabel("Отчество");
            middleNameLabel.Location = new Point(22, 178);
            _middleNameTextBox = CreateTextBox(22, 198);

            var phoneLabel = Theme.FieldLabel("Телефон");
            phoneLabel.Location = new Point(22, 236);
            _phoneTextBox = CreateTextBox(22, 256);
            _phoneTextBox.Width = 240;

            var regularLabel = new Label
            {
                Text = _client != null && _client.IsRegular
                    ? "Постоянный клиент: скидка 3 % на услуги"
                    : "Скидка 3 % предоставляется начиная с третьего обращения",
                ForeColor = _client != null && _client.IsRegular ? Theme.Success : Theme.TextSecondary,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(22, 286),
                Size = new Size(390, 20)
            };

            var saveButton = Theme.PrimaryButton("Сохранить");
            saveButton.Location = new Point(206, 314);
            saveButton.Size = new Size(100, 32);
            saveButton.Click += SaveButtonClick;

            var cancelButton = Theme.SecondaryButton("Отмена");
            cancelButton.Location = new Point(312, 314);
            cancelButton.Size = new Size(100, 32);
            cancelButton.DialogResult = DialogResult.Cancel;

            if (_client != null)
            {
                _lastNameTextBox.Text = _client.LastName;
                _firstNameTextBox.Text = _client.FirstName;
                _middleNameTextBox.Text = _client.IsNull("MiddleName") ? string.Empty : _client.MiddleName;
                _phoneTextBox.Text = _client.IsNull("Phone") ? string.Empty : _client.Phone;
            }

            Controls.Add(title);
            Controls.Add(lastNameLabel);
            Controls.Add(_lastNameTextBox);
            Controls.Add(firstNameLabel);
            Controls.Add(_firstNameTextBox);
            Controls.Add(middleNameLabel);
            Controls.Add(_middleNameTextBox);
            Controls.Add(phoneLabel);
            Controls.Add(_phoneTextBox);
            Controls.Add(regularLabel);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            ResumeLayout(false);
        }

        private TextBox CreateTextBox(int left, int top)
        {
            var textBox = Theme.Input();
            textBox.Location = new Point(left, top);
            textBox.Size = new Size(390, 25);
            return textBox;
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            var lastName = _lastNameTextBox.Text.Trim();
            var firstName = _firstNameTextBox.Text.Trim();

            if (lastName.Length == 0 || firstName.Length == 0)
            {
                MessageBox.Show(this, "Фамилия и имя обязательны для заполнения.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _lastNameTextBox.Focus();
                return;
            }

            try
            {
                if (_client == null)
                {
                    _repository.InsertClient(lastName, firstName,
                        _middleNameTextBox.Text.Trim(), _phoneTextBox.Text.Trim());
                }
                else
                {
                    _repository.UpdateClient(_client.ClientId, lastName, firstName,
                        _middleNameTextBox.Text.Trim(), _phoneTextBox.Text.Trim());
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
    }
}
