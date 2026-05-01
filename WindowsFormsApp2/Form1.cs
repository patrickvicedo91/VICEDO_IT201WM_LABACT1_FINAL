using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeApp();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private class Vehicle
        {
            public string PlateNumber { get; }
            public string VehicleType { get; }
            public int HoursParked { get; }
            public string Slot { get; }

            public Vehicle(string plateNumber, string vehicleType, int hoursParked, string slot)
            {
                PlateNumber = plateNumber;
                VehicleType = vehicleType;
                HoursParked = hoursParked;
                Slot = slot;
            }
        }

        private class ParkingManager
        {
            private readonly Dictionary<string, Vehicle> _slots = new Dictionary<string, Vehicle>();

            public bool IsOccupied(string slot) => _slots.ContainsKey(slot);

            public bool Register(Vehicle v)
            {
                if (string.IsNullOrWhiteSpace(v?.Slot)) return false;
                if (IsOccupied(v.Slot)) return false;
                _slots[v.Slot] = v;
                return true;
            }

            public bool Remove(string slot)
            {
                return _slots.Remove(slot);
            }

            public Vehicle GetBySlot(string slot)
            {
                _slots.TryGetValue(slot, out var v);
                return v;
            }
        }

        private readonly ParkingManager parking = new ParkingManager();

        private void InitializeApp()
        {
            comboBox1.Items.AddRange(new[] { "Car", "Motorcycle", "Van" });
            comboBox1.SelectedIndex = 0;
            comboBox2.Items.AddRange(new[] { "None", "Employee" });
            comboBox2.SelectedIndex = 0;
            comboBox2.Items.Add("Senior");

            foreach (var ctl in groupBox3.Controls)
            {
                if (ctl is Button b)
                {
                    b.Tag = b.Text;
                    b.Click += SlotButton_Click;
                }
            }

            button1.Click += RegisterVehicle_Click;
            button2.Click += UpdateStatus_Click;

            if (button40 != null) button40.Click += ProcessPayment_Click;
            if (button39 != null) button39.Click += ClearForm_Click;
        }

        private Button FindSlotButton(string slotName)
        {
            foreach (var ctl in groupBox3.Controls)
            {
                if (ctl is Button b)
                {
                    if ((b.Tag as string) == slotName || string.Equals(b.Text, slotName, StringComparison.OrdinalIgnoreCase))
                        return b;
                }
            }
            return null;
        }

        private void SlotButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button b)) return;
            var slotName = b.Tag as string ?? b.Text;
            textBox4.Text = slotName;

            var v = parking.GetBySlot(slotName);
            if (v != null)
            {
                textBox1.Text = v.PlateNumber;
                comboBox1.Text = v.VehicleType;
                textBox3.Text = v.HoursParked.ToString();
                UpdateCurrentTransaction(v);
            }
            else
            {
                label8.Text = "Plate Number";
                label9.Text = "Vehicle Info";
                label10.Text = "Duration";
                label11.Text = "Slot";
                label12.Text = "Overtime Fee";
                label13.Text = "Total";
                label14.Text = "Service Charge";
                label15.Text = "Standard Fee";
            }
        }

        private void RegisterVehicle_Click(object sender, EventArgs e)
        {
            var plate = textBox1.Text.Trim();
            var type = comboBox1.Text.Trim();
            if (!int.TryParse(textBox3.Text.Trim(), out var hours)) hours = 0;
            var slot = textBox4.Text.Trim();

            if (string.IsNullOrWhiteSpace(plate) || string.IsNullOrWhiteSpace(type) || string.IsNullOrWhiteSpace(slot))
            {
                MessageBox.Show("Please fill Plate, Vehicle Type and Assigned Slot before registering.");
                return;
            }

            if (parking.IsOccupied(slot))
            {
                MessageBox.Show("Selected slot is already occupied.");
                return;
            }

            var v = new Vehicle(plate, type, hours, slot);
            if (!parking.Register(v))
            {
                MessageBox.Show("Unable to register vehicle.");
                return;
            }

            var btn = FindSlotButton(slot);
            if (btn != null)
            {
                btn.BackColor = Color.Red;
                btn.Text = plate;
            }

            UpdateCurrentTransaction(v);
            ComputeAndDisplayFees(v);
        }

        private void UpdateStatus_Click(object sender, EventArgs e)
        {
            var slot = textBox4.Text.Trim();
            if (string.IsNullOrWhiteSpace(slot))
            {
                MessageBox.Show("Enter slot to update status.");
                return;
            }

            if (!parking.IsOccupied(slot))
            {
                MessageBox.Show("Slot is already free.");
                return;
            }

            parking.Remove(slot);
            var btn = FindSlotButton(slot);
            if (btn != null)
            {
                btn.BackColor = Color.YellowGreen;
                btn.Text = btn.Tag as string ?? slot;
            }

            MessageBox.Show($"Slot {slot} is now free.");
        }

        private decimal lastTotal = 0m;

        private void ComputeAndDisplayFees(Vehicle v)
        {
            var rate = 0m;
            switch (v.VehicleType)
            {
                case "Car": rate = 50m; break;
                case "Motorcycle": rate = 30m; break;
                case "Van": rate = 70m; break;
                default: rate = 30m; break;
            }

            var standard = v.HoursParked * rate;
            var service = 20m;
            var overtime = 0m;
            if (v.HoursParked > 8)
            {
                overtime = (v.HoursParked - 8) * 30m;
            }

            var total = standard + service + overtime;
            lastTotal = total;

            label15.Text = $"Standard Fee P{standard}";
            label14.Text = $"Service Charge P{service}";
            label13.Text = $"Total P{total}";
            label12.Text = $"Overtime Fee P{overtime}";
        }

        private void UpdateCurrentTransaction(Vehicle v)
        {
            label8.Text = $"Plate: {v.PlateNumber}";
            label9.Text = $"Vehicle Info: {v.VehicleType}";
            label10.Text = $"Duration: {v.HoursParked} hrs";
            label11.Text = $"Slot: {v.Slot}";
        }

        private void ProcessPayment_Click(object sender, EventArgs e)
        {
            if (lastTotal <= 0m)
            {
                var plate = textBox1.Text.Trim();
                var type = comboBox1.Text.Trim();
                if (!int.TryParse(textBox3.Text.Trim(), out var hrs)) hrs = 0;
                if (string.IsNullOrWhiteSpace(type) || hrs <= 0)
                {
                    MessageBox.Show("No computed transaction to pay. Register a vehicle first or fill Hours and Vehicle Type.");
                    return;
                }
                var temp = new Vehicle(plate, type, hrs, textBox4.Text.Trim());
                ComputeAndDisplayFees(temp);
            }
            if (!decimal.TryParse(textBox2.Text.Trim(), out var paid))
            {
                MessageBox.Show("Enter a valid pay amount.");
                return;
            }

            var discountFactor = 1m;
            if (string.Equals(comboBox2.Text, "Employee", StringComparison.OrdinalIgnoreCase))
                discountFactor = 0.9m;
            if (string.Equals(comboBox2.Text, "Senior", StringComparison.OrdinalIgnoreCase))
                discountFactor = 0.8m;

            var discountedTotal = Math.Round(lastTotal * discountFactor, 2);
            if (paid < discountedTotal)
            {
                MessageBox.Show($"Insufficient payment. Amount due: P{discountedTotal}");
                return;
            }

            var change = paid - discountedTotal;
            label7.Text = $"Change: P{change:0.##}";

            label13.Text = $"Total P{discountedTotal}";

            var slot = textBox4.Text.Trim();
            if (string.IsNullOrWhiteSpace(slot) && label11.Text.StartsWith("Slot:"))
            {
                slot = label11.Text.Substring(5).Trim();
            }

            var receipt = new StringBuilder();
            receipt.AppendLine("----- Receipt -----");
            receipt.AppendLine($"Date: {DateTime.Now}");
            receipt.AppendLine(label8.Text);
            receipt.AppendLine(label9.Text);
            receipt.AppendLine(label10.Text);
            receipt.AppendLine(label11.Text);
            receipt.AppendLine(label15.Text);
            receipt.AppendLine(label14.Text);
            receipt.AppendLine(label12.Text);
            var discountAmount = Math.Round(lastTotal - discountedTotal, 2);
            receipt.AppendLine($"Discount: {comboBox2.Text} (P{discountAmount})");
            receipt.AppendLine($"Total Due: P{discountedTotal}");
            receipt.AppendLine($"Paid: P{paid}");
            receipt.AppendLine($"Change: P{change:0.##}");
            receipt.AppendLine("-------------------");

            richTextBox1.AppendText(receipt.ToString());

            if (!string.IsNullOrWhiteSpace(slot))
            {
                parking.Remove(slot);
                var btn = FindSlotButton(slot);
                if (btn != null)
                {
                    btn.BackColor = Color.YellowGreen;
                    btn.Text = btn.Tag as string ?? slot;
                }
            }

            lastTotal = 0m;
        }

        private void GenerateReceipt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                MessageBox.Show("No receipt to generate.");
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Text Files|*.txt|All Files|*.*";
                dlg.DefaultExt = "txt";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(dlg.FileName, richTextBox1.Text);
                    MessageBox.Show("Receipt saved.");
                }
            }
        }

        private void ClearForm_Click(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            textBox2.Text = string.Empty;
            label7.Text = "Change";
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            richTextBox1.Clear();
            label8.Text = "Plate Number";
            label9.Text = "Vehicle Info";
            label10.Text = "Duration";
            label11.Text = "Slot";
            label12.Text = "Overtime Fee";
            label13.Text = "Total";
            label14.Text = "Service Charge";
            label15.Text = "Standard Fee";
            lastTotal = 0m;
        }

        private void button39_Click(object sender, EventArgs e)
        {
            ClearForm_Click(sender, e);
        }
    }
}
