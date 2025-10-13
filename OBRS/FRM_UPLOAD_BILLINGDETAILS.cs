using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_UPLOAD_BILLINGDETAILS : Form
    {
        public static FRM_UPLOAD_BILLINGDETAILS _instance;
        public FRM_UPLOAD_BILLINGDETAILS()
        {
            _instance = this;
            InitializeComponent();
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
                // Check if the file extension is .pdf            
            }           
        }

        private void FRM_UPLOAD_BILLINGDETAILS_Load(object sender, EventArgs e)
        {
            select_billing();

            bool BILLING = false;
            string Validation = string.Empty;
            Validation = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + lbltransnum.Text + "'";
            BILLING = CRUD.RETRIEVESINGLE(Validation);
            if (BILLING == true)
            {
                btnFowardtoFinish.Text = "FOWARD TO - FOR COST APP";
                btnFowardtoFinish.BackColor = Color.ForestGreen;
            }
            else
            {
                btnFowardtoFinish.Text = "FOWARD TO - FINISHED REQUEST";
                btnFowardtoFinish.BackColor = Color.Red;
            }

            if (lblsection.Text == "SHIP")
            {
                btnFowardtoFinish.Visible = true;
            }
            else
            {
                btnFowardtoFinish.Visible = false;
            }
        }

        public void document_billing_details()
        {
            lbltransnum.Text = FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling;
            lblRequestype.Text = FRM_DELIVERED_DOCUMENT.DDRequestType;
            lblsection.Text = FRM_DOCUMENTS_VIEWINGPAGE.uploadingbilling_section;
            lblFullname.Text = "ORS SHIPPING PIC";
        }

        public void cargo_billing_details()
        {
            lblsection.Text = FRM_UPDATE_CARGOREQUEST.uploadingbilling_section;
            lbltransnum.Text = FRM_UPDATE_CARGOREQUEST.transanum_to_uploadbilling;
            lblRequestype.Text = FRM_DELIVERED_CARGO.DCRequestType;
            lblFullname.Text = "ORS SHIPPING PIC";
        }

        public void select_billing()
        {
            bool BILLING = false;
            string Validation = string.Empty;
            Validation = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + lbltransnum.Text + "'";
            BILLING = CRUD.RETRIEVESINGLE(Validation);
            if (BILLING == true)
            {
                string select_tblbillingdetails = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + lbltransnum.Text + "'";
                CRUD.RETRIEVEDTG(dtg_billing_view,select_tblbillingdetails);
                this.dtg_billing_view.Columns["ID"].Visible = false;
                this.dtg_billing_view.Columns["Billing Incharge"].Visible = false;
                this.dtg_billing_view.Columns["Date Uploaded"].Visible = false;
            }
            else
            {
                
            }
        }


        string link;
        async private void btnUploadFile_Click(object sender, EventArgs e)
        {
            if (Path.GetExtension(richtxtFilePath.Text).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                if (lblRequestype.Text == "DOCUMENT 👁️")
                {
                    //if (richtxtFilePath.Text == "")
                    //{
                    //    MessageBox.Show("Please select File");
                    //}
                    //else
                    //{
                    //    string input = richtxtFilePath.Text;
                    //    int index = input.LastIndexOf("\\");
                    //    if (index > 0)
                    //    {
                    //        input = input.Substring(0, index);
                    //    }

                    //    string fileName1 = "" + richtxtFilePath.Text + "";
                    //    string filename = Path.GetFileName(fileName1);

                    //    string source1Path = @"" + input + "";
                    //    string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD BILLING DETAILS\" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling + @"\";
                    //    //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                    //    // Use Path class to manipulate file and directory paths.
                    //    string source1File = System.IO.Path.Combine(source1Path, filename);
                    //    string destFile = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                    //    // To copy a folder's contents to a new location:
                    //    // Create a new target folder.
                    //    // If the directory already exists, this method does not create a new directory.
                    //    System.IO.Directory.CreateDirectory(targetPath);
                    //    link = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                    //    string loa_application_form = "Insert into [dbo].[Tbl_Billing_Details] (Transnum,[Billing Incharge],FileLink,[Date Uploaded])values('" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling + "','" + FRM_DOCUMENTS_VIEWINGPAGE.uploadingbilling_incharge + "','" + targetPath + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "','" + DateTime.Now.ToString() + "',N'👁️')";
                    //    CRUD.CUD(loa_application_form);

                    //    // To copy a file to another location and
                    //    // overwrite the destination file if it already exists.
                    //    System.IO.File.Copy(source1File, destFile, true);


                    //    DataProgressBar.Step = 2;

                    //    var progress = new Progress<int>(v =>
                    //    {
                    //        // so it can safely update form controls
                    //        DataProgressBar.Value = v;
                    //    });

                    //    // Run operation in another thread
                    //    await Task.Run(() => DoWork(progress));

                    //    // TODO: Do something after all calculations
                    //    //materialProgressBar1.Maximum = 100;    
                    //    richtxtFilePath.Text = "";
                    //    select_billing();
                    //    btnFowardtoFinish.Text = "FOWARD TO - FOR COST APP";
                    //    btnFowardtoFinish.BackColor = Color.ForestGreen;
                    //}

                    if (string.IsNullOrWhiteSpace(richtxtFilePath.Text))
                    {
                        MessageBox.Show("Please select a file.");
                    }
                    else
                    {
                        // Extract file name and directory
                        string input = richtxtFilePath.Text;
                        string source1Path = Path.GetDirectoryName(input);
                        string filename = Path.GetFileName(input);

                        // Define target directory
                        string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD BILLING DETAILS\"
                                            + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling + @"\";

                        // Ensure the directory exists
                        Directory.CreateDirectory(targetPath);

                        // Define destination file name (renaming to include "ORS")
                        string newFileName = Path.GetFileNameWithoutExtension(filename) + "ORS" + Path.GetExtension(filename);
                        string destFile = Path.Combine(targetPath, newFileName);

                        // Copy file to the target location
                        File.Copy(input, destFile, true);

                        // Store the file path in the database
                        string fileLink = targetPath + newFileName;
                        string sqlInsert = "INSERT INTO [dbo].[Tbl_Billing_Details] (Transnum, [Billing Incharge], FileLink, [Date Uploaded], [Show]) " +
                                           "VALUES (@Transnum, @BillingIncharge, @FileLink, @DateUploaded,@Show)";


                        using (SqlConnection conn = new SqlConnection(connection.conString))
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand(sqlInsert, conn))
                            {
                                cmd.Parameters.AddWithValue("@Transnum", FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling);
                                cmd.Parameters.AddWithValue("@BillingIncharge", FRM_DOCUMENTS_VIEWINGPAGE.uploadingbilling_incharge);
                                cmd.Parameters.AddWithValue("@FileLink", fileLink);
                                cmd.Parameters.AddWithValue("@DateUploaded", DateTime.Now);
                                cmd.Parameters.AddWithValue("@Show", "👁️");
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Retrieve all uploaded files from the database for this transaction
                        List<string> fileLinks = new List<string>();
                        string sqlSelect = "SELECT FileLink FROM [dbo].[Tbl_Billing_Details] WHERE Transnum = @Transnum";
                       
                        using (SqlConnection conn = new SqlConnection(connection.conString))
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand(sqlSelect, conn))
                            {
                                cmd.Parameters.AddWithValue("@Transnum", FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling);
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    
                                }
                            }
                        }

                        // Display all attached files
                        //MessageBox.Show("Attached files:\n" + string.Join("\n", fileLinks), "Files Attached");

                        // Progress bar update (async task)
                        DataProgressBar.Step = 2;
                        var progress = new Progress<int>(v => { DataProgressBar.Value = v; });
                        await Task.Run(() => DoWork(progress));

                        // Clear UI
                        richtxtFilePath.Text = "";
                        select_billing();
                        btnFowardtoFinish.Text = "FOWARD TO - FOR COST APP";
                        btnFowardtoFinish.BackColor = Color.ForestGreen;
                    }
                }
                else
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
                        string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD BILLING DETAILS\" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadbilling + @"\";
                        //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                        // Use Path class to manipulate file and directory paths.
                        string source1File = System.IO.Path.Combine(source1Path, filename);
                        string destFile = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                        // To copy a folder's contents to a new location:
                        // Create a new target folder.
                        // If the directory already exists, this method does not create a new directory.
                        System.IO.Directory.CreateDirectory(targetPath);
                        link = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                        string loa_application_form = "Insert into [dbo].[Tbl_Billing_Details] (Transnum,[Billing Incharge],FileLink,[Date Uploaded],[Show])values('" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadbilling + "','" + FRM_UPDATE_CARGOREQUEST.uploadingbilling_incharge + "','" + targetPath + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "','" + DateTime.Now.ToString() + "',N'👁️')";
                        CRUD.CUD(loa_application_form);

                        // To copy a file to another location and
                        // overwrite the destination file if it already exists.
                        System.IO.File.Copy(source1File, destFile, true);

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
                        select_billing();                      
                        btnFowardtoFinish.Text = "FOWARD TO - FOR COST APP";
                        btnFowardtoFinish.BackColor = Color.ForestGreen;
                    }
                }
            }
            else
            {
                MessageBox.Show("PDF file format only, Kindly browse new file.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
            builder.Append("<h2>[ORS] DOCUMENT REQUEST FOR COST APPLICATION</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you ORS Billing is now available and can proceed cost application.<br>");
            builder.Append("Please upload once available.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + lbltransnum.Text + " </font> </b>  is pending For Cost App. ");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + FRM_DELIVERED_DOCUMENT.DDBudgetController + " (" + FRM_DELIVERED_DOCUMENT.DDSection + ", " + FRM_DELIVERED_DOCUMENT.DDCostCenter + ") "); builder.Append("<br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_qtydocument = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_Document_Details] where Section = '" + FRM_DELIVERED_DOCUMENT.DDSection + "' AND [TransacNum] = '" + lbltransnum.Text + "'";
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
            builder.Append("Requestor " + FRM_DELIVERED_DOCUMENT.DDBudgetController + " submitted Document Request For Cost App " + DateTime.Now + "");
            builder.Append("<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            innerStringx = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtox = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox = String.Join(", ", emailtox.ToArray());
            SENDEMAIL_URGENT_EW(tempModel_tox, "", "[BIPH_ORS] - Document Request For Cost Application");
        }

        void SENDEMAIL_URGENT_EW(string WhoToEmail2, string CC_to2, string subject2)
        {

            //emailtosx = WhoToEmail2;

            //if (emailtosx == "")
            //{
            //    MessageBox.Show("Please type your email address!");
            //}
            //else
            //{
            //    try
            //    {
            //        //Email structure.
            //        MailMessage mail = new MailMessage();
            //        mail.Headers.Add("Importance", "High");
            //        mail.From = new MailAddress("ORS@brother-biph.com.ph");
            //        mail.To.Add(FRM_DELIVERED_DOCUMENT.DDRequestorEmail);
            //        mail.CC.Add(FormatMultipleEmailAddresses(emailtosx));
            //        SmtpClient client = new SmtpClient();
            //        client.Port = 25;
            //        client.DeliveryMethod = SmtpDeliveryMethod.Network;
            //        client.UseDefaultCredentials = false;
            //        client.Host = "10.113.10.1";
            //        mail.Subject = subject2;
            //        mail.Attachments.Add(new Attachment(link));
            //        mail.Body = innerStringx;
            //        mail.IsBodyHtml = true;
            //        client.Send(mail);
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error " + ex.Message);
            //    }

            //}


            emailtosx = WhoToEmail2;

            if (string.IsNullOrEmpty(emailtosx))
            {
                MessageBox.Show("Please type your email address!");
                return;
            }

            try
            {
                // Email structure
                MailMessage mail = new MailMessage();
                mail.Headers.Add("Importance", "High");
                mail.From = new MailAddress("ORS@brother-biph.com.ph");
                mail.To.Add(FRM_DELIVERED_DOCUMENT.DDRequestorEmail);
                mail.CC.Add(FormatMultipleEmailAddresses(emailtosx));
                mail.Subject = subject2;
                mail.Body = innerStringx;
                mail.IsBodyHtml = true;

                // Retrieve file paths from the database and attach them
                List<string> filePaths = RetrieveAttachmentsFromDatabase();
                foreach (string filePath in filePaths)
                {
                    mail.Attachments.Add(new Attachment(filePath));
                }

                // Send email
                SmtpClient client = new SmtpClient
                {
                    Port = 25,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Host = "10.113.10.1"
                };
                client.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        List<string> RetrieveAttachmentsFromDatabase()
        {
            List<string> filePaths = new List<string>();
            string connectionString = connection.conString;
            string query = "SELECT FileLink FROM Tbl_Billing_Details WHERE [Transnum] = '" + lbltransnum.Text + "'"; // Modify your query

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string filePath = reader["FileLink"].ToString();

                        // Check if file exists before adding
                        if (File.Exists(filePath))
                        {
                            filePaths.Add(filePath);
                        }
                    }
                }
            }

            return filePaths;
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

        private void forcostapp_email_cargo()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] CARGO REQUEST FOR COST APPLICATION</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you ORS Billing is now available and can proceed cost application.<br>");
            builder.Append("Please upload once available.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color=blue>" + lbltransnum.Text + "</font></b>  is pending For Cost App. <br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + FRM_DELIVERED_CARGO.DCBudgetController + " " + "(" + FRM_DELIVERED_CARGO.DCSection + "," + FRM_DELIVERED_CARGO.DCLocalNumber + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where BudgetController = '" + FRM_DELIVERED_CARGO.DCBudgetController + "' AND Section = '" + FRM_DELIVERED_CARGO.DCSection + "' AND [TransacNum] = '" + lbltransnum.Text + "'";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc1 = CRUD.dt.Rows[0]["Description of Goods"].ToString();
            //foreach (DataRow rows in CRUD.dt.Rows)
            //{
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + FRM_DELIVERED_CARGO.DCTotalNoOfBox + "</td>";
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
            builder.Append("" + FRM_DELIVERED_CARGO.DCBudgetController + " submitted Cargo Request For Cost App " + DateTime.Now.ToString() + "<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

            innerStringx1 = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtosx1 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox1 = String.Join(", ", emailtosx1.ToArray());
            SENDEMAIL_URGENT2(tempModel_tox1, "", "[BIPH_ORS]  - Cargo Request For Cost Application");
        }

        void SENDEMAIL_URGENT2(string WhoToEmail2, string CC_to2, string subject2)
        {
            //emailtosx1 = WhoToEmail2;

            //if (emailtosx1 == "")
            //{
            //    MessageBox.Show("Please type your email address!");
            //}
            //else
            //{
            //    try
            //    {
            //        //Email structure.
            //        MailMessage mail = new MailMessage();
            //        mail.Headers.Add("Importance", "High");
            //        mail.From = new MailAddress("ORS@brother-biph.com.ph");
            //        mail.To.Add(FRM_DELIVERED_CARGO.DCRequestorEmail);
            //        mail.CC.Add(FormatMultipleEmailAddresses2(emailtosx1));
            //        SmtpClient client = new SmtpClient();
            //        client.Port = 25;
            //        client.DeliveryMethod = SmtpDeliveryMethod.Network;
            //        client.UseDefaultCredentials = false;
            //        client.Host = "10.113.10.1";
            //        mail.Subject = subject2;
            //        mail.Attachments.Add(new Attachment(link));
            //        mail.Body = innerStringx1;
            //        mail.IsBodyHtml = true;
            //        client.Send(mail);
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Error " + ex.Message);
            //    }
            //}

            emailtosx = WhoToEmail2;

            if (string.IsNullOrEmpty(emailtosx))
            {
                MessageBox.Show("Please type your email address!");
                return;
            }

            try
            {
                // Email structure
                MailMessage mail = new MailMessage();
                mail.Headers.Add("Importance", "High");
                mail.From = new MailAddress("ORS@brother-biph.com.ph");
                mail.To.Add(FRM_DELIVERED_CARGO.DCRequestorEmail);
                mail.CC.Add(FormatMultipleEmailAddresses(emailtosx));
                mail.Subject = subject2;
                mail.Body = innerStringx1;
                mail.IsBodyHtml = true;

                // Retrieve file paths from the database and attach them
                List<string> filePaths = RetrieveAttachmentsFromDatabasecargo();
                foreach (string filePath in filePaths)
                {
                    mail.Attachments.Add(new Attachment(filePath));
                }

                // Send email
                SmtpClient client = new SmtpClient
                {
                    Port = 25,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Host = "10.113.10.1"
                };
                client.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        List<string> RetrieveAttachmentsFromDatabasecargo()
        {
            List<string> filePaths = new List<string>();
            string connectionString = connection.conString;
            string query = "SELECT FileLink FROM [dbo].[Tbl_Billing_Details] WHERE [TransNum] = '" + lbltransnum.Text + "'"; // Modify your query

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string filePath = reader["FileLink"].ToString();

                        // Check if file exists before adding
                        if (File.Exists(filePath))
                        {
                            filePaths.Add(filePath);
                        }
                    }
                }
            }

            return filePaths;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_UPLOAD_BILLINGDETAILS_MouseDown(object sender, MouseEventArgs e)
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

        private void update_forcost_app()
        {
            if (lblRequestype.Text == "DOCUMENT 👁️")
            {               
                    string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FOR COST APP' WHERE [SYSTEM TRANSACTION] = '" + lbltransnum.Text + "'";
                    BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);
                    FRM_DELIVERED_DOCUMENT._instance.select_delivered();
                    CHILDFRM_DELIVERED_CATEGORY._instance.countall_tbl_masterlist_delivered();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.doc_close_me();
            }
            else
            {              
                    string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FOR COST APP' WHERE [SYSTEM TRANSACTION] = '" + lbltransnum.Text + "'";
                    BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);
                    FRM_DELIVERED_CARGO._instance.select_delivered_cargo();
                    CHILDFRM_DELIVERED_CATEGORY._instance.countall_tbl_masterlist_delivered();
                    FRM_UPDATE_CARGOREQUEST._instance.cargo_close_me();   
            }
        }

        private void btnFowardtoFinish_Click(object sender, EventArgs e)
        {

            if (btnFowardtoFinish.Text == "FOWARD TO - FINISHED REQUEST")
            {
                //No billing proceed to finished request
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to end this request? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialogResult == DialogResult.Yes)
                {
                    if (lblRequestype.Text == "DOCUMENT 👁️")
                    {
                        if (txtWaybill.Text == "" || txtCurrency.Text == "" || txtCost.Text == "")
                        {
                            MessageBox.Show("Please fill the blanks provided in Billing Details.", "Notice.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            return;
                        }
                        else
                        {
                            upload_na_billing_documents();
                            upload_na_forcostapp_documents();
                            insert_billingdetails();
                            // TODO: Do something after all calculations
                            //materialProgressBar1.Maximum = 100;    
                            richtxtFilePath.Text = "";

                            string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FINISHED',[APPROVER ID] = '99' WHERE [SYSTEM TRANSACTION] = '" + lbltransnum.Text + "'";
                            BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);

                            MessageBox.Show("Billing Details Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            FRM_DELIVERED_DOCUMENT._instance.select_delivered();
                            CHILDFRM_DELIVERED_CATEGORY._instance.countall_tbl_masterlist_delivered();
                            FRM_DOCUMENTS_VIEWINGPAGE._instance.doc_close_me();
                            this.Close();
                        }
                        
                    }
                    else
                    {
                        if (txtWaybill.Text == "" || txtCurrency.Text == "" || txtCost.Text == "")
                        {
                            MessageBox.Show("Please fill the blanks provided in Billing Details.", "Notice.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            return;
                        }
                        else
                        {
                            upload_na_billing_cargo();
                            upload_na_forcostapp_cargo();
                            insert_billingdetails();
                            // TODO: Do something after all calculations
                            //materialProgressBar1.Maximum = 100;    
                            richtxtFilePath.Text = "";

                            string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FINISHED',[APPROVER ID] = '99' WHERE [SYSTEM TRANSACTION] = '" + lbltransnum.Text + "'";
                            BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);

                            MessageBox.Show("Billing Details Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            FRM_DELIVERED_CARGO._instance.select_delivered_cargo();
                            CHILDFRM_DELIVERED_CATEGORY._instance.countall_tbl_masterlist_delivered();
                            FRM_UPDATE_CARGOREQUEST._instance.cargo_close_me();
                            this.Close();
                        }                        
                    }
                }
                else
                {

                }
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show("Are you sure you want to proceed the billing documents? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.Yes)
                {
                    if (lblRequestype.Text == "DOCUMENT 👁️")
                    {
                        if (txtWaybill.Text == "" || txtCurrency.Text == "" || txtCost.Text == "")
                        {
                            MessageBox.Show("Please fill the blanks provided in Billing Details.", "Notice.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            return;
                        }
                        else
                        {
                            forcostapp_email();
                            update_forcost_app();
                            insert_billingdetails();
                            MessageBox.Show("Billing Details Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            this.Close();
                        }
                        
                    }
                    else
                    {
                        if (txtWaybill.Text == "" || txtCurrency.Text == "" || txtCost.Text == "")
                        {
                            MessageBox.Show("Please fill the blanks provided in Billing Details.", "Notice.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            return;
                        }
                        else
                        {
                            forcostapp_email_cargo();
                            update_forcost_app();
                            insert_billingdetails();
                            MessageBox.Show("Billing Details Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                            this.Close();
                        }                      
                    }                    
                }
                else
                {

                }

            }          
        }

        public void insert_billingdetails()
        {
            //if(txtWaybill.Text == "" || txtCurrency.Text == "" || txtCost.Text == "")
            //{
            //    MessageBox.Show("Please fill the blanks provided.", "Notice.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            //}
            //else
            //{
        //}
                string insert_tbladditional_billing = "INSERT INTO [dbo].[Tbl_Additional_Billing_Details] ([TransacNum],[WaybillNo],[ATDPort],[BillingReceivedDate],[Currency],[Cost]) VALUES ('" + lbltransnum.Text + "','" + txtWaybill.Text + "','" + datetimeATD.Value.ToString("yyyy-MM-dd") + "','" + datetimeBillingReceived.Value.ToString("yyyy-MM-dd") + "','" + txtCurrency.Text + "','" + txtCost.Text + "')";
                CRUD.CUD(insert_tbladditional_billing);
            //}


           
        }


        public void upload_na_billing_documents()
        {
            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            int index = input.LastIndexOf("\\");
            if (index > 0)
            {
                input = input.Substring(0, index);
            }

            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD BILLING DETAILS\" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename);
            string destFile = System.IO.Path.Combine(targetPath, filename);


            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);
            link = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

            string loa_application_form = "Insert into [dbo].[Tbl_Billing_Details] (Transnum,[Billing Incharge],FileLink,[Date Uploaded])values('" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling + "','" + FRM_DOCUMENTS_VIEWINGPAGE.uploadingbilling_incharge + "','" + targetPath + "','" + DateTime.Now.ToString() + "')";
            CRUD.CUD(loa_application_form);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);
        }

        public void upload_na_billing_cargo()
        {
            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            int index = input.LastIndexOf("\\");
            if (index > 0)
            {
                input = input.Substring(0, index);
            }

            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD BILLING DETAILS\" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadbilling + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename);
            string destFile = System.IO.Path.Combine(targetPath, filename);

            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);
            link = System.IO.Path.Combine(targetPath, filename);

            string loa_application_form = "Insert into [dbo].[Tbl_Billing_Details] (Transnum,[Billing Incharge],FileLink,[Date Uploaded])values('" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadbilling + "','" + FRM_UPDATE_CARGOREQUEST.uploadingbilling_incharge + "','" + targetPath + filename + "','" + DateTime.Now.ToString() + "')";
            CRUD.CUD(loa_application_form);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);
        }

        public void upload_na_forcostapp_documents()
        {
            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            int index = input.LastIndexOf("\\");
            if (index > 0)
            {
                input = input.Substring(0, index);
            }

            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD FOR COST APPLICATION\" + lbltransnum.Text + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename);
            string destFile = System.IO.Path.Combine(targetPath, filename);

            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);

            string for_cost_app = "Insert into [dbo].[Tbl_For_Cost_Application] ([Transnum],[Incharge],[FileLink],[Date Uploaded])values('" + FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadbilling + "','" + FRM_DOCUMENTS_VIEWINGPAGE.uploadingbilling_incharge + "','" + targetPath + filename + "','" + DateTime.Now.ToString() + "')";
            CRUD.CUD(for_cost_app);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);
        }

        public void upload_na_forcostapp_cargo()
        {
            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            int index = input.LastIndexOf("\\");
            if (index > 0)
            {
                input = input.Substring(0, index);
            }

            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\NAlogodontdelete.pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD FOR COST APPLICATION\" + lbltransnum.Text + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename);
            string destFile = System.IO.Path.Combine(targetPath, filename);

            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);

            string for_cost_app = "Insert into [dbo].[Tbl_For_Cost_Application] ([Transnum],[Incharge],[FileLink],[Date Uploaded])values('" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadbilling + "','" + FRM_UPDATE_CARGOREQUEST.uploadingbilling_incharge + "','" + targetPath + filename + "','" + DateTime.Now.ToString() + "')";
            CRUD.CUD(for_cost_app);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);
        }

        string FileLink;
        private void dtg_billing_view_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                try
                {
                    
                }
                catch
                {

                }
            }
            else if (e.ColumnIndex == 5)
            {
                try
                {
                    FileLink = dtg_billing_view.Rows[e.RowIndex].Cells["FileLink"].Value.ToString();
                    webViewpdf.Navigate(FileLink);
                }
                catch
                {

                }
            }
        }

        private void dtg_billing_view_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_billing_view.Rows[e.RowIndex].Cells[5].Style.Font = new Font("Microsoft Sans Serif", 15);
            dtg_billing_view.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.MediumAquamarine;
        }
    }

}
