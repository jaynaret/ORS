using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using static System.Windows.Forms.LinkLabel;

namespace OBRS
{
    public partial class CHILDFRM_REQUEST : Form
    {
        public CHILDFRM_REQUEST()
        {
            InitializeComponent();
            initialize_webview();
        }

        private void CHILDFRM_REQUEST_Load(object sender, EventArgs e)
        {
            lblLink.Text = (@"//apbiphbpsts01/htdocs/ors%20guidlines/Guideline.html");
        }

        public void initialize_webview()
        {
            this.Controls.Add(webView);
            webView.Dock = DockStyle.Fill;
            webView.BringToFront();
            webView.Source = new Uri("file://apbiphbpsts01/htdocs/ors%20guidlines/Guideline.html");
        }

        private void DownloadPdfButton_Click(object sender, EventArgs e)
        {
            string pdfUrl = "file://apbiphbpsts01/htdocs/ors%20guidlines/Guideline.pdf"; // Assuming the PDF is in the same directory

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = "Guideline.pdf";
            saveFileDialog.DefaultExt = ".pdf";
            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (System.Net.WebClient client = new System.Net.WebClient())
                    {
                        client.DownloadFile(pdfUrl, saveFileDialog.FileName);
                        MessageBox.Show("PDF downloaded successfully!", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error downloading PDF: {ex.Message}", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.Controls.Add(webView);
            webView.Dock = DockStyle.Fill;
            webView.BringToFront();
            webView.Source = new Uri("file://apbiphbpsts01/htdocs/ors%20guidlines/Guideline.html");
        }
          
        private void btnDownloadExcel_Click(object sender, EventArgs e)
        {
            string sourcePath = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Guidelines.xlsx";

            // Get the user's Downloads folder path
            string downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

            // Extract the file name from the source path
            string fileName = Path.GetFileName(sourcePath);

            // Create the full destination path
            string destinationPath = Path.Combine(downloadsPath, fileName);
            // Now you can copy the file
            try
            {
                File.Copy(sourcePath, destinationPath, true); // 'true' allows overwrite
                MessageBox.Show("File downloaded successfully to your Downloads folder!");
                //// Open the Downloads folder
                //Process.Start("explorer.exe", downloadsPath);
                // Open the file
                Process.Start(new ProcessStartInfo()
                {
                    FileName = destinationPath,
                    UseShellExecute = true // Required to open with default app
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error downloading file: " + ex.Message);
            }
        }




    }
}
