using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AutoservisApp.Data;
using AutoservisApp.Models;

namespace AutoservisApp
{
    public partial class CreateShiftForm : Form
    {
        private ComboBox cmbMaster;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStartTime;
        private NumericUpDown nudDuration;
        private Button btnSave;
        private Button btnCancel;

        public CreateShiftForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Создание смены";
            this.Size = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int labelWidth = 120;
            int controlWidth = 200;
            int controlLeft = 140;

            Label lblMaster = new Label() { Text = "Мастер:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            cmbMaster = new ComboBox() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            LoadMasters();
            y += 40;

            Label lblDate = new Label() { Text = "Дата смены:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            dtpDate = new DateTimePicker() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), Format = DateTimePickerFormat.Short };
            dtpDate.Value = DateTime.Now;
            y += 40;

            Label lblStartTime = new Label() { Text = "Время начала:", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            dtpStartTime = new DateTimePicker() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), Format = DateTimePickerFormat.Time, ShowUpDown = true };
            dtpStartTime.Value = DateTime.Now;
            y += 40;

            Label lblDuration = new Label() { Text = "Длительность (ч):", Location = new Point(20, y), Size = new Size(labelWidth, 25) };
            nudDuration = new NumericUpDown() { Location = new Point(controlLeft, y), Size = new Size(controlWidth, 25), Minimum = 1, Maximum = 12, Value = 8 };
            y += 50;

            btnSave = new Button() { Text = "Создать", Location = new Point(100, y), Size = new Size(90, 35), BackColor = Color.LightGreen };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button() { Text = "Отмена", Location = new Point(210, y), Size = new Size(90, 35), BackColor = Color.LightCoral };
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            this.Controls.AddRange(new Control[] { lblMaster, cmbMaster, lblDate, dtpDate, lblStartTime, dtpStartTime, lblDuration, nudDuration, btnSave, btnCancel });
        }

        private void LoadMasters()
        {
            var masters = DatabaseHelper.GetMasters().Where(u => u.Role == UserRole.RepairMaster).ToList();
            cmbMaster.DisplayMember = "FullName";
            cmbMaster.ValueMember = "Id";
            cmbMaster.DataSource = masters;
            cmbMaster.SelectedIndex = -1;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (cmbMaster.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedMaster = (User)cmbMaster.SelectedItem;

            var activeShift = DatabaseHelper.GetActiveShiftForMaster(selectedMaster.Id);
            if (activeShift != null)
            {
                MessageBox.Show($"У мастера {selectedMaster.FullName} уже есть активная смена!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime startDateTime = dtpDate.Value.Date + dtpStartTime.Value.TimeOfDay;
            DateTime endDateTime = startDateTime.AddHours((double)nudDuration.Value);

            var newShift = new Shift
            {
                ShiftDate = dtpDate.Value.Date,
                MasterId = selectedMaster.Id,
                MasterName = selectedMaster.FullName,
                StartTime = startDateTime,
                EndTime = endDateTime,
                IsActive = true
            };

            DatabaseHelper.AddShift(newShift);
            MessageBox.Show($"Смена для мастера {selectedMaster.FullName} успешно создана!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}