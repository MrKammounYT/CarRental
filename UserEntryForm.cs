using System;
using System.Windows.Forms;
using Projet2.ADO;
using Projet2.Models;
using Projet2.Utils;

namespace Projet2
{
    public partial class UserEntryForm : Form
    {
        private User _userToEdit;

        public UserEntryForm()
        {
            InitializeComponent();
        }

        public UserEntryForm(User user)
        {
            InitializeComponent();
            _userToEdit = user;
            PopulateFields();
        }

        private void PopulateFields()
        {
            if (_userToEdit != null)
            {
                txtName.Text = _userToEdit.FullName;
                txtPhone.Text = _userToEdit.PhoneNumber;
                txtLicense.Text = _userToEdit.DrivingLicenseNumber;
                txtEmail.Text = _userToEdit.Email;
                this.Text = "Edit Client"; // Update window title
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Utils.Utils.IsNotEmpty(txtName.Text, "Full Name")) return;
            if (!Utils.Utils.IsNotEmpty(txtPhone.Text, "Phone Number")) return;
            if (!Utils.Utils.IsNotEmpty(txtLicense.Text, "Driving License")) return;
            if (!Utils.Utils.IsNotEmpty(txtEmail.Text, "Email")) return;

            if (!Utils.Utils.IsValidPhoneNumber(txtPhone.Text)) return;
            if (!Utils.Utils.IsValidEmail(txtEmail.Text)) return;

            try
            {
                if (_userToEdit == null)
                {
                    // Mode: Create New
                    User newUser = new User(
                        txtName.Text,
                        txtPhone.Text,
                        txtLicense.Text,
                        txtEmail.Text
                    );
                    UserADO.Add(newUser);
                    Utils.Utils.ShowInfo("Client added successfully!");
                }
                else
                {
                    // Mode: Edit Existing
                    _userToEdit.FullName = txtName.Text;
                    _userToEdit.PhoneNumber = txtPhone.Text;
                    _userToEdit.DrivingLicenseNumber = txtLicense.Text;
                    _userToEdit.Email = txtEmail.Text;

                    UserADO.Update(_userToEdit);
                    Utils.Utils.ShowInfo("Client updated successfully!");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Utils.Utils.ShowError("Error saving client: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}