using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Email : Form
    {
        public Email()
        {
            InitializeComponent();
            SetupEmailsTable();
            LoadFakeEmails();

            dgvEmails.CellDoubleClick += dgvEmails_CellDoubleClick;
        }


        private void SetupEmailsTable()
        {
            dgvEmails.Columns.Clear();

            dgvEmails.Columns.Add("From", "From");
            dgvEmails.Columns.Add("Subject", "Subject");
            dgvEmails.Columns.Add("Date", "Date");
            dgvEmails.Columns.Add("Message", "Message");

            dgvEmails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmails.ReadOnly = true;

            dgvEmails.Columns["Message"].Visible = false;
        }
        private void LoadFakeEmails()
        {
            dgvEmails.Rows.Clear();

            dgvEmails.Rows.Add(
                "manager@smartkeeper.com",
                "Stock Warning",
                "19/05/2026",
                "Some warehouse products are running low. Please check the Inventory Monitor."
            );

            dgvEmails.Rows.Add(
                "supplier@cocacola.com",
                "Delivery Update",
                "18/05/2026",
                "Your Coca Cola delivery is scheduled for tomorrow morning."
            );

            dgvEmails.Rows.Add(
                "admin@smartkeeper.com",
                "System Report",
                "17/05/2026",
                "Daily sales and stock reports have been generated successfully."
            );
        }
        private void button1_Click(object sender, EventArgs e)
        {
            NewMail newmail = new NewMail();
            newmail.Show();
        }

        private void dgvEmails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string from = dgvEmails.Rows[e.RowIndex].Cells["From"].Value.ToString();
                string subject = dgvEmails.Rows[e.RowIndex].Cells["Subject"].Value.ToString();
                string date = dgvEmails.Rows[e.RowIndex].Cells["Date"].Value.ToString();

                string message = "";

                if (dgvEmails.Columns.Contains("Message"))
                {
                    message = dgvEmails.Rows[e.RowIndex].Cells["Message"].Value.ToString();
                }
                else
                {
                    message = "This is a fake prototype email message.";
                }

                EmailDetails detailsForm = new EmailDetails(from, subject, date, message);
                detailsForm.Show();
            }
        }

        private void Email_Load(object sender, EventArgs e)
        {

        }
    }
}
