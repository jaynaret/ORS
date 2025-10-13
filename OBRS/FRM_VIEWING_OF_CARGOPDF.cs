using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_VIEWING_OF_CARGOPDF : Form
    {
        public static FRM_VIEWING_OF_CARGOPDF _instance;
        public FRM_VIEWING_OF_CARGOPDF()
        {
            _instance = this;
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_VIEWING_OF_CARGOPDF_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        public void finished_FINISHED_REQUEST_Cargo_file()
        {
            try
            {
                txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.Transactionno1;
                txtsection.Text = FRM_UPDATE_CARGOREQUEST.Section2;
                string select_cargopdf = "select * from Tbl_Cargo_Label_InvoicePacking where Transnum = '" + FRM_UPDATE_CARGOREQUEST.Transactionno1 + "' and Requestor = '" + FRM_UPDATE_CARGOREQUEST.BudgetController1 + "'";
                CRUD.RETRIEVESINGLE(select_cargopdf);
                lblFullname.Text = CRUD.dt.Rows[0]["Requestor"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date_Requested"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["Cargo_Filelink"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);               
            }
        }

        public void finished_FINISHED_REQUEST_Cargo_filep2()
        {
            try
            {
                txtTransacNum.Text = FRM_CARGO_EDITPAGE.Transacnum1;
                txtsection.Text = FRM_CARGO_EDITPAGE.section;
                string select_cargopdf = "select * from Tbl_Cargo_Label_InvoicePacking where Transnum = '" + txtTransacNum.Text + "' and Requestor = '" + FRM_FINISHED_CARGOREQUEST.FBudgetController + "'";
                CRUD.RETRIEVESINGLE(select_cargopdf);
                lblFullname.Text = CRUD.dt.Rows[0]["Requestor"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date_Requested"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["Cargo_Filelink"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            finished_FINISHED_REQUEST_Cargo_file();
        }

        private void FRM_VIEWING_OF_CARGOPDF_Load(object sender, EventArgs e)
        {
            select_status_column();
        }

        string status;
        private void select_status_column()
        {
            
            string update_section_spv_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [TransacNum] = '" + txtTransacNum.Text + "' ";
            BPS_LOGIN.RETRIEVESINGLE(update_section_spv_approval);
            status = BPS_LOGIN.dt.Rows[0]["STATUS"].ToString();
            if(status == "ENDORSE TO WH")
            {
                btnDownloadEsig.Visible = true;
            }
            else if (status == "FOR PICK UP")
            {
                btnDownloadEsig.Visible = true;
            }
            else if (status == "DELIVERED")
            {
                btnDownloadEsig.Visible = true;
            }
            else if (status == "FOR COST APP")
            {
                btnDownloadEsig.Visible = true;
            }
            else if (status == "FINISHED")
            {
                btnDownloadEsig.Visible = true;
            }
            else
            {

            }
        }

        public Image ConvertByteArrayToImage(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }

        string oilink;
        Microsoft.Office.Interop.Excel.Application oXL;
        Microsoft.Office.Interop.Excel._Workbook oWB;
        Microsoft.Office.Interop.Excel._Worksheet oSheet;
        Microsoft.Office.Interop.Excel._Worksheet oSheet2;
        string approvedby;
        string employeename;
        string description;
        string Link;

        private void btnDownloadEsig_Click(object sender, EventArgs e)
        {


            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "SELECT * FROM [dbo].[Tbl_Templateformat_Identification] WHERE [Transnum] = '"+ txtTransacNum.Text+ "' AND [RowCount] = '80'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                string select_itemdescription = "SELECT TOP(1) * FROM [dbo].[Tbl_Masterlist_ItemDescription] WHERE [TransacNum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVESINGLE(select_itemdescription);
                description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;
                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + txtTransacNum.Text + ".xlsx");

                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
                oSheet = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
                int intRow = 0;

                dtg_esignature.DataSource = null;
                DataSet ds = new DataSet();
                using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;"))
                {
                    string sql = "Select TOP(1) * from V_ORS_ft_AprvSystem where [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "' order by approvalseq desc";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(ds);
                    dtg_esignature.DataSource = ds.Tables[0];
                    dtg_esignature.AllowUserToResizeColumns = true;
                    dtg_esignature.AllowUserToOrderColumns = true;
                    dtg_esignature.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dtg_esignature.DefaultCellStyle.Font = new Font("Calibri", 13, FontStyle.Regular);
                    dtg_esignature.EnableHeadersVisualStyles = false;
                    dtg_esignature.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                    dtg_esignature.AllowUserToAddRows = false;
                    dtg_esignature.DataSource = ds.Tables[0];
                }
                approvedby = dtg_esignature.Rows[0].Cells["Approve_By"].Value.ToString();
                pictureBox2.Image = ConvertByteArrayToImage((byte[])dtg_esignature.Rows[0].Cells["ESignature"].Value);

                {
                    Microsoft.Office.Interop.Excel.Range oRangesss = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[120, 7];
                    float Leftsss = (float)((double)oRangesss.Left) + 10;
                    float Topsss = (float)((double)oRangesss.Top);
                    const float ImageSizesss = 90;

                    Microsoft.Office.Interop.Excel.Range oRangesss2 = (Microsoft.Office.Interop.Excel.Range)oSheet2.Cells[130, 7];
                    float Leftsss2 = (float)((double)oRangesss2.Left) + 30;
                    float Topsss2 = (float)((double)oRangesss2.Top);
                    const float ImageSizesss2 = 90;

                    pictureBox2.Image.Save(@"C:\OBRS\TEMP\" + approvedby + ".png", ImageFormat.Png);
                    oSheet.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss, Topsss, ImageSizesss, ImageSizesss);
                    oSheet2.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss2, Topsss2, ImageSizesss2, ImageSizesss2);
                    //oSheet.Cells[125, 6] = approvedby;
                   // oSheet2.Cells[133, 7] = approvedby;

                    File.Delete(@"C:\OBRS\TEMP\" + approvedby + ".png");

                    string destinationPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\" + description + "_" + txtTransacNum.Text + ".xlsx";
                    string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";

                    // Check if the file already exists
                    if (File.Exists(destinationPath))
                    {
                        // Optionally, open the Downloads folder

                        MessageBox.Show("File already exist at: '" + destinationPath + "'", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Process.Start("explorer.exe", downloadsPath);
                    }
                    else
                    {
                        // To copy a folder's contents to a new location:                     
                        // Open the Downloads folder
                        oWB.SaveAs(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\" + description + "_" + txtTransacNum.Text + ".xlsx");
                        Process.Start("explorer.exe", downloadsPath);
                        //Thread.Sleep(TimeSpan.FromSeconds(3));
                        MessageBox.Show("File downloaded to: '" + destinationPath + "'", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    oWB.PrintOutEx(1, 10, 1);
                    MessageBox.Show("E-Signature Generated. Saved in Download.", "Printing.....", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    oWB.Close(false);
                    oXL.Quit();
                    //generate_email_forpdfattachment();
                }
            }
            else
            {
                string select_itemdescription = "SELECT TOP(1) * FROM [dbo].[Tbl_Masterlist_ItemDescription] WHERE [TransacNum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVESINGLE(select_itemdescription);
                description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;
                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + txtTransacNum.Text + ".xlsx");

                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
                oSheet = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
                int intRow = 0;

                dtg_esignature.DataSource = null;
                DataSet ds = new DataSet();
                using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;"))
                {
                    string sql = "Select TOP(1) * from V_ORS_ft_AprvSystem where [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "' order by approvalseq desc";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(ds);
                    dtg_esignature.DataSource = ds.Tables[0];
                    dtg_esignature.AllowUserToResizeColumns = true;
                    dtg_esignature.AllowUserToOrderColumns = true;
                    dtg_esignature.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dtg_esignature.DefaultCellStyle.Font = new Font("Calibri", 13, FontStyle.Regular);
                    dtg_esignature.EnableHeadersVisualStyles = false;
                    dtg_esignature.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                    dtg_esignature.AllowUserToAddRows = false;
                    dtg_esignature.DataSource = ds.Tables[0];
                }
                approvedby = dtg_esignature.Rows[0].Cells["Approve_By"].Value.ToString();
                pictureBox2.Image = ConvertByteArrayToImage((byte[])dtg_esignature.Rows[0].Cells["ESignature"].Value);

                {
                    Microsoft.Office.Interop.Excel.Range oRangesss = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[78, 7];
                    float Leftsss = (float)((double)oRangesss.Left) + 30;
                    float Topsss = (float)((double)oRangesss.Top);
                    const float ImageSizesss = 90;

                    Microsoft.Office.Interop.Excel.Range oRangesss2 = (Microsoft.Office.Interop.Excel.Range)oSheet2.Cells[72, 7];
                    float Leftsss2 = (float)((double)oRangesss2.Left) + 40;
                    float Topsss2 = (float)((double)oRangesss2.Top);
                    const float ImageSizesss2 = 90;

                    pictureBox2.Image.Save(@"C:\OBRS\TEMP\" + approvedby + ".png", ImageFormat.Png);
                    oSheet.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss, Topsss, ImageSizesss, ImageSizesss);
                    oSheet2.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss2, Topsss2, ImageSizesss2, ImageSizesss2);
                    //oSheet.Cells[83, 7] = approvedby;
                    //oSheet2.Cells[77, 7] = approvedby;

                    File.Delete(@"C:\OBRS\TEMP\" + approvedby + ".png");
                 
                    string destinationPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\" + description + "_" + txtTransacNum.Text + ".xlsx";
                    string downloadsPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";

                    // Check if the file already exists
                    if (File.Exists(destinationPath))
                    {
                        // Optionally, open the Downloads folder
                        
                        MessageBox.Show("File already exist at: '" + destinationPath + "'", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Process.Start("explorer.exe", downloadsPath);
                    }
                    else
                    {
                        // To copy a folder's contents to a new location:                     
                        // Open the Downloads folder
                        oWB.SaveAs(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads\" + description + "_" + txtTransacNum.Text + ".xlsx");
                        Process.Start("explorer.exe", downloadsPath);
                        //Thread.Sleep(TimeSpan.FromSeconds(3));
                        MessageBox.Show("File downloaded to: '" + destinationPath + "'", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
               
                    oWB.PrintOutEx(1, 10, 1);
                    MessageBox.Show("E-Signature Generated. Printing...", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    oWB.Close(false);
                    oXL.Quit();
                }
            }




            
        }

        public void autogenerate_esig_ENTOWH()
        {

        }

        MailMessage mail;
        //Microsoft.Office.Interop.Excel.Application oXL;
        //Microsoft.Office.Interop.Excel._Workbook oWB;
        //Microsoft.Office.Interop.Excel._Worksheet oSheet;      
        string innerString;
        string itemdesc;
        private void generate_email_forpdfattachment()
        {


            try
            {
                StringBuilder builder = new StringBuilder();
                builder.AppendLine();
                builder.Append("<h2>[ORS] FINISHED CARGO REQUEST</h2>");
                builder.Append("<br>" + DateTime.Now);
                builder.Append("<br>");
                builder.Append("<br>");
                builder.Append("<br>Dear" + " " + BPS_LOGIN.FullName + "," + "<br>");
                builder.Append("<br>");
                builder.Append("<br>");
                builder.Append("Good day!");
                builder.Append("<br>");
                builder.Append("<br>");
                // builder.Append("Please view Shipment Request in ORS.<br>");
                // builder.Append("<br>");
                builder.Append("Kindly see and check the attached file above from your requested transaction. <br>");
                builder.Append("<br>");
                builder.Append("Shipment No: <b><font color=blue>" + txtTransacNum.Text + "</font></b>  <br>");
                builder.Append("<br>");

                string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
                mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
                mailBody += "</tr>";

                string select_cargodetails = "SELECT top 1  * FROM Tbl_Masterlist_ItemDescription where BudgetController = '" + lblFullname.Text + "' AND Section = '" + txtsection.Text + "' AND [TransacNum] = '"+txtTransacNum.Text+"' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);

                itemdesc = CRUD.dt.Rows[0]["Description of Goods"].ToString();
                //foreach (DataRow rows in CRUD.dt.Rows)
                //{
                mailBody += "<tr align='Center'>";
                mailBody += "<td stlye='color:blue;'>" + FRM_UPDATE_CARGOREQUEST.totalqty + "</td>";
                mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";

                mailBody += "</tr>";
                //}
                mailBody += "</table>";

                builder.Append("" + mailBody);
                builder.Append("<br>");
                builder.Append("<br>Thank you.<br>");
                builder.Append("Best Regards.<br>");
                builder.Append("<br><b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b><br></font>");
                builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

                innerString = builder.ToString();

                string emailto;
                emailto = BPS_LOGIN.Email;

                mail = new MailMessage("ORS@brother-biph.com.ph", emailto);
                mail.Attachments.Add(new Attachment(oilink + ".pdf"));

                SmtpClient client = new SmtpClient();
                client.Port = 25;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Host = "10.113.10.1";
                mail.Subject = "[ORS] FINISHED REQUEST PDF FILE";
                mail.Body = innerString;
                mail.IsBodyHtml = true;



                client.Send(mail);
                innerString = null;
                // mailBody = null;
                builder = null;
            }
            catch (Exception e)
            {

            }
        }



    }
}
