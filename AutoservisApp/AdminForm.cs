using AutoservisApp.Data;
using AutoservisApp.Models;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AutoservisApp
{
    public partial class AdminForm : Form
    {
        private User _currentUser;
        private TabControl tabControl;
        private DataGridView dgvOrders;
        private DataGridView dgvMasters;
        private DataGridView dgvShifts;
        private Button btnCreateOrder;
        private Button btnAddUser;
        private Button btnCreateShift;
        private Button btnChangeStatus;
        private Button btnRefresh;
        private ComboBox cmbStatusFilter;
        private DateTimePicker dtpDueDate;

        public AdminForm(User user)
        {
            _currentUser = user;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = $"Автосервис - Администратор ({_currentUser.FullName})";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += (s, e) => this.Close();
            fileMenu.DropDownItems.Add(exitItem);

            ToolStripMenuItem statsMenu = new ToolStripMenuItem("Статистика");
            ToolStripMenuItem viewStatsItem = new ToolStripMenuItem("Просмотр статистики");
            viewStatsItem.Click += (s, e) => ShowStatistics();
            statsMenu.DropDownItems.Add(viewStatsItem);
            fileMenu.DropDownItems.Add(statsMenu);

            menuStrip.Items.Add(fileMenu);

            tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;

            TabPage ordersTab = new TabPage("Заказы");

            dgvOrders = new DataGridView();
            dgvOrders.Location = new Point(10, 50);
            dgvOrders.Size = new Size(950, 450);
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;

            btnCreateOrder = new Button();
            btnCreateOrder.Text = "Новый заказ";
            btnCreateOrder.Location = new Point(10, 10);
            btnCreateOrder.Size = new Size(120, 30);
            btnCreateOrder.BackColor = Color.LightGreen;
            btnCreateOrder.Click += BtnCreateOrder_Click;

            btnChangeStatus = new Button();
            btnChangeStatus.Text = "Сменить статус";
            btnChangeStatus.Location = new Point(140, 10);
            btnChangeStatus.Size = new Size(120, 30);
            btnChangeStatus.Click += BtnChangeStatus_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(270, 10);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += (s, e) => LoadOrders();

            Label lblFilter = new Label();
            lblFilter.Text = "Фильтр по статусу:";
            lblFilter.Location = new Point(400, 15);
            lblFilter.Size = new Size(100, 20);

            cmbStatusFilter = new ComboBox();
            cmbStatusFilter.Location = new Point(500, 12);
            cmbStatusFilter.Size = new Size(120, 25);
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Items.AddRange(new string[] { "Все", "Создан", "В ремонте", "Готов" });
            cmbStatusFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => LoadOrders();

            Label lblDueDate = new Label();
            lblDueDate.Text = "Срок исполнения:";
            lblDueDate.Location = new Point(640, 15);
            lblDueDate.Size = new Size(100, 20);

            dtpDueDate = new DateTimePicker();
            dtpDueDate.Location = new Point(740, 12);
            dtpDueDate.Size = new Size(150, 25);
            dtpDueDate.Format = DateTimePickerFormat.Short;

            ordersTab.Controls.AddRange(new Control[] { dgvOrders, btnCreateOrder, btnChangeStatus, btnRefresh, lblFilter, cmbStatusFilter, lblDueDate, dtpDueDate });

            TabPage mastersTab = new TabPage("Мастера");

            dgvMasters = new DataGridView();
            dgvMasters.Location = new Point(10, 50);
            dgvMasters.Size = new Size(950, 450);
            dgvMasters.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMasters.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvMasters.ReadOnly = true;

            btnAddUser = new Button();
            btnAddUser.Text = "Добавить пользователя";
            btnAddUser.Location = new Point(10, 10);
            btnAddUser.Size = new Size(150, 30);
            btnAddUser.BackColor = Color.LightBlue;
            btnAddUser.Click += BtnAddUser_Click;

            mastersTab.Controls.AddRange(new Control[] { dgvMasters, btnAddUser });

            TabPage shiftsTab = new TabPage("Смены");

            dgvShifts = new DataGridView();
            dgvShifts.Location = new Point(10, 50);
            dgvShifts.Size = new Size(950, 450);
            dgvShifts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvShifts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvShifts.ReadOnly = true;

            btnCreateShift = new Button();
            btnCreateShift.Text = "Создать смену";
            btnCreateShift.Location = new Point(10, 10);
            btnCreateShift.Size = new Size(150, 30);
            btnCreateShift.BackColor = Color.LightBlue;
            btnCreateShift.Click += BtnCreateShift_Click;

            shiftsTab.Controls.AddRange(new Control[] { dgvShifts, btnCreateShift });

            tabControl.Controls.AddRange(new TabPage[] { ordersTab, mastersTab, shiftsTab });

            this.Controls.Add(tabControl);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        private void ShowStatistics()
        {
            var stats = DatabaseHelper.GetOrderStats();
            string message = "Статистика по заказам:\n\n";
            foreach (DataRow row in stats.Rows)
            {
                message += $"Дата: {row["order_date"]:yyyy-MM-dd}\n";
                message += $"  Всего: {row["total_orders"]}\n";
                message += $"  Создано: {row["created_count"]}\n";
                message += $"  В ремонте: {row["in_repair_count"]}\n";
                message += $"  Готово: {row["ready_count"]}\n\n";
            }
            MessageBox.Show(message, "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadData()
        {
            LoadOrders();
            LoadMasters();
            LoadShifts();
        }

        private void LoadOrders()
        {
            var orders = DatabaseHelper.GetAllOrders();

            string filter = cmbStatusFilter.SelectedItem?.ToString();
            if (filter != "Все" && !string.IsNullOrEmpty(filter))
            {
                OrderStatus status = filter == "Создан" ? OrderStatus.Created : (filter == "В ремонте" ? OrderStatus.InRepair : OrderStatus.Ready);
                orders = orders.Where(o => o.Status == status).ToList();
            }

            var orderList = orders.Select(o => new
            {
                o.Id,
                Клиент = o.ClientName,
                Телефон = o.ClientPhone,
                Автомобиль = o.CarModel,
                Номер = o.LicensePlate,
                Тип_ремонта = o.RepairType,
                Нормо_часы = o.StandardHours,
                Статус = o.Status == OrderStatus.Created ? "Создан" : (o.Status == OrderStatus.InRepair ? "В ремонте" : "Готов"),
                Мастер = o.AssignedMasterName ?? "Не назначен",
                Дата_создания = o.CreatedDate.ToShortDateString(),
                Срок = o.DueDate?.ToShortDateString() ?? "Не установлен"
            }).ToList();

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = orderList;
            dgvOrders.AutoResizeColumns();
        }

        private void LoadMasters()
        {
            var masters = DatabaseHelper.GetMasters();
            dgvMasters.DataSource = null;
            dgvMasters.DataSource = masters.Select(m => new
            {
                m.Id,
                ФИО = m.FullName,
                Логин = m.Username,
                Роль = m.Role == UserRole.RepairMaster ? "Мастер по ремонту" : "Мастер-приёмщик"
            }).ToList();
            dgvMasters.AutoResizeColumns();
        }

        private void LoadShifts()
        {
            var shifts = DatabaseHelper.GetAllShifts();
            dgvShifts.DataSource = null;
            dgvShifts.DataSource = shifts.Select(s => new
            {
                s.Id,
                Дата = s.ShiftDate.ToShortDateString(),
                Мастер = s.MasterName,
                Начало = s.StartTime.ToShortTimeString(),
                Конец = s.EndTime.ToShortTimeString(),
                Активна = s.IsActive ? "Да" : "Нет",
                Заказов = s.OrdersCount
            }).ToList();
            dgvShifts.AutoResizeColumns();
        }

        private void BtnCreateOrder_Click(object sender, EventArgs e)
        {
            var orderForm = OrderForm.CreateNewOrder();
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
                MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnChangeStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заказ!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = (int)dgvOrders.SelectedRows[0].Cells[0].Value;
            var order = DatabaseHelper.GetOrderById(orderId);

            if (order != null)
            {
                var statusForm = new ChangeStatusForm(order, false);
                if (statusForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void BtnAddUser_Click(object sender, EventArgs e)
        {
            var userForm = new AddUserForm();
            if (userForm.ShowDialog() == DialogResult.OK)
            {
                LoadMasters();
                MessageBox.Show("Пользователь успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnCreateShift_Click(object sender, EventArgs e)
        {
            var shiftForm = new CreateShiftForm();
            if (shiftForm.ShowDialog() == DialogResult.OK)
            {
                LoadShifts();
                MessageBox.Show("Смена успешно создана!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}