using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Projet2.ADO;
using Projet2.Models;
using Projet2.Utils;

namespace Projet2
{
    public partial class ContractList : Form
    {
        private List<RentContract> _cachedContracts;

        public ContractList()
        {
            InitializeComponent();
            this.Load += ContractList_Load;
            this.txtSearch.TextChanged += txtSearch_TextChanged;
            this.btnDelete.Click += btnDelete_Click;
        }

        private void ContractList_Load(object sender, EventArgs e)
        {
            LoadContracts();
        }

        private void LoadContracts()
        {
            _cachedContracts = RentContractADO.GetAll();

            dgvContracts.DataSource = _cachedContracts;
            if (dgvContracts.Columns["ContractId"] != null)
                dgvContracts.Columns["ContractId"].Visible = false;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            if (_cachedContracts != null)
            {
                var filteredList = _cachedContracts.Where(c =>
                    (c.Client != null && c.Client.FullName.ToLower().Contains(search)) ||
                    (c.RentedCar != null && c.RentedCar.Name.ToLower().Contains(search)) ||
                    (c.RentedCar != null && c.RentedCar.Model.ToLower().Contains(search))
                ).ToList();

                dgvContracts.DataSource = filteredList;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count > 0)
            {
                RentContract selectedContract = (RentContract)dgvContracts.SelectedRows[0].DataBoundItem;

                DialogResult result = MessageBox.Show($"Delete contract for {selectedContract.Client.FullName}?",
                                                      "Confirm Delete",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (selectedContract.RentedCar != null)
                        {
                            selectedContract.RentedCar.IsAvailable = true;
                            CarADO.Update(selectedContract.RentedCar);
                        }

                        RentContractADO.Delete(selectedContract.ContractId);

                        LoadContracts();
                    }
                    catch (Exception ex)
                    {
                        Utils.Utils.ShowError("Error deleting contract: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a contract to delete.");
            }
        }
    }
}