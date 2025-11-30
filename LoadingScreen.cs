using System;
using System.Windows.Forms;

namespace Projet2
{
    public partial class LoadingScreen : Form
    {
        public LoadingScreen()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value += 2;
            lblLoading.Text = "Loading... " + progressBar1.Value + "%";

            if (progressBar1.Value >= 100)
            {
                timer1.Stop();
                this.Hide();

                Main dashboard = new Main();
                dashboard.Closed += (s, args) => this.Close();
                dashboard.Show();
            }
        }
    }
}