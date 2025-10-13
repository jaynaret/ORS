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
    public partial class FRM_ORSDOC_SPVAPPROVAL_NOTIF : Form
    {
        public FRM_ORSDOC_SPVAPPROVAL_NOTIF()
        {
            InitializeComponent();
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }

            
        }

        private void FRM_ORSDOC_SPVAPPROVAL_NOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            //load_tbl_masterlist_request_docu();
            cmbxShowEntries.SelectedIndex = 0;
        }

        private void dtg_requestnotif_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_requestnotif.Columns[1].Width = 200;
            //dtg_requestnotif.Columns[3].Frozen = true;
            //dtg_requestnotif.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }

        public static string STransacNum;
        public static string SRequestType;
        public static string SShipmentMode;
        public static string SChargeTo;
        public static string SIncoterms;
        public static string SCostCenter;
        public static string SBudgetController;
        public static string SPayerAccountNo;
        public static string SCompanyName;
        public static string SCountry;
        public static string SAddress;
        public static string SCity;
        public static string SPostalCode;
        public static string SContactNumber;
        public static string SContactPerson;
        public static string SCompanyName3rdParty;
        public static string SCountry3rdParty;
        public static string SAddress3rdParty;
        public static string SCity3rdParty;
        public static string SPostalCode3rdParty;
        public static string SContactNumber3rdParty;
        public static string SContactPerson3rdParty;
        public static string SRemarks;
        public static string SRequestorEmail;
        public static string SSection;
        public static string SLocalNumber;
        public static string SDateReceived;

        private void dtg_requestnotif_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    STransacNum = dtg_requestnotif.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    SRequestType = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    SShipmentMode = dtg_requestnotif.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    SChargeTo = dtg_requestnotif.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    SIncoterms = dtg_requestnotif.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    SCostCenter = dtg_requestnotif.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    SBudgetController = dtg_requestnotif.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    SPayerAccountNo = dtg_requestnotif.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    SCompanyName = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    SCountry = dtg_requestnotif.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    SAddress = dtg_requestnotif.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    SCity = dtg_requestnotif.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    SPostalCode = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    SContactNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    SContactPerson = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    SCompanyName3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    SCountry3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    SAddress3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    SCity3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    SPostalCode3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    SContactNumber3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    SContactPerson3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    SRemarks = dtg_requestnotif.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    SRequestorEmail = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    SSection = dtg_requestnotif.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    SLocalNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    SDateReceived = dtg_requestnotif.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_orsspv();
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
