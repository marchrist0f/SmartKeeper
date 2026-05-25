namespace WinFormsApp1
{
    partial class EmailDetails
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
            lblFrom = new Label();
            lblSubject = new Label();
            lblDate = new Label();
            txtMessage = new RichTextBox();
            btnReply = new Button();
            btnClose = new Button();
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
            panel1.Size = new Size(616, 76);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(276, 9);
            label1.Name = "label1";
            label1.Size = new Size(209, 46);
            label1.TabIndex = 0;
            label1.Text = "Email Details";
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 13F);
            lblFrom.Location = new Point(12, 92);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(75, 30);
            lblFrom.TabIndex = 1;
            lblFrom.Text = "From: ";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Segoe UI", 13F);
            lblSubject.Location = new Point(12, 122);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(89, 30);
            lblSubject.TabIndex = 2;
            lblSubject.Text = "Subject:";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 13F);
            lblDate.Location = new Point(12, 152);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(63, 30);
            lblDate.TabIndex = 3;
            lblDate.Text = "Date:";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 185);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(589, 215);
            txtMessage.TabIndex = 4;
            txtMessage.Text = "";
            // 
            // btnReply
            // 
            btnReply.Location = new Point(23, 422);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(94, 29);
            btnReply.TabIndex = 5;
            btnReply.Text = "Reply";
            btnReply.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(145, 422);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(94, 29);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // EmailDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Tomato;
            ClientSize = new Size(616, 458);
            Controls.Add(btnClose);
            Controls.Add(btnReply);
            Controls.Add(txtMessage);
            Controls.Add(lblDate);
            Controls.Add(lblSubject);
            Controls.Add(lblFrom);
            Controls.Add(panel1);
            Name = "EmailDetails";
            Text = "EmailDetails";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label lblFrom;
        private Label lblSubject;
        private Label lblDate;
        private RichTextBox txtMessage;
        private Button btnReply;
        private Button btnClose;
    }
}