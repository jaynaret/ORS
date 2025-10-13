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
    public partial class FRM_VIEWING_CARGO_FORCOSTAPP : Form
    {
        public static FRM_VIEWING_CARGO_FORCOSTAPP _instance;
        public FRM_VIEWING_CARGO_FORCOSTAPP()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_CARGO_FORCOSTAPP_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_VIEWING_CARGO_FORCOSTAPP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        public void viewing_of_forcostapp_cargo()
        {
            try
            {
                txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.transanum_to_verifyforcostapp;
                string select_loa_data = "select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_verifyforcostapp + "' and [Incharge] = '" + FRM_UPDATE_CARGOREQUEST.verifyforcostapp_incharge + "'";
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

        public void viewing_of_finished_forcostapp_cargo()
        {
            try
            {
                txtTransacNum.Text = FRM_CARGO_EDITPAGE.Transacnum_forcostapp;
                string select_loa_data = "select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + FRM_CARGO_EDITPAGE.Transacnum_forcostapp + "' and [Incharge] = '" + FRM_CARGO_EDITPAGE.BudController_forcostapp + "'";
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

        public void viewcostapp_close_me_cargo()
        {
            this.Close();
        }

        public static string transanum_to_updateforcostapp = "";
        public static string updateforcostapp_incharge = "";
        private void btnUploadNew_Click(object sender, EventArgs e)
        {
            transanum_to_updateforcostapp = txtTransacNum.Text;
            updateforcostapp_incharge = lblFullname.Text;

            FRM_UPLOAD_FORCOST_APP_CARGO a = new FRM_UPLOAD_FORCOST_APP_CARGO();
            FRM_UPLOAD_FORCOST_APP_CARGO._instance.cargo_forcostapp_update();
            a.ShowDialog();
        }

        private void btnConfirmCostApplication_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Confirmation: Are Cost Application Correct? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                string update_status_finished = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FINISHED' WHERE [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "'";
                BPS_LOGIN.CUD_Approval_Insert(update_status_finished);
                FRM_FORCOSTAPP_CARGO._instance.select_forcostapp_cargo();
                CHILDFRM_FORCOSTAPP_CATEGORY._instance.countall_tbl_masterlist_forcostapp();
                finished_email_cargo();
                this.Close();
                FRM_UPDATE_CARGOREQUEST._instance.cargo_close_me();
                MessageBox.Show("Request Successfully Done.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }


        //======================================== CARGO FOR COST APP
        private string FormatMultipleEmailAddresses2(string emailAddresses)
        {
            var delimiters = new[] { ',', ';' };

            var addresses = emailAddresses.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(",", addresses);
        }

        string innerStringx1;
        string tempModel_tox1;
        string emailtosx1;

        string qty1;
        string itemdesc1;

        private void finished_email_cargo()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] FINISHED CARGO REQUEST</h2>");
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
            builder.Append("Shipment No: <b><font color=blue>" + txtTransacNum.Text + "</font></b>  is now Finished. <br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + FRM_FORCOSTAPP_CARGO.FCCBudgetController + " " + "(" + FRM_FORCOSTAPP_CARGO.FCCSection + "," + FRM_FORCOSTAPP_CARGO.FCCLocalNumber + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where BudgetController = '" + FRM_FORCOSTAPP_CARGO.FCCBudgetController + "' AND Section = '" + FRM_FORCOSTAPP_CARGO.FCCSection + "' AND [TransacNum] = '"+txtTransacNum.Text+"'";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc1 = CRUD.dt.Rows[0]["Description of Goods"].ToString();
            //foreach (DataRow rows in CRUD.dt.Rows)
            //{
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + FRM_FORCOSTAPP_CARGO.FCCTotalNoOfBox + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc1 + "</td>";

            mailBody += "</tr>";
            //}
            mailBody += "</table>";

            builder.Append("" + mailBody);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>Thank you.<br>");
            builder.Append("Best Regards.<br>");
            builder.Append("<br><b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b><br></font>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

            innerStringx1 = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtosx1 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox1 = String.Join(", ", emailtosx1.ToArray());
            SENDEMAIL_URGENT2(tempModel_tox1, "", "[BIPH_ORS]  - Finished Cargo Request");
        }

        void SENDEMAIL_URGENT2(string WhoToEmail2, string CC_to2, string subject2)
        {

            emailtosx1 = WhoToEmail2;

            if (emailtosx1 == "")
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
                    mail.To.Add(FormatMultipleEmailAddresses2(emailtosx1));
                    mail.CC.Add(FRM_FORCOSTAPP_CARGO.FCCRequestorEmail);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;
                    mail.Body = innerStringx1;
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
