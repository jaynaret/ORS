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
    public partial class VERIFICATION_FORPICKUP : Form
    {
        public static VERIFICATION_FORPICKUP _instance;
        public VERIFICATION_FORPICKUP()
        {
            _instance = this;
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void lblDpcumentviewingpage_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void VERIFICATION_FORPICKUP_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void VERIFICATION_FORPICKUP_Load(object sender, EventArgs e)
        {
            

        }

        public void transnum_doc()
        {
            lblTransacNum.Text = FRM_FORPICKUP_DOCUMENT.FPTransacNum;
            lblrequesttype.Text = FRM_FORPICKUP_DOCUMENT.FPRequestType;
            lblfullname.Text = FRM_FORPICKUP_DOCUMENT.FPBudgetController;
            select_tbl_forpickupnote();
        }

        public void transnum_cargo()
        {
            lblTransacNum.Text = FRM_FORPICKUP_CARGO.FPTransnum;
            lblrequesttype.Text = FRM_FORPICKUP_CARGO.FPRequestType;
            select_tbl_forpickupnote();
        }



        private void select_tbl_forpickupnote()
        {
            bool dtg_forpickupnote = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_ForPickUp_Note] where [TransacNum] = '" + lblTransacNum.Text + "' ";
            dtg_forpickupnote = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_forpickupnote == true)
            {
                richtxtReason.Text = CRUD.dt.Rows[0]["Note"].ToString();
            }
            else
            {
                return;
            }

        }

        private void btnSavenote_Click(object sender, EventArgs e)
        {
            if(richtxtReason.Text == "")
            {
                MessageBox.Show("Kindly fill up the blanks provided.", "Information.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {

                bool select_tblforpicknote = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_ForPickUp_Note] where [TransacNum] = '" + lblTransacNum.Text + "' ";
                select_tblforpicknote = CRUD.RETRIEVESINGLE(Validation);
                if (select_tblforpicknote == true)
                {
                    string update_note = "UPDATE [dbo].[Tbl_ForPickUp_Note] SET [Note] = '"+ richtxtReason .Text+ "' WHERE [TransacNum] = '" + lblTransacNum.Text + "'";
                    CRUD.CUD(update_note);
                    select_tbl_forpickupnote();
                    if (lblrequesttype.Text == "DOCUMENT 👁️")
                    {
                        note_email();
                    }
                    else
                    {
                        note_cargo_email();
                    }                      
                    MessageBox.Show("Succesfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string insert_note = "INSERT INTO [dbo].[Tbl_ForPickUp_Note] ([TransacNum], [Note]) VALUES ('" + lblTransacNum.Text + "','" + richtxtReason.Text + "')";
                    CRUD.CUD(insert_note);
                    select_tbl_forpickupnote();
                    if (lblrequesttype.Text == "DOCUMENT 👁️")
                    {
                        note_email();
                    }
                    else
                    {
                        note_cargo_email();
                    }
                    MessageBox.Show("Succesfully Saved.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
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

        public void delivered_email()
        {

            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] DOCUMENT REQUEST FOR DELIVERED</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that your shipment is already pick up and you can<br>");
            builder.Append("now see the shipment status in courier website.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + lblTransacNum.Text + " </font> </b>  is pending for Delivered. ");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder.Append("<br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_qtydocument = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_Document_Details] where BudgetController = '" + lblfullname.Text + "' AND Section = '" + FRM_FORPICKUP_DOCUMENT.FPSection + "' AND [TransacNum] = '" + lblTransacNum.Text + "' ";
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
            builder.Append("History");
            builder.Append("<br>");
            builder.Append("Requestor " + BPS_LOGIN.FullName + " submitted Document Request for Delivered " + DateTime.Now + "");
            builder.Append("<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            innerStringx = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtox = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox = String.Join(", ", emailtox.ToArray());
            SENDEMAIL_URGENT_EW(tempModel_tox, "", "[BIPH_ORS] - Document Request for Delivered");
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
                    mail.To.Add(FRM_FORPICKUP_DOCUMENT.FPRequestorEmail);
                    mail.CC.Add(FormatMultipleEmailAddresses(emailtosx));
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

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            update_trans_delivered();
            delete_note();
           
        }

        private void update_trans_delivered()
        {
            if(lblrequesttype.Text == "DOCUMENT 👁️")
            {
                DialogResult dialogResult = MessageBox.Show("Confirmation: Are item/s already picked up by courier? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.Yes)
                {
                    string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'DELIVERED' WHERE [SYSTEM TRANSACTION] = '" + lblTransacNum.Text + "'";
                    delivered_email();
                    BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);
                    FRM_FORPICKUP_DOCUMENT._instance.select_forpickup();
                    CHILDFRM_FORPICKUP_CATEGORY._instance.countall_tbl_masterlist_forpickup();
                    MessageBox.Show("Success, Item/s Already Pick Up By Courier.", "Information.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.doc_close_me();


                }
                else if (dialogResult == DialogResult.No)
                {
                    return;
                }
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show("Confirmation: Are item/s already picked up by courier? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.Yes)
                {
                    string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'DELIVERED' WHERE [SYSTEM TRANSACTION] = '" + lblTransacNum.Text + "'";     
                    BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);
                    delivered_wh();
                    FRM_FORPICKUP_CARGO._instance.select_forpickup_cargo();
                    CHILDFRM_FORPICKUP_CATEGORY._instance.countall_tbl_masterlist_forpickup();
                    
                    MessageBox.Show("Success, Item/s Already Pick Up By Courier.", "Information.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    FRM_UPDATE_CARGOREQUEST._instance.cargo_close_me();
                }
                else if (dialogResult == DialogResult.No)
                {
                    return;
                }
            }


            
        }

        //======================================== CARGO FOR PICK UP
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

        private void delivered_wh()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] CARGO REQUEST FOR DELIVERED</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that your shipment is already pick up and you can<br>");
            builder.Append("now see the shipment status in courier website.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color=blue>" + lblTransacNum.Text + "</font></b>  is pending for Delivered. <br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + FRM_FORPICKUP_CARGO.FPBudgetController + " " + "(" + FRM_FORPICKUP_CARGO.FPSection + "," + FRM_FORPICKUP_CARGO.FPLocalNumber + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where BudgetController = '" + FRM_FORPICKUP_CARGO.FPBudgetController + "' AND Section = '" + FRM_FORPICKUP_CARGO.FPSection + "' AND [TransacNum] = '" + lblTransacNum.Text + "'";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc1 = CRUD.dt.Rows[0]["Description of Goods"].ToString();
            //foreach (DataRow rows in CRUD.dt.Rows)
            //{
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + FRM_FORPICKUP_CARGO.FPTotalNoOfBox + "</td>";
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
            builder.Append("<br>History :<br>");
            builder.Append("" + FRM_FORPICKUP_CARGO.FPBudgetController  + " submitted Cargo Request For Delivered " + DateTime.Now.ToString() + "<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

            innerStringx1 = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtosx1 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox1 = String.Join(", ", emailtosx1.ToArray());
            SENDEMAIL_URGENT2(tempModel_tox1, "", "[BIPH_ORS]  - Cargo Request For Delivered Notification");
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
                    mail.To.Add(FRM_FORPICKUP_CARGO.FPRequestorEmail);
                    mail.CC.Add(FormatMultipleEmailAddresses2(emailtosx1));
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



        private void delete_note()
        {
            
            string delete_forpickup_note = "DELETE FROM Tbl_ForPickUp_Note WHERE [TransacNum] = '"+lblTransacNum.Text+"'";
            CRUD.CUD(delete_forpickup_note);
        }


        string innerStringx11;
        string tempModel_tox11;
        string emailtosx11;
        string qty11;
        string itemdesc11;

        public void note_email()
        {

            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] DOCUMENT REQUEST ON HOLD FOR PICK UP</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that your shipment is on hold.<br>");
            builder.Append("<br>");
            builder.Append("Reason on hold: <b><h1><font color = BLUE > " + richtxtReason.Text + " </font></h1></b><br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + lblTransacNum.Text + " </font> </b>.");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder.Append("<br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_qtydocument = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_Document_Details] where [TransacNum] = '" + lblTransacNum.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_qtydocument);
            qty11 = CRUD.dt.Rows[0]["Quantity"].ToString();
            itemdesc11 = CRUD.dt.Rows[0]["Description/Items"].ToString();

            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + qty11 + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc11 + "</td>";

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
            builder.Append("History");
            builder.Append("<br>");
            builder.Append("Requestor " + BPS_LOGIN.FullName + " submitted Document Request for Delivered " + DateTime.Now + "");
            builder.Append("<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            innerStringx11 = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtox = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox11 = String.Join(", ", emailtox.ToArray());
            SENDEMAIL_URGENT_EW11(tempModel_tox11, "", "[BIPH_ORS] - Document Request For Pick Up");
        }

        void SENDEMAIL_URGENT_EW11(string WhoToEmail2, string CC_to2, string subject2)
        {

            emailtosx11 = WhoToEmail2;

            if (emailtosx11 == "")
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
                    mail.To.Add(FRM_FORPICKUP_DOCUMENT.FPRequestorEmail);
                    mail.CC.Add(FormatMultipleEmailAddresses(emailtosx11));
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;
                    mail.Body = innerStringx11;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }


        string innerStringx12;
        string tempModel_tox12;
        string emailtosx12;

        string qty12;
        string itemdesc12;

        private void note_cargo_email()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] CARGO REQUEST ON HOLD FOR PICK UP</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that your shipment is on hold.<br>");
            builder.Append("<br>");
            builder.Append("Reason on hold: <b><h1><font color = BLUE > " + richtxtReason.Text + " </font></h1></b><br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color=blue>" + lblTransacNum.Text + "</font></b>.<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + FRM_FORPICKUP_CARGO.FPBudgetController + " " + "(" + FRM_FORPICKUP_CARGO.FPSection + "," + FRM_FORPICKUP_CARGO.FPLocalNumber + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where BudgetController = '" + FRM_FORPICKUP_CARGO.FPBudgetController + "' AND Section = '" + FRM_FORPICKUP_CARGO.FPSection + "' AND [TransacNum] = '" + lblTransacNum.Text + "'";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc12 = CRUD.dt.Rows[0]["Description of Goods"].ToString();
            //foreach (DataRow rows in CRUD.dt.Rows)
            //{
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + FRM_FORPICKUP_CARGO.FPTotalNoOfBox + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc12 + "</td>";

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
            builder.Append("<br>History :<br>");
            builder.Append("" + FRM_FORPICKUP_CARGO.FPBudgetController + " submitted Cargo Request For Delivered " + DateTime.Now.ToString() + "<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

            innerStringx12 = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtosx1 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox12 = String.Join(", ", emailtosx1.ToArray());
            SENDEMAIL_URGENT22(tempModel_tox12, "", "[BIPH_ORS]  - Cargo Request For Pick Up");
        }

        void SENDEMAIL_URGENT22(string WhoToEmail2, string CC_to2, string subject2)
        {

            emailtosx12 = WhoToEmail2;

            if (emailtosx12 == "")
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
                    mail.To.Add(FRM_FORPICKUP_CARGO.FPRequestorEmail);
                    mail.CC.Add(FormatMultipleEmailAddresses2(emailtosx12));
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;
                    mail.Body = innerStringx12;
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
