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
    public partial class FRM_UPLOAD_LOA : Form
    {

        public FRM_UPLOAD_LOA()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_UPLOAD_LOA_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }
    
        string fileExt;
        string filePath;
        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();//open dialog to choose file
            if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK)//if there is a file choosen by the user
            {
                filePath = file.FileName;//get the path of the file
                fileExt = Path.GetExtension(filePath);//get the file extension
                richtxtFilePath.Text = filePath;
                richtxtFilePath.Text = richtxtFilePath.Text.Replace(".pdf.pdf", ".pdf");       
            }
        }

    
        private async void btnUploadFile_Click(object sender, EventArgs e)
        {
            if (richtxtFilePath.Text == "")
            {
                MessageBox.Show("Please select File");
            }
            else
            {
                string input = richtxtFilePath.Text;
                int index = input.LastIndexOf("\\");
                if (index > 0)
                {
                    input = input.Substring(0, index);
                }

                string fileName1 = "" + richtxtFilePath.Text + "";
                string filename = Path.GetFileName(fileName1);

                string source1Path = @"" + input + "";
                string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\LOA APPLICATION FORMS\" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + @"\";
                //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                //Use Path class to manipulate file and directory paths.
                string source1File = System.IO.Path.Combine(source1Path, filename);
                string destFile = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                // To copy a folder's contents to a new location:
                // Create a new target folder.
                // If the directory already exists, this method does not create a new directory.
                System.IO.Directory.CreateDirectory(targetPath);

                //string loa_application_form = "update tbl_InhouseCalibrationMAIN set CertificateStats = 'UPLOADED', Temporary_Link = '" + targetPath + "\\" + filename.Replace(".xlsx", "").Replace("xls", "") + " INHOUSE" + Path.GetExtension(fileName1) + "', Status = 'Ongoing', Approver1 = '" + cmb1stApprover.Text + "', Approver2 = '" + cmbFinalApprover.Text + "' where WorkOrderNo = '" + txtWorkOrderNo.Text + "'";
                //CRUD.CUD(loa_application_form);

                string loa_application_form = "Insert into Tbl_LOA_Application (Transnum,[PEZA Incharge],FileLink,[Date Uploaded])values('"+FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa+ "','" + FRM_UPDATE_CARGOREQUEST.name_to_uploadloa + "','" + targetPath  + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "','"+DateTime.Now.ToString()+"')";
                CRUD.CUD(loa_application_form);

                attachment_document();
                attachment_document_label();
                function_Centralized_Approval();
                generate_folder();
                transfer_to_sectionspvapproval();
                delete_in_tbl_forLOA();


                // To copy a file to another location and
                // overwrite the destination file if it already exists.
                System.IO.File.Copy(source1File, destFile, true);
                // comboBox1.Text = "";
                     
                FRM_LOA_APPLICATION_NOTIF._instance.load_tbl_masterlist_cargo_loaapp();
                FRM_UPDATE_CARGOREQUEST._instance.close_this_form();
                FRM_MOTHERFORM._instance.update_all_status();
                FRM_MOTHERFORM._instance.Selectallnotiffromrequest();

                DataProgressBar.Step = 2;

                var progress = new Progress<int>(v =>
                {
                    // so it can safely update form controls
                    DataProgressBar.Value = v;
                });

                // Run operation in another thread
                await Task.Run(() => DoWork(progress));

                // TODO: Do something after all calculations
                //materialProgressBar1.Maximum = 100;    
                richtxtFilePath.Text = "";
                MessageBox.Show("LOA Application Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Close();
            }
        }

        private void Calculate(int i)
        {
            double pow = Math.Pow(i, i);
        }
        public void DoWork(IProgress<int> progress)
        {
            // This method is executed in the context of
            // another thread (different than the main UI thread),
            // so use only thread-safe code
            for (int j = 0; j < 100000; j++)
            {
                Calculate(j);

                // Use progress to notify UI thread that progress has
                // changed
                if (progress != null)
                    progress.Report((j + 1) * 100 / 100000);
            }
        }

        private void transfer_to_sectionspvapproval()
        {
            string transfer_to_sectionspvapproval = "Insert into Tbl_Cargo_SectionSpvApproval ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received])(SELECT [TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received] from[dbo].[Tbl_Cargo_ForLoaApplication] where TransacNum = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "')";
            CRUD.CUD(transfer_to_sectionspvapproval);
        }

        private void delete_in_tbl_forLOA()
        {
            string delete_current_data = "Delete from Tbl_Cargo_ForLoaApplication where TransacNum = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "'";
            CRUD.CUD(delete_current_data);
        }


        private void FRM_UPLOAD_LOA_Load(object sender, EventArgs e)
        {
            lblFullname.Text = "Shipping Local Group";
            select_all_from_temporarytable_fortransfer();
            select_all_from_temporarytable_fortransferPL();
            select_all_from_temporarytable_fortransferCargodetails();
            select_all_from_description_of_goods();
        }

        public void select_all_from_description_of_goods()
        {
            string Select_descriptionofgoods = "select top(9) * from [dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_Descriptofgoods, Select_descriptionofgoods);
            this.dtg_Descriptofgoods.Columns["ID"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Sales Order"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Section"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Part Code"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Quantity"].Visible = false;
            this.dtg_Descriptofgoods.Columns["UOM"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Unit Value"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Currency"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Country of Origin"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Modify"].Visible = false;
            this.dtg_Descriptofgoods.Columns["BudgetController"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Total Amount"].Visible = false;
            this.dtg_Descriptofgoods.Columns["Weight"].Visible = false;
        }


        public void select_all_from_temporarytable_fortransfer()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_fortransfer_toexcel, Select_itemdescription);
            //  this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Sales Order"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Currency"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Country of Origin"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Section"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["BudgetController"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Modify"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["TransacNum"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["RequestType"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Weight"].Visible = false;
        }

        public void select_all_from_temporarytable_fortransferPL()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_fortransferPL, Select_itemdescription);
            //  this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransferPL.Columns["Unit Value"].Visible = false;
            this.dtg_fortransferPL.Columns["Total Amount"].Visible = false;
            this.dtg_fortransferPL.Columns["Sales Order"].Visible = false;
            this.dtg_fortransferPL.Columns["Currency"].Visible = false;
            this.dtg_fortransferPL.Columns["Country of Origin"].Visible = false;
            this.dtg_fortransferPL.Columns["Section"].Visible = false;
            this.dtg_fortransferPL.Columns["BudgetController"].Visible = false;
            this.dtg_fortransferPL.Columns["Modify"].Visible = false;
            this.dtg_fortransferPL.Columns["ID"].Visible = false;
            this.dtg_fortransferPL.Columns["TransacNum"].Visible = false;
            this.dtg_fortransferPL.Columns["RequestType"].Visible = false;
            this.dtg_fortransferPL.Columns["Weight"].Visible = false;
        }

        public void select_all_from_temporarytable_fortransferCargodetails()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Masterlist_CargoDetails] where TransacNum = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_fortransferCargodetails, Select_itemdescription);
            //  this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Weight"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Modify"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Million"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Section"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["BudgetController"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["ID"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["TransacNum"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["RequestType"].Visible = false;
        }

        string innerString;
        string tempModel_to;
        string emailtos;
        string itemdescc;
        string remarksreq;

        string APPROVETRANS;
        void function_Centralized_Approval()
        {
            try
            {
                string select_cargoremarks = "SELECT * FROM [dbo].[Tbl_Masterlist_Request_Cargo] where [TransacNum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargoremarks);
                remarksreq = CRUD.dt.Rows[0]["Remarks"].ToString();

                string select_cargodetails = "SELECT top 1  * FROM Tbl_Masterlist_ItemDescription where BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' AND Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' AND [TransacNum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
                itemdescc = CRUD.dt.Rows[0]["Description of Goods"].ToString();


                //   CRUD.RETRIEVESINGLE("SELECT *  FROM [dbo].[Tbl_Masterlist_Request_Documents] WHERE [TransacNum] = '" + transactionnumber + "' ");
                //     string Details = P_code + System.Environment.NewLine + Qty + System.Environment.NewLine + DateDetails + System.Environment.NewLine + DateNeeded + System.Environment.NewLine + requestor;

                //---> CENTRALIZED LOGIN AND APPROVAL HANDLING  <---           
                string Insert_Approval = "INSERT INTO Tbl_ApprovalTRANSACTION([TRANSACTION NUMBER],[SYSTEM ID],[SYSTEM TRANSACTION],[CASE],[DETAILS],[REQUESTOR],[REQUESTOR EMAIL],[REMARKS],[REQUEST SECTION]) " +
                                         " VALUES ('" + BPS_LOGIN.TransNUM_ApprovalHub() + "', " +
                                         " '15' , " +
                                         "  '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' , " +
                                         " '2','"+ itemdescc + "','" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "','" + FRM_LOA_APPLICATION_NOTIF.FRequestorEmail + "','" + remarksreq + "','" + FRM_LOA_APPLICATION_NOTIF.FSection + "' ) ";
                BPS_LOGIN.CUD_Approval_Insert(Insert_Approval);

                //string select_tblApprovalHub = "Select max([TRANSACTION NUMBER]) AS TRANSNO from  Tbl_ApprovalTRANSACTION where [SYSTEM ID] = '15'";
                //BPS_LOGIN.RETRIEVESINGLE(select_tblApprovalHub);

                string select_tblApprovalHub = "Select [TRANSACTION NUMBER] AS TRANSNO from  Tbl_ApprovalTRANSACTION where [SYSTEM TRANSACTION] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "'";
                BPS_LOGIN.RETRIEVESINGLE(select_tblApprovalHub);



                APPROVETRANS = BPS_LOGIN.dt.Rows[0]["TRANSNO"].ToString();

                // ---> SEND AN EMAIL OF 'FOR APPROVAL'
                StringBuilder builder2 = new StringBuilder();
                builder2.AppendLine();
                builder2.Append("<h2>[ORS] CARGO REQUEST</h2>");
                builder2.Append("<br>" + DateTime.Now);
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<font color = BLUE >Dear: Requestor's SPV,</font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Good day!<br>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Please view Shipment Request in ORS.<br>");
                builder2.Append("Please login to your ORS account to view the request.<br>");
                builder2.Append("<br>");
                builder2.Append("Shipment No: <b><font color = BLUE > " + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + " </font> </b>  is now for your approval. ");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Requested by: " + FRM_LOA_APPLICATION_NOTIF.FBudgetController + " (" + FRM_LOA_APPLICATION_NOTIF.FSection + ", " + FRM_LOA_APPLICATION_NOTIF.FCostCenter + ") "); builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br>");

                string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
                mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
                mailBody += "</tr>";


                
                //foreach (DataRow rows in CRUD.dt.Rows)
                //{
                mailBody += "<tr align='Center'>";
                mailBody += "<td stlye='color:blue;'>" + FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs + "</td>";
                mailBody += "<td stlye='color:blue;'>" + itemdescc + "</td>";

                mailBody += "</tr>";
                //}
                mailBody += "</table>";



                builder2.Append("" + mailBody);

                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("APPROVAL LINK: <a href='http://apbiphbpswb01:8080//approval-system/index.php?systemID=" + 15 + "&systemNo=" + APPROVETRANS + "&linktype=approval ' > ORS APPROVAL </a> ");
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
                builder2.Append("Requestor " + FRM_LOA_APPLICATION_NOTIF.FBudgetController + " submitted Shipment request on " + DateTime.Now + "");
                builder2.Append("<br>");             
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br><b><font color=red><h4>This is an auto generated email, Do not reply!</b><br></font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br>").AppendLine();
                innerString = builder2.ToString();


                string selectRecipientTo = "SELECT [EMAIL ADDRESS] from [dbo].[Tbl_System_Approver_list] where [APPROVER NUMBER] = 1  AND [SYSTEM ID] = '15' AND [SECTION] = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "'";
                BPS_LOGIN.RETRIEVESINGLE(selectRecipientTo);

                var emailto = BPS_LOGIN.dt.AsEnumerable().Select(row => row["EMAIL ADDRESS"].ToString());
                tempModel_to = String.Join(", ", emailto.ToArray());
                SENDEMAIL_URGENT(tempModel_to, "", "[BIPH_ORS]  - Section SPV Approval Notification");
            }

            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
        }

        void SENDEMAIL_URGENT(string WhoToEmail, string CC_to, string subject)
        {

            emailtos = WhoToEmail;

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
                    mail.CC.Add(FRM_UPDATE_CARGOREQUEST.requestoremail);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject;
                    mail.Attachments.Add(new Attachment(ollink + ".xlsx"));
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

        string ollink;
        string ollink1;
        string country_origin;
        string description;
        Microsoft.Office.Interop.Excel.Application oXL;
        Microsoft.Office.Interop.Excel._Workbook oWB;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1;
        Microsoft.Office.Interop.Excel._Worksheet oSheet2;
        private void attachment_document()
        {

            string countofitems;
            string Validation = "select count(*) as result from Tbl_Masterlist_ItemDescription where BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' AND Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' and [TransacNum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "'";
            CRUD.RETRIEVESINGLE(Validation);
            countofitems = CRUD.dt.Rows[0]["result"].ToString();
            if (Convert.ToInt32(countofitems) >= 31)
            {
                //copyAlltoClipboardsss(); // - DTG PASTE
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;

                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\ORS_Template_80.xlsx");

                //string currentSheet = "Sheet1";
                //Microsoft.Office.Interop.Excel.Worksheet excelWorksheet =(Microsoft.Office.Interop.Excel.Worksheet)excelSheet.get_Item(currentSheet);
                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
                oSheet1 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
                //Microsoft.Office.Interop.Excel.Range items = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[35, 2]; // - DTG PASTE
                //oSheet.Cells[4, 24] = Home.ratesss;// sum 

                string select_itemdesc = "SELECT top 1  * FROM Tbl_Masterlist_ItemDescription where BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' AND Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' and [TransacNum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_itemdesc);
                country_origin = CRUD.dt.Rows[0]["Country of Origin"].ToString();
                description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                oSheet1.Cells[3, 6] = FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa;// 2nd Floor 
                oSheet1.Cells[3, 7] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet1.Cells[9, 2] = FRM_LOA_APPLICATION_NOTIF.FCompanyName;
                oSheet1.Cells[10, 2] = FRM_LOA_APPLICATION_NOTIF.FAddress;
                oSheet1.Cells[11, 2] = FRM_LOA_APPLICATION_NOTIF.FCity;
                oSheet1.Cells[12, 2] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                oSheet1.Cells[5, 6] = FRM_LOA_APPLICATION_NOTIF.FTypeOfInvoice;
                oSheet1.Cells[13, 2] = "Contact no:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactNumber;
                oSheet1.Cells[14, 2] = "Attention to:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactPerson;
                if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Courier via DHL")
                {
                    oSheet1.Cells[30, 1] = "DHL";
                    oSheet1.Cells[30, 6] = "DHL";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Courier via Fed Ex")
                {
                    oSheet1.Cells[30, 1] = "Fed Ex";
                    oSheet1.Cells[30, 6] = "Fed Ex";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Domestic via OCS")
                {
                    oSheet1.Cells[30, 1] = "OCS";
                    oSheet1.Cells[30, 6] = "OCS";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Sea Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 6] = "-";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Air Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 6] = "-";
                }
                oSheet1.Cells[24, 1] = FRM_LOA_APPLICATION_NOTIF.FShipmentMode;
                oSheet1.Cells[27, 3] = FRM_LOA_APPLICATION_NOTIF.FCountry;

                for (int i = 0; dtg_fortransfer_toexcel.RowCount > i; i++)
                {
                    oSheet1.Cells[32 + i, 2] = dtg_fortransferPL.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet1.Cells[32 + i, 3] = dtg_fortransferPL.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet1.Cells[32 + i, 5] = dtg_fortransferPL.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet1.Cells[32 + i, 6] = dtg_fortransferPL.Rows[i].Cells["UOM"].Value.ToString();
                    oSheet1.Cells[32 + i, 7] = dtg_fortransferPL.Rows[i].Cells["Unit Value"].Value.ToString();
                    oSheet1.Cells[32 + i, 8] = dtg_fortransferPL.Rows[i].Cells["Total Amount"].Value.ToString();
                    oSheet1.Cells[32 + i, 9] = dtg_fortransferPL.Rows[i].Cells["Country of Origin"].Value.ToString();
                }

                oSheet1.Cells[122, 1] = FRM_LOA_APPLICATION_NOTIF.FIncoterms;
                oSheet1.Cells[115, 8] = "$" + FRM_LOA_APPLICATION_NOTIF.FTotalAmount;
                oSheet1.Cells[115, 5] = FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs;
                oSheet1.Cells[121, 3] = country_origin;

                string remarks;
                bool dtg_itemdesc = false;
                string Validationremarks = string.Empty;
                Validationremarks = "SELECT [RemarksInput] FROM [dbo].[Tbl_Templateformat_Identification] WHERE [Transnum] = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "'";
                dtg_itemdesc = CRUD.RETRIEVESINGLE(Validationremarks);
                if (dtg_itemdesc == true)
                {
                    remarks = CRUD.dt.Rows[0]["RemarksInput"].ToString();
                    oSheet1.Cells[121, 3] = remarks;

                }
                else
                {
                    
                }           

                oSheet2.Cells[3, 7] = FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa;// 2nd Floor 
                oSheet2.Cells[3, 8] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet2.Cells[9, 2] = FRM_LOA_APPLICATION_NOTIF.FCompanyName;
                oSheet2.Cells[10, 2] = FRM_LOA_APPLICATION_NOTIF.FAddress;
                oSheet2.Cells[11, 2] = FRM_LOA_APPLICATION_NOTIF.FCity;
                oSheet2.Cells[12, 2] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                oSheet2.Cells[5, 7] = FRM_LOA_APPLICATION_NOTIF.FTypeOfInvoice;
                oSheet2.Cells[13, 2] = "Contact no:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactNumber;
                oSheet2.Cells[14, 2] = "Attention to:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactPerson;
                if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Courier via DHL")
                {
                    oSheet2.Cells[30, 1] = "DHL";
                    oSheet2.Cells[30, 7] = "DHL";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Courier via Fed Ex")
                {
                    oSheet2.Cells[30, 1] = "Fed Ex";
                    oSheet2.Cells[30, 7] = "Fed Ex";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Domestic via OCS")
                {
                    oSheet2.Cells[30, 1] = "OCS";
                    oSheet2.Cells[30, 7] = "OCS";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Sea Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 7] = "-";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Air Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 7] = "-";
                }
                oSheet2.Cells[24, 1] = FRM_LOA_APPLICATION_NOTIF.FShipmentMode;
                oSheet2.Cells[27, 3] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                oSheet2.Cells[35, 8] = FRM_LOA_APPLICATION_NOTIF.FTotalWeight;

               

                //items.Select(); // - DTG PASTE
                //oSheet.PasteSpecial(items, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true); // - DTG PASTE
                //oSheet.Columns.AutoFit(); // - DTG PASTE

                

                for (int i = 0; dtg_fortransferPL.RowCount > i; i++)
                {
                    oSheet2.Cells[35 + i, 2] = dtg_fortransferPL.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet2.Cells[35 + i, 3] = dtg_fortransferPL.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet2.Cells[35 + i, 6] = dtg_fortransferPL.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet2.Cells[35 + i, 7] = dtg_fortransferPL.Rows[i].Cells["UOM"].Value.ToString();

                    oSheet1.Cells[35 + i, 6] = dtg_fortransferPL.Rows[i].Cells["Country of Origin"].Value.ToString();
                }

                for (int i = 0; dtg_fortransferCargodetails.RowCount > i; i++)
                {
                    oSheet2.Cells[118 + i, 2] = dtg_fortransferCargodetails.Rows[i].Cells["No. of Packages"].Value.ToString();
                    oSheet2.Cells[118 + i, 3] = dtg_fortransferCargodetails.Rows[i].Cells["Length"].Value.ToString();
                    oSheet2.Cells[118 + i, 4] = dtg_fortransferCargodetails.Rows[i].Cells["Width"].Value.ToString();
                    oSheet2.Cells[118 + i, 5] = dtg_fortransferCargodetails.Rows[i].Cells["Height"].Value.ToString();
                }


                oSheet2.Cells[117, 9] = FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs;
                oSheet2.Cells[118, 9] = FRM_LOA_APPLICATION_NOTIF.FTotalWeight;
                oSheet2.Cells[119, 9] = FRM_LOA_APPLICATION_NOTIF.FTotalNoOfBox;
                oSheet2.Cells[120, 9] = FRM_LOA_APPLICATION_NOTIF.FTotalVolumem3;
                oSheet2.Cells[130, 1] = FRM_LOA_APPLICATION_NOTIF.FIncoterms;
                oSheet2.Cells[129, 3] = country_origin;

                string remarks1;
                bool dtg_itemdesc1 = false;
                string Validationremarks1 = string.Empty;
                Validationremarks1 = "SELECT [RemarksInput] FROM [dbo].[Tbl_Templateformat_Identification] WHERE [Transnum] = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "'";
                dtg_itemdesc1 = CRUD.RETRIEVESINGLE(Validationremarks1);
                if (dtg_itemdesc1 == true)
                {
                    remarks1 = CRUD.dt.Rows[0]["RemarksInput"].ToString();
                    oSheet2.Cells[131, 3] = remarks1;

                }
                else
                {

                }

                // Set the page setup to A4
                oSheet1.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
                // Set the page setup to A4
                oSheet2.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;


                oXL.Visible = true;
                oXL.UserControl = true;

                //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
                //oSheet.PrintOutEx();    

                ollink = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\";

                System.IO.Directory.CreateDirectory(ollink);
                //  ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
                ollink = ollink + description + "_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "";

                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + ".pdf");

                ollink1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + FRM_LOA_APPLICATION_NOTIF.FTransnum + ".pdf";

                string fileName1 = "" + ollink1 + "";
                string filename = Path.GetFileName(fileName1);


                string cargo_request = "Insert into Tbl_Cargo_Label_InvoicePacking (Transnum,Cargo_Filelink,Requestor,Date_Requested)values('" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "','" + ollink + Path.GetExtension(fileName1) + "','" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "', '" + DateTime.Now.ToString() + "')";
                CRUD.CUD(cargo_request);

                oSheet2.SaveAs(ollink);
                oWB.Close();
                oXL.Quit();
            }
            else
            {
                //copyAlltoClipboardsss(); // - DTG PASTE
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;

                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\ORS_Template_30.xlsx");

                //string currentSheet = "Sheet1";
                //Microsoft.Office.Interop.Excel.Worksheet excelWorksheet =(Microsoft.Office.Interop.Excel.Worksheet)excelSheet.get_Item(currentSheet);
                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2]; //PL
                oSheet1 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1]; //INV
                //Microsoft.Office.Interop.Excel.Range items = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[35, 2]; // - DTG PASTE
                //oSheet.Cells[4, 24] = Home.ratesss;// sum 

                string select_itemdesc = "SELECT top 1  * FROM Tbl_Masterlist_ItemDescription where BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' AND Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' and [TransacNum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_itemdesc);
                country_origin = CRUD.dt.Rows[0]["Country of Origin"].ToString();
                description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                oSheet2.Cells[3, 8] = FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa;// 2nd Floor 
                oSheet2.Cells[3, 9] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet2.Cells[9, 2] = FRM_LOA_APPLICATION_NOTIF.FCompanyName;
                oSheet2.Cells[10, 2] = FRM_LOA_APPLICATION_NOTIF.FAddress;
                oSheet2.Cells[11, 2] = FRM_LOA_APPLICATION_NOTIF.FCity;
                oSheet2.Cells[12, 2] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                oSheet2.Cells[5, 8] = FRM_LOA_APPLICATION_NOTIF.FTypeOfInvoice;
                oSheet2.Cells[13, 2] = "Contact no:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactNumber;
                oSheet2.Cells[14, 2] = "Attention to:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactPerson;
                oSheet2.Cells[24, 1] = FRM_LOA_APPLICATION_NOTIF.FShipmentMode;
                if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Courier via DHL")
                {
                    oSheet2.Cells[30, 1] = "DHL";
                    oSheet2.Cells[30, 8] = "DHL";

                    oSheet1.Cells[28, 1] = "DHL";
                    oSheet1.Cells[28, 6] = "DHL";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Courier via Fed Ex")
                {
                    oSheet2.Cells[30, 1] = "Fed Ex";
                    oSheet2.Cells[30, 8] = "Fed Ex";

                    oSheet1.Cells[28, 1] = "Fed Ex";
                    oSheet1.Cells[28, 6] = "Fed Ex";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Domestic via OCS")
                {
                    oSheet2.Cells[30, 1] = "OCS";
                    oSheet2.Cells[30, 8] = "OCS";

                    oSheet1.Cells[28, 1] = "OCS";
                    oSheet1.Cells[28, 6] = "OCS";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Sea Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 8] = "-";

                    oSheet1.Cells[28, 1] = "-";
                    oSheet1.Cells[28, 6] = "-";
                }
                else if (FRM_LOA_APPLICATION_NOTIF.FShipmentMode == "Air Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 8] = "-";

                    oSheet1.Cells[28, 1] = "-";
                    oSheet1.Cells[28, 6] = "-";
                }
                oSheet2.Cells[27, 3] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                oSheet2.Cells[72, 1] = FRM_LOA_APPLICATION_NOTIF.FIncoterms;
                //oSheet2.Cells[65, 8] = "$" + FRM_LOA_APPLICATION_NOTIF.FTotalAmount;
                //oSheet2.Cells[65, 5] = FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs;
                oSheet2.Cells[71, 3] = country_origin;


                oSheet1.Cells[3, 7] = FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa;// 2nd Floor 
                oSheet1.Cells[3, 8] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet1.Cells[8, 2] = FRM_LOA_APPLICATION_NOTIF.FCompanyName;
                oSheet1.Cells[9, 2] = FRM_LOA_APPLICATION_NOTIF.FAddress;
                oSheet1.Cells[10, 2] = FRM_LOA_APPLICATION_NOTIF.FCity;
                oSheet1.Cells[11, 2] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                oSheet1.Cells[5, 6] = FRM_LOA_APPLICATION_NOTIF.FTypeOfInvoice;
                oSheet1.Cells[12, 2] = "Contact no:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactNumber;
                oSheet1.Cells[13, 2] = "Attention to:" + "  " + FRM_LOA_APPLICATION_NOTIF.FContactPerson;
                oSheet1.Cells[22, 1] = FRM_LOA_APPLICATION_NOTIF.FShipmentMode;

                oSheet1.Cells[27, 3] = FRM_LOA_APPLICATION_NOTIF.FCountry;
                //oSheet1.Cells[35, 8] = FRM_LOA_APPLICATION_NOTIF.FTotalWeight;
                oSheet2.Cells[68, 3] = FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs;
                oSheet2.Cells[69, 3] = FRM_LOA_APPLICATION_NOTIF.FTotalWeight;
                oSheet2.Cells[70, 3] = FRM_LOA_APPLICATION_NOTIF.FTotalNoOfBox;
                oSheet2.Cells[71, 3] = FRM_LOA_APPLICATION_NOTIF.FTotalVolumem3;
                oSheet2.Cells[80, 3] = country_origin;
                oSheet2.Cells[81, 3] = FRM_LOA_APPLICATION_NOTIF.FIncoterms;
                

                //items.Select(); // - DTG PASTE
                //oSheet.PasteSpecial(items, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true); // - DTG PASTE
                //oSheet.Columns.AutoFit(); // - DTG PASTE      

                for (int i = 0; dtg_fortransfer_toexcel.RowCount > i; i++)
                {
                    oSheet2.Cells[35 + i, 2] = dtg_fortransfer_toexcel.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet2.Cells[35 + i, 3] = dtg_fortransfer_toexcel.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet2.Cells[35 + i, 6] = dtg_fortransfer_toexcel.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet2.Cells[35 + i, 7] = dtg_fortransfer_toexcel.Rows[i].Cells["UOM"].Value.ToString();
                    oSheet2.Cells[35 + i, 8] = dtg_fortransfer_toexcel.Rows[i].Cells["Country of Origin"].Value.ToString();
                    oSheet2.Cells[35 + i, 9] = dtg_fortransfer_toexcel.Rows[i].Cells["Weight"].Value.ToString();
                }

                for (int i = 0; dtg_fortransferPL.RowCount > i; i++)
                {
                    //oSheet1.Cells[35 + i, 2] = dtg_fortransferPL.Rows[i].Cells["Part Code"].Value.ToString();
                    //oSheet1.Cells[35 + i, 3] = dtg_fortransferPL.Rows[i].Cells["Description of Goods"].Value.ToString();
                    //oSheet1.Cells[35 + i, 4] = dtg_fortransferPL.Rows[i].Cells["Quantity"].Value.ToString();
                    //oSheet1.Cells[35 + i, 5] = dtg_fortransferPL.Rows[i].Cells["UOM"].Value.ToString();

                    oSheet1.Cells[32 + i, 2] = dtg_fortransferPL.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet1.Cells[32 + i, 3] = dtg_fortransferPL.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet1.Cells[32 + i, 5] = dtg_fortransferPL.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet1.Cells[32 + i, 6] = dtg_fortransferPL.Rows[i].Cells["UOM"].Value.ToString();
                    oSheet1.Cells[32 + i, 7] = dtg_fortransferPL.Rows[i].Cells["Unit Value"].Value.ToString();
                    oSheet1.Cells[32 + i, 8] = dtg_fortransferPL.Rows[i].Cells["Total Amount"].Value.ToString();
                    oSheet1.Cells[32 + i, 9] = dtg_fortransferPL.Rows[i].Cells["Country of Origin"].Value.ToString();
                }

                for (int i = 0; dtg_fortransferCargodetails.RowCount > i; i++)
                {
                    oSheet2.Cells[68 + i, 6] = dtg_fortransferCargodetails.Rows[i].Cells["No. of Packages"].Value.ToString();
                    oSheet2.Cells[68 + i, 7] = dtg_fortransferCargodetails.Rows[i].Cells["Length"].Value.ToString();
                    oSheet2.Cells[68 + i, 8] = dtg_fortransferCargodetails.Rows[i].Cells["Width"].Value.ToString();
                    oSheet2.Cells[68 + i, 9] = dtg_fortransferCargodetails.Rows[i].Cells["Height"].Value.ToString();
                }

                // Set the page setup to A4
                oSheet1.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
                // Set the page setup to A4
                oSheet2.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

                oXL.Visible = true;
                oXL.UserControl = true;

                //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
                //oSheet.PrintOutEx();

                ollink = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\";

                System.IO.Directory.CreateDirectory(ollink);

                //  ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
                ollink = ollink + description + "_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "";
             
                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + ".pdf");

                ollink1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + FRM_LOA_APPLICATION_NOTIF.FTransnum + ".pdf";

                string fileName1 = "" + ollink1 + "";
                string filename = Path.GetFileName(fileName1);

                string cargo_request = "Insert into Tbl_Cargo_Label_InvoicePacking (Transnum,Cargo_Filelink,Requestor,Date_Requested)values('" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "','" + ollink + Path.GetExtension(fileName1) + "','" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "', '" + DateTime.Now.ToString() + "')";
                CRUD.CUD(cargo_request);

                oSheet2.SaveAs(ollink);
                oWB.Close();
                oXL.Quit();
            }          
        }

        string ollink_1;
        string ollink_;
        Microsoft.Office.Interop.Excel.Application oXL_;
        Microsoft.Office.Interop.Excel._Workbook oWB_;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1_;
        private void attachment_document_label()
        {
            // copyAlltoClipboardsss(); // - DTG PASTE
            oXL_ = new Microsoft.Office.Interop.Excel.Application();
            oXL_.Visible = false;

            oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo_Label.xlsx");

            oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

            oSheet1_.Cells[1, 10] = FRM_LOA_APPLICATION_NOTIF.FPackageType;
            oSheet1_.Cells[1, 9] = FRM_LOA_APPLICATION_NOTIF.FTotalNoOfBox;
            oSheet1_.Cells[12, 2] = FRM_LOA_APPLICATION_NOTIF.FCompanyName;
            oSheet1_.Cells[13, 2] = FRM_LOA_APPLICATION_NOTIF.FAddress;
            oSheet1_.Cells[14, 2] = FRM_LOA_APPLICATION_NOTIF.FCity;
            oSheet1_.Cells[15, 2] = FRM_LOA_APPLICATION_NOTIF.FCountry;

            oSheet1_.Cells[17, 2] = FRM_LOA_APPLICATION_NOTIF.FContactPerson;

            oSheet1_.Cells[18, 2] = FRM_LOA_APPLICATION_NOTIF.FContactNumber;
           
            oSheet1_.Cells[20, 2] = FRM_LOA_APPLICATION_NOTIF.FSection;

            for (int i = 0; dtg_Descriptofgoods.RowCount > i; i++)
            {
                oSheet1_.Cells[2 + i, 2] = dtg_Descriptofgoods.Rows[i].Cells["Description of Goods"].Value.ToString();
            }

            // Set the page setup to A4
            oSheet1_.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
           

            oXL_.Visible = true;
            oXL_.UserControl = true;

            //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
            //oSheet.PrintOutEx();    

            ollink_ = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\";

            System.IO.Directory.CreateDirectory(ollink_);
            ollink_ = ollink_ + "Cargo_Label_" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "";

            oWB_.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + FRM_LOA_APPLICATION_NOTIF.FTransnum + ".pdf");

            ollink_1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + FRM_LOA_APPLICATION_NOTIF.FTransnum + ".pdf";


            string fileName1 = "" + ollink_1 + "";
            string filename = Path.GetFileName(fileName1);

            string cargo_label = "Insert into Tbl_Cargo_Label (Transnum,Cargo_Fileno,Requestor,Date_Requested)values('" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "','" + ollink_ + Path.GetExtension(fileName1) + "','" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "', '" + DateTime.Now.ToString() + "')";
            CRUD.CUD(cargo_label);

            oSheet1_.SaveAs(ollink_);
            oWB_.Close();
            oXL_.Quit();
        }

        string TRNumber;

        private void generate_folder()
        {
            string select_itemdesc = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' AND [SYSTEM TRANSACTION] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_itemdesc);
            TRNumber = BPS_LOGIN.dt.Rows[0]["TRANSACTION NUMBER"].ToString();

            var dir = @"\\apbiphbpswb01\file_attachment\" + TRNumber + "";  // folder location

            if (!Directory.Exists(dir))  // if it doesn't exist, create
                Directory.CreateDirectory(dir);

            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + ".pdf";
            int index = input.LastIndexOf("\\");
            if (index > 0)
            {
                input = input.Substring(0, index);
            }

            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + ".pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphbpswb01\file_attachment\" + TRNumber + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename);
            string destFile = System.IO.Path.Combine(targetPath, filename);

            //--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------->> Copy File Invoice\Packing List

            string input1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + ".pdf";
            int index1 = input1.LastIndexOf("\\");
            if (index1 > 0)
            {
                input1 = input1.Substring(0, index1);
            }

            string fileName11 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + ".pdf";
            string filename1 = Path.GetFileName(fileName11);

            string source1Path1 = @"" + input1 + "";
            string targetPath1 = @"\\apbiphbpswb01\file_attachment\" + TRNumber + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File1 = System.IO.Path.Combine(source1Path1, filename1);
            string destFile1 = System.IO.Path.Combine(targetPath1, filename1);

            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);
            System.IO.Directory.CreateDirectory(targetPath1);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);
            System.IO.File.Copy(source1File1, destFile1, true);

            BPS_LOGIN.Approval_Attachment(TRNumber, FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa, filename, targetPath);
            BPS_LOGIN.Approval_Attachment(TRNumber, FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa, filename1, targetPath1);
        }
    }
}
