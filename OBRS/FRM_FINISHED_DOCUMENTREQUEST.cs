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
    public partial class FRM_FINISHED_DOCUMENTREQUEST : Form
    {
        public FRM_FINISHED_DOCUMENTREQUEST()
        {
            InitializeComponent();
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }



            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }

            
        }

        private void FRM_FINISHED_DOCUMENTREQUEST_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            //load_tbl_masterlist_request_docu();
            cmbxShowEntries.SelectedIndex = 0;

            if (BPS_LOGIN.SECTION == "SHIP")
            {
                btnDownloadFinished.Visible = true;
            }
            else
            {
                btnDownloadFinished.Visible = false;
            }
        }

        private void dtg_requestnotif_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_requestnotif.Columns[1].Width = 200;
            dtg_requestnotif.Columns[3].Frozen = true;
            dtg_requestnotif.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }

        public static string M1TransacNum;
        public static string M1RequestType;
        public static string M1ShipmentMode;
        public static string M1ChargeTo;
        public static string M1Incoterms;
        public static string M1CostCenter;
        public static string M1BudgetController;
        public static string M1PayerAccountNo;
        public static string M1CompanyName;
        public static string M1Country;
        public static string M1Address;
        public static string M1City;
        public static string M1PostalCode;
        public static string M1ContactNumber;
        public static string M1ContactPerson;
        public static string M1CompanyName3rdParty;
        public static string M1Country3rdParty;
        public static string M1Address3rdParty;
        public static string M1City3rdParty;
        public static string M1PostalCode3rdParty;
        public static string M1ContactNumber3rdParty;
        public static string M1ContactPerson3rdParty;
        public static string M1Remarks;
        public static string M1RequestorEmail;
        public static string M1Section;
        public static string M1LocalNumber;
        public static string M1DateReceived;

        private void dtg_requestnotif_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    M1TransacNum = dtg_requestnotif.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    M1RequestType = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    M1ShipmentMode = dtg_requestnotif.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    M1ChargeTo = dtg_requestnotif.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    M1Incoterms = dtg_requestnotif.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    M1CostCenter = dtg_requestnotif.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    M1BudgetController = dtg_requestnotif.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    M1PayerAccountNo = dtg_requestnotif.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    M1CompanyName = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    M1Country = dtg_requestnotif.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    M1Address = dtg_requestnotif.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    M1City = dtg_requestnotif.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    M1PostalCode = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    M1ContactNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    M1ContactPerson = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    M1CompanyName3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    M1Country3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    M1Address3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    M1City3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    M1PostalCode3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    M1ContactNumber3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    M1ContactPerson3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    M1Remarks = dtg_requestnotif.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    M1RequestorEmail = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    M1Section = dtg_requestnotif.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    M1LocalNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    M1DateReceived = dtg_requestnotif.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_finished();
                    a.ShowDialog();

                }
                catch
                {

                }
            }
        }

        private void btnDownloadFinished_Click(object sender, EventArgs e)
        {
            FRM_DOWNLOAD_FINISHEDREQUEST_DOCS a = new FRM_DOWNLOAD_FINISHEDREQUEST_DOCS();
            //FRM_CARGO_EDITPAGE._instance.load_forloa_details();
            // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
            a.ShowDialog();
        }
    }
}
