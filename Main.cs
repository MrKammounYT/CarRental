using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projet2
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void CarList_Click(object sender, EventArgs e)
        {
            CarList carForm = new CarList();
            carForm.ShowDialog();
        }

        private void RentCar_Click_1(object sender, EventArgs e)
        {
            RentCarForm rentCarForm = new RentCarForm();
            rentCarForm.ShowDialog();
        }

        private void ContractList_Click_1(object sender, EventArgs e)
        {
            ContractList contract = new ContractList();
            contract.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            UsersList userForm = new UsersList();
            userForm.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}