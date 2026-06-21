using System;
using System.Drawing;
using System.Windows.Forms;
using AutoservisApp.Data;
using AutoservisApp.Models;

namespace AutoservisApp
{
    public partial class ChangeStatusForm : Form
    {
        private Order _order;
        private bool _isRepairMasterOnly;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;
        private Label lblCurrentStatus;

        public ChangeStatusForm(Order order, bool isRepairMasterOnly = false)
        {
            _order = order;
            _isRepairMasterOnly = isRepairMasterOnly;
            InitializeComponent();
            LoadCurrentStatus();
        }

        private void InitializeComponent()
        {
            this.Text = "Изменение статуса заказа";
            this.Size = new Size(350, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;

            Label lblInfo = new Label();
            lblInfo.Text = $"Заказ №{_order.Id} - {_order.ClientName} ({_order.CarModel})";
            lblInfo.Location = new Point(20, y);
            lblInfo.Size = new Size(300, 25);
            lblInfo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            y += 35;

            Label lblStatus = new Label();
            lblStatus.Text = "Текущий статус:";
            lblStatus.Location = new Point(20, y);
            lblStatus.Size = new Size(100, 25);

            lblCurrentStatus = new Label();
            lblCurrentStatus.Location = new Point(130, y);
            lblCurrentStatus.Size = new Size(150, 25);
            y += 35;

            Label lblNewStatus = new Label();
            lblNewStatus.Text = "Новый статус:";
            lblNewStatus.Location = new Point(20, y);
            lblNewStatus.Size = new Size(100, 25);

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(130, y);
            cmbStatus.Size = new Size(150, 25);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

            if (_isRepairMasterOnly)
            {
                cmbStatus.Items.AddRange(new string[] { "В ремонте", "Готов" });
            }
            else
            {
                cmbStatus.Items.AddRange(new string[] { "Создан", "В ремонте", "Готов" });
            }
            cmbStatus.SelectedIndex = 0;
            y += 45;

            btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Location = new Point(80, y);
            btnSave.Size = new Size(80, 35);
            btnSave.BackColor = Color.LightGreen;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Location = new Point(180, y);
            btnCancel.Size = new Size(80, 35);
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblInfo, lblStatus, lblCurrentStatus, lblNewStatus, cmbStatus, btnSave, btnCancel });
        }

        private void LoadCurrentStatus()
        {
            string statusText = _order.Status == OrderStatus.Created ? "Создан" :
                                (_order.Status == OrderStatus.InRepair ? "В ремонте" : "Готов");
            lblCurrentStatus.Text = statusText;

            if (_order.Status == OrderStatus.Created)
                lblCurrentStatus.ForeColor = Color.Orange;
            else if (_order.Status == OrderStatus.InRepair)
                lblCurrentStatus.ForeColor = Color.Blue;
            else
                lblCurrentStatus.ForeColor = Color.Green;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string selectedStatus = cmbStatus.SelectedItem.ToString();
            OrderStatus newStatus;

            switch (selectedStatus)
            {
                case "Создан":
                    newStatus = OrderStatus.Created;
                    break;
                case "В ремонте":
                    newStatus = OrderStatus.InRepair;
                    break;
                default:
                    newStatus = OrderStatus.Ready;
                    break;
            }

            DatabaseHelper.UpdateOrderStatus(_order.Id, newStatus, 1);
            MessageBox.Show($"Статус заказа №{_order.Id} изменён на \"{selectedStatus}\"!", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}