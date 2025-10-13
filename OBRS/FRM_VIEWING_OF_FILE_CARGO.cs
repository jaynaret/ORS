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
    public partial class FRM_VIEWING_OF_FILE_CARGO : Form
    {
        public static FRM_VIEWING_OF_FILE_CARGO _instance;
        public FRM_VIEWING_OF_FILE_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_OF_FILE_CARGO_Load(object sender, EventArgs e)
        {

        }

        private void FRM_VIEWING_OF_FILE_CARGO_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            } 
        }

        public void finished_FINISHED_REQUEST_Cargo()
        {
            try
            {
                txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.Transactionno1;
                string select_cargopdf_label = "select * from Tbl_Cargo_Label where Transnum = '" + FRM_UPDATE_CARGOREQUEST.Transactionno1 + "' and Requestor = '" + FRM_UPDATE_CARGOREQUEST.BudgetController1 + "'";
                CRUD.RETRIEVESINGLE(select_cargopdf_label);

                lblFullname.Text = CRUD.dt.Rows[0]["Requestor"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date_Requested"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["Cargo_Fileno"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);

                
                if (Convert.ToInt32(FRM_UPDATE_CARGOREQUEST.TotalNoOfBoxQty) >= 2)
                {
                    btnprintlabels.Visible = true;
                }
                else
                {
                    btnprintlabels.Visible = false;
                }
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                close();
            }
        }

        private void close()
        {
            btnClose.PerformClick();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            finished_FINISHED_REQUEST_Cargo();
        }

      
        string boxqty;

        string ollink_1;
        string ollink_;
        Microsoft.Office.Interop.Excel.Application oXL_;
        Microsoft.Office.Interop.Excel._Workbook oWB_;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1_;

        private void btnprintlabels_Click(object sender, EventArgs e)
        {
           
            string select_countofbox = "SELECT [TotalNo.OfBox] as boxqty FROM Tbl_Masterlist_Request_Cargo WHERE [TransacNum] = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVESINGLE(select_countofbox);
            boxqty = CRUD.dt.Rows[0]["boxqty"].ToString();

            //for (int i = 0; count > i; i++)
            //{
            //    // copyAlltoClipboardsss(); // - DTG PASTE
            //    oXL_ = new Microsoft.Office.Interop.Excel.Application();
            //    oXL_.Visible = false;

            //    oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Label\" + "Cargo_Label_" + txtTransacNum.Text + ".xlsx");

            //    oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

            //    oSheet1_.Cells[1, 7] = count;
            //    oSheet1_.Cells[1, 9] = boxqty;

            //    oWB_.PrintOutEx(1, 10, 1);
            //    oWB_.Close(false);
            //    oXL_.Quit();

            //    if (count == Convert.ToInt32(boxqty))
            //    {
            //        MessageBox.Show("Cargo Labels Successfully Generated. Printing...", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //        break;
            //    }
            //}

            for (int i = 1; i <= Convert.ToInt32(boxqty); i++)
            {
                // Initialize Excel application and workbook once outside the loop
                var oXL_ = new Microsoft.Office.Interop.Excel.Application();
                var oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + txtTransacNum.Text + ".xlsx");

              
                    oXL_.Visible = false;
                    var oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

                    // Set cell values
                    oSheet1_.Cells[1, 7] = i;
                    oSheet1_.Cells[1, 9] = boxqty;

                    // Print the workbook
                    oWB_.PrintOutEx(1, 10, 1);

                    oWB_.Close(false);
                    oXL_.Quit();

                    // Check if the loop should break
                    if (i >= Convert.ToInt32(boxqty))
                    {
                        MessageBox.Show("Cargo Labels Successfully Printed.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        break;
                    }              
            }
        }


    }
}
