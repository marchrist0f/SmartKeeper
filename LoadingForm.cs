using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class LoadingForm : Form
    {
        int progress = 0;
        public LoadingForm()
        {
            InitializeComponent();

            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            lblLoadingText.Text = "Starting...";
            timer1.Interval = 500; 
            timer1.Tick += timer1_Tick;

            timer1.Start();
        }

        private void LoadingForm_Load(object sender, EventArgs e)
        {

        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            progress += 20;
            progressBar1.Value = progress;

            if (progress == 20)
            {
                lblLoadingText.Text = "Loading database...";
            }
            else if (progress == 40)
            {
                lblLoadingText.Text = "Loading customers...";
            }
            else if (progress == 60)
            {
                lblLoadingText.Text = "Loading sales...";
            }
            else if (progress == 80)
            {
                lblLoadingText.Text = "Preparing dashboard...";
            }
            else if (progress >= 100)
            {
                timer1.Stop();

                lblLoadingText.Text = "Opening...";

                Dashboard dashboard = new Dashboard();
                dashboard.Show();

                this.Hide();
            }
        }
    }
}
