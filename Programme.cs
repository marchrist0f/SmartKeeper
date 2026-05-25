using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Programme : Form
    {
        private List<StaffShift> shiftList = new List<StaffShift>();

        public Programme()
        {
            InitializeComponent();

            LoadStaffMembers();
            SetupProgrammeGrid();

            btnAddProgramme.Click += btnAddProgramme_Click;
           
        }

        private class StaffShift
        {
            public string StaffName { get; set; }
            public bool Morning { get; set; }
            public bool Afternoon { get; set; }
            public bool Night { get; set; }
        }

        private void Programme_Load(object sender, EventArgs e)
        {
         
        }

        private void LoadStaffMembers()
        {
            cmbStaffMember.Items.Clear();

            cmbStaffMember.Items.Add("Andreas Georgiou");
            cmbStaffMember.Items.Add("Maria Ioannou");
            cmbStaffMember.Items.Add("Giorgos Demetriou");
            cmbStaffMember.Items.Add("Eleni Christodoulou");
            cmbStaffMember.Items.Add("Marios Nicolaou");

            cmbStaffMember.SelectedIndex = 0;
        }

        private void SetupProgrammeGrid()
        {
            dgvProgramme.Columns.Clear();

            dgvProgramme.AutoGenerateColumns = false;
            dgvProgramme.AllowUserToAddRows = false;
            dgvProgramme.ReadOnly = true;
            dgvProgramme.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProgramme.MultiSelect = false;

            dgvProgramme.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Staff Name",
                DataPropertyName = "StaffName",
                Name = "StaffName",
                Width = 180
            });

            dgvProgramme.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "6:00 - 14:00",
                DataPropertyName = "Morning",
                Name = "Morning",
                Width = 110


            });

            dgvProgramme.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "14:00 - 22:00",
                DataPropertyName = "Afternoon",
                Name = "Afternoon",
                Width = 110
            });

            dgvProgramme.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "22:00 - 6:00",
                DataPropertyName = "Night",
                Name = "Night",
                Width = 110
            });
        }

        private void btnAddProgramme_Click(object sender, EventArgs e)
        {
            if (cmbStaffMember.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose a staff member.");
                return;
            }

            if (!chkMorning.Checked && !chkAfternoon.Checked && !chkNight.Checked)
            {
                MessageBox.Show("Please choose at least one shift.");
                return;
            }

            StaffShift newShift = new StaffShift
            {
                StaffName = cmbStaffMember.Text,
                Morning = chkMorning.Checked,
                Afternoon = chkAfternoon.Checked,
                Night = chkNight.Checked
            };

            shiftList.Add(newShift);

            RefreshProgrammeGrid();
            ClearFields();

            MessageBox.Show("Shift added successfully.");
        }

        private void RefreshProgrammeGrid()
        {
            dgvProgramme.DataSource = null;
            dgvProgramme.DataSource = shiftList;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            chkMorning.Checked = false;
            chkAfternoon.Checked = false;


            chkNight.Checked = false;

            if (cmbStaffMember.Items.Count > 0)
            {
                cmbStaffMember.SelectedIndex = 0;
            }
        }
    }
}