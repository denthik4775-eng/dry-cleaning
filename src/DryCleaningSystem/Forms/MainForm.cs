using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DryCleaningSystem.Data;
using DryCleaningSystem.UI;

namespace DryCleaningSystem.Forms
{
    internal sealed class MainForm : Form
    {
        private readonly UserInfo _user;
        private readonly Repository _repository = new Repository();
        private DryCleaningDataSet _data;
        private DataTable _userViewTable;
        private Font _boldFont;

        private TabControl _tabs;
        private TabPage _ordersPage;
        private TabPage _clientsPage;
        private TabPage _servicesPage;
        private TabPage _reportsPage;
        private TabPage _usersPage;

        private BindingSource _ordersSource;
        private BindingSource _clientsSource;
        private BindingSource _servicesSource;
        private BindingSource _statsSource;
        private BindingSource _serviceStatsSource;
        private BindingSource _usersSource;

        private DataGridView _ordersGrid;
        private DataGridView _clientsGrid;
        private DataGridView _servicesGrid;
        private DataGridView _statsGrid;
        private DataGridView _serviceStatsGrid;
        private DataGridView _usersGrid;

        private ComboBox _branchFilter;
        private ComboBox _statusFilter;
        private TextBox _orderSearch;
        private TextBox _clientSearch;
        private Label _ordersInfo;
        private Label _clientsInfo;
        private Label _servicesInfo;
        private Label _usersInfo;

        private Button _readyButton;
        private Button _issueButton;
        private Button _cancelOrderButton;

        private BarChartPanel _chart;
        private Label _cardOrders;
        private Label _cardRevenue;
        private Label _cardAverage;
        private Label _cardRegular;

        private ToolStripStatusLabel _statusLabel;

        public MainForm(UserInfo user)
        {
            _user = user;
            InitializeComponent();
            Shown += delegate { LoadData(); };
        }

        public bool LogoutRequested { get; private set; }

        private void InitializeComponent()
        {
            SuspendLayout();

            Text = "Информационная система «Химчистка»";
            ClientSize = new Size(1340, 840);
            MinimumSize = new Size(1120, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.WindowBack;
            Font = Theme.BaseFont;
            _boldFont = new Font("Segoe UI", 9F, FontStyle.Bold);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Theme.WindowBack,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var menu = BuildMenu();
            var header = BuildHeader();

            _tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Point(18, 6),
                Margin = new Padding(0)
            };

            BuildOrdersPage();
            BuildClientsPage();
            BuildServicesPage();
            BuildReportsPage();

            if (_user.Role == "Администратор")
            {
                BuildUsersPage();
            }

            _statusLabel = new ToolStripStatusLabel
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "Готово"
            };

            var statusStrip = new StatusStrip
            {
                Dock = DockStyle.Fill,
                SizingGrip = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 8.5F),
                Padding = new Padding(8, 0, 8, 0)
            };
            statusStrip.Items.Add(_statusLabel);
            statusStrip.Items.Add(new ToolStripStatusLabel(
                "Сервер: localhost · БД: DryCleaningDB · " + DateTime.Now.ToString("dd.MM.yyyy")));

            root.Controls.Add(menu, 0, 0);
            root.Controls.Add(header, 0, 1);
            root.Controls.Add(_tabs, 0, 2);
            root.Controls.Add(statusStrip, 0, 3);
            Controls.Add(root);
            MainMenuStrip = menu;
            ResumeLayout(false);
        }

        private MenuStrip BuildMenu()
        {
            var menu = new MenuStrip
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F),
                Padding = new Padding(10, 3, 0, 3),
                Margin = new Padding(0)
            };

            var fileMenu = new ToolStripMenuItem("Файл");
            var logoutItem = new ToolStripMenuItem("Сменить пользователя");
            logoutItem.Click += delegate
            {
                LogoutRequested = true;
                Close();
            };
            var exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += delegate { Close(); };
            fileMenu.DropDownItems.Add(logoutItem);
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add(exitItem);

            var ordersMenu = new ToolStripMenuItem("Заказы");
            var newOrderItem = new ToolStripMenuItem("Оформить заказ");
            newOrderItem.Click += delegate { CreateOrder(); };
            var refreshItem = new ToolStripMenuItem("Обновить данные");
            refreshItem.ShortcutKeys = Keys.F5;
            refreshItem.Click += delegate { LoadData(); };
            ordersMenu.DropDownItems.Add(newOrderItem);
            ordersMenu.DropDownItems.Add(refreshItem);

            var directoriesMenu = new ToolStripMenuItem("Справочники");
            var clientsItem = new ToolStripMenuItem("Клиенты");
            clientsItem.Click += delegate { _tabs.SelectedTab = _clientsPage; };
            var servicesItem = new ToolStripMenuItem("Виды услуг");
            servicesItem.Click += delegate { _tabs.SelectedTab = _servicesPage; };
            directoriesMenu.DropDownItems.Add(clientsItem);
            directoriesMenu.DropDownItems.Add(servicesItem);

            var reportsMenu = new ToolStripMenuItem("Отчёты");
            var refreshReportsItem = new ToolStripMenuItem("Обновить отчёты");
            refreshReportsItem.Click += delegate
            {
                RefreshStatistics();
                _tabs.SelectedTab = _reportsPage;
            };
            reportsMenu.DropDownItems.Add(refreshReportsItem);

            var helpMenu = new ToolStripMenuItem("Справка");
            var aboutItem = new ToolStripMenuItem("О программе");
            aboutItem.Click += delegate
            {
                MessageBox.Show(this,
                    "Информационная система «Химчистка»\r\n" +
                    "Версия 1.0\r\n\r\n" +
                    "Курсовой проект по МДК 05.02\r\n" +
                    "«Разработка кода информационных систем»\r\n\r\n" +
                    "Студент: Кузьмин Данила Дмитриевич, группа 424\r\n" +
                    "Специальность 09.02.07",
                    "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            helpMenu.DropDownItems.Add(aboutItem);

            menu.Items.Add(fileMenu);
            menu.Items.Add(ordersMenu);
            menu.Items.Add(directoriesMenu);
            menu.Items.Add(reportsMenu);

            if (_user.Role == "Администратор")
            {
                var adminMenu = new ToolStripMenuItem("Администрирование");
                var usersItem = new ToolStripMenuItem("Пользователи системы");
                usersItem.Click += delegate { _tabs.SelectedTab = _usersPage; };
                adminMenu.DropDownItems.Add(usersItem);
                menu.Items.Add(adminMenu);
            }

            menu.Items.Add(helpMenu);
            return menu;
        }

        private Panel BuildHeader()
        {
            var header = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Accent,
                Margin = new Padding(0)
            };

            var appCaption = new Label
            {
                Text = "ИНФОРМАЦИОННАЯ СИСТЕМА",
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(200, 226, 236),
                AutoSize = true,
                Location = new Point(22, 10),
                BackColor = Color.Transparent
            };

            var appTitle = new Label
            {
                Text = "Химчистка",
                Font = new Font("Segoe UI Semibold", 19F),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(19, 25),
                BackColor = Color.Transparent
            };

            var rightPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 440,
                BackColor = Color.Transparent
            };

            var userLabel = new Label
            {
                Text = _user.FullName,
                Font = new Font("Segoe UI Semibold", 10F),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Dock = DockStyle.Top,
                Height = 34,
                Padding = new Padding(0, 8, 18, 0)
            };

            var roleText = _user.Role + (_user.BranchName == null ? "  •  все филиалы" : "  •  " + _user.BranchName);
            var roleLabel = new Label
            {
                Text = roleText,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(205, 230, 238),
                TextAlign = ContentAlignment.TopRight,
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 0, 19, 0)
            };

            rightPanel.Controls.Add(roleLabel);
            rightPanel.Controls.Add(userLabel);

            header.Controls.Add(rightPanel);
            header.Controls.Add(appCaption);
            header.Controls.Add(appTitle);
            return header;
        }

        private Panel CreateTitlePanel(string title, string subtitle)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            panel.Controls.Add(new Label
            {
                Text = title,
                Font = new Font("Segoe UI Semibold", 14F),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(16, 12)
            });

            panel.Controls.Add(new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Theme.TextSecondary,
                AutoSize = true,
                Location = new Point(18, 39)
            });

            return panel;
        }

        private static Panel CreateGridHost(DataGridView grid)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 0)
            };
            panel.Controls.Add(grid);
            return panel;
        }

        private static FlowLayoutPanel CreateActionBar()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(10, 10, 10, 8),
                Margin = new Padding(0)
            };
        }

        private static Label FilterLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = Theme.TextSecondary,
                Margin = new Padding(6, 7, 4, 0)
            };
        }

        // ------------------------------------------------------------------
        // Страница заказов
        // ------------------------------------------------------------------

        private void BuildOrdersPage()
        {
            _ordersPage = new TabPage("Заказы")
            {
                BackColor = Theme.WindowBack,
                Padding = new Padding(10)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));

            layout.Controls.Add(CreateTitlePanel("Заказы",
                "Приём изделий, контроль готовности, выдача и отмена заказов"), 0, 0);

            var filters = CreateActionBar();
            filters.Padding = new Padding(10, 11, 10, 8);

            _branchFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 170,
                Font = Theme.BaseFont,
                Margin = new Padding(0, 2, 8, 0)
            };
            _branchFilter.SelectedIndexChanged += delegate { ApplyOrdersFilter(); };

            _statusFilter = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 140,
                Font = Theme.BaseFont,
                Margin = new Padding(0, 2, 8, 0)
            };
            _statusFilter.Items.AddRange(new object[] { "Все статусы", "Принят", "Готов", "Выдан", "Отменён" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.SelectedIndexChanged += delegate { ApplyOrdersFilter(); };

            _orderSearch = Theme.Input();
            _orderSearch.Width = 280;
            _orderSearch.Margin = new Padding(0, 2, 8, 0);
            _orderSearch.TextChanged += delegate { ApplyOrdersFilter(); };

            var resetButton = Theme.SecondaryButton("Сбросить");
            resetButton.Margin = new Padding(0, 1, 0, 0);
            resetButton.Click += delegate
            {
                _statusFilter.SelectedIndex = 0;
                _orderSearch.Text = string.Empty;
                if (!_user.BranchId.HasValue)
                {
                    _branchFilter.SelectedIndex = 0;
                }
            };

            filters.Controls.Add(FilterLabel("Филиал:"));
            filters.Controls.Add(_branchFilter);
            filters.Controls.Add(FilterLabel("Статус:"));
            filters.Controls.Add(_statusFilter);
            filters.Controls.Add(FilterLabel("Поиск:"));
            filters.Controls.Add(_orderSearch);
            filters.Controls.Add(resetButton);

            layout.Controls.Add(filters, 0, 1);

            _ordersGrid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0) };
            Theme.StyleGrid(_ordersGrid);
            _ordersGrid.Columns.Add(Theme.TextColumn("OrderId", "№", 34,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _ordersGrid.Columns.Add(Theme.TextColumn("AcceptedAt", "Дата приёма", 72, "dd.MM.yyyy HH:mm"));
            _ordersGrid.Columns.Add(Theme.TextColumn("ClientFIO", "Клиент", 130));
            _ordersGrid.Columns.Add(Theme.TextColumn("Phone", "Телефон", 74));
            _ordersGrid.Columns.Add(Theme.TextColumn("ServiceName", "Услуга", 118));
            _ordersGrid.Columns.Add(Theme.TextColumn("ItemDescription", "Изделие", 132));
            _ordersGrid.Columns.Add(Theme.TextColumn("BranchName", "Филиал", 68));
            _ordersGrid.Columns.Add(Theme.TextColumn("ComplexityName", "Сложность", 66));
            _ordersGrid.Columns.Add(Theme.TextColumn("UrgencyName", "Срочность", 66));
            _ordersGrid.Columns.Add(Theme.TextColumn("DiscountPercent", "Скидка, %", 44, "0.##",
                DataGridViewContentAlignment.MiddleRight));
            _ordersGrid.Columns.Add(Theme.TextColumn("TotalPrice", "Сумма, ₽", 66, "N2",
                DataGridViewContentAlignment.MiddleRight));
            _ordersGrid.Columns.Add(Theme.TextColumn("Status", "Статус", 58,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _ordersGrid.Columns.Add(Theme.TextColumn("ReturnedAt", "Выдан", 72, "dd.MM.yyyy HH:mm"));
            _ordersGrid.CellFormatting += OrdersGridCellFormatting;
            _ordersGrid.SelectionChanged += delegate { UpdateOrderButtons(); };
            _ordersGrid.CellDoubleClick += delegate { ShowOrderCard(); };

            _ordersSource = new BindingSource();
            _ordersGrid.DataSource = _ordersSource;

            layout.Controls.Add(CreateGridHost(_ordersGrid), 0, 2);

            var actions = CreateActionBar();
            actions.Padding = new Padding(10, 9, 10, 8);

            var newOrderButton = Theme.PrimaryButton("Оформить заказ");
            newOrderButton.Click += delegate { CreateOrder(); };

            _readyButton = Theme.SecondaryButton("Готов к выдаче");
            _readyButton.Click += delegate { ChangeStatus("Готов"); };

            _issueButton = Theme.SecondaryButton("Выдать");
            _issueButton.Click += delegate { ChangeStatus("Выдан"); };

            _cancelOrderButton = Theme.SecondaryButton("Отменить заказ");
            _cancelOrderButton.Click += delegate { ChangeStatus("Отменён"); };

            var refreshButton = Theme.SecondaryButton("Обновить");
            refreshButton.Click += delegate { LoadData(); };

            _ordersInfo = new Label
            {
                AutoSize = true,
                ForeColor = Theme.TextSecondary,
                Margin = new Padding(18, 8, 0, 0)
            };

            actions.Controls.Add(newOrderButton);
            actions.Controls.Add(_readyButton);
            actions.Controls.Add(_issueButton);
            actions.Controls.Add(_cancelOrderButton);
            actions.Controls.Add(refreshButton);
            actions.Controls.Add(_ordersInfo);

            layout.Controls.Add(actions, 0, 3);

            _ordersPage.Controls.Add(layout);
            _tabs.TabPages.Add(_ordersPage);
        }

        private void OrdersGridCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.ColumnIndex < 0)
            {
                return;
            }

            if (_ordersGrid.Columns[e.ColumnIndex].DataPropertyName != "Status")
            {
                return;
            }

            var status = e.Value.ToString();
            switch (status)
            {
                case "Принят":
                    e.CellStyle.ForeColor = Color.FromArgb(23, 105, 170);
                    break;
                case "Готов":
                    e.CellStyle.ForeColor = Theme.Warning;
                    break;
                case "Выдан":
                    e.CellStyle.ForeColor = Theme.Success;
                    break;
                case "Отменён":
                    e.CellStyle.ForeColor = Theme.Danger;
                    break;
                default:
                    return;
            }

            e.CellStyle.Font = _boldFont;
        }

        // ------------------------------------------------------------------
        // Страница клиентов
        // ------------------------------------------------------------------

        private void BuildClientsPage()
        {
            _clientsPage = new TabPage("Клиенты")
            {
                BackColor = Theme.WindowBack,
                Padding = new Padding(10)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(CreateTitlePanel("Клиенты",
                "База клиентов химчистки и признак постоянного клиента"), 0, 0);

            var actions = CreateActionBar();
            actions.Padding = new Padding(10, 11, 10, 8);

            _clientSearch = Theme.Input();
            _clientSearch.Width = 300;
            _clientSearch.Margin = new Padding(0, 2, 10, 0);
            _clientSearch.TextChanged += delegate { ApplyClientsFilter(); };

            var addButton = Theme.PrimaryButton("Добавить клиента");
            addButton.Click += delegate { EditClient(null); };
            var editButton = Theme.SecondaryButton("Изменить");
            editButton.Click += delegate
            {
                var row = GetSelectedClient();
                if (row != null)
                {
                    EditClient(row);
                }
            };
            var deleteButton = Theme.SecondaryButton("Удалить");
            deleteButton.Click += delegate { DeleteClient(); };
            var refreshButton = Theme.SecondaryButton("Обновить");
            refreshButton.Click += delegate { LoadData(); };

            _clientsInfo = new Label
            {
                AutoSize = true,
                ForeColor = Theme.TextSecondary,
                Margin = new Padding(16, 8, 0, 0)
            };

            actions.Controls.Add(FilterLabel("Поиск:"));
            actions.Controls.Add(_clientSearch);
            actions.Controls.Add(addButton);
            actions.Controls.Add(editButton);
            actions.Controls.Add(deleteButton);
            actions.Controls.Add(refreshButton);
            actions.Controls.Add(_clientsInfo);
            layout.Controls.Add(actions, 0, 1);

            _clientsGrid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0) };
            Theme.StyleGrid(_clientsGrid);
            _clientsGrid.Columns.Add(Theme.TextColumn("ClientId", "№", 36,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _clientsGrid.Columns.Add(Theme.TextColumn("LastName", "Фамилия", 95));
            _clientsGrid.Columns.Add(Theme.TextColumn("FirstName", "Имя", 85));
            _clientsGrid.Columns.Add(Theme.TextColumn("MiddleName", "Отчество", 95));
            _clientsGrid.Columns.Add(Theme.TextColumn("Phone", "Телефон", 110));
            _clientsGrid.Columns.Add(Theme.CheckColumn("IsRegular", "Постоянный", 55));
            _clientsGrid.Columns.Add(Theme.TextColumn("OrdersCount", "Заказов", 50,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _clientsGrid.Columns.Add(Theme.TextColumn("CreatedAt", "Дата регистрации", 90, "dd.MM.yyyy"));
            _clientsGrid.CellDoubleClick += delegate
            {
                var row = GetSelectedClient();
                if (row != null)
                {
                    EditClient(row);
                }
            };

            _clientsSource = new BindingSource();
            _clientsGrid.DataSource = _clientsSource;

            layout.Controls.Add(CreateGridHost(_clientsGrid), 0, 2);
            _clientsPage.Controls.Add(layout);
            _tabs.TabPages.Add(_clientsPage);
        }

        private void ApplyClientsFilter()
        {
            if (_clientsSource == null || _data == null)
            {
                return;
            }

            var text = _clientSearch.Text.Trim().Replace("'", "''");
            _clientsSource.Filter = text.Length == 0
                ? null
                : string.Format(
                    "LastName LIKE '%{0}%' OR FirstName LIKE '%{0}%' OR MiddleName LIKE '%{0}%' OR Phone LIKE '%{0}%'",
                    text);

            var visible = _clientsSource.Count;
            var total = _data.Clients.Count;
            var regular = _data.Clients.Rows.Cast<DryCleaningDataSet.ClientsRow>().Count(row => row.IsRegular);
            _clientsInfo.Text = string.Format("Показано: {0} из {1} · постоянных: {2}", visible, total, regular);
        }

        // ------------------------------------------------------------------
        // Страница видов услуг
        // ------------------------------------------------------------------

        private void BuildServicesPage()
        {
            _servicesPage = new TabPage("Виды услуг")
            {
                BackColor = Theme.WindowBack,
                Padding = new Padding(10)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(CreateTitlePanel("Виды услуг",
                "Прайс-лист химчистки: категории, базовые стоимости и надбавки"), 0, 0);

            var actions = CreateActionBar();
            actions.Padding = new Padding(10, 11, 10, 8);

            var addButton = Theme.PrimaryButton("Добавить услугу");
            addButton.Click += delegate { EditServiceType(null); };
            var editButton = Theme.SecondaryButton("Изменить");
            editButton.Click += delegate
            {
                var row = GetSelectedServiceType();
                if (row != null)
                {
                    EditServiceType(row);
                }
            };
            var deleteButton = Theme.SecondaryButton("Удалить");
            deleteButton.Click += delegate { DeleteServiceType(); };
            var refreshButton = Theme.SecondaryButton("Обновить");
            refreshButton.Click += delegate { LoadData(); };

            _servicesInfo = new Label
            {
                AutoSize = true,
                ForeColor = Theme.TextSecondary,
                Margin = new Padding(16, 8, 0, 0)
            };

            actions.Controls.Add(addButton);
            actions.Controls.Add(editButton);
            actions.Controls.Add(deleteButton);
            actions.Controls.Add(refreshButton);
            actions.Controls.Add(_servicesInfo);

            if (_user.Role == "Приёмщик")
            {
                addButton.Visible = false;
                editButton.Visible = false;
                deleteButton.Visible = false;
            }

            layout.Controls.Add(actions, 0, 1);

            _servicesGrid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0) };
            Theme.StyleGrid(_servicesGrid);
            _servicesGrid.Columns.Add(Theme.TextColumn("ServiceTypeId", "№", 36,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _servicesGrid.Columns.Add(Theme.TextColumn("Name", "Наименование услуги", 200));
            _servicesGrid.Columns.Add(Theme.TextColumn("ServiceKind", "Категория", 120));
            _servicesGrid.Columns.Add(Theme.TextColumn("BasePrice", "Базовая стоимость, ₽", 100, "N2",
                DataGridViewContentAlignment.MiddleRight));
            _servicesGrid.Columns.Add(Theme.TextColumn("OrdersCount", "Заказов", 60,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _servicesGrid.CellDoubleClick += delegate
            {
                if (_user.Role == "Приёмщик")
                {
                    return;
                }

                var row = GetSelectedServiceType();
                if (row != null)
                {
                    EditServiceType(row);
                }
            };

            _servicesSource = new BindingSource();
            _servicesGrid.DataSource = _servicesSource;

            layout.Controls.Add(CreateGridHost(_servicesGrid), 0, 2);
            _servicesPage.Controls.Add(layout);
            _tabs.TabPages.Add(_servicesPage);
        }

        // ------------------------------------------------------------------
        // Страница отчётов
        // ------------------------------------------------------------------

        private void BuildReportsPage()
        {
            _reportsPage = new TabPage("Отчёты")
            {
                BackColor = Theme.WindowBack,
                Padding = new Padding(10)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 262F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var titlePanel = CreateTitlePanel("Отчёты и статистика",
                "Показатели работы филиалов и популярность услуг");
            layout.Controls.Add(titlePanel, 0, 0);

            var cards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Theme.WindowBack,
                Margin = new Padding(0)
            };
            for (var i = 0; i < 4; i++)
            {
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }

            cards.Controls.Add(CreateCard("ЗАКАЗОВ", out _cardOrders), 0, 0);
            cards.Controls.Add(CreateCard("ВЫРУЧКА, ₽", out _cardRevenue), 1, 0);
            cards.Controls.Add(CreateCard("СРЕДНИЙ ЧЕК, ₽", out _cardAverage), 2, 0);
            cards.Controls.Add(CreateCard("ПОСТОЯННЫХ КЛИЕНТОВ", out _cardRegular), 3, 0);
            layout.Controls.Add(cards, 0, 1);

            var chartHost = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 8, 0, 0),
                Padding = new Padding(12, 8, 12, 12)
            };
            chartHost.Controls.Add(new Label
            {
                Text = "Выручка по филиалам, ₽",
                Font = Theme.HeaderFont,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 24
            });
            _chart = new BarChartPanel { Dock = DockStyle.Fill };
            chartHost.Controls.Add(_chart);
            _chart.BringToFront();
            layout.Controls.Add(chartHost, 0, 2);

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                BackColor = Theme.Border,
                Margin = new Padding(0, 8, 0, 0)
            };
            split.Resize += delegate
            {
                try
                {
                    split.SplitterDistance = Math.Max(300, (int)(split.Width * 0.55));
                }
                catch (InvalidOperationException)
                {
                    // размеры ещё не рассчитаны
                }
            };

            split.Panel1.BackColor = Color.White;
            split.Panel1.Padding = new Padding(12, 8, 12, 12);
            split.Panel1.Controls.Add(CreateStatisticsGrid());
            split.Panel1.Controls.Add(CreateSectionLabel("Статистика по филиалам"));

            split.Panel2.BackColor = Color.White;
            split.Panel2.Padding = new Padding(12, 8, 12, 12);
            split.Panel2.Controls.Add(CreateServiceStatisticsGrid());
            split.Panel2.Controls.Add(CreateSectionLabel("Популярность услуг"));

            layout.Controls.Add(split, 0, 3);

            _reportsPage.Controls.Add(layout);
            _tabs.TabPages.Add(_reportsPage);
        }

        private static Panel CreateCard(string caption, out Label valueLabel)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(14, 10, 14, 8)
            };

            valueLabel = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI Semibold", 18F),
                ForeColor = Theme.Accent,
                Dock = DockStyle.Top,
                Height = 38,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var captionLabel = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Theme.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft
            };

            card.Controls.Add(captionLabel);
            card.Controls.Add(valueLabel);
            return card;
        }

        private static Label CreateSectionLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = Theme.HeaderFont,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Top,
                Height = 26
            };
        }

        private DataGridView CreateStatisticsGrid()
        {
            _statsGrid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_statsGrid);
            _statsGrid.Columns.Add(Theme.TextColumn("BranchName", "Филиал", 110));
            _statsGrid.Columns.Add(Theme.TextColumn("OrdersCount", "Заказов", 60,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _statsGrid.Columns.Add(Theme.TextColumn("IssuedCount", "Выдано", 60,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _statsGrid.Columns.Add(Theme.TextColumn("Revenue", "Выручка, ₽", 90, "N2",
                DataGridViewContentAlignment.MiddleRight));
            _statsGrid.Columns.Add(Theme.TextColumn("AverageCheck", "Средний чек, ₽", 90, "N2",
                DataGridViewContentAlignment.MiddleRight));
            _statsGrid.Columns.Add(Theme.TextColumn("RegularClients", "Постоянных", 70,
                alignment: DataGridViewContentAlignment.MiddleCenter));

            _statsSource = new BindingSource();
            _statsGrid.DataSource = _statsSource;
            return _statsGrid;
        }

        private DataGridView CreateServiceStatisticsGrid()
        {
            _serviceStatsGrid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_serviceStatsGrid);
            _serviceStatsGrid.Columns.Add(Theme.TextColumn("ServiceName", "Услуга", 150));
            _serviceStatsGrid.Columns.Add(Theme.TextColumn("ServiceKind", "Категория", 100));
            _serviceStatsGrid.Columns.Add(Theme.TextColumn("OrdersCount", "Заказов", 55,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _serviceStatsGrid.Columns.Add(Theme.TextColumn("Revenue", "Выручка, ₽", 90, "N2",
                DataGridViewContentAlignment.MiddleRight));

            _serviceStatsSource = new BindingSource();
            _serviceStatsGrid.DataSource = _serviceStatsSource;
            return _serviceStatsGrid;
        }

        // ------------------------------------------------------------------
        // Страница пользователей
        // ------------------------------------------------------------------

        private void BuildUsersPage()
        {
            _usersPage = new TabPage("Пользователи")
            {
                BackColor = Theme.WindowBack,
                Padding = new Padding(10)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(CreateTitlePanel("Пользователи системы",
                "Учётные записи сотрудников, роли и права доступа"), 0, 0);

            var actions = CreateActionBar();
            actions.Padding = new Padding(10, 11, 10, 8);

            var addButton = Theme.PrimaryButton("Добавить пользователя");
            addButton.Click += delegate { EditUser(null); };
            var editButton = Theme.SecondaryButton("Изменить");
            editButton.Click += delegate
            {
                var userId = GetSelectedUserId();
                if (userId.HasValue)
                {
                    EditUser(_data.Users.FindByUserId(userId.Value));
                }
            };
            var deleteButton = Theme.SecondaryButton("Удалить");
            deleteButton.Click += delegate { DeleteUser(); };
            var refreshButton = Theme.SecondaryButton("Обновить");
            refreshButton.Click += delegate { LoadData(); };

            _usersInfo = new Label
            {
                AutoSize = true,
                ForeColor = Theme.TextSecondary,
                Margin = new Padding(16, 8, 0, 0)
            };

            actions.Controls.Add(addButton);
            actions.Controls.Add(editButton);
            actions.Controls.Add(deleteButton);
            actions.Controls.Add(refreshButton);
            actions.Controls.Add(_usersInfo);
            layout.Controls.Add(actions, 0, 1);

            _usersGrid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0) };
            Theme.StyleGrid(_usersGrid);
            _usersGrid.Columns.Add(Theme.TextColumn("UserId", "№", 36,
                alignment: DataGridViewContentAlignment.MiddleCenter));
            _usersGrid.Columns.Add(Theme.TextColumn("Login", "Логин", 100));
            _usersGrid.Columns.Add(Theme.TextColumn("Role", "Роль", 110));
            _usersGrid.Columns.Add(Theme.TextColumn("FullName", "ФИО сотрудника", 230));
            _usersGrid.Columns.Add(Theme.TextColumn("BranchName", "Филиал", 120));
            _usersGrid.Columns.Add(Theme.CheckColumn("IsActive", "Активна", 55));
            _usersGrid.CellDoubleClick += delegate
            {
                var userId = GetSelectedUserId();
                if (userId.HasValue)
                {
                    EditUser(_data.Users.FindByUserId(userId.Value));
                }
            };

            _usersSource = new BindingSource();
            _usersGrid.DataSource = _usersSource;

            layout.Controls.Add(CreateGridHost(_usersGrid), 0, 2);
            _usersPage.Controls.Add(layout);
            _tabs.TabPages.Add(_usersPage);
        }

        // ------------------------------------------------------------------
        // Загрузка и обновление данных
        // ------------------------------------------------------------------

        private void LoadData()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _data = _repository.LoadAll();
                AddComputedColumns();
                BindData();
                RefreshStatistics();
                _statusLabel.Text = "Данные загружены: " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception exception)
            {
                MessageBox.Show(this,
                    "Не удалось загрузить данные из базы DryCleaningDB.\r\n\r\n" + exception.Message,
                    "Ошибка доступа к данным", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void AddComputedColumns()
        {
            if (!_data.Clients.Columns.Contains("OrdersCount"))
            {
                var column = _data.Clients.Columns.Add("OrdersCount", typeof(int));
                column.Expression = "Count(Child(FK_Orders_Clients).OrderId)";
            }

            if (!_data.ServiceTypes.Columns.Contains("OrdersCount"))
            {
                var column = _data.ServiceTypes.Columns.Add("OrdersCount", typeof(int));
                column.Expression = "Count(Child(FK_Orders_ServiceTypes).OrderId)";
            }
        }

        private void BindData()
        {
            _ordersSource.DataSource = null;
            _ordersSource.DataMember = "vw_OrderDetails";
            _ordersSource.DataSource = _data;

            _clientsSource.DataSource = null;
            _clientsSource.DataMember = "Clients";
            _clientsSource.DataSource = _data;

            _servicesSource.DataSource = null;
            _servicesSource.DataMember = "ServiceTypes";
            _servicesSource.DataSource = _data;

            _statsSource.DataSource = null;
            _statsSource.DataMember = "vw_BranchStatistics";
            _statsSource.DataSource = _data;

            if (_data.Relations.Contains("FK_Orders_Clients"))
            {
                _data.Relations["FK_Orders_Clients"].Nested = false;
            }

            var branches = new List<BranchFilterItem>
            {
                new BranchFilterItem(0, "Все филиалы")
            };
            branches.AddRange(_data.Branches.Rows.Cast<DryCleaningDataSet.BranchesRow>()
                .OrderBy(row => row.Name)
                .Select(row => new BranchFilterItem(row.BranchId, row.Name)));

            _branchFilter.Items.Clear();
            foreach (var item in branches)
            {
                _branchFilter.Items.Add(item);
            }

            if (_user.BranchId.HasValue)
            {
                for (var i = 0; i < _branchFilter.Items.Count; i++)
                {
                    var item = _branchFilter.Items[i] as BranchFilterItem;
                    if (item != null && item.Id == _user.BranchId.Value)
                    {
                        _branchFilter.SelectedIndex = i;
                        break;
                    }
                }

                _branchFilter.Enabled = false;
            }
            else
            {
                _branchFilter.SelectedIndex = 0;
            }

            ApplyOrdersFilter();
            ApplyClientsFilter();
            RefreshServicesInfo();
            RefreshUsers();
        }

        private void ApplyOrdersFilter()
        {
            if (_ordersSource == null || _data == null)
            {
                return;
            }

            var conditions = new List<string>();

            var branch = _branchFilter.SelectedItem as BranchFilterItem;
            if (branch != null && branch.Id > 0)
            {
                conditions.Add("BranchId = " + branch.Id);
            }

            var status = _statusFilter.SelectedItem as string;
            if (!string.IsNullOrEmpty(status) && status != "Все статусы")
            {
                conditions.Add("Status = '" + status + "'");
            }

            var text = _orderSearch.Text.Trim().Replace("'", "''");
            if (text.Length > 0)
            {
                conditions.Add(string.Format(
                    "(ClientFIO LIKE '%{0}%' OR Phone LIKE '%{0}%' OR ItemDescription LIKE '%{0}%' OR ServiceName LIKE '%{0}%')",
                    text));
            }

            _ordersSource.Filter = conditions.Count == 0 ? null : string.Join(" AND ", conditions);

            decimal sum = 0;
            foreach (var item in _ordersSource.List)
            {
                var view = item as DataRowView;
                if (view != null)
                {
                    sum += Convert.ToDecimal(view["TotalPrice"]);
                }
            }

            if (_ordersInfo != null)
            {
                _ordersInfo.Text = string.Format("Показано: {0} из {1} · Сумма: {2:N2} ₽",
                    _ordersSource.Count, _data.vw_OrderDetails.Count, sum);
            }

            UpdateOrderButtons();
        }

        private void RefreshServicesInfo()
        {
            if (_servicesInfo == null || _data == null)
            {
                return;
            }

            _servicesInfo.Text = string.Format("Всего видов услуг: {0}", _data.ServiceTypes.Count);
        }

        private void RefreshUsers()
        {
            if (_usersPage == null || _data == null)
            {
                return;
            }

            var table = new DataTable("UsersView");
            table.Columns.Add("UserId", typeof(int));
            table.Columns.Add("Login", typeof(string));
            table.Columns.Add("Role", typeof(string));
            table.Columns.Add("FullName", typeof(string));
            table.Columns.Add("BranchName", typeof(string));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var user in _data.Users.Rows.Cast<DryCleaningDataSet.UsersRow>().OrderBy(row => row.Login))
            {
                var branchName = "Все филиалы";
                if (!user.IsNull("BranchId"))
                {
                    var branch = _data.Branches.FindByBranchId(user.BranchId);
                    if (branch != null)
                    {
                        branchName = branch.Name;
                    }
                }

                table.Rows.Add(user.UserId, user.Login, user.Role, user.FullName, branchName, user.IsActive);
            }

            _userViewTable = table;
            _usersSource.DataSource = _userViewTable;
            _usersInfo.Text = string.Format("Всего учётных записей: {0}", table.Rows.Count);
        }

        private void RefreshStatistics()
        {
            if (_data == null || _chart == null)
            {
                return;
            }

            var branchRows = _data.vw_BranchStatistics.Rows
                .Cast<DryCleaningDataSet.vw_BranchStatisticsRow>()
                .Where(row => !_user.BranchId.HasValue || row.BranchId == _user.BranchId.Value)
                .OrderBy(row => row.BranchId)
                .ToList();

            var orders = _data.vw_OrderDetails.Rows
                .Cast<DryCleaningDataSet.vw_OrderDetailsRow>()
                .Where(row => row.Status != "Отменён")
                .Where(row => !_user.BranchId.HasValue || row.BranchId == _user.BranchId.Value)
                .ToList();

            var issued = orders.Where(row => row.Status == "Выдан").ToList();
            var revenue = issued.Sum(row => row.TotalPrice);
            var average = issued.Count == 0 ? 0 : Math.Round(revenue / issued.Count, 2);

            _cardOrders.Text = orders.Count.ToString("N0");
            _cardRevenue.Text = revenue.ToString("N0");
            _cardAverage.Text = average.ToString("N0");
            _cardRegular.Text = branchRows.Sum(row => row.RegularClients).ToString("N0");

            _chart.SetData(branchRows.Select(row => new ChartItem(row.BranchName, row.Revenue)));

            _statsSource.Filter = _user.BranchId.HasValue
                ? "BranchId = " + _user.BranchId.Value
                : null;

            var serviceTable = new DataTable("ServiceStatistics");
            serviceTable.Columns.Add("ServiceName", typeof(string));
            serviceTable.Columns.Add("ServiceKind", typeof(string));
            serviceTable.Columns.Add("OrdersCount", typeof(int));
            serviceTable.Columns.Add("Revenue", typeof(decimal));

            foreach (var group in orders.GroupBy(row => new { row.ServiceName, row.ServiceKind })
                .OrderByDescending(group => group.Sum(row => row.TotalPrice)))
            {
                serviceTable.Rows.Add(
                    group.Key.ServiceName,
                    group.Key.ServiceKind,
                    group.Count(),
                    Math.Round(group.Sum(row => row.TotalPrice), 2));
            }

            _serviceStatsSource.DataSource = serviceTable;
        }

        // ------------------------------------------------------------------
        // Операции с заказами
        // ------------------------------------------------------------------

        private void CreateOrder()
        {
            if (_data == null)
            {
                return;
            }

            using (var form = new OrderEditForm(_repository, _data, _user))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                    _statusLabel.Text = "Заказ оформлен и принят в работу.";
                }
            }
        }

        private void ChangeStatus(string status)
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                return;
            }

            if (order.Status == status)
            {
                return;
            }

            if (status == "Выдан")
            {
                var answer = MessageBox.Show(this,
                    string.Format("Выдать заказ № {0} клиенту {1}?\r\nСумма к оплате: {2:N2} ₽.",
                        order.OrderId, order.ClientFIO, order.TotalPrice),
                    "Выдача заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            if (status == "Отменён")
            {
                var answer = MessageBox.Show(this,
                    string.Format("Отменить заказ № {0}?", order.OrderId),
                    "Отмена заказа", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                _repository.UpdateOrderStatus(order.OrderId, status);
                LoadData();
                _statusLabel.Text = string.Format("Статус заказа № {0} изменён на «{1}».", order.OrderId, status);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка изменения статуса",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowOrderCard()
        {
            var order = GetSelectedOrder();
            if (order == null)
            {
                return;
            }

            var text = string.Format(
                "Заказ № {0}\r\n\r\n" +
                "Клиент: {1}\r\nТелефон: {2}\r\n\r\n" +
                "Услуга: {3}\r\nИзделие: {4}\r\nФилиал: {5}\r\n\r\n" +
                "Принят: {6:dd.MM.yyyy HH:mm}\r\nПлановый возврат: {7:dd.MM.yyyy HH:mm}\r\n" +
                "Фактически выдан: {8}\r\n\r\n" +
                "Базовая стоимость: {9:N2} ₽\r\nСложность: {10} (+{11:0.##} %)\r\n" +
                "Срочность: {12} (+{13:0.##} %)\r\nСкидка: {14:0.##} %\r\n" +
                "Итого: {15:N2} ₽\r\n\r\nСтатус: {16}",
                order.OrderId, order.ClientFIO,
                order.IsNull("Phone") ? "не указан" : order.Phone,
                order.ServiceName, order.ItemDescription, order.BranchName,
                order.AcceptedAt, order.PlannedReturnAt,
                order.IsNull("ReturnedAt") ? "—" : order.ReturnedAt.ToString("dd.MM.yyyy HH:mm"),
                order.BasePrice, order.ComplexityName, order.ComplexityPercent,
                order.UrgencyName, order.UrgencyPercent, order.DiscountPercent,
                order.TotalPrice, order.Status);

            MessageBox.Show(this, text, "Карточка заказа", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateOrderButtons()
        {
            var order = GetSelectedOrder();
            if (_readyButton == null || order == null)
            {
                if (_readyButton != null)
                {
                    _readyButton.Enabled = false;
                    _issueButton.Enabled = false;
                    _cancelOrderButton.Enabled = false;
                }

                return;
            }

            _readyButton.Enabled = order.Status == "Принят";
            _issueButton.Enabled = order.Status == "Принят" || order.Status == "Готов";
            _cancelOrderButton.Enabled = order.Status == "Принят" || order.Status == "Готов";
        }

        private DryCleaningDataSet.vw_OrderDetailsRow GetSelectedOrder()
        {
            var view = _ordersSource == null ? null : _ordersSource.Current as DataRowView;
            return view == null ? null : view.Row as DryCleaningDataSet.vw_OrderDetailsRow;
        }

        // ------------------------------------------------------------------
        // Операции со справочниками
        // ------------------------------------------------------------------

        private DryCleaningDataSet.ClientsRow GetSelectedClient()
        {
            var view = _clientsSource == null ? null : _clientsSource.Current as DataRowView;
            return view == null ? null : view.Row as DryCleaningDataSet.ClientsRow;
        }

        private void EditClient(DryCleaningDataSet.ClientsRow client)
        {
            using (var form = new ClientEditForm(_repository, client))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                    _statusLabel.Text = client == null ? "Добавлен новый клиент." : "Данные клиента сохранены.";
                }
            }
        }

        private void DeleteClient()
        {
            var client = GetSelectedClient();
            if (client == null)
            {
                return;
            }

            var answer = MessageBox.Show(this,
                string.Format("Удалить клиента «{0} {1}»?", client.LastName, client.FirstName),
                "Удаление клиента", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repository.DeleteClient(client.ClientId);
                LoadData();
                _statusLabel.Text = "Клиент удалён.";
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка удаления",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DryCleaningDataSet.ServiceTypesRow GetSelectedServiceType()
        {
            var view = _servicesSource == null ? null : _servicesSource.Current as DataRowView;
            return view == null ? null : view.Row as DryCleaningDataSet.ServiceTypesRow;
        }

        private void EditServiceType(DryCleaningDataSet.ServiceTypesRow service)
        {
            var kinds = _data.ServiceTypes.Rows.Cast<DryCleaningDataSet.ServiceTypesRow>()
                .Select(row => row.ServiceKind)
                .Distinct()
                .OrderBy(kind => kind)
                .ToArray();

            using (var form = new ServiceTypeEditForm(_repository, service, kinds))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                    _statusLabel.Text = service == null ? "Добавлен новый вид услуги." : "Вид услуги сохранён.";
                }
            }
        }

        private void DeleteServiceType()
        {
            var service = GetSelectedServiceType();
            if (service == null)
            {
                return;
            }

            var answer = MessageBox.Show(this,
                string.Format("Удалить вид услуги «{0}»?", service.Name),
                "Удаление вида услуги", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repository.DeleteServiceType(service.ServiceTypeId);
                LoadData();
                _statusLabel.Text = "Вид услуги удалён.";
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка удаления",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ------------------------------------------------------------------
        // Операции с пользователями
        // ------------------------------------------------------------------

        private int? GetSelectedUserId()
        {
            var view = _usersSource == null ? null : _usersSource.Current as DataRowView;
            if (view == null)
            {
                return null;
            }

            return Convert.ToInt32(view["UserId"]);
        }

        private void EditUser(DryCleaningDataSet.UsersRow user)
        {
            if (_data == null)
            {
                return;
            }

            using (var form = new UserEditForm(_repository, user, _data))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                    _statusLabel.Text = "Учётная запись сохранена.";
                }
            }
        }

        private void DeleteUser()
        {
            var userId = GetSelectedUserId();
            if (!userId.HasValue)
            {
                return;
            }

            if (userId.Value == _user.UserId)
            {
                MessageBox.Show(this, "Нельзя удалить учётную запись текущего пользователя.",
                    "Удаление пользователя", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = _data.Users.FindByUserId(userId.Value);
            if (user == null)
            {
                return;
            }

            var answer = MessageBox.Show(this,
                string.Format("Удалить учётную запись «{0}»?", user.Login),
                "Удаление пользователя", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repository.DeleteUser(userId.Value);
                LoadData();
                _statusLabel.Text = "Учётная запись удалена.";
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Ошибка удаления",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class BranchFilterItem
        {
            public BranchFilterItem(int id, string name)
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
