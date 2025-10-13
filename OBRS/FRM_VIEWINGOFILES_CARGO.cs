using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_VIEWINGOFILES_CARGO : Form
    {
        public static FRM_VIEWINGOFILES_CARGO _instance;
        public FRM_VIEWINGOFILES_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWINGOFILES_CARGO_Load(object sender, EventArgs e)
        {
            
        }

        public void check_missing_value()
        {
            txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.TransID;
            bool sqlquery = false;
            string Validation = string.Empty;
            Validation = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + txtTransacNum.Text + "' AND [Delete] = N'❌'";
            sqlquery = CRUD.RETRIEVESINGLE(Validation);
            if (sqlquery == true)
            {
                
            }
            else
            {
                string update_tbltemporaryallocation = "UPDATE [dbo].[Tbl_Temporary_FileAllocation] SET [DELETE] = N'❌' WHERE [Transnum] = '"+ txtTransacNum.Text+ "'";
                CRUD.CUD(update_tbltemporaryallocation);
            }
           
            string select_tblfileallocation = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVEDTG(dtg_cargo_view, select_tblfileallocation);
            this.dtg_cargo_view.Columns["ID"].Visible = false;
        }

        public void select_tbl_tempfileallocation()
        {
            check_missing_value();           
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_VIEWINGOFILES_CARGO_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void dtg_cargo_view_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_cargo_view.Rows[e.RowIndex].Cells[4].Style.Font = new Font("Microsoft Sans Serif",15);
            dtg_cargo_view.Rows[e.RowIndex].Cells[4].Style.BackColor = Color.MediumAquamarine;
            dtg_cargo_view.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.LightCoral;
            dtg_cargo_view.Rows[e.RowIndex].Cells[5].Style.ForeColor = Color.Black;
        }

        string FileLink;
        private void dtg_cargo_view_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Make sure the clicked row and column are valid
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                try
                {
                    if (e.ColumnIndex == 4)
                    {
                        var fileLink = dtg_cargo_view.Rows[e.RowIndex].Cells["FileLink"].Value?.ToString();

                        if (!string.IsNullOrEmpty(fileLink))
                        {
                            webBrowseLOA.Navigate(fileLink);
                        }
                        else
                        {
                            MessageBox.Show("No file link found in the selected row.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else if (e.ColumnIndex == 5)
                    {
                        DialogResult dialogResult = MessageBox.Show(
                            "Warning: Deleting may cause loss of data. Are you sure you want to delete this data?",
                            "Confirmation",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );

                        if (dialogResult == DialogResult.Yes)
                        {
                            var fileName = dtg_cargo_view.Rows[e.RowIndex].Cells["FileName"].Value?.ToString();

                            if (!string.IsNullOrEmpty(fileName))
                            {
                                string deleteQuery = $"DELETE FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [FileName] = '{fileName}'";
                                CRUD.CUD(deleteQuery);

                                select_tbl_tempfileallocation();
                            }
                            else
                            {
                                MessageBox.Show("Filename is missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        public static string TransID;
        string TRN_Transnum;
        private void btnRefreshFiles_Click(object sender, EventArgs e)
        {
           
                 string select_webtransnum = "SELECT * FROM [dbo].[Tbl_Attachment] WHERE [TRANSACTION NUMBER] = '" + txtTransacNum.Text + "'";
                BPS_LOGIN.RETRIEVESINGLE(select_webtransnum);
                TRN_Transnum = BPS_LOGIN.dt.Rows[0]["TRANSACTION NUMBER"].ToString();
                    
            string folderPath = @"\\apbiphbpswb01\file_attachment\" + TRN_Transnum + ""; // Replace with your actual folder path

            // Get all file paths
            string[] filePaths = Directory.GetFiles(folderPath);

            // Extract file names
            List<string> fileNames = new List<string>();
            foreach (string filePath in filePaths)
            {
                fileNames.Add(Path.GetFileName(filePath));
            }

            // Print file names (optional)

            string select_tblviewcargofiles = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + TRN_Transnum + "'";
            bool validation = CRUD.RETRIEVESINGLE(select_tblviewcargofiles);
            if (validation == true)
            {
                TransID = TRN_Transnum;
                string delete_files = "DELETE FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '"+ TRN_Transnum + "'";
                CRUD.CUD(delete_files);

                foreach (string fileName in fileNames)
                {
                    string cargo_request = "Insert into [dbo].[Tbl_Temporary_FileAllocation] (Transnum,FileLink,FileName,[View],[Delete])values('" + TRN_Transnum + "','" + folderPath + @"\" + fileName + "','" + fileName + "',N'👁️',N'❌')";
                    CRUD.CUD(cargo_request);
                }
                TransID = TRN_Transnum;
                string select_tblfileallocation = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVEDTG(dtg_cargo_view, select_tblfileallocation);
                this.dtg_cargo_view.Columns["ID"].Visible = false;

            }
            else
            {
                foreach (string fileName in fileNames)
                {
                    string cargo_request = "Insert into [dbo].[Tbl_Temporary_FileAllocation] (Transnum,FileLink,FileName,[View],[Delete])values('" + TRN_Transnum + "','" + folderPath + @"\" + fileName + "','" + fileName + "',N'👁️',N'❌')";
                    CRUD.CUD(cargo_request);


                }
                TransID = TRN_Transnum;
                string select_tblfileallocation = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVEDTG(dtg_cargo_view, select_tblfileallocation);
                this.dtg_cargo_view.Columns["ID"].Visible = false;
            }
        }


        string fileExt;
        string filePath;
        private void btnUploadFiles_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();//open dialog to choose file
            if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK)//if there is a file choosen by the user
            {
                filePath = file.FileName;//get the path of the file
                fileExt = Path.GetExtension(filePath);//get the file extension
                richtxtFilePath.Text = filePath;
                richtxtFilePath.Text = richtxtFilePath.Text.Replace(".pdf.pdf", ".pdf");

                //--------------------------------------------------------------------------------------------------------------------------------------------------> Upload File
                string input = richtxtFilePath.Text;
                int index = input.LastIndexOf("\\");
                if (index > 0)
                {
                    input = input.Substring(0, index);
                }
                string fileName1 = "" + richtxtFilePath.Text + "";
                string filename = Path.GetFileName(fileName1);

                string source1Path = @"" + input + "";
                string targetPath = @"\\apbiphbpswb01\file_attachment\" + txtTransacNum.Text + @"\";
                //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                //Use Path class to manipulate file and directory paths.

                string source1File = System.IO.Path.Combine(source1Path, filename);
                string destFile = System.IO.Path.Combine(targetPath, filename);

                // To copy a folder's contents to a new location:
                // Create a new target folder.
                // If the directory already exists, this method does not create a new directory.
                System.IO.Directory.CreateDirectory(targetPath);

                string upload_file_docs = "Insert into Tbl_Temporary_FileAllocation (Transnum,FileLink,FileName,[View],[Delete]) values ('" + txtTransacNum.Text + "','" + targetPath + filename.Replace(".pdf", "") + Path.GetExtension(fileName1) + "','"+ filename + "',N'👁️',N'❌')";
                CRUD.CUD(upload_file_docs);

                //To copy a file to another location and
                //overwrite the destination file if it already exists.
                System.IO.File.Copy(source1File, destFile, true);
                MessageBox.Show("Successfully added the uploaded file.", "Information.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //btnRefreshFiles.PerformClick();
                select_tbl_tempfileallocation();
            }
            else
            {

            }
         }

        private void richtxtFilePath_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
