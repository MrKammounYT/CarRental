using System;
using System.Windows.Forms;
using Projet2.ADO;
using Projet2.Models;
using Projet2.Utils;

namespace Projet2
{
    public partial class CarEntryForm : Form
    {
        private Car _carToEdit;

        public CarEntryForm()
        {
            InitializeComponent();
        }

        public CarEntryForm(Car car)
        {
            InitializeComponent();
            _carToEdit = car;
            PopulateFields();
        }

        private void PopulateFields()
        {
            if (_carToEdit != null)
            {
                txtName.Text = _carToEdit.Name;
                txtModel.Text = _carToEdit.Model;
                txtYear.Text = _carToEdit.Year.ToString();
                txtLicense.Text = _carToEdit.LicensePlate;
                txtSeats.Text = _carToEdit.Seats.ToString();
                txtPower.Text = _carToEdit.Horsepower.ToString();

                txtLicense.Enabled = false;
                this.Text = "Edit Car";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Utils.Utils.IsNotEmpty(txtName.Text, "Name")) return;
            if (!Utils.Utils.IsNotEmpty(txtModel.Text, "Model")) return;
            if (!Utils.Utils.IsNotEmpty(txtLicense.Text, "License Plate")) return;

            if (!Utils.Utils.IsValidInteger(txtYear.Text, "Year", out int year)) return;
            if (!Utils.Utils.IsValidInteger(txtSeats.Text, "Seats", out int seats)) return;
            if (!Utils.Utils.IsValidInteger(txtPower.Text, "Horsepower", out int power)) return;

            decimal dailyRate = (_carToEdit != null) ? _carToEdit.DailyRate : 50.0m;

            try
            {
                if (_carToEdit == null)
                {
                    Car newCar = new Car(
                        txtName.Text,
                        txtModel.Text,
                        year,
                        txtLicense.Text,
                        seats,
                        power,
                        dailyRate
                    );
                    CarADO.Add(newCar);
                    Utils.Utils.ShowInfo("Car added successfully!");
                }
                else
                {
                    _carToEdit.Name = txtName.Text;
                    _carToEdit.Model = txtModel.Text;
                    _carToEdit.Year = year;
                    _carToEdit.Seats = seats;
                    _carToEdit.Horsepower = power;

                    CarADO.Update(_carToEdit);
                    Utils.Utils.ShowInfo("Car updated successfully!");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Utils.Utils.ShowError("Error saving car: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}