namespace WinFormsApp1
{
    partial class NewMail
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
            label3 = new Label();
            label4 = new Label();
            cmbReceiver = new ComboBox();
            txtSubject = new TextBox();
            txtMessage = new RichTextBox();
            btnSend = new Button();
            btnCancel = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGray;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(748, 76);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(310, 20);
            label1.Name = "label1";
            label1.Size = new Size(161, 46);
            label1.TabIndex = 0;
            label1.Text = "New Mail";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(12, 88);
            label2.Name = "label2";
            label2.Size = new Size(47, 30);
            label2.TabIndex = 1;
            label2.Text = "To: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13F);
            label3.Location = new Point(12, 152);
            label3.Name = "label3";
            label3.Size = new Size(89, 30);
            label3.TabIndex = 2;
            label3.Text = "Subject:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F);
            label4.Location = new Point(12, 208);
            label4.Name = "label4";
            label4.Size = new Size(104, 30);
            label4.TabIndex = 3;
            label4.Text = "Message:";
            // 
            // cmbReceiver
            // 
            cmbReceiver.FormattingEnabled = true;
            cmbReceiver.Location = new Point(50, 93);
            cmbReceiver.Name = "cmbReceiver";
            cmbReceiver.Size = new Size(143, 28);
            cmbReceiver.TabIndex = 4;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(107, 157);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(212, 27);
            txtSubject.TabIndex = 5;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 241);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(541, 197);
            txtMessage.TabIndex = 6;
            txtMessage.Text = "";
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 457);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 7;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(134, 457);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // NewMail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(748, 596);
            Controls.Add(btnCancel);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(txtSubject);
            Controls.Add(cmbReceiver);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "NewMail";
            Text = "NewMail";
            Load += NewMail_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbReceiver;
        private TextBox txtSubject;
        private RichTextBox txtMessage;
        private Button btnSend;
        private Button btnCancel;
    }
}