using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_VIEWING_DOC_FORCOSTAPP : Form
    {
        public static FRM_VIEWING_DOC_FORCOSTAPP _instance;
        public FRM_VIEWING_DOC_FORCOSTAPP()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_DOC_FORCOSTAPP_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_VIEWING_DOC_FORCOSTAPP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        public void viewing_of_forcostapp()
        {
            try
            {
                txtTransacNum.Text = FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_verifyforcostapp;
                string select_loa_data = "select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_verifyforcostapp + "' and [Incharge] = '" + FRM_DOCUMENTS_VIEWINGPAGE.verifyforcostapp_incharge + "'";
                CRUD.RETRIEVESINGLE(select_loa_data);
                lblFullname.Text = CRUD.dt.Rows[0]["Incharge"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["FileLink"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClose.PerformClick();
            }
        }

        public void viewing_of_finished_forcostapp()
        {
            try
            {
                txtTransacNum.Text = FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_verifyfinished;
                string select_loa_data = "select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_verifyfinished + "' and [Incharge] = '" + FRM_DOCUMENTS_VIEWINGPAGE.verifyfinished_incharge + "'";
                CRUD.RETRIEVESINGLE(select_loa_data);
                lblFullname.Text = CRUD.dt.Rows[0]["Incharge"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["FileLink"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClose.PerformClick();
            }
            btnUploadNew.Visible = false;
            btnConfirmCostApplication.Visible = false;
        }

        public static string transanum_to_updateforcostapp = "";
        public static string updateforcostapp_incharge = "";
        private void btnUploadNew_Click(object sender, EventArgs e)
        {
            transanum_to_updateforcostapp = txtTransacNum.Text;
            updateforcostapp_incharge = lblFullname.Text;

            FRM_UPLOAD_FORCOST_APP a = new FRM_UPLOAD_FORCOST_APP();
            FRM_UPLOAD_FORCOST_APP._instance.document_forcostapp_update();
            a.ShowDialog();
        }

        public void viewcostapp_close_me()
        {
            this.Close();
        }

        private void btnConfirmCostApplication_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Confirmation: Are Cost Application Correct? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                string update_status_finished = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FINISHED' WHERE [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "'";
                BPS_LOGIN.CUD_Approval_Insert(update_status_finished);
                FRM_FORCOSTAPP_DOCUMENT._instance.select_forcostapp();
                CHILDFRM_FORCOSTAPP_CATEGORY._instance.countall_tbl_masterlist_forcostapp();
                forcostapp_email();
                this.Close();
                FRM_DOCUMENTS_VIEWINGPAGE._instance.doc_close_me();
                MessageBox.Show("Request Successfully Done.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
           
        }

        private string FormatMultipleEmailAddresses(string emailAddresses)
        {
            var delimiters = new[] { ',', ';' };

            var addresses = emailAddresses.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(",", addresses);
        }

        string innerStringx;
        string tempModel_tox;
        string emailtosx;
        string qty;
        string itemdesc;

        public void forcostapp_email()
        {

            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] FINISHED DOCUMENT REQUEST</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Shipment transaction already closed.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + txtTransacNum.Text + " </font> </b>  is now Finished. ");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + FRM_FORCOSTAPP_DOCUMENT.FCBudgetController + " (" + FRM_FORCOSTAPP_DOCUMENT.FCSection + ", " + FRM_FORCOSTAPP_DOCUMENT.FCCostCenter + ") "); builder.Append("<br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_qtydocument = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_Document_Details] where BudgetController = '" + FRM_FORCOSTAPP_DOCUMENT.FCBudgetController + "' AND Section = '" + FRM_FORCOSTAPP_DOCUMENT.FCSection + "' AND [TransacNum] = '"+txtTransacNum.Text+"' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_qtydocument);
            qty = CRUD.dt.Rows[0]["Quantity"].ToString();
            itemdesc = CRUD.dt.Rows[0]["Description/Items"].ToString();

            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + qty + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";

            mailBody += "</table>";
            builder.Append("" + mailBody);
            builder.Append("<br>");
            builder.Append("<br>");                      
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Thank you!<br>");
            builder.Append("Best Regards,");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b></font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            innerStringx = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist] ";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtox = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox = String.Join(", ", emailtox.ToArray());
            SENDEMAIL_URGENT_EW(tempModel_tox, "", "[BIPH_ORS] - Finished Document Request");
        }

        void SENDEMAIL_URGENT_EW(string WhoToEmail2, string CC_to2, string subject2)
        {
            emailtosx = WhoToEmail2;
            if (emailtosx == "")
            {
                MessageBox.Show("Please type your email address!");
            }
            else
            {
                try
                {
                    //Email structure.
                    MailMessage mail = new MailMessage();
                    mail.Headers.Add("Importance", "High");
                    mail.From = new MailAddress("ORS@brother-biph.com.ph");
                    mail.To.Add(FormatMultipleEmailAddresses(emailtosx));
                    mail.CC.Add(FRM_FORCOSTAPP_DOCUMENT.FCRequestorEmail);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;
                    mail.Body = innerStringx;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }
            }
        }



    }
}
