using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class FormStats : Form
    {
        public FormStats()
        {
            InitializeComponent();

            btnPredict.Click += btnPredict_Click;
        }

        private void FormStats_Load(object sender, EventArgs e)
        {
            lblResult.Text = "Waiting for prediction...";
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            string selectedDate = dtpDate.Value.ToString("yyyy-MM-dd");

            string pythonExe = "python3";
            string scriptPath = Path.Combine(Application.StartupPath, "croissant_model.py");

            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = pythonExe;
            psi.Arguments = $"\"{scriptPath}\" {selectedDate}";
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;

            try
            {
                using (Process process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrWhiteSpace(error))
                    {
                        MessageBox.Show("Python error:\n" + error);
                        return;
                    }

                    lblResult.Text = "Predicted croissants needed: " + output.Trim();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error running Python:\n" + ex.Message);
            }
        }
    }
}