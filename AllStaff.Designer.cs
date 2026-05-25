namespace WinFormsApp1
{
    partial class AllStaff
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
            dgvStaff = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnAddStaff = new Button();
            txtFullName = new TextBox();
            txtPhone = new TextBox();
            txtSalary = new TextBox();
            cmbRole = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(778, 82);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(301, 36);
            label1.Name = "label1";
            label1.Size = new Size(107, 37);
            label1.TabIndex = 0;
            label1.Text = "All Staff";
            // 
            // dgvStaff
            // 
            dgvStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStaff.Location = new Point(26, 106);
            dgvStaff.Name = "dgvStaff";
            dgvStaff.Size = new Size(701, 186);
            dgvStaff.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(26, 313);
            label2.Name = "label2";
            label2.Size = new Size(128, 25);
            label2.TabIndex = 2;
            label2.Text = "Add new Staff:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(26, 350);
            label3.Name = "label3";
            label3.Size = new Size(63, 25);
            label3.TabIndex = 3;
            label3.Text = "Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(26, 375);
            label4.Name = "label4";
            label4.Size = new Size(50, 25);
            label4.TabIndex = 4;
            label4.Text = "Role:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F);
            label5.Location = new Point(26, 400);
            label5.Name = "label5";
            label5.Size = new Size(66, 25);
            label5.TabIndex = 5;
            label5.Text = "Phone:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 13F);
            label6.Location = new Point(26, 425);
            label6.Name = "label6";
            label6.Size = new Size(63, 25);
            label6.TabIndex = 6;
            label6.Text = "Salary:";
            // 
            // btnAddStaff
            // 
            btnAddStaff.Location = new Point(266, 350);
            btnAddStaff.Name = "btnAddStaff";
            btnAddStaff.Size = new Size(70, 26);
            btnAddStaff.TabIndex = 7;
            btnAddStaff.Text = "Add";
            btnAddStaff.UseVisualStyleBackColor = true;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(95, 353);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(143, 23);
            txtFullName.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(95, 403);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(136, 23);
            txtPhone.TabIndex = 9;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(94, 436);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(137, 23);
            txtSalary.TabIndex = 10;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(94, 378);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(140, 23);
            cmbRole.TabIndex = 11;
            // 
            // AllStaff
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(778, 503);
            Controls.Add(cmbRole);
            Controls.Add(txtSalary);
            Controls.Add(txtPhone);
            Controls.Add(txtFullName);
            Controls.Add(btnAddStaff);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvStaff);
            Controls.Add(panel1);
            Name = "AllStaff";
            Text = "AllStaff";
            Load += AllStaff_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStaff).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private DataGridView dgvStaff;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnAddStaff;
        private TextBox txtFullName;
        private TextBox txtPhone;
        private TextBox txtSalary;
        private ComboBox cmbRole;
    }
}