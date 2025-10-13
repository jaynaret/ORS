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
    public partial class FRM_DELIVERED_DOCUMENT : Form
    {
        public static FRM_DELIVERED_DOCUMENT _instance;
        public FRM_DELIVERED_DOCUMENT()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_DELIVERED_DOCUMENT_Load(object sender, EventArgs e)
        {
            select_delivered();
        }

        public void select_delivered()
        {

            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'DELIVERED' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_delivered, select_tbltransaction_delivered);
                this.dtg_delivered.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'DELIVERED' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_delivered, select_tbltransaction_delivered);
                this.dtg_delivered.Columns["ID"].Visible = false;
            }

          
        }

        private void dtg_delivered_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_delivered.Columns[1].Width = 200;
            //dtg_delivered.Columns[3].Frozen = true;
            //dtg_delivered.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }

        public static string DDTransacNum;
        public static string DDRequestType;
        public static string DDhipmentMode;
        public static string DDChargeTo;
        public static string DDIncoterms;
        public static string DDCostCenter;
        public static string DDBudgetController;
        public static string DDPayerAccountNo;
        public static string DDCompanyName;
        public static string DDCountry;
        public static string DDAddress;
        public static string DDCity;
        public static string DDPostalCode;
        public static string DDContactNumber;
        public static string DDContactPerson;
        public static string DDCompanyName3rdParty;
        public static string DDCountry3rdParty;
        public static string DDAddress3rdParty;
        public static string DDCity3rdParty;
        public static string DDPostalCode3rdParty;
        public static string DDContactNumber3rdParty;
        public static string DDContactPerson3rdParty;
        public static string DDRemarks;
        public static string DDRequestorEmail;
        public static string DDSection;
        public static string DDLocalNumber;
        public static string DDDateReceived;



        private void dtg_delivered_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    DDTransacNum = dtg_delivered.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    DDRequestType = dtg_delivered.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    DDhipmentMode = dtg_delivered.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    DDChargeTo = dtg_delivered.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    DDIncoterms = dtg_delivered.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    DDCostCenter = dtg_delivered.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    DDBudgetController = dtg_delivered.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    DDPayerAccountNo = dtg_delivered.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    DDCompanyName = dtg_delivered.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    DDCountry = dtg_delivered.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    DDAddress = dtg_delivered.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    DDCity = dtg_delivered.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    DDPostalCode = dtg_delivered.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    DDContactNumber = dtg_delivered.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    DDContactPerson = dtg_delivered.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    DDCompanyName3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    DDCountry3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    DDAddress3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    DDCity3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    DDPostalCode3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    DDContactNumber3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    DDContactPerson3rdParty = dtg_delivered.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    DDRemarks = dtg_delivered.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    DDRequestorEmail = dtg_delivered.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    DDSection = dtg_delivered.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    DDLocalNumber = dtg_delivered.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    DDDateReceived = dtg_delivered.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_delivered();
                    a.ShowDialog();

                }
                catch
                {

                }
            }
        }

        private void dtg_delivered_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtg_delivered.Columns[1].Width = 200;
            dtg_delivered.Columns[3].Frozen = true;


            // Change row color based on specific value
            for (int i = 0; i < dtg_delivered.RowCount; i++)
            {
                if (dtg_delivered.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                {

                    dtg_delivered.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                    dtg_delivered.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                    dtg_delivered.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                    dtg_delivered.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                }
                if (dtg_delivered.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                {

                    dtg_delivered.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    dtg_delivered.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                }
            }
        }
    }
}
