using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Projet2.ADO;
using Projet2.Models;
using Projet2.Utils;

namespace Projet2
{
    public partial class RentCarForm : Form
    {
        private List<Car> _availableCars;
        private Car _selectedCar;

        public RentCarForm()
        {
            InitializeComponent();
        }

        private void RentCarForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadAvailableCars();
        }

        private void LoadUsers()
        {
            var users = UserADO.GetAll();
            cmbUsers.DataSource = users;
            // The ToString() method in User.cs handles how it looks in the combo box
        }

        private void LoadAvailableCars()
        {
            // Only fetch cars where IsAvailable is true
            _availableCars = CarADO.GetAll().Where(c => c.IsAvailable).ToList();
            dgvCars.DataSource = _availableCars;

            // Hide columns we don't need to see to make it cleaner
            if (dgvCars.Columns["IsAvailable"] != null) dgvCars.Columns["IsAvailable"].Visible = false;
        }

        private void txtSearchCar_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchCar.Text.ToLower();
            if (_availableCars != null)
            {
                var filtered = _availableCars.Where(c =>
                    c.Name.ToLower().Contains(search) ||
                    c.Model.ToLower().Contains(search)
                ).ToList();
                dgvCars.DataSource = filtered;
            }
        }

        private void btnNewUser_Click(object sender, EventArgs e)
        {
            UserEntryForm form = new UserEntryForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Refresh the list to show the new user
                // Optionally select the last one added
                if (cmbUsers.Items.Count > 0)
                    cmbUsers.SelectedIndex = cmbUsers.Items.Count - 1;
            }
        }

        private void dgvCars_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCars.SelectedRows.Count > 0)
            {
                _selectedCar = (Car)dgvCars.SelectedRows[0].DataBoundItem;
                CalculatePrice();
            }
            else
            {
                _selectedCar = null;
                lblTotalPrice.Text = "$0.00";
            }
        }

        private void dtp_ValueChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void CalculatePrice()
        {
            if (_selectedCar != null && dtpEnd.Value > dtpStart.Value)
            {
                int days = (dtpEnd.Value - dtpStart.Value).Days;
                if (days < 1) days = 1;

                decimal total = days * _selectedCar.DailyRate;
                lblTotalPrice.Text = $"${total:F2}";
            }
            else
            {
                lblTotalPrice.Text = "$0.00";
            }
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 1. Validation
            if (cmbUsers.SelectedItem == null)
            {
                Utils.Utils.ShowError("Please select a client.");
                return;
            }

            if (_selectedCar == null)
            {
                Utils.Utils.ShowError("Please select a car.");
                return;
            }

            if (dtpStart.Value.Date < DateTime.Now.Date)
            {
                Utils.Utils.ShowError("Start date cannot be in the past.");
                return;
            }

            if (dtpEnd.Value <= dtpStart.Value)
            {
                Utils.Utils.ShowError("End date must be after start date.");
                return;
            }

            User selectedClient = (User)cmbUsers.SelectedItem;

            // 2. Create Contract
            RentContract contract = new RentContract(_selectedCar, selectedClient, dtpStart.Value, dtpEnd.Value);

            // 3. Save Contract & Update Car Status
            try
            {
                // Add Contract
                RentContractADO.Add(contract);

                // Update Car to Unavailable
                _selectedCar.IsAvailable = false;
                CarADO.Update(_selectedCar);

                Utils.Utils.ShowInfo("Car rented successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                Utils.Utils.ShowError("Error processing rental: " + ex.Message);
            }
        }
    }
}