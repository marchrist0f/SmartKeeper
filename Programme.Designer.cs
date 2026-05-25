namespace WinFormsApp1
{
    partial class Programme
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            cmbStaffMember = new ComboBox();
            label3 = new Label();
            chkMorning = new CheckBox();
            chkAfternoon = new CheckBox();
            chkNight = new CheckBox();
            btnAddProgramme = new Button();
            dgvProgramme = new DataGridView();
            dateTimePicker1 = new DateTimePicker();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProgramme).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(998, 94);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(321, 43);
            label1.Name = "label1";
            label1.Size = new Size(149, 37);
            label1.TabIndex = 0;
            label1.Text = "Proggrame";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(12, 112);
            label2.Name = "label2";
            label2.Size = new Size(130, 25);
            label2.TabIndex = 1;
            label2.Text = "Select Member";
            // 
            // cmbStaffMember
            // 
            cmbStaffMember.FormattingEnabled = true;
            cmbStaffMember.Location = new Point(136, 115);
            cmbStaffMember.Name = "cmbStaffMember";
            cmbStaffMember.Size = new Size(165, 23);
            cmbStaffMember.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(12, 150);
            label3.Name = "label3";
            label3.Size = new Size(117, 25);
            label3.TabIndex = 3;
            label3.Text = "Choose Shift:";
            // 
            // chkMorning
            // 
            chkMorning.AutoSize = true;
            chkMorning.Location = new Point(12, 187);
            chkMorning.Name = "chkMorning";
            chkMorning.Size = new Size(79, 19);
            chkMorning.TabIndex = 4;
            chkMorning.Text = "6:00-14:00";
            chkMorning.UseVisualStyleBackColor = true;
            // 
            // chkAfternoon
            // 
            chkAfternoon.AutoSize = true;
            chkAfternoon.Location = new Point(90, 187);
            chkAfternoon.Name = "chkAfternoon";
            chkAfternoon.Size = new Size(85, 19);
            chkAfternoon.TabIndex = 5;
            chkAfternoon.Text = "14:00-22:00";
            chkAfternoon.UseVisualStyleBackColor = true;
            // 
            // chkNight
            // 
            chkNight.AutoSize = true;
            chkNight.Location = new Point(176, 187);
            chkNight.Name = "chkNight";
            chkNight.Size = new Size(79, 19);
            chkNight.TabIndex = 6;
            chkNight.Text = "22:00-6:00";
            chkNight.UseVisualStyleBackColor = true;
            // 
            // btnAddProgramme
            // 
            btnAddProgramme.Location = new Point(12, 221);
            btnAddProgramme.Name = "btnAddProgramme";
            btnAddProgramme.Size = new Size(58, 25);
            btnAddProgramme.TabIndex = 7;
            btnAddProgramme.Text = "Add";
            btnAddProgramme.UseVisualStyleBackColor = true;
            // 
            // dgvProgramme
            // 
            dgvProgramme.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProgramme.Location = new Point(339, 123);
            dgvProgramme.Name = "dgvProgramme";
            dgvProgramme.Size = new Size(641, 214);
            dgvProgramme.TabIndex = 8;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(113, 224);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(207, 23);
            dateTimePicker1.TabIndex = 9;
            // 
            // Programme
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(998, 367);
            Controls.Add(dateTimePicker1);
            Controls.Add(dgvProgramme);
            Controls.Add(btnAddProgramme);
            Controls.Add(chkNight);
            Controls.Add(chkAfternoon);
            Controls.Add(chkMorning);
            Controls.Add(label3);
            Controls.Add(cmbStaffMember);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "Programme";
            Text = "Programme";
            Load += Programme_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProgramme).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private ComboBox cmbStaffMember;
        private Label label3;
        private CheckBox chkMorning;
        private CheckBox chkAfternoon;
        private CheckBox chkNight;
        private Button btnAddProgramme;
        private DataGridView dgvProgramme;
        private DateTimePicker dateTimePicker1;
    }
}