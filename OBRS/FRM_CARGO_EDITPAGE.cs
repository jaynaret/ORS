using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
    public partial class FRM_CARGO_EDITPAGE : Form
    {
        public static FRM_CARGO_EDITPAGE _instance;
        public FRM_CARGO_EDITPAGE()
        {
            _instance = this;
            InitializeComponent();
        }
   
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_CARGO_EDITPAGE_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_CARGO_EDITPAGE_Load(object sender, EventArgs e)
        {

        }

        private void select_itemdescription()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + BPS_LOGIN.SECTION + "' and TransacNum = '"+ lblInvoice .Text+ "' and BudgetController = '"+FRM_REQUESTNOTIF_CARGO.CBudgetController+"'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
        }

        private void select_itemdescription2()
        {
            string select_itemdescription2 = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + FRM_FINISHED_CARGOREQUEST.FSection + "' and TransacNum = '" + lblInvoice.Text + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdesc2, select_itemdescription2);
            this.dtg_itemdesc2.Columns["ID"].Visible = false;
            this.dtg_itemdesc2.Columns["TransacNum"].Visible = false;
            this.dtg_itemdesc2.Columns["RequestType"].Visible = false;
            this.dtg_itemdesc2.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            this.dtg_itemdesc2.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdesc2.Columns["Section"].Visible = false;
            this.dtg_itemdesc2.Columns["BudgetController"].Visible = false;
            this.dtg_itemdesc2.Columns["Currency"].Visible = false;
            this.dtg_itemdesc2.Columns["Unit Value"].Visible = false;
            this.dtg_itemdesc2.Columns["Total Amount"].Visible = false;
        }

        private void select_cargodetails()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where SECTION = '" + FRM_FINISHED_CARGOREQUEST.FSection + "' and TransacNum = '" + lblInvoice.Text + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;                   
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
          
        }

        private void select_itemdescription_forloa()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + FRM_FINISHED_CARGOREQUEST.FSection + "' and TransacNum = '" + lblInvoice.Text + "' and BudgetController = '" + FRM_FINISHED_CARGOREQUEST.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void select_itemdescription2_forloa()
        {
            string select_itemdescription2 = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + FRM_FINISHED_CARGOREQUEST.FSection + "' and TransacNum = '" + lblInvoice.Text + "' and BudgetController = '" + FRM_FINISHED_CARGOREQUEST.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdesc2, select_itemdescription2);
            this.dtg_itemdesc2.Columns["ID"].Visible = false;
            this.dtg_itemdesc2.Columns["TransacNum"].Visible = false;
            this.dtg_itemdesc2.Columns["RequestType"].Visible = false;
            this.dtg_itemdesc2.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            this.dtg_itemdesc2.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdesc2.Columns["Section"].Visible = false;
            this.dtg_itemdesc2.Columns["BudgetController"].Visible = false;
            this.dtg_itemdesc2.Columns["Currency"].Visible = false;
            this.dtg_itemdesc2.Columns["Unit Value"].Visible = false;
            this.dtg_itemdesc2.Columns["Total Amount"].Visible = false;
            this.dtg_itemdesc2.Columns["Modify"].Visible = false;
        }

        private void select_cargodetails_forloa()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where SECTION = '" + FRM_FINISHED_CARGOREQUEST.FSection + "' and TransacNum = '" + lblInvoice.Text + "' and BudgetController = '" + FRM_FINISHED_CARGOREQUEST.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
        }
 
        private void dtg_itemdescription_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }

        private void dtg_itemdesc2_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
           // dtg_itemdesc2.Columns[2].Frozen = true;
        }

        private void dtg_LoaAppdetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
           // dtg_LoaAppdetails.Columns[2].Frozen = true;
        }

        public void load_forloa_details()
        {
            lblInvoice.Text = FRM_FINISHED_CARGOREQUEST.FTransnum;
            lblInvoice2.Text = FRM_FINISHED_CARGOREQUEST.FTransnum;
            lblDate.Text = FRM_FINISHED_CARGOREQUEST.FDateReceived;
            lblDate2.Text = FRM_FINISHED_CARGOREQUEST.FDateReceived;
            lblTypeofInvoice2.Text = FRM_FINISHED_CARGOREQUEST.FTypeOfInvoice;
            lblTypeofInvoice.Text = FRM_FINISHED_CARGOREQUEST.FTypeOfInvoice;
            lblTypeofInvoice.Text = FRM_FINISHED_CARGOREQUEST.FTypeOfInvoice;
            lblConsignee.Text = FRM_FINISHED_CARGOREQUEST.FCompanyName;
            lblConsignee2.Text = FRM_FINISHED_CARGOREQUEST.FCompanyName;
            lblAddress.Text = FRM_FINISHED_CARGOREQUEST.FAddress;
            lblAddress2.Text = FRM_FINISHED_CARGOREQUEST.FAddress;
            lblContactNumber.Text = FRM_FINISHED_CARGOREQUEST.FContactNumber;
            lblContactNumber2.Text = FRM_FINISHED_CARGOREQUEST.FContactNumber;
            lblContactPerson.Text = FRM_FINISHED_CARGOREQUEST.FContactPerson;
            lblContactPerson2.Text = FRM_FINISHED_CARGOREQUEST.FContactPerson;
            lblShipment.Text = FRM_FINISHED_CARGOREQUEST.FShipmentMode;
            lblShipment2.Text = FRM_FINISHED_CARGOREQUEST.FShipmentMode;
            lblShipment3.Text = FRM_FINISHED_CARGOREQUEST.FShipmentMode;
            lblShipment4.Text = FRM_FINISHED_CARGOREQUEST.FShipmentMode;
            lblShipment5.Text = FRM_FINISHED_CARGOREQUEST.FShipmentMode;
            lblShipment6.Text = FRM_FINISHED_CARGOREQUEST.FShipmentMode;
            lblIncoterms.Text = FRM_FINISHED_CARGOREQUEST.FIncoterms;
            lblTotalWeight.Text = FRM_FINISHED_CARGOREQUEST.FTotalWeight;
            lblTotalQty.Text = FRM_FINISHED_CARGOREQUEST.FTotalQtyPcs;
            lblTotalAmount.Text = '$' + FRM_FINISHED_CARGOREQUEST.FTotalAmount;
            lblTotalGrossWeightPL.Text = FRM_FINISHED_CARGOREQUEST.FTotalWeight;
            lblTotalQuantityPL.Text = FRM_FINISHED_CARGOREQUEST.FTotalQtyPcs;
            lblTotalVolumePL.Text = FRM_FINISHED_CARGOREQUEST.FTotalVolumem3;
            lblTotalBoxPL.Text = FRM_FINISHED_CARGOREQUEST.FTotalNoOfBox;
           

            select_itemdescription_forloa();
            select_itemdescription2_forloa();
            select_cargodetails_forloa();
            check_loa_app();

            lblBudgetController.Text = FRM_FINISHED_CARGOREQUEST.FBudgetController;
        }

        private void check_loa_app()
        {
            bool btn_viewloa = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_LOA_Application where Transnum = '" + lblInvoice.Text + "'";
            btn_viewloa = CRUD.RETRIEVESINGLE(Validation);
            if (btn_viewloa == true)
            {
                btnDownloadLoa.Visible = true;
            }
            else
            {
                btnDownloadLoa.Visible = false;
            }
        }

        public void load_cargosectiospv_approval()
        {
            lblInvoice.Text = FRM_REQUESTNOTIF_CARGO.CTransnum;
            lblInvoice2.Text = FRM_REQUESTNOTIF_CARGO.CTransnum;
            lblDate.Text = FRM_REQUESTNOTIF_CARGO.CDateReceived;
            lblDate2.Text = FRM_REQUESTNOTIF_CARGO.CDateReceived;
            lblTypeofInvoice2.Text = FRM_REQUESTNOTIF_CARGO.CTypeOfInvoice;
            lblTypeofInvoice.Text = FRM_REQUESTNOTIF_CARGO.CTypeOfInvoice;
            lblTypeofInvoice.Text = FRM_REQUESTNOTIF_CARGO.CTypeOfInvoice;
            lblConsignee.Text = FRM_REQUESTNOTIF_CARGO.CCompanyName;
            lblConsignee2.Text = FRM_REQUESTNOTIF_CARGO.CCompanyName;
            lblAddress.Text = FRM_REQUESTNOTIF_CARGO.CAddress;
            lblAddress2.Text = FRM_REQUESTNOTIF_CARGO.CAddress;
            lblContactNumber.Text = FRM_REQUESTNOTIF_CARGO.CContactNumber;
            lblContactNumber2.Text = FRM_REQUESTNOTIF_CARGO.CContactNumber;
            lblContactPerson.Text = FRM_REQUESTNOTIF_CARGO.CContactPerson;
            lblContactPerson2.Text = FRM_REQUESTNOTIF_CARGO.CContactPerson;
            lblShipment.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            lblShipment2.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            lblShipment3.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            lblShipment4.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            lblShipment5.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            lblShipment6.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            lblIncoterms.Text = FRM_REQUESTNOTIF_CARGO.CIncoterms;
            lblTotalWeight.Text = FRM_REQUESTNOTIF_CARGO.CTotalWeight;
            lblTotalQty.Text = FRM_REQUESTNOTIF_CARGO.CTotalQtyPcs;
            lblTotalAmount.Text = '$' + FRM_REQUESTNOTIF_CARGO.CTotalAmount;

            lblTotalGrossWeightPL.Text = FRM_REQUESTNOTIF_CARGO.CTotalWeight;
            lblTotalQuantityPL.Text = FRM_REQUESTNOTIF_CARGO.CTotalQtyPcs;
            lblTotalVolumePL.Text = FRM_REQUESTNOTIF_CARGO.CTotalVolumem3;
            lblTotalBoxPL.Text = FRM_REQUESTNOTIF_CARGO.CTotalNoOfBox;

            select_itemdescription();
            select_itemdescription2();
            select_cargodetails();

            lblBudgetController.Text = FRM_REQUESTNOTIF_CARGO.CBudgetController;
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
        string itemdescription;
        private void btnDownloadPDF_Click(object sender, EventArgs e)
        {
            string select_itemdescription = "SELECT TOP(1) * from [dbo].[Tbl_Masterlist_ItemDescription] WHERE [TransacNum] = '"+ lblInvoice .Text + "'";
            CRUD.RETRIEVESINGLE(select_itemdescription);
            itemdescription = CRUD.dt.Rows[0]["Description of Goods"].ToString();

            oXL = new Microsoft.Office.Interop.Excel.Application();
            oXL.Visible = true;

            oWB = oXL.Workbooks.Open(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\"+ itemdescription + "_"+ lblInvoice.Text+".xlsx");
            oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
            oSheet = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
            int intRow = 0;

            
            dtg_esignature.DataSource = null;
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;"))
            {
                string sql = "Select TOP(1) * from V_ORS_ft_AprvSystem where [SYSTEM TRANSACTION] = '" + lblInvoice.Text + "' order by approvalseq desc";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(ds);
                dtg_esignature.DataSource = ds.Tables[0];
                dtg_esignature.AllowUserToResizeColumns = true;
                dtg_esignature.AllowUserToOrderColumns = true;
                dtg_esignature.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                //dgvDropDown.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
                //dgvDropDown.ColumnHeadersDefaultCellStyle.ForeColor = Color.DarkGray;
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
                //string select_tbl_esignature = "select * from V_ORS_ft_AprvSystem";
                //CRUD.RETRIEVESINGLE(select_tbl_esignature);
                //employeename =CRUD.dt.Rows[0][""]

                Microsoft.Office.Interop.Excel.Range oRangesss = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[80, 7];              
                float Leftsss = (float)((double)oRangesss.Left) + 30;
                float Topsss = (float)((double)oRangesss.Top);
                const float ImageSizesss = 80;

                Microsoft.Office.Interop.Excel.Range oRangesss2 = (Microsoft.Office.Interop.Excel.Range)oSheet2.Cells[74, 7];
                float Leftsss2 = (float)((double)oRangesss2.Left) + 30;
                float Topsss2 = (float)((double)oRangesss2.Top);
                const float ImageSizesss2 = 80;

                pictureBox2.Image.Save(@"C:\OBRS\TEMP\" + approvedby + ".png", ImageFormat.Png);
                oSheet.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss, Topsss, ImageSizesss, ImageSizesss);
                oSheet2.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss2, Topsss2, ImageSizesss2, ImageSizesss2);
                oSheet.Cells[83, 7] = approvedby;
                oSheet2.Cells[77, 7] = approvedby;

                File.Delete(@"C:\OBRS\TEMP\" + approvedby + ".png");
                oWB.SaveAs(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\"+ "F_Cargo_"+ lblInvoice.Text+".xlsx");
                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\" + "F_Cargo_" + lblInvoice.Text  + ".pdf");

                oilink = @"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\" + "F_Cargo_" + lblInvoice.Text +"";

                oWB.Close();
                oXL.Quit();
                generate_email_forpdfattachment();
                MessageBox.Show("Downloaded PDF sent via Email.", "SucCess.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
           
        }

        public static string transanum_to_viewloa = "";
        public static string pezaincharge_to_viewloa = "";
        private void btnDownloadLoa_Click(object sender, EventArgs e)
        {
            pezaincharge_to_viewloa = FRM_FINISHED_CARGOREQUEST.FBudgetController;
            transanum_to_viewloa = lblInvoice.Text;
            FRM_VIEWING_OF_LOA a = new FRM_VIEWING_OF_LOA();
            FRM_VIEWING_OF_LOA._instance.finished_loa_request();
            a.ShowDialog();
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
                builder.Append("<br>Dear" +" "+ BPS_LOGIN.FullName + "," + "<br>");
                builder.Append("<br>");
                builder.Append("<br>");
                builder.Append("Good day!");
                builder.Append("<br>");
                builder.Append("<br>");
                // builder.Append("Please view Shipment Request in ORS.<br>");
                // builder.Append("<br>");
                builder.Append("Kindly see and check the attached file above from your requested transaction. <br>");
                builder.Append("<br>");
                builder.Append("Shipment No: <b><font color=blue>" + FRM_FINISHED_CARGOREQUEST.FTransnum + "</font></b>  <br>");
                builder.Append("<br>");

                string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
                mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
                mailBody += "</tr>";

                string select_cargodetails = "SELECT top 1  * FROM Tbl_Masterlist_ItemDescription where BudgetController = '" + FRM_FINISHED_CARGOREQUEST.FBudgetController + "' AND Section = '" + FRM_FINISHED_CARGOREQUEST.FSection + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
                itemdesc = CRUD.dt.Rows[0]["Description of Goods"].ToString();
                //foreach (DataRow rows in CRUD.dt.Rows)
                //{
                mailBody += "<tr align='Center'>";
                mailBody += "<td stlye='color:blue;'>" + FRM_FINISHED_CARGOREQUEST.FTotalQtyPcs + "</td>";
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
                mail.Subject = "[ORS]FINISHED REQUEST PDF FILE";
                mail.Body = innerString;
                mail.IsBodyHtml = true;
                client.Send(mail);
                innerString = null;
                // mailBody = null;
                builder = null;
            }
            catch(Exception e)
            {
               
            }
        }

        public static string Transacnum;
        public static string BudController;

        private void btnViewlabel_Click(object sender, EventArgs e)
        {
            Transacnum = lblInvoice.Text;
            BudController = lblBudgetController.Text;

            FRM_VIEWING_OF_FILE_CARGO2 a = new FRM_VIEWING_OF_FILE_CARGO2();
            FRM_VIEWING_OF_FILE_CARGO2._instance.finished_FINISHED_REQUEST_Cargo2();
            a.ShowDialog();
        }

        public static string Transacnum1;
        public static string section;
        private void btnViewInvoicePacking_Click(object sender, EventArgs e)
        {
            Transacnum1 = lblInvoice.Text;
            section = FRM_FINISHED_CARGOREQUEST.FSection;

            FRM_VIEWING_OF_CARGOPDF a = new FRM_VIEWING_OF_CARGOPDF();
            FRM_VIEWING_OF_CARGOPDF._instance.finished_FINISHED_REQUEST_Cargo_filep2();
            a.ShowDialog();
        }

        public static string Transacnum_billing;
        public static string BudController_billing;
        private void btnViewBilling_Click(object sender, EventArgs e)
        {
            Transacnum_billing = lblInvoice.Text;
            BudController_billing = lblBudgetController.Text;

            FRM_VIEWING_CARGO_BILLING a = new FRM_VIEWING_CARGO_BILLING();
            FRM_VIEWING_CARGO_BILLING._instance.viewing_of_finished_details();
            a.ShowDialog();
        }

        public static string Transacnum_forcostapp;
        public static string BudController_forcostapp;
        private void btnViewForCostApp_Click(object sender, EventArgs e)
        {
            Transacnum_forcostapp = lblInvoice.Text;
            BudController_forcostapp = lblBudgetController.Text;

            FRM_VIEWING_CARGO_FORCOSTAPP a = new FRM_VIEWING_CARGO_FORCOSTAPP();
            FRM_VIEWING_CARGO_FORCOSTAPP._instance.viewing_of_finished_forcostapp_cargo();
            a.ShowDialog();
        }
    }
}
