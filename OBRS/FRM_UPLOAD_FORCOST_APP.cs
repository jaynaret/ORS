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
    public partial class FRM_UPLOAD_FORCOST_APP : Form
    {
        public static FRM_UPLOAD_FORCOST_APP _instance;
        public FRM_UPLOAD_FORCOST_APP()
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


        private void FRM_UPLOAD_FORCOST_APP_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_UPLOAD_FORCOST_APP_MouseDown(object sender, MouseEventArgs e)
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

        public void document_forcostapp_details()
        {
            lbltransnum.Text = FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_uploadforcostapp;
            lblRequestype.Text = FRM_FORCOSTAPP_DOCUMENT.FCRequestType;
            lblFullname.Text = FRM_DOCUMENTS_VIEWINGPAGE.uploadforcostapp_incharge;
        }
        public void document_forcostapp_update()
        {
            lbltransnum.Text = FRM_VIEWING_DOC_FORCOSTAPP.transanum_to_updateforcostapp;
            lblRequestype.Text = FRM_FORCOSTAPP_DOCUMENT.FCRequestType;
            lblFullname.Text = FRM_VIEWING_DOC_FORCOSTAPP.updateforcostapp_incharge;
        }

       

        private void update_finished_request()
        {
            //if (lblRequestype.Text == "DOCUMENT 👁️")
            //{
            //    string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FINISHED' WHERE [SYSTEM TRANSACTION] = '" + lbltransnum.Text + "'";
            //    BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);
            //    FRM_DELIVERED_DOCUMENT._instance.select_delivered();
            //    CHILDFRM_DELIVERED_CATEGORY._instance.countall_tbl_masterlist_delivered();
            //    FRM_DOCUMENTS_VIEWINGPAGE._instance.doc_close_me();
            //}
            //else
            //{
            //    string update_status_delivered = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FINISHED' WHERE [SYSTEM TRANSACTION] = '" + lbltransnum.Text + "'";
            //    BPS_LOGIN.CUD_Approval_Insert(update_status_delivered);
            //    FRM_DELIVERED_CARGO._instance.select_delivered_cargo();
            //    CHILDFRM_DELIVERED_CATEGORY._instance.countall_tbl_masterlist_delivered();
            //    FRM_UPDATE_CARGOREQUEST._instance.cargo_close_me();
            //}
        }

        async private void btnUploadFile_Click(object sender, EventArgs e)
        {
            bool select_tblforcostapp = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + lbltransnum.Text + "'";
            select_tblforcostapp = CRUD.RETRIEVESINGLE(Validation);
            if (select_tblforcostapp == true)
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
                    string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD FOR COST APPLICATION\" + lbltransnum.Text + @"\";
                    //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                    // Use Path class to manipulate file and directory paths.
                    string source1File = System.IO.Path.Combine(source1Path, filename);
                    string destFile = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                    // To copy a folder's contents to a new location:
                    // Create a new target folder.
                    // If the directory already exists, this method does not create a new directory.
                    System.IO.Directory.CreateDirectory(targetPath);
                   
                    string for_cost_app = "UPDATE [dbo].[Tbl_For_Cost_Application] SET [FileLink] = '" + targetPath + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "' WHERE [Transnum] = '"+ lbltransnum.Text + "'";
                    CRUD.CUD(for_cost_app);

                    // To copy a file to another location and
                    // overwrite the destination file if it already exists.
                    System.IO.File.Copy(source1File, destFile, true);
                    // comboBox1.Text = "";
                    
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
                    forcostapp_email();
                    //update_forcost_app();

                    MessageBox.Show("For Cost Application Successfully Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.Close();
                    FRM_VIEWING_DOC_FORCOSTAPP._instance.viewcostapp_close_me();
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
                    string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOAD FOR COST APPLICATION\" + lbltransnum.Text + @"\";
                    //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                    // Use Path class to manipulate file and directory paths.
                    string source1File = System.IO.Path.Combine(source1Path, filename);
                    string destFile = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

                    // To copy a folder's contents to a new location:
                    // Create a new target folder.
                    // If the directory already exists, this method does not create a new directory.
                    System.IO.Directory.CreateDirectory(targetPath);
                   
                    string for_cost_app = "Insert into [dbo].[Tbl_For_Cost_Application] ([Transnum],[Incharge],[FileLink],[Date Uploaded])values('" + lbltransnum.Text + "','" + lblFullname.Text + "','" + targetPath + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "','" + DateTime.Now.ToString() + "')";
                    CRUD.CUD(for_cost_app);

                    // To copy a file to another location and
                    // overwrite the destination file if it already exists.
                    System.IO.File.Copy(source1File, destFile, true);
                    // comboBox1.Text = "";
                   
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
                    forcostapp_email();
                    //update_forcost_app();

                    MessageBox.Show("For Cost Application Successfully Uploaded!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    this.Close();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_forcostapp();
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

        string emailtosx1;
        string tempModel_tox2;

        public void forcostapp_email()
        {

            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] FOR COST APPLICATION CHECKING DOCUMENT REQUEST</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Shipping ORS PIC,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Cost Application already created.<br>");
            builder.Append("Kindly login to your ORS account if you want to view or confirm the request.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + lbltransnum.Text + " </font> </b>  is for verification of Cost Application. ");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder.Append("<br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_qtydocument = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_Document_Details] where BudgetController = '" + lblFullname.Text + "' AND Section = '" + BPS_LOGIN.SECTION + "' AND [TransacNum] = '" + lbltransnum.Text + "' ";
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
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            innerStringx = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_ForCostApp_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtox = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox = String.Join(", ", emailtox.ToArray());

            string selectRecipientTo1 = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo1);

            var emailtox2 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox2 = String.Join(", ", emailtox2.ToArray());


            SENDEMAIL_URGENT_EW(tempModel_tox, tempModel_tox2, "[BIPH_ORS] - For Cost Application Checking Document Request");
        }

        void SENDEMAIL_URGENT_EW(string WhoToEmail2, string CC_to2, string subject2)
        {
            emailtosx = WhoToEmail2;
            emailtosx1 = CC_to2;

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
                    mail.CC.Add(FormatMultipleEmailAddresses(emailtosx1));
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
