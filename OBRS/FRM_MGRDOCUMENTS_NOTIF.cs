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
    public partial class FRM_MGRDOCUMENTS_NOTIF : Form
    {
        public FRM_MGRDOCUMENTS_NOTIF()
        {
            InitializeComponent();
        }

        private void FRM_MGRDOCUMENTS_NOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            //load_tbl_masterlist_request_docu();
            cmbxShowEntries.SelectedIndex = 0;
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }



            
        }

        private void dtg_requestnotif_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_requestnotif.Columns[1].Width = 200;
            //dtg_requestnotif.Columns[3].Frozen = true;
            //dtg_requestnotif.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }


        public static string MGRTransacNum;
        public static string MGRRequestType;
        public static string MGRShipmentMode;
        public static string MGRChargeTo;
        public static string MGRIncoterms;
        public static string MGRCostCenter;
        public static string MGRBudgetController;
        public static string MGRPayerAccountNo;
        public static string MGRCompanyName;
        public static string MGRCountry;
        public static string MGRAddress;
        public static string MGRCity;
        public static string MGRPostalCode;
        public static string MGRContactNumber;
        public static string MGRContactPerson;
        public static string MGRCompanyName3rdParty;
        public static string MGRCountry3rdParty;
        public static string MGRAddress3rdParty;
        public static string MGRCity3rdParty;
        public static string MGRPostalCode3rdParty;
        public static string MGRContactNumber3rdParty;
        public static string MGRContactPerson3rdParty;
        public static string MGRRemarks;
        public static string MGRRequestorEmail;
        public static string MGRSection;
        public static string MGRLocalNumber;
        public static string MGRDateReceived;

        private void dtg_requestnotif_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    MGRTransacNum = dtg_requestnotif.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    MGRRequestType = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    MGRShipmentMode = dtg_requestnotif.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    MGRChargeTo = dtg_requestnotif.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    MGRIncoterms = dtg_requestnotif.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    MGRCostCenter = dtg_requestnotif.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    MGRBudgetController = dtg_requestnotif.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    MGRPayerAccountNo = dtg_requestnotif.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    MGRCompanyName = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    MGRCountry = dtg_requestnotif.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    MGRAddress = dtg_requestnotif.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    MGRCity = dtg_requestnotif.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    MGRPostalCode = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    MGRContactNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    MGRContactPerson = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    MGRCompanyName3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    MGRCountry3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    MGRAddress3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    MGRCity3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    MGRPostalCode3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    MGRContactNumber3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    MGRContactPerson3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    MGRRemarks = dtg_requestnotif.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    MGRRequestorEmail = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    MGRSection = dtg_requestnotif.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    MGRLocalNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    MGRDateReceived = dtg_requestnotif.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                   

                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_sectionmgr();
                     a.ShowDialog();
                }
                catch
                {

                }
            }
        }

        private void dtg_requestnotif_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtg_requestnotif.Columns[1].Width = 200;
            dtg_requestnotif.Columns[3].Frozen = true;


            // Change row color based on specific value
            for (int i = 0; i < dtg_requestnotif.RowCount; i++)
            {
                if (dtg_requestnotif.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                {

                    dtg_requestnotif.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                    dtg_requestnotif.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                    dtg_requestnotif.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                    dtg_requestnotif.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                }
                if (dtg_requestnotif.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                {

                    dtg_requestnotif.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    dtg_requestnotif.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                }
            }
        }
    }
}
