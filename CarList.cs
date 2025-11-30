using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Projet2.ADO;
using Projet2.Models;

namespace Projet2
{
    public partial class CarList : Form
    {
        private List<Car> _cachedCars;

        public CarList()
        {
            InitializeComponent();
        }

        private void AddCars_Load(object sender, EventArgs e)
        {
            LoadCarsList();
        }

        private void LoadCarsList()
        {
            _cachedCars = CarADO.GetAll();
            dataGridView1.DataSource = _cachedCars;
        }



        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string search = textBox3.Text.ToLower();

            if (_cachedCars != null)
            {
                var filteredList = _cachedCars.Where(c =>
                    c.Name.ToLower().Contains(search) ||
                    c.Model.ToLower().Contains(search) ||
                    c.LicensePlate.ToLower().Contains(search)
                ).ToList();

                dataGridView1.DataSource = filteredList;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CarEntryForm entryForm = new CarEntryForm();

            if (entryForm.ShowDialog() == DialogResult.OK)
            {
                LoadCarsList();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                Car selectedCar = (Car)dataGridView1.SelectedRows[0].DataBoundItem;

                DialogResult result = MessageBox.Show($"Are you sure you want to delete {selectedCar.Name} {selectedCar.Model}?",
                                                      "Confirm Delete",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    CarADO.Delete(selectedCar.LicensePlate);
                    LoadCarsList();
                }
            }
            else
            {
                MessageBox.Show("Please select a car to delete.");
            }
        }

        private void edit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                Car selectedCar = (Car)dataGridView1.SelectedRows[0].DataBoundItem;

                CarEntryForm entryForm = new CarEntryForm(selectedCar);

                if (entryForm.ShowDialog() == DialogResult.OK)
                {
                    LoadCarsList(); 
                }
            }
            else
            {
                MessageBox.Show("Please select a car to edit.");
            }
        }
    }
}