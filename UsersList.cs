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
using Projet2.Utils;

namespace Projet2
{
    public partial class UsersList : Form
    {
        private List<User> _cachedUsers;

        public UsersList()
        {
            InitializeComponent();
            this.Load += UsersList_Load;
            this.txtSearch.TextChanged += txtSearch_TextChanged;
            this.btnAddUser.Click += btnAddUser_Click;
            this.btnDeleteUser.Click += btnDeleteUser_Click;
            // Assuming you have a button named 'edit' or 'btnEdit' in your designer
            // this.btnEdit.Click += edit_Click; 
        }

        private void UsersList_Load(object sender, EventArgs e)
        {
            LoadUsersList();
        }

        private void LoadUsersList()
        {
            _cachedUsers = UserADO.GetAll();
            dgvUsers.DataSource = _cachedUsers;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            if (_cachedUsers != null)
            {
                var filteredList = _cachedUsers.Where(u =>
                    u.FullName.ToLower().Contains(search) ||
                    u.DrivingLicenseNumber.ToLower().Contains(search) ||
                    u.PhoneNumber.Contains(search)
                ).ToList();

                dgvUsers.DataSource = filteredList;
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            UserEntryForm userEntryForm = new UserEntryForm();
            if (userEntryForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsersList();
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                User selectedUser = (User)dgvUsers.SelectedRows[0].DataBoundItem;

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete client {selectedUser.FullName}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        UserADO.Delete(selectedUser.Id);
                        LoadUsersList();
                    }
                    catch (Exception ex)
                    {
                        Utils.Utils.ShowError("Could not delete user. They might have active contracts.\nDetails: " +
                                              ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user to delete.");
            }
        }

        private void edit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                User selectedUser = (User)dgvUsers.SelectedRows[0].DataBoundItem;
                UserEntryForm userEntryForm = new UserEntryForm(selectedUser);

                if (userEntryForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsersList();
                }
            }
            else
            {
                MessageBox.Show("Please select a client to edit.");
            }
        }
    }
}