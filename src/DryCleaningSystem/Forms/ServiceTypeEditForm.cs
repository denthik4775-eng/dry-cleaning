using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DryCleaningSystem.Data;
using DryCleaningSystem.UI;

namespace DryCleaningSystem.Forms
{
    internal sealed class ServiceTypeEditForm : Form
    {
        private readonly Repository _repository;
        private readonly DryCleaningSystem.Data.DryCleaningDataSet.ServiceTypesRow _service;
        private TextBox _nameTextBox;
        private ComboBox _kindComboBox;
        private NumericUpDown _priceNumeric;

        public ServiceTypeEditForm(Repository repository,
            DryCleaningSystem.Data.DryCleaningDataSet.ServiceTypesRow service, string[] kinds)
        {
            _repository = repository;
            _service = service;
            InitializeComponent(kinds);
        }

        private void InitializeComponent(string[] kinds)
        {
            SuspendLayout();

            Text = _service == null ? "Новый вид услуги" : "Редактирование вида услуги";
            ClientSize = new Size(460, 320);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = Theme.BaseFont;

            var title = new Label
            {
                Text = _service == null ? "Вид услуги" : "Вид услуги № " + _service.ServiceTypeId,
                Font = new Font("Segoe UI Semibold", 13F),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(22, 18)
            };

            var nameLabel = Theme.FieldLabel("Наименование услуги *");
            nameLabel.Location = new Point(22, 62);

            _nameTextBox = Theme.Input();
            _nameTextBox.Location = new Point(22, 82);
            _nameTextBox.Size = new Size(412, 25);

            var kindLabel = Theme.FieldLabel("Категория (тип услуги) *");
            kindLabel.Location = new Point(22, 118);

            _kindComboBox = new ComboBox
            {
                Location = new Point(22, 138),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDown,
                Font = Theme.BaseFont
            };
            _kindComboBox.Items.AddRange(kinds.Cast<object>().ToArray());

            var priceLabel = Theme.FieldLabel("Базовая стоимость, ₽ *");
            priceLabel.Location = new Point(290, 118);

            _priceNumeric = new NumericUpDown
            {
                Location = new Point(290, 138),
                Size = new Size(144, 25),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 1000000,
                Increment = 50,
                ThousandsSeparator = true,
                Font = Theme.BaseFont,
                TextAlign = HorizontalAlignment.Right
            };

            var hint = new Label
            {
                Text = "Итоговая стоимость рассчитывается с учётом сложности,\r\nсрочности и скидки постоянного клиента.",
                ForeColor = Theme.TextSecondary,
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(22, 180),
                Size = new Size(412, 40)
            };

            var saveButton = Theme.PrimaryButton("Сохранить");
            saveButton.Location = new Point(226, 272);
            saveButton.Size = new Size(100, 32);
            saveButton.Click += SaveButtonClick;

            var cancelButton = Theme.SecondaryButton("Отмена");
            cancelButton.Location = new Point(332, 272);
            cancelButton.Size = new Size(100, 32);
            cancelButton.DialogResult = DialogResult.Cancel;

            if (_service != null)
            {
                _nameTextBox.Text = _service.Name;
                _kindComboBox.Text = _service.ServiceKind;
                _priceNumeric.Value = _service.BasePrice;
            }

            Controls.Add(title);
            Controls.Add(nameLabel);
            Controls.Add(_nameTextBox);
            Controls.Add(kindLabel);
            Controls.Add(_kindComboBox);
            Controls.Add(priceLabel);
            Controls.Add(_priceNumeric);
            Controls.Add(hint);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            ResumeLayout(false);
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            var name = _nameTextBox.Text.Trim();
            var kind = _kindComboBox.Text.Trim();
            var price = _priceNumeric.Value;

            if (name.Length == 0 || kind.Length == 0)
            {
                MessageBox.Show(this, "Заполните наименование и категорию услуги.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (price <= 0)
            {
                MessageBox.Show(this, "Стоимость услуги должна быть больше нуля.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_service == null)
                {
                    _repository.InsertServiceType(name, kind, price);
                }
                else
                {
                    _repository.UpdateServiceType(_service.ServiceTypeId, name, kind, price);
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
