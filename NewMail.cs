using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class NewMail : Form
    {
        public NewMail()
        {
            InitializeComponent();

            LoadReceivers();
            btnSend.Click += btnSend_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void LoadReceivers() { 
            cmbReceiver.Items.Clear();

            cmbReceiver.Items.Add("Store Manager");
            cmbReceiver.Items.Add("District Manager");
            cmbReceiver.Items.Add("HR");
            cmbReceiver.Items.Add("Accounting");
            cmbReceiver.Items.Add("Supplier");

            cmbReceiver.SelectedIndex = 0;
        }
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (cmbReceiver.SelectedItem == null)
            {
                MessageBox.Show("Please choose a receiver.");
                return;
            }



            if (string.IsNullOrWhiteSpace(txtSubject.Text))
            {
                MessageBox.Show("Please enter a subject.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Please enter a message.");
                return;
            }

            string receiver = cmbReceiver.SelectedItem.ToString();
            string subject = txtSubject.Text;
            string message = txtMessage.Text;

            MessageBox.Show(
                "email sent successfully!\n\n" +
                "To: " + receiver + "\n" +
                "Subject: " + subject + "\n\n" +
                message,
                "Email Sent",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void NewMail_Load(object sender, EventArgs e)
        {

        }
    }
}
