using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class AllStaff : Form
    {

        private List<StaffMember> staffList = new List<StaffMember>();
        private int nextStaffId = 6;
        public AllStaff()
        {
            InitializeComponent();
            SetupStaffGrid();
            LoadComboBoxes();
            LoadFakeStaff();
            btnAddStaff.Click += btnAddStaff_Click;
        }
        private class StaffMember
        {
            public int StaffID { get; set; }
            public string FullName { get; set; }
            public string Role { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public decimal Salary { get; set; }
            public string Shift { get; set; }
            public bool ActiveNow { get; set; }
        }

        private void SetupStaffGrid()
        {
            dgvStaff.Columns.Clear();
            dgvStaff.AutoGenerateColumns = false;
            dgvStaff.AllowUserToAddRows = false;
            dgvStaff.ReadOnly = true;
            dgvStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStaff.MultiSelect = false;

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Staff ID",
                DataPropertyName = "StaffID",
                Name = "StaffID"
            });

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Full Name",
                DataPropertyName = "FullName",
                Name = "FullName",
                Width = 150
            });

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Role",
                DataPropertyName = "Role",
                Name = "Role",
                Width = 120
            });

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Phone",
                DataPropertyName = "Phone",
                Name = "Phone",
                Width = 100
            });

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Email",
                DataPropertyName = "Email",
                Name = "Email",
                Width = 170
            });

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Salary",
                DataPropertyName = "Salary",
                Name = "Salary"
            });

            dgvStaff.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Shift",
                DataPropertyName = "Shift",
                Name = "Shift"
            });

            dgvStaff.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Active",
                DataPropertyName = "ActiveNow",
                Name = "ActiveNow"
            });
        }
        private void LoadComboBoxes()
        {
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Cashier");
            cmbRole.Items.Add("Stock Manager");
            cmbRole.Items.Add("Sales Assistant");
            cmbRole.Items.Add("Cleaner");
            cmbRole.Items.Add("Security");
            cmbRole.Items.Add("Store Manager");

            
            cmbRole.SelectedIndex = 0;
            
        }

        private void LoadFakeStaff()
        {
            staffList.Clear();

            staffList.Add(new StaffMember
            {
                StaffID = 1,
                FullName = "Andreas Georgiou",
                Role = "Store Manager",
                Phone = "99123456",
                Email = "andreas@smartkeeper.com",
                Salary = 1800,
                Shift = "Morning",
                ActiveNow = true
            });

            staffList.Add(new StaffMember
            {
                StaffID = 2,
                FullName = "Maria Ioannou",
                Role = "Cashier",
                Phone = "99765432",
                Email = "maria@smartkeeper.com",
                Salary = 1100,
                Shift = "Morning",
                ActiveNow = true
            });

            staffList.Add(new StaffMember
            {
                StaffID = 3,
                FullName = "Giorgos Demetriou",
                Role = "Stock Manager",
                Phone = "96555111",
                Email = "giorgos@smartkeeper.com",
                Salary = 1300,
                Shift = "Afternoon",
                ActiveNow = false
            });

            staffList.Add(new StaffMember
            {
                StaffID = 4,
                FullName = "Eleni Christodoulou",
                Role = "Sales Assistant",
                Phone = "97888999",
                Email = "eleni@smartkeeper.com",
                Salary = 1050,
                Shift = "Afternoon",
                ActiveNow = true
            });

            staffList.Add(new StaffMember
            {
                StaffID = 5,
                FullName = "Marios Nicolaou",
                Role = "Security",
                Phone = "94444555",
                Email = "marios@smartkeeper.com",
                Salary = 1200,
                Shift = "Night",
                ActiveNow = false
            });

            RefreshStaffGrid();
        }
        private void RefreshStaffGrid()
        {
            dgvStaff.DataSource = null;
            dgvStaff.DataSource = staffList;
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text == "" || txtPhone.Text == "" ||  txtSalary.Text == "")
            {
                MessageBox.Show("Please fill in all staff details.");
                return;
            }

            decimal salary;

            if (!decimal.TryParse(txtSalary.Text, out salary))
            {
                MessageBox.Show("Salary must be a number.");
                return;
            }

            StaffMember newStaff = new StaffMember
            {
                StaffID = nextStaffId,
                FullName = txtFullName.Text,
                Role = cmbRole.Text,
                Phone = txtPhone.Text,
               
                Salary = salary,
                
            };

            staffList.Add(newStaff);
            nextStaffId++;

            RefreshStaffGrid();
    

            MessageBox.Show("New fake staff member added successfully.");
        }

        private void AllStaff_Load(object sender, EventArgs e)
        {

        }
    }
}
