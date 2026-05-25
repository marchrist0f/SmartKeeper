using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Map : Form
    {
        public Map()
        {
            InitializeComponent();
        }

        private void Map_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NewMail newmail = new NewMail();
            newmail.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Expecting Order today: " +
                "OrderID: 1123,334" +
                "Expected by: 12:00");
        }
    }
}
