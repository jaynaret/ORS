using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_DOWNLOAD_FINISHEDREQUEST : Form
    {
        public FRM_DOWNLOAD_FINISHEDREQUEST()
        {
            InitializeComponent();
        }

        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label8_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void datetimeStart_ValueChanged(object sender, EventArgs e)
        {
            btnCheckSuggestedData.Enabled = true;
        }

        private void btnCheckSuggestedData_Click(object sender, EventArgs e)
        {
            picselect.Visible = false;
            label12.Visible = false;
            dtg_cargo.Visible = true;
            btnDownload.Enabled = true;

            bool validation = false;
            string daterange = string.Empty;
            daterange = "SELECT * FROM [dbo].[Download_Cargo_Masterlist] WHERE [Request Status] = 'FINISHED' AND [Date Received] Between '" + datetimeStart.Text + "' and  '" + datetimeEnd.Text + "'";
            validation = CRUD.RETRIEVESINGLE(daterange);
            if (validation == true)
            {
                string daterange1 = "SELECT * FROM [dbo].[Download_Cargo_Masterlist] WHERE [Request Status] = 'FINISHED' AND [Date Received] Between '" + datetimeStart.Text + "' and  '" + datetimeEnd.Text + "'";
                CRUD.RETRIEVEDTG(dtg_cargo, daterange1);
                //this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else
            {
                MessageBox.Show("No transactions were found within the selected date range. Please verify the dates and try again.", "Not Found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Confirmation: Are you sure you want to download the filtered data? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    string pathsss = @"C:\Users\" + System.Security.Principal.WindowsIdentity.GetCurrent().Name.Replace("AP\\", "") + @"\Desktop\";
                    System.IO.Directory.CreateDirectory(pathsss);

                    copyAlltoClipboardsss();

                    Microsoft.Office.Interop.Excel.Application xlexcel;
                    Microsoft.Office.Interop.Excel.Workbook xlWorkBook;
                    Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet;

                    object misValue = System.Reflection.Missing.Value;
                    xlexcel = new Microsoft.Office.Interop.Excel.Application();
                    xlexcel.Visible = true;
                    xlWorkBook = xlexcel.Workbooks.Add(misValue);
                    xlWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

                    Microsoft.Office.Interop.Excel.Range CR = (Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Cells[1, 1];

                    // xlWorkSheet.Cells[3, "XL"].Cells.NumberFormat = "@";

                    CR.Select();

                    xlWorkSheet.Cells.NumberFormat = "@";
                    string DateNowVal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string folderPath = pathsss;
                    xlWorkBook.SaveAs(folderPath + "CARGO_FINISHED_REQUEST_ " + DateTime.Now.ToString("MM dd yyyy HHmmss") + ".xlsx", Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookDefault, Type.Missing, Type.Missing,
                false, false, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlNoChange,
                Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                    xlWorkSheet.PasteSpecial(CR, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true);
                    xlWorkSheet.Columns.AutoFit();
                    //MessageBox.Show("Successfully Exported the Data.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    MessageBox.Show("The file has been downloaded successfully!", "Download Complete.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch
                {

                }

               
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }

        private void copyAlltoClipboardsss()
        {

            //dgvComponentList.SelectAll();
            //DataObject dataObj = dgvComponentList.GetClipboardContent();
            //if (dataObj != null)
            //    Clipboard.SetDataObject(dataObj);
            dtg_cargo.SelectAll();
            //Copy to clipboard
            dtg_cargo.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            DataObject dataObj = dtg_cargo.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_cargo.Columns[1].Width = 175;
            dtg_cargo.Columns[1].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }

        private void FRM_DOWNLOAD_FINISHEDREQUEST_Load(object sender, EventArgs e)
        {
         
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void btnClose_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
