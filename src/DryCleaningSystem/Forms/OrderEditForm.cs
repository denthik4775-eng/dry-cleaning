using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DryCleaningSystem.Data;
using DryCleaningSystem.UI;

namespace DryCleaningSystem.Forms
{
    internal sealed class OrderEditForm : Form
    {
        private readonly Repository _repository;
        private DryCleaningDataSet _data;
        private readonly UserInfo _user;

        private ComboBox _clientComboBox;
        private ComboBox _serviceComboBox;
        private ComboBox _branchComboBox;
        private ComboBox _complexityComboBox;
        private ComboBox _urgencyComboBox;
        private DateTimePicker _acceptedPicker;
        private DateTimePicker _plannedReturnPicker;
        private TextBox _itemTextBox;

        private Label _basePriceValue;
        private Label _complexityValue;
        private Label _urgencyValue;
        private Label _discountValue;
        private Label _totalValue;
        private Label _discountHint;

        public OrderEditForm(Repository repository, DryCleaningDataSet data, UserInfo user)
        {
            _repository = repository;
            _data = data;
            _user = user;
            InitializeComponent();
            BindLookups();
            Recalculate();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Оформление нового заказа";
            ClientSize = new Size(700, 640);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = Theme.BaseFont;

            var title = new Label
            {
                Text = "Приём заказа",
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(22, 16)
            };

            var subtitle = new Label
            {
                Text = "Заполните сведения об изделии и параметрах услуги",
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(24, 44)
            };

            var clientLabel = Theme.FieldLabel("Клиент *");
            clientLabel.Location = new Point(22, 74);

            _clientComboBox = CreateComboBox(22, 94, 520);
            _clientComboBox.DropDownWidth = 620;

            var addClientButton = Theme.SecondaryButton("+ Новый клиент");
            addClientButton.Location = new Point(552, 93);
            addClientButton.Size = new Size(126, 27);
            addClientButton.Click += AddClientButtonClick;

            var serviceLabel = Theme.FieldLabel("Вид услуги *");
            serviceLabel.Location = new Point(22, 132);

            _serviceComboBox = CreateComboBox(22, 152, 656);
            _serviceComboBox.DropDownWidth = 620;

            var branchLabel = Theme.FieldLabel("Филиал *");
            branchLabel.Location = new Point(22, 190);

            _branchComboBox = CreateComboBox(22, 210, 310);

            var complexityLabel = Theme.FieldLabel("Сложность *");
            complexityLabel.Location = new Point(348, 190);

            _complexityComboBox = CreateComboBox(348, 210, 150);

            var urgencyLabel = Theme.FieldLabel("Срочность *");
            urgencyLabel.Location = new Point(514, 190);

            _urgencyComboBox = CreateComboBox(514, 210, 164);

            var acceptedLabel = Theme.FieldLabel("Дата и время приёма *");
            acceptedLabel.Location = new Point(22, 248);

            _acceptedPicker = new DateTimePicker
            {
                Location = new Point(22, 268),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                ShowUpDown = true,
                Font = Theme.BaseFont,
                Value = DateTime.Now
            };

            var plannedLabel = Theme.FieldLabel("Плановая дата возврата *");
            plannedLabel.Location = new Point(240, 248);

            _plannedReturnPicker = new DateTimePicker
            {
                Location = new Point(240, 268),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                ShowUpDown = true,
                Font = Theme.BaseFont,
                Value = DateTime.Today.AddDays(3).AddHours(18)
            };

            var itemLabel = Theme.FieldLabel("Описание изделия *");
            itemLabel.Location = new Point(22, 306);

            _itemTextBox = Theme.Input();
            _itemTextBox.Location = new Point(22, 326);
            _itemTextBox.Size = new Size(656, 56);
            _itemTextBox.Multiline = true;
            _itemTextBox.ScrollBars = ScrollBars.Vertical;

            var priceGroup = new GroupBox
            {
                Text = "Расчёт стоимости",
                Location = new Point(22, 396),
                Size = new Size(656, 182),
                Font = Theme.HeaderFont,
                ForeColor = Theme.TextPrimary,
                BackColor = Color.White
            };

            var basePriceTitle = CreatePriceTitle("Базовая стоимость услуги", 24);
            _basePriceValue = CreatePriceValue(24);

            var complexityTitle = CreatePriceTitle("Надбавка за сложность", 52);
            _complexityValue = CreatePriceValue(52);

            var urgencyTitle = CreatePriceTitle("Надбавка за срочность", 80);
            _urgencyValue = CreatePriceValue(80);

            var discountTitle = CreatePriceTitle("Скидка постоянного клиента", 108);
            _discountValue = CreatePriceValue(108);

            _discountHint = new Label
            {
                ForeColor = Theme.TextSecondary,
                Font = new Font("Segoe UI", 8F),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(300, 105),
                Size = new Size(140, 24)
            };

            var separator = new Label
            {
                BorderStyle = BorderStyle.Fixed3D,
                Location = new Point(18, 136),
                Size = new Size(620, 2),
                Text = string.Empty
            };

            var totalTitle = new Label
            {
                Text = "ИТОГО К ОПЛАТЕ",
                Font = new Font("Segoe UI Semibold", 10F),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 148)
            };

            _totalValue = new Label
            {
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Theme.Accent,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Location = new Point(440, 140),
                Size = new Size(200, 30),
                Text = "0,00 ₽"
            };

            priceGroup.Controls.Add(basePriceTitle);
            priceGroup.Controls.Add(_basePriceValue);
            priceGroup.Controls.Add(complexityTitle);
            priceGroup.Controls.Add(_complexityValue);
            priceGroup.Controls.Add(urgencyTitle);
            priceGroup.Controls.Add(_urgencyValue);
            priceGroup.Controls.Add(discountTitle);
            priceGroup.Controls.Add(_discountValue);
            priceGroup.Controls.Add(_discountHint);
            priceGroup.Controls.Add(separator);
            priceGroup.Controls.Add(totalTitle);
            priceGroup.Controls.Add(_totalValue);

            var saveButton = Theme.PrimaryButton("Оформить заказ");
            saveButton.Location = new Point(474, 592);
            saveButton.Size = new Size(130, 34);
            saveButton.Click += SaveButtonClick;

            var cancelButton = Theme.SecondaryButton("Отмена");
            cancelButton.Location = new Point(610, 592);
            cancelButton.Size = new Size(68, 34);
            cancelButton.DialogResult = DialogResult.Cancel;

            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(clientLabel);
            Controls.Add(_clientComboBox);
            Controls.Add(addClientButton);
            Controls.Add(serviceLabel);
            Controls.Add(_serviceComboBox);
            Controls.Add(branchLabel);
            Controls.Add(_branchComboBox);
            Controls.Add(complexityLabel);
            Controls.Add(_complexityComboBox);
            Controls.Add(urgencyLabel);
            Controls.Add(_urgencyComboBox);
            Controls.Add(acceptedLabel);
            Controls.Add(_acceptedPicker);
            Controls.Add(plannedLabel);
            Controls.Add(_plannedReturnPicker);
            Controls.Add(itemLabel);
            Controls.Add(_itemTextBox);
            Controls.Add(priceGroup);
            Controls.Add(saveButton);
            Controls.Add(cancelButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            ResumeLayout(false);
        }

        private Label CreatePriceTitle(string text, int top)
        {
            return new Label
            {
                Text = text,
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(20, top + 3)
            };
        }

        private Label CreatePriceValue(int top)
        {
            return new Label
            {
                ForeColor = Theme.TextPrimary,
                TextAlign = ContentAlignment.MiddleRight,
                AutoSize = false,
                Location = new Point(430, top),
                Size = new Size(210, 22),
                Text = "0,00 ₽"
            };
        }

        private ComboBox CreateComboBox(int left, int top, int width)
        {
            var comboBox = new ComboBox
            {
                Location = new Point(left, top),
                Size = new Size(width, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.BaseFont
            };
            comboBox.SelectedIndexChanged += delegate { Recalculate(); };
            return comboBox;
        }

        private void BindLookups()
        {
            var selectedClient = _clientComboBox.SelectedItem as LookupItem;
            var selectedService = _serviceComboBox.SelectedItem as LookupItem;
            var selectedBranch = _branchComboBox.SelectedItem as LookupItem;
            var selectedComplexity = _complexityComboBox.SelectedItem as LookupItem;
            var selectedUrgency = _urgencyComboBox.SelectedItem as LookupItem;

            _clientComboBox.DataSource = _data.Clients.Rows.Cast<DryCleaningDataSet.ClientsRow>()
                .Select(row => new LookupItem
                {
                    Id = row.ClientId,
                    Text = string.Format("{0} {1} {2}{3}",
                        row.LastName, row.FirstName,
                        row.IsNull("MiddleName") ? string.Empty : row.MiddleName,
                        row.IsNull("Phone") ? string.Empty : "  •  " + row.Phone)
                })
                .OrderBy(item => item.Text)
                .ToList();

            _serviceComboBox.DataSource = _data.ServiceTypes.Rows.Cast<DryCleaningDataSet.ServiceTypesRow>()
                .OrderBy(row => row.ServiceKind)
                .ThenBy(row => row.Name)
                .Select(row => new LookupItem
                {
                    Id = row.ServiceTypeId,
                    Price = row.BasePrice,
                    Text = string.Format("{0} ({1}) — {2:N2} ₽", row.Name, row.ServiceKind, row.BasePrice)
                })
                .ToList();

            _branchComboBox.DataSource = _data.Branches.Rows.Cast<DryCleaningDataSet.BranchesRow>()
                .OrderBy(row => row.Name)
                .Select(row => new LookupItem { Id = row.BranchId, Text = row.Name })
                .ToList();

            _complexityComboBox.DataSource = _data.ComplexityRates.Rows.Cast<DryCleaningDataSet.ComplexityRatesRow>()
                .OrderBy(row => row.ComplexityRateId)
                .Select(row => new LookupItem
                {
                    Id = row.ComplexityRateId,
                    Percent = row.RatePercent,
                    Text = string.Format("{0} (+{1:0.##} %)", row.Name, row.RatePercent)
                })
                .ToList();

            _urgencyComboBox.DataSource = _data.UrgencyRates.Rows.Cast<DryCleaningDataSet.UrgencyRatesRow>()
                .OrderBy(row => row.UrgencyRateId)
                .Select(row => new LookupItem
                {
                    Id = row.UrgencyRateId,
                    Percent = row.RatePercent,
                    Text = string.Format("{0} (+{1:0.##} %)", row.Name, row.RatePercent)
                })
                .ToList();

            RestoreSelection(_clientComboBox, selectedClient);
            RestoreSelection(_serviceComboBox, selectedService);
            RestoreSelection(_branchComboBox, selectedBranch);
            RestoreSelection(_complexityComboBox, selectedComplexity);
            RestoreSelection(_urgencyComboBox, selectedUrgency);

            if (_branchComboBox.SelectedItem == null && _branchComboBox.Items.Count > 0)
            {
                _branchComboBox.SelectedIndex = 0;
            }

            if (_user.BranchId.HasValue)
            {
                SelectById(_branchComboBox, _user.BranchId.Value);
                _branchComboBox.Enabled = false;
            }
        }

        private static void RestoreSelection(ComboBox comboBox, LookupItem previous)
        {
            if (previous != null)
            {
                SelectById(comboBox, previous.Id);
            }
        }

        private static void SelectById(ComboBox comboBox, int id)
        {
            for (var i = 0; i < comboBox.Items.Count; i++)
            {
                var item = comboBox.Items[i] as LookupItem;
                if (item != null && item.Id == id)
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        private void AddClientButtonClick(object sender, EventArgs e)
        {
            using (var form = new ClientEditForm(_repository, null))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            try
            {
                _data = _repository.LoadAll();
                BindLookups();
                Recalculate();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка обновления данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetClientOrderCount()
        {
            var client = _clientComboBox.SelectedItem as LookupItem;
            if (client == null)
            {
                return 0;
            }

            return _data.vw_OrderDetails.Rows.Cast<DryCleaningDataSet.vw_OrderDetailsRow>()
                .Count(row => row.ClientId == client.Id && row.Status != "Отменён");
        }

        private void Recalculate()
        {
            if (_basePriceValue == null)
            {
                return;
            }

            var service = _serviceComboBox.SelectedItem as LookupItem;
            var complexity = _complexityComboBox.SelectedItem as LookupItem;
            var urgency = _urgencyComboBox.SelectedItem as LookupItem;

            if (service == null)
            {
                return;
            }

            var basePrice = service.Price;
            var complexityPercent = complexity == null ? 0 : complexity.Percent;
            var urgencyPercent = urgency == null ? 0 : urgency.Percent;

            var priorOrders = GetClientOrderCount();
            var discountPercent = priorOrders >= 2 ? 3m : 0m;

            var total = Math.Round(
                basePrice * (1 + complexityPercent / 100m + urgencyPercent / 100m) * (1 - discountPercent / 100m),
                2, MidpointRounding.AwayFromZero);

            _basePriceValue.Text = basePrice.ToString("N2") + " ₽";
            _complexityValue.Text = "+" + (basePrice * complexityPercent / 100m).ToString("N2") + " ₽  (" +
                                    complexityPercent.ToString("0.##") + " %)";
            _urgencyValue.Text = "+" + (basePrice * urgencyPercent / 100m).ToString("N2") + " ₽  (" +
                                 urgencyPercent.ToString("0.##") + " %)";

            if (discountPercent > 0)
            {
                var discountSum = Math.Round(
                    basePrice * (1 + complexityPercent / 100m + urgencyPercent / 100m) * discountPercent / 100m,
                    2, MidpointRounding.AwayFromZero);
                _discountValue.Text = "−" + discountSum.ToString("N2") + " ₽  (3 %)";
                _discountValue.ForeColor = Theme.Success;
                _discountHint.Text = "постоянный клиент";
            }
            else
            {
                _discountValue.Text = "0,00 ₽  (0 %)";
                _discountValue.ForeColor = Theme.TextPrimary;
                _discountHint.Text = "обращений: " + priorOrders + " из 3";
            }

            _totalValue.Text = total.ToString("N2") + " ₽";
        }

        private void SaveButtonClick(object sender, EventArgs e)
        {
            var client = _clientComboBox.SelectedItem as LookupItem;
            var service = _serviceComboBox.SelectedItem as LookupItem;
            var branch = _branchComboBox.SelectedItem as LookupItem;
            var complexity = _complexityComboBox.SelectedItem as LookupItem;
            var urgency = _urgencyComboBox.SelectedItem as LookupItem;

            if (client == null || service == null || branch == null || complexity == null || urgency == null)
            {
                MessageBox.Show(this, "Выберите клиента, услугу, филиал, сложность и срочность.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = _itemTextBox.Text.Trim();
            if (item.Length == 0)
            {
                MessageBox.Show(this, "Укажите описание изделия.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _itemTextBox.Focus();
                return;
            }

            if (_plannedReturnPicker.Value < _acceptedPicker.Value)
            {
                MessageBox.Show(this, "Плановая дата возврата не может быть раньше даты приёма.",
                    "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var priorOrders = GetClientOrderCount();
            var discountPercent = priorOrders >= 2 ? 3m : 0m;
            var basePrice = service.Price;
            var total = Math.Round(
                basePrice * (1 + complexity.Percent / 100m + urgency.Percent / 100m) *
                (1 - discountPercent / 100m), 2, MidpointRounding.AwayFromZero);

            var input = new OrderInput
            {
                ClientId = client.Id,
                ServiceTypeId = service.Id,
                BranchId = branch.Id,
                ComplexityRateId = complexity.Id,
                UrgencyRateId = urgency.Id,
                AcceptedAt = _acceptedPicker.Value,
                PlannedReturnAt = _plannedReturnPicker.Value,
                ItemDescription = item,
                BasePrice = basePrice,
                ComplexityPercent = complexity.Percent,
                UrgencyPercent = urgency.Percent,
                DiscountPercent = discountPercent,
                TotalPrice = total,
                CreatedByUserId = _user.UserId
            };

            try
            {
                _repository.InsertOrder(input);
                if (discountPercent > 0)
                {
                    _repository.SetClientRegular(client.Id);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка сохранения заказа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class LookupItem
        {
            public int Id { get; set; }

            public string Text { get; set; }

            public decimal Price { get; set; }

            public decimal Percent { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
