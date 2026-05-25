using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            txtPassword.PasswordChar = '*';
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "admin" && password == "itsasecret")
            {
                MessageBox.Show("Login successful!" + " Welcome " + username);

                LoadingForm loadingForm = new LoadingForm();
                loadingForm.Show();

                this.Hide();
            }
            else {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }
    }
}
