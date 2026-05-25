using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class EmailDetails : Form
    {
        private string senderEmail;
        private string selectedSubject;

        public EmailDetails(string from, string subject, string date, string message)
        {
            InitializeComponent();

            senderEmail = from;
            selectedSubject = subject;

            lblFrom.Text = "From: " + from;
            lblSubject.Text = "Subject: " + subject;
            lblDate.Text = "Date: " + date;
            txtMessage.Text = message;
        }

        private void btnReply_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Replying to: " + senderEmail);

            NewMail newMail = new NewMail();
            newMail.Show();
        }
    }
}