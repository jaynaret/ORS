using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace OBRS
{
    public partial class FRM_REQUESTDOCUMENTS_EDITPAGE : Form
    {
        public static FRM_REQUESTDOCUMENTS_EDITPAGE _instance;
        public FRM_REQUESTDOCUMENTS_EDITPAGE()
        {
            _instance = this;
            InitializeComponent();
        }
        string innerString; // ---> Declared string
        string emailto; // ---> Declared string

        string transactionnumber;
        //-----------------------------------------------------------------------------------> Close function
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //-----------------------------------------------------------------------------------> Dragform
        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }
        //-----------------------------------------------------------------------------------> Dragform
        private void label27_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        //-----------------------------------------------------------------------------------> Form Load
        private void FRM_REQUESTDOCUMENTS_EDITPAGE_Load(object sender, EventArgs e)
        {
            txtShipment.Text = CHILDFRM_REQUESTDOCUMENTS.Shipmentmode;
            txtChargeto.Text = CHILDFRM_REQUESTDOCUMENTS.Chargeto;
            txtIncoterms.Text = CHILDFRM_REQUESTDOCUMENTS.Incoterms;
            txtCostcenter.Text = CHILDFRM_REQUESTDOCUMENTS.Costcenter;
            txtBudgetcontroller.Text = CHILDFRM_REQUESTDOCUMENTS.Budgetcontroller;
            txtPayeraccount.Text = CHILDFRM_REQUESTDOCUMENTS.Payeraccountno;
            txtCompanyname.Text = CHILDFRM_REQUESTDOCUMENTS.Companyname;
            txtCountry.Text = CHILDFRM_REQUESTDOCUMENTS.Country;
            txtAddress.Text = CHILDFRM_REQUESTDOCUMENTS.Address;
            txtCity.Text = CHILDFRM_REQUESTDOCUMENTS.City;
            txtPostalcode.Text = CHILDFRM_REQUESTDOCUMENTS.Postalcode;
            txtContactnumber.Text = CHILDFRM_REQUESTDOCUMENTS.Contactnumber;
            txtContactperson.Text = CHILDFRM_REQUESTDOCUMENTS.Contactperson;
            txtCompanyname3rd.Text = CHILDFRM_REQUESTDOCUMENTS.Companyname3rd;
            txtCountry3rd.Text = CHILDFRM_REQUESTDOCUMENTS.Country3rd;
            txtAddress3rd.Text = CHILDFRM_REQUESTDOCUMENTS.Address3rd;
            txtCity3rd.Text = CHILDFRM_REQUESTDOCUMENTS.City3rd;
            txtPostalcode3rd.Text = CHILDFRM_REQUESTDOCUMENTS.Postalcode3rd;
            txtContactnumber3rd.Text = CHILDFRM_REQUESTDOCUMENTS.Contactnumber3rd;
            txtContactperson3rd.Text = CHILDFRM_REQUESTDOCUMENTS.Contactperson3rd;
            txtEmailaddress.Text = CHILDFRM_REQUESTDOCUMENTS.Requestemail ;
            txtSection.Text = CHILDFRM_REQUESTDOCUMENTS.Section;
            txtLocalnumber.Text = CHILDFRM_REQUESTDOCUMENTS.Localnumber;
            txtComments.Text = CHILDFRM_REQUESTDOCUMENTS.Remarks;
            txtUrgentResult.Text = CHILDFRM_REQUESTDOCUMENTS.UrgentrequestDoc;
            txtUploadFileLink.Text = CHILDFRM_REQUESTDOCUMENTS.UploadFile;

            if (txtUrgentResult.Text == "YES")
            {
                lblReason.Visible = true;
                txtReasonUrgency.Visible = true;
            }
            else
            {

            }

            select_all_from_temporarytable_documentsdetails();
            select_all_from_descriptionitems();
        }
        //-----------------------------------------------------------------------------------> Select all statement in Tbl_Temporary_DocumentsDetails
        public void select_all_from_descriptionitems()
        {
            string Select_documentsdetails = "select top(9) * from [dbo].[Tbl_Temporary_DocumentsDetails] where SECTION = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + txtBudgetcontroller.Text + "'";
            CRUD.RETRIEVEDTG(dtg_DescriptionItems, Select_documentsdetails);
            this.dtg_DescriptionItems.Columns["ID"].Visible = false;
            this.dtg_DescriptionItems.Columns["Section"].Visible = false;
            this.dtg_DescriptionItems.Columns["BudgetController"].Visible = false;
            this.dtg_DescriptionItems.Columns["Invoice Number"].Visible = false;
            this.dtg_DescriptionItems.Columns["Quantity"].Visible = false;
            this.dtg_DescriptionItems.Columns["UOM"].Visible = false;
            this.dtg_DescriptionItems.Columns["Unit Weight"].Visible = false;
            this.dtg_DescriptionItems.Columns["Country of Origin"].Visible = false;
            this.dtg_DescriptionItems.Columns["Modify"].Visible = false;

        }
        //-----------------------------------------------------------------------------------> Select all statement in Tbl_Temporary_DocumentsDetails
        public void select_all_from_temporarytable_documentsdetails()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Temporary_DocumentsDetails] where SECTION = '"+BPS_LOGIN.SECTION+"' and BudgetController = '"+ txtBudgetcontroller .Text+ "'";
            CRUD.RETRIEVEDTG(dtg_Editpage, Select_documentsdetails);
            this.dtg_Editpage.Columns["ID"].Visible = false;
            this.dtg_Editpage.Columns["Section"].Visible = false;
            this.dtg_Editpage.Columns["BudgetController"].Visible = false;
            this.dtg_Editpage.Columns["Modify"].Visible = false;
        }
        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Documents   
       
        public void btnSubmit_Click(object sender, EventArgs e)
        {
            transactionnumber = BPS_LOGIN.TransNUM_();
            string request_document = "Insert into Tbl_Masterlist_Request_Documents ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "')";
            CRUD.CUD(request_document);        
            //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
            string document_details = "Insert into [dbo].[Tbl_Masterlist_Document_Details] (TransacNum,RequestType,[Invoice Number],[Description/Items],Quantity,UOM,[Unit Weight],[Country of Origin],Section,BudgetController)(SELECT '"+ transactionnumber + "',N'DOCUMENT',[Invoice Number],[Description/Items], Quantity, UOM,[Unit Weight],[Country of Origin], Section,'" + txtBudgetcontroller .Text+ "' from[dbo].[Tbl_Temporary_DocumentsDetails] where Section = '"+ BPS_LOGIN.SECTION + "')";
            CRUD.CUD(document_details);
            MessageBox.Show("Request Document Successfully Sent", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);         
            generate_email_forspvrequestor(); // generate email
            CHILDFRM_REQUESTDOCUMENTS._instance.refresh_RequestDoc_form(); //reload form
            FRM_MOTHERFORM._instance.Selectallnotiffromrequest(); // select all table masterlist_requestdocuments
            this.Close();                   
        }
        //-----------------------------------------------------------------------------------> Select all statement in Tbl_Masterlist_Document_Details
        public void select_tbl_masterlistdocumentdetails()
        {
           // label24.Visible = true;
           //// lblDateReceived.Visible = true;
           // string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '"+lblTransacNum.Text+"'";
           // CRUD.RETRIEVEDTG(dtg_Editpage, Select_documentsdetails);
           // this.dtg_Editpage.Columns["ID"].Visible = false;
           // this.dtg_Editpage.Columns["Section"].Visible = false;
           // this.dtg_Editpage.Columns["BudgetController"].Visible = false;
        }

        MailMessage mail;
        Microsoft.Office.Interop.Excel.Application oXL;
        Microsoft.Office.Interop.Excel._Workbook oWB;
        Microsoft.Office.Interop.Excel._Worksheet oSheet;
        string mailBody2;
        string mailBody1;
        string SPVinnerString;
        string tempModel_to2;
        string emailtos2;
        string tempModel_to3;
        string emailtos3;
        private void generate_email_forspvrequestor()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] DOCUMENT REQUEST FOR NEXT WORKING DAYS</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that this request is for Next Working Days.<br>");
            builder.Append("Also, kindly login to your ORS account if you want to view the request.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + transactionnumber + " </font> </b>  is pending for next working days. ");
            builder.Append("<br>");
            builder.Append("<br>");      
            builder.Append("<br>");
            builder.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder.Append("<br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM Tbl_Temporary_DocumentsDetails where BudgetController = '" + txtBudgetcontroller.Text + "' AND Section = '" + txtSection.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc = CRUD.dt.Rows[0]["Description/Items"].ToString();

            string select_qtydocument = "SELECT top 1  * FROM Tbl_Temporary_DocumentsDetails where BudgetController = '" + txtBudgetcontroller.Text + "' AND Section = '" + txtSection.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_qtydocument);
            qty = CRUD.dt.Rows[0]["Quantity"].ToString();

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
            builder.Append("Requestor " + BPS_LOGIN.FullName + " submitted Shipment request on " + DateTime.Now + "");
            builder.Append("<br>");         
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            SPVinnerString = builder.ToString();

            string selectRecipientTo = "SELECT [PIC Email] from Tbl_Admin_Email_Masterlist";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailto2 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_to2 = String.Join(", ", emailto2.ToArray());

            string selectRecipientTo3 = "SELECT [PIC Email] from [dbo].[Tbl_Pezagroup_LOA_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo3);

            var emailto3 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_to3 = String.Join(", ", emailto3.ToArray());

            SENDEMAIL_URGENT2(tempModel_to2, tempModel_to3, "[BIPH_ORS]  - Document Request for Next Working Days Notification");          
        }

        void SENDEMAIL_URGENT2(string WhoToEmail2, string CC_to2, string subject2)
        {

            emailtos2 = WhoToEmail2;
            emailtos3 = CC_to2;

            if (emailtos2 == "")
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
                    mail.To.Add(txtEmailaddress.Text);
                    mail.CC.Add(FormatMultipleEmailAddresses(emailtos2));
                    //mail.CC.Add(FormatMultipleEmailAddresses2(emailtos3));                  
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;             
                    mail.Body = SPVinnerString;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            transactionnumber = BPS_LOGIN.TransNUM_();
            if (txtUrgentResult.Text == "YES")
                {
                     if (txtReasonUrgency.Text == "")
                     {
                            MessageBox.Show("Input Reason of Urgency First.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     }
                     else
                     {
                    //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Cargo_SectionSpvApproval
                    string request_Sectionspvapproval = "Insert into Tbl_Documents_SectionSpvApproval ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived],[Urgent Request]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "','" + txtUrgentResult.Text + "')";
                    CRUD.CUD(request_Sectionspvapproval);
                    //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Documents
                    string request_document = "Insert into Tbl_Masterlist_Request_Documents ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived],[Request Status],[Urgent Request]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "','SECTION SPV APPROVAL','" + txtUrgentResult.Text + "')";
                    CRUD.CUD(request_document);
                    //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Documents
                    string request_document_transactionlogs = "Insert into Tbl_TransactionLogs_Documents ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived],[Request Status],[DateTime Progress],[Urgent Request]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "','SECTION SPV APPROVAL','" + DateTime.Now.ToString() + "','" + txtUrgentResult.Text + "')";
                    CRUD.CUD(request_document_transactionlogs);
                    //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
                    string document_details = "Insert into [dbo].[Tbl_Masterlist_Document_Details] (TransacNum,RequestType,[Invoice Number],[Description/Items],Quantity,UOM,[Unit Weight],[Country of Origin],Section,BudgetController,Modify)(SELECT '" + transactionnumber + "',N'DOCUMENT',[Invoice Number],[Description/Items], Quantity, UOM,[Unit Weight],[Country of Origin], Section,'" + txtBudgetcontroller.Text + "','EDIT' from[dbo].[Tbl_Temporary_DocumentsDetails] where Section = '" + BPS_LOGIN.SECTION + "' and [BudgetController] = '" + txtBudgetcontroller.Text + "')";
                    CRUD.CUD(document_details);

                    //-----------------------------------------------------------------------------------> Insert in Reason of Urgency
                    string document_reason_urgency = "Insert into Tbl_Urgent_Reason ([TransacNum],[Reason]) values ('"+transactionnumber+ "','" + txtReasonUrgency.Text + "')";
                    CRUD.CUD(document_reason_urgency);

                    attachment_document_label();
                    function_Centralized_Approval();
                    generate_folder();
                    
                    if(txtUploadFileLink.Text == "")
                    {

                    }
                    else
                    {
                        upload_file_documents();
                    }                   
                    MessageBox.Show("Request Document Successfully Sent", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CHILDFRM_REQUESTDOCUMENTS._instance.refresh_RequestDoc_form(); //reload form
                    FRM_MOTHERFORM._instance.Selectallnotiffromrequest(); // select all table masterlist_requestdocuments
                    this.Close();
                    }             
                }

                else
                {
              

                //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Cargo_SectionSpvApproval
                string request_Sectionspvapproval = "Insert into Tbl_Documents_SectionSpvApproval ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived],[Urgent Request]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "','" + txtUrgentResult.Text + "')";
                CRUD.CUD(request_Sectionspvapproval);
                //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Documents
                string request_document = "Insert into Tbl_Masterlist_Request_Documents ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived],[Request Status],[Urgent Request]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "','SECTION SPV APPROVAL','" + txtUrgentResult.Text + "')";
                CRUD.CUD(request_document);
                //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Documents
                string request_document_transactionlogs = "Insert into Tbl_TransactionLogs_Documents ([TransacNum],[RequestType],[ShipmentMode],[ChargeTo],[Incoterms],[CostCenter],[BudgetController],[PayerAccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[ContactNumber],[ContactPerson],[CompanyName3rdParty],[Country3rdParty],[Address3rdParty],[City3rdParty],[PostalCode3rdParty],[ContactNumber3rdParty],[ContactPerson3rdParty],[Remarks],[RequestorEmail],[Section],[LocalNumber],[DateReceived],[Request Status],[DateTime Progress],[Urgent Request]) values ('" + transactionnumber + "',N'DOCUMENT 👁️','" + txtShipment.Text + "','" + txtChargeto.Text + "','" + txtIncoterms.Text + "','" + txtCostcenter.Text + "','" + txtBudgetcontroller.Text + "','" + txtPayeraccount.Text + "','" + txtCompanyname.Text + "','" + txtCountry.Text + "','" + txtAddress.Text + "','" + txtCity.Text + "','" + txtPostalcode.Text + "','" + txtContactnumber.Text + "','" + txtContactperson.Text + "','" + txtCompanyname3rd.Text + "','" + txtCountry3rd.Text + "','" + txtAddress3rd.Text + "','" + txtCity3rd.Text + "','" + txtPostalcode3rd.Text + "','" + txtContactnumber3rd.Text + "','" + txtContactperson3rd.Text + "','" + txtComments.Text + "','" + txtEmailaddress.Text + "','" + txtSection.Text + "','" + txtLocalnumber.Text + "','" + DateTime.Now.ToString() + "','SECTION SPV APPROVAL','" + DateTime.Now.ToString() + "','" + txtUrgentResult.Text + "')";
                CRUD.CUD(request_document_transactionlogs);
                //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
                string document_details = "Insert into [dbo].[Tbl_Masterlist_Document_Details] (TransacNum,RequestType,[Invoice Number],[Description/Items],Quantity,UOM,[Unit Weight],[Country of Origin],Section,BudgetController,Modify)(SELECT '" + transactionnumber + "',N'DOCUMENT',[Invoice Number],[Description/Items], Quantity, UOM,[Unit Weight],[Country of Origin], Section,'" + txtBudgetcontroller.Text + "','EDIT' from[dbo].[Tbl_Temporary_DocumentsDetails] where Section = '" + BPS_LOGIN.SECTION + "' and [BudgetController] = '" + txtBudgetcontroller.Text + "')";
                CRUD.CUD(document_details);

                ////-----------------------------------------------------------------------------------> Insert in Reason of Urgency
                //string document_reason_urgency = "Insert into Tbl_Urgent_Reason ([TransacNum],[Reason]) values ('" + transactionnumber + "','" + txtReasonUrgency.Text + "')";
                //CRUD.CUD(document_reason_urgency);

                attachment_document_label();
                function_Centralized_Approval();
                generate_folder();
                if (txtUploadFileLink.Text == "")
                {

                }
                else
                {
                    upload_file_documents();
                }
                MessageBox.Show("Request Document Successfully Sent", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CHILDFRM_REQUESTDOCUMENTS._instance.refresh_RequestDoc_form(); //reload form
                FRM_MOTHERFORM._instance.Selectallnotiffromrequest(); // select all table masterlist_requestdocuments
                this.Close();
            }                     
        }

        private void panel4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

   
        string tempModel_to;
        string emailtos;
        string itemdesc;
        string itemdescxxx;
        string qty;
        string APPROVETRANS;
        string emailtos4;
        string tempModel_to4;

        void function_Centralized_Approval()
        {
            try
            {
                string select_cargodetailsxxx = "SELECT top 1  * FROM Tbl_Temporary_DocumentsDetails where BudgetController = '" + txtBudgetcontroller.Text + "' AND Section = '" + txtSection.Text + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetailsxxx);
                itemdescxxx = CRUD.dt.Rows[0]["Description/Items"].ToString();

                //     string Details = P_code + System.Environment.NewLine + Qty + System.Environment.NewLine + DateDetails + System.Environment.NewLine + DateNeeded + System.Environment.NewLine + requestor;

                //---> CENTRALIZED LOGIN AND APPROVAL HANDLING  <---           
                string Insert_Approval = "INSERT INTO Tbl_ApprovalTRANSACTION([TRANSACTION NUMBER],[SYSTEM ID],[SYSTEM TRANSACTION],[CASE],[DETAILS],[REQUESTOR],[REQUESTOR EMAIL],[REMARKS],[REQUEST SECTION]) " +
                                         " VALUES ('" + BPS_LOGIN.TransNUM_ApprovalHub() + "', " +
                                         " '15' , " +
                                         "  '" + transactionnumber + "' , " +
                                         " '2','"+ itemdescxxx + "','" + BPS_LOGIN.FullName + "','" + BPS_LOGIN.Email + "','N/A','"+BPS_LOGIN.SECTION+"' )";
                BPS_LOGIN.CUD_Approval_Insert(Insert_Approval);

                string select_tblApprovalHub = "Select max([TRANSACTION NUMBER]) AS TRANSNO from  Tbl_ApprovalTRANSACTION where [SYSTEM ID] = '15'";
                BPS_LOGIN.RETRIEVESINGLE(select_tblApprovalHub);

                APPROVETRANS = BPS_LOGIN.dt.Rows[0]["TRANSNO"].ToString();


                // ---> SEND AN EMAIL OF 'FOR APPROVAL'
                StringBuilder builder2 = new StringBuilder();
                builder2.AppendLine();
                builder2.Append("<h2>[ORS] DOCUMENT REQUEST</h2>");
                builder2.Append("<br>" + DateTime.Now);
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<font color = BLUE >Dear: Requestor's SPV,</font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Good day!<br>");
                builder2.Append("<br>");
                builder2.Append("Please view Shipment Request in ORS.<br>");
                builder2.Append("Please login to your ORS account to view the request.<br>");
                builder2.Append("<br>");
                builder2.Append("Shipment No: <b><font color = BLUE > " + transactionnumber + " </font> </b>  is now for your approval. ");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br>");

                string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
                mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
                mailBody += "</tr>";

                string select_cargodetails = "SELECT top 1  * FROM Tbl_Temporary_DocumentsDetails where BudgetController = '" + txtBudgetcontroller.Text + "' AND Section = '" + txtSection.Text + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
                itemdesc = CRUD.dt.Rows[0]["Description/Items"].ToString();

                string select_qtydocument = "SELECT top 1  * FROM Tbl_Temporary_DocumentsDetails where BudgetController = '" + txtBudgetcontroller.Text + "' AND Section = '" + txtSection.Text + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_qtydocument);
                qty = CRUD.dt.Rows[0]["Quantity"].ToString();

                mailBody += "<tr align='Center'>";
                mailBody += "<td stlye='color:blue;'>" + qty + "</td>";
                mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";
                mailBody += "</table>";
                builder2.Append("" + mailBody);
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("APPROVAL LINK: <a href='http://apbiphbpswb01:8080//approval-system/index.php?systemID=" + 15 + "&systemNo=" + APPROVETRANS + "&linktype=approval' > ORS APPROVAL </a> ");
                builder2.Append("<br>");
                builder2.Append("<br>");              
                builder2.Append("<br>");
                builder2.Append("Thank you!<br>");
                builder2.Append("Best Regards,");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b></font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("History");
                builder2.Append("<br>");
                builder2.Append("Requestor " + BPS_LOGIN.FullName + " submitted Shipment request on " + DateTime.Now + "");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br><b><font color=red><h4>This is an auto generated email, Do not reply!</b><br></font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br>").AppendLine();
                innerString = builder2.ToString();

                string selectRecipientTo = "SELECT [EMAIL ADDRESS] from [dbo].[Tbl_System_Approver_list] where [APPROVER NUMBER] = 1  AND [SYSTEM ID] = '15' AND [SECTION] = '" + txtSection.Text + "' ";
                BPS_LOGIN.RETRIEVESINGLE(selectRecipientTo);

                var emailto = BPS_LOGIN.dt.AsEnumerable().Select(row => row["EMAIL ADDRESS"].ToString());
                tempModel_to = String.Join(", ", emailto.ToArray());

                string selectRecipientTo2 = "SELECT [PIC Email] from Tbl_Admin_Email_Masterlist";
                CRUD.RETRIEVESINGLE(selectRecipientTo2);

                var emailto2 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
                tempModel_to2 = String.Join(", ", emailto2.ToArray());

                SENDEMAIL_URGENT(tempModel_to, tempModel_to2, "[BIPH_ORS]  - Section SPV Approval Notification");               
            }

            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }

        }

        void SENDEMAIL_URGENT(string WhoToEmail, string CC_to, string subject)
        {

            emailtos = WhoToEmail;
            emailtos4 = CC_to;

            if (emailtos == "")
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
                    mail.To.Add(FormatMultipleEmailAddresses(emailtos));
                    //mail.CC.Add(FormatMultipleEmailAddresses(emailtos4));
                    mail.CC.Add(txtEmailaddress.Text);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject;
                    mail.Attachments.Add(new Attachment(ollink_ + ".xlsx"));
                    mail.Body = innerString;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }

        private string FormatMultipleEmailAddresses(string emailAddresses)
        {
            var delimiters = new[] { ',', ';' };

            var addresses = emailAddresses.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(",", addresses);
        }

        private string FormatMultipleEmailAddresses2(string emailAddresses)
        {
            var delimiters = new[] { ',', ';' };

            var addresses = emailAddresses.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(",", addresses);
        }

        private void upload_file_documents()
        {
            if (txtUploadFileLink.Text == "")
            {

            }
            else
            {
                string input = txtUploadFileLink.Text;
                int index = input.LastIndexOf("\\");
                if (index > 0)
                {
                    input = input.Substring(0, index);
                }

                string fileName1 = "" + txtUploadFileLink.Text + "";
                string filename = Path.GetFileName(fileName1);

                string source1Path = @"" + input + "";
                string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOADED FILES REQUEST\" + transactionnumber + @"\";
                //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                //Use Path class to manipulate file and directory paths.

                string source1File = System.IO.Path.Combine(source1Path, filename);
                string destFile = System.IO.Path.Combine(targetPath, filename);

                // To copy a folder's contents to a new location:
                // Create a new target folder.
                // If the directory already exists, this method does not create a new directory.
                System.IO.Directory.CreateDirectory(targetPath);

                string upload_file_docs = "Insert into Tbl_UploadFile_Docs (Transnum,[UploadBy],FileLink,[Date Uploaded])values('" + transactionnumber + "','" + CHILDFRM_REQUESTDOCUMENTS.Budgetcontroller + "','" + targetPath + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "','" + DateTime.Now.ToString() + "')";
                CRUD.CUD(upload_file_docs);

                // To copy a file to another location and
                // overwrite the destination file if it already exists.
                System.IO.File.Copy(source1File, destFile, true);
                // comboBox1.Text = "";

                MessageBox.Show("File Uploaded Successfully!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }


        string ollink_;
        string ollink_1;
        string filename;
        string Description;
        Microsoft.Office.Interop.Excel.Application oXL_;
        Microsoft.Office.Interop.Excel._Workbook oWB_;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1_;
        
        private void attachment_document_label()
        {
            string select_document_details = "SELECT TOP(1) * FROM Tbl_Masterlist_Document_Details where [TransacNum] = '"+ transactionnumber + "'";
            CRUD.RETRIEVESINGLE(select_document_details);
            Description = CRUD.dt.Rows[0]["Description/Items"].ToString();

            // copyAlltoClipboardsss(); // - DTG PASTE
            oXL_ = new Microsoft.Office.Interop.Excel.Application();
            oXL_.Visible = false;
            oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs_Label.xlsx");
            oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

            oSheet1_.Cells[12, 2] = txtCompanyname.Text;
            oSheet1_.Cells[13, 2] = txtAddress.Text;
            oSheet1_.Cells[14, 2] = txtCity.Text;
            oSheet1_.Cells[15, 2] = txtCountry.Text;
            oSheet1_.Cells[17, 2] = txtContactperson.Text;
            oSheet1_.Cells[18, 2] = txtContactnumber.Text;
            //oSheet1_.Cells[19, 2] = txtShipment.Text;
            oSheet1_.Cells[20, 2] = txtSection.Text;


            for (int i = 0; dtg_DescriptionItems.RowCount > i; i++)
            {
                oSheet1_.Cells[2 + i, 2] = dtg_DescriptionItems.Rows[i].Cells["Description/Items"].Value.ToString();
            }

            // Set the page setup to A4
            oSheet1_.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

            oXL_.Visible = true;
            oXL_.UserControl = true;

            //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
            //oSheet.PrintOutEx();    

            ollink_ = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs Label\";

            System.IO.Directory.CreateDirectory(ollink_);
            //  ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
            ollink_ = ollink_ + Description + "_" + transactionnumber + "";
          
            oWB_.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs Label\" + Description + "_" + transactionnumber + ".pdf");
            
            ollink_1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs Label\" + Description + "_"+ transactionnumber + ".pdf";

            string fileName1 = "" + ollink_1 + "";
            string filename = Path.GetFileName(fileName1);
            string document_label = "Insert into Tbl_Document_Label (Transnum,Document_Fileno,Requestor,Date_Requested)values('" + transactionnumber + "','" + ollink_1.Replace(".pdf", "") + Path.GetExtension(fileName1) +"','" + txtBudgetcontroller.Text + "', '"+ DateTime.Now.ToString() +"')";
            CRUD.CUD(document_label);

            oSheet1_.SaveAs(ollink_);
            oWB_.Close();
            oXL_.Quit();
        }

        string TRNumber;
        private void generate_folder()
        {
            string select_itemdesc = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' and [SYSTEM TRANSACTION] = '" + transactionnumber + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_itemdesc);

            TRNumber = BPS_LOGIN.dt.Rows[0]["TRANSACTION NUMBER"].ToString();

            var dir = @"\\apbiphbpswb01\file_attachment\" + TRNumber + "";  // folder location

            if (!Directory.Exists(dir))  // if it doesn't exist, create
                Directory.CreateDirectory(dir);

            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs Label\" + Description + "_"+ transactionnumber + ".pdf";
            int index = input.LastIndexOf("\\");
            if (index > 0)
            {
                input = input.Substring(0, index);
            }


            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs Label\" + Description + "_" + transactionnumber + ".pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphbpswb01\file_attachment\" + TRNumber + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename);
            string destFile = System.IO.Path.Combine(targetPath, filename);

            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);

            BPS_LOGIN.Approval_Attachment(TRNumber, transactionnumber, filename, targetPath);           
        }
    }
}
