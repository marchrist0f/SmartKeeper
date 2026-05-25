namespace WinFormsApp1
{
    partial class LoadingForm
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
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            lblLoadingText = new Label();
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // lblLoadingText
            // 
            lblLoadingText.AutoSize = true;
            lblLoadingText.Location = new Point(232, 78);
            lblLoadingText.Name = "lblLoadingText";
            lblLoadingText.Size = new Size(50, 20);
            lblLoadingText.TabIndex = 0;
            lblLoadingText.Text = "label1";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(95, 101);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(329, 44);
            progressBar1.TabIndex = 1;
            // 
            // LoadingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(562, 187);
            Controls.Add(progressBar1);
            Controls.Add(lblLoadingText);
            Name = "LoadingForm";
            Text = "LoadingForm";
            Load += LoadingForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private Label lblLoadingText;
        private ProgressBar progressBar1;
    }
}