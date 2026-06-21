using AutoservisApp.Data;
using AutoservisApp.Models;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AutoservisApp
{
    public partial class OrderForm : Form
    {
        private Order _editingOrder;
        private bool _isNewOrder = true;

        private TextBox txtClientName;
        private TextBox txtClientPhone;
        private TextBox txtCarModel;
        private TextBox txtLicensePlate;
        private ComboBox cmbRepairType;
        private NumericUpDown nudStandardHours;
        private TextBox txtDescription;
        private ComboBox cmbMaster;
        private DateTimePicker dtpDueDate;
        private Button btnSave;
        private Button btnCancel;

        private OrderForm()
        {
            InitializeComponent();
            LoadMasters();
            LoadServiceTypes();
        }

        public static OrderForm CreateNewOrder()
        {
            var form = new OrderForm();
            form._isNewOrder = true;
            form._editingOrder = null;
            form.Text = "Новый заказ";
            return form;
        }

        public static OrderForm CreateEditOrder(Order order)
        {
            var form = new OrderForm();
            form._isNewOrder = false;
            form._editingOrder = order;
            form.Text = "Редактирование заказа";
            form.LoadOrderData();
            return form;
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int y = 20;
            int labelWidth = 120;
            int controlWidth = 300;
            int controlLeft = 140;

            Label lblClientName = new Label() { Text = "Клиент:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtClientName = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25) };
            y += 35;

            Label lblClientPhone = new Label() { Text = "Телефон:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtClientPhone = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25) };
            y += 35;

            Label lblCarModel = new Label() { Text = "Автомобиль:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtCarModel = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25) };
            y += 35;

            Label lblLicensePlate = new Label() { Text = "Гос. номер:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtLicensePlate = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25) };
            y += 35;

            Label lblRepairType = new Label() { Text = "Тип ремонта:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            cmbRepairType = new ComboBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRepairType.SelectedIndexChanged += CmbRepairType_SelectedIndexChanged;
            y += 35;

            Label lblStandardHours = new Label() { Text = "Нормо-часы:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            nudStandardHours = new NumericUpDown() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), DecimalPlaces = 1, Minimum = 0.1M, Maximum = 100M, Value = 1 };
            y += 35;

            Label lblDueDate = new Label() { Text = "Срок исполнения:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            dtpDueDate = new DateTimePicker() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), Format = DateTimePickerFormat.Short };
            dtpDueDate.Value = DateTime.Now.AddDays(3);
            y += 35;

            Label lblMaster = new Label() { Text = "Назначить мастера:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            cmbMaster = new ComboBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            y += 35;

            Label lblDescription = new Label() { Text = "Описание работ:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            txtDescription = new TextBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 80), Multiline = true, Height = 80 };
            y += 95;

            btnSave = new Button() { Text = "Сохранить", Location = new Point(140, y), Size = new Size(100, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button() { Text = "Отмена", Location = new Point(260, y), Size = new Size(100, 35), BackColor = Color.LightCoral };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblClientName, txtClientName, lblClientPhone, txtClientPhone,
                lblCarModel, txtCarModel, lblLicensePlate, txtLicensePlate, lblRepairType, cmbRepairType,
                lblStandardHours, nudStandardHours, lblDueDate, dtpDueDate, lblMaster, cmbMaster,
                lblDescription, txtDescription, btnSave, btnCancel });
        }

        private void LoadServiceTypes()
        {
            var dt = DatabaseHelper.GetServiceTypes();
            cmbRepairType.DisplayMember = "service_name";
            cmbRepairType.ValueMember = "id";
            cmbRepairType.DataSource = dt;
            cmbRepairType.SelectedIndex = -1;
        }

        private void CmbRepairType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRepairType.SelectedItem != null)
            {
                DataRowView row = (DataRowView)cmbRepairType.SelectedItem;
                nudStandardHours.Value = Convert.ToDecimal(row["default_hours"]);
            }
        }

        private void LoadMasters()
        {
            var masters = DatabaseHelper.GetMasters().Where(u => u.Role == UserRole.RepairMaster).ToList();
            cmbMaster.DisplayMember = "FullName";
            cmbMaster.ValueMember = "Id";
            cmbMaster.DataSource = masters;
            cmbMaster.SelectedIndex = -1;
        }

        private void LoadOrderData()
        {
            if (_editingOrder == null) return;

            txtClientName.Text = _editingOrder.ClientName;
            txtClientPhone.Text = _editingOrder.ClientPhone;
            txtCarModel.Text = _editingOrder.CarModel;
            txtLicensePlate.Text = _editingOrder.LicensePlate;

            for (int i = 0; i < cmbRepairType.Items.Count; i++)
            {
                DataRowView row = (DataRowView)cmbRepairType.Items[i];
                if (row["service_name"].ToString() == _editingOrder.RepairType)
                {
                    cmbRepairType.SelectedIndex = i;
                    break;
                }
            }

            nudStandardHours.Value = (decimal)_editingOrder.StandardHours;
            txtDescription.Text = _editingOrder.Description;
            if (_editingOrder.DueDate.HasValue)
                dtpDueDate.Value = _editingOrder.DueDate.Value;
            if (_editingOrder.AssignedMasterId.HasValue)
                cmbMaster.SelectedValue = _editingOrder.AssignedMasterId.Value;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text))
            {
                MessageBox.Show("Введите имя клиента!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCarModel.Text))
            {
                MessageBox.Show("Введите модель автомобиля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRepairType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип ремонта!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isNewOrder)
            {
                _editingOrder = new Order();
            }

            DataRowView selectedRepair = (DataRowView)cmbRepairType.SelectedItem;
            _editingOrder.RepairType = selectedRepair["service_name"].ToString();
            _editingOrder.ClientName = txtClientName.Text;
            _editingOrder.ClientPhone = txtClientPhone.Text;
            _editingOrder.CarModel = txtCarModel.Text;
            _editingOrder.LicensePlate = txtLicensePlate.Text;
            _editingOrder.StandardHours = (double)nudStandardHours.Value;
            _editingOrder.Description = txtDescription.Text;
            _editingOrder.DueDate = dtpDueDate.Value;

            if (cmbMaster.SelectedValue != null && (int)cmbMaster.SelectedValue > 0)
            {
                _editingOrder.AssignedMasterId = (int)cmbMaster.SelectedValue;
            }

            if (_isNewOrder)
            {
                DatabaseHelper.AddOrder(_editingOrder);
            }
            else
            {
                DatabaseHelper.UpdateOrder(_editingOrder);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}