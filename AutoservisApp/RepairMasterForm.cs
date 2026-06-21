using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoservisApp.Data;
using AutoservisApp.Models;

namespace AutoservisApp
{
    public partial class RepairMasterForm : Form
    {
        private User _currentUser;
        private DataGridView dgvOrders;
        private Button btnCreateOrder;
        private Button btnChangeStatus;
        private Button btnRefresh;
        private Label lblShiftInfo;
        private Shift _activeShift;

        public RepairMasterForm(User user)
        {
            _currentUser = user;
            InitializeComponent();
            CheckActiveShift();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.Text = $"Автосервис - Мастер по ремонту ({_currentUser.FullName})";
            this.Size = new Size(1000, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblShiftInfo = new Label();
            lblShiftInfo.Location = new Point(10, 10);
            lblShiftInfo.Size = new Size(700, 30);
            lblShiftInfo.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblShiftInfo.ForeColor = Color.Blue;

            dgvOrders = new DataGridView();
            dgvOrders.Location = new Point(10, 50);
            dgvOrders.Size = new Size(960, 440);
            dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;

            btnCreateOrder = new Button();
            btnCreateOrder.Text = "Новый заказ";
            btnCreateOrder.Location = new Point(10, 50);
            btnCreateOrder.Size = new Size(120, 30);
            btnCreateOrder.BackColor = Color.LightGreen;
            btnCreateOrder.Click += BtnCreateOrder_Click;

            btnChangeStatus = new Button();
            btnChangeStatus.Text = "Сменить статус";
            btnChangeStatus.Location = new Point(140, 50);
            btnChangeStatus.Size = new Size(120, 30);
            btnChangeStatus.Click += BtnChangeStatus_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(270, 50);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += (s, e) => LoadOrders();

            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += (s, e) => this.Close();
            fileMenu.DropDownItems.Add(exitItem);
            menuStrip.Items.Add(fileMenu);

            this.Controls.AddRange(new Control[] { dgvOrders, btnCreateOrder, btnChangeStatus, btnRefresh, lblShiftInfo, menuStrip });
            this.MainMenuStrip = menuStrip;
        }

        private void CheckActiveShift()
        {
            _activeShift = DatabaseHelper.GetActiveShiftForMaster(_currentUser.Id);

            if (_activeShift == null)
            {
                lblShiftInfo.Text = "ВНИМАНИЕ: У вас нет активной смены! Обратитесь к администратору.";
                lblShiftInfo.ForeColor = Color.Red;
            }
            else
            {
                lblShiftInfo.Text = $"Активная смена: {_activeShift.ShiftDate.ToShortDateString()} | Мастер: {_activeShift.MasterName} | Начало: {_activeShift.StartTime.ToShortTimeString()}";
                lblShiftInfo.ForeColor = Color.Green;
            }
        }

        private void LoadOrders()
        {
            var orders = DatabaseHelper.GetOrdersByMaster(_currentUser.Id);

            dgvOrders.DataSource = null;
            dgvOrders.DataSource = orders.Select(o => new
            {
                o.Id,
                Клиент = o.ClientName,
                Телефон = o.ClientPhone,
                Автомобиль = o.CarModel,
                Номер = o.LicensePlate,
                Тип_ремонта = o.RepairType,
                Нормо_часы = o.StandardHours,
                Статус = o.Status == OrderStatus.Created ? "Создан" : (o.Status == OrderStatus.InRepair ? "В ремонте" : "Готов"),
                Дата_создания = o.CreatedDate.ToShortDateString(),
                Срок = o.DueDate?.ToShortDateString() ?? "Не установлен",
                Описание = o.Description
            }).ToList();

            dgvOrders.AutoResizeColumns();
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
                var statusForm = new ChangeStatusForm(order, true);
                if (statusForm.ShowDialog() == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }
    }
}