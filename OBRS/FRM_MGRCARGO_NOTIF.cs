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
    public partial class FRM_MGRCARGO_NOTIF : Form
    {
        public FRM_MGRCARGO_NOTIF()
        {
            InitializeComponent();
        }

        private void FRM_MGRCARGO_NOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            cmbxShowEntries.SelectedIndex = 0;
        }

        
        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '2' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }
         
        }

        private void dtg_requestnotif_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_requestnotif.Columns[1].Width = 200;
            //dtg_requestnotif.Columns[3].Frozen = true;
            //dtg_requestnotif.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }


        public static string MGRTransnum;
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
        public static string MGRTotalNoOfBox;
        public static string MGRTotalQtyPcs;
        public static string MGRTotalWeight;
        public static string MGRTotalVolumem3;
        public static string MGRPackageType;
        public static string MGRTypeOfInvoice;
        public static string MGRCompanyInvoice;
        public static string MGRAddressInvoice;
        public static string MGRContactNumberInvoice;
        public static string MGRContactPersonInvoice;
        public static string MGRForEvaluation;
        public static string MGRTotalAmount;
        public static string MGRSpecialInstruction;
        public static string MGRContainsDangerous;
        public static string MGRIdentification;
        private void dtg_requestnotif_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {

                }
                else
                {
                    if (e.ColumnIndex == 3)
                    {
                        MGRTransnum = dtg_requestnotif.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        MGRRequestType = dtg_requestnotif.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        MGRShipmentMode = dtg_requestnotif.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        MGRChargeTo = dtg_requestnotif.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        MGRIncoterms = dtg_requestnotif.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        MGRCostCenter = dtg_requestnotif.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        MGRBudgetController = dtg_requestnotif.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        MGRPayerAccountNo = dtg_requestnotif.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        MGRCompanyName = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        MGRCountry = dtg_requestnotif.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        MGRAddress = dtg_requestnotif.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        MGRCity = dtg_requestnotif.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        MGRPostalCode = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        MGRContactNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        MGRContactPerson = dtg_requestnotif.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        MGRCompanyName3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        MGRCountry3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        MGRAddress3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        MGRCity3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        MGRPostalCode3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        MGRContactNumber3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        MGRContactPerson3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        MGRRemarks = dtg_requestnotif.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        MGRRequestorEmail = dtg_requestnotif.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        MGRSection = dtg_requestnotif.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        MGRLocalNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        MGRDateReceived = dtg_requestnotif.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        MGRTotalNoOfBox = dtg_requestnotif.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        MGRTotalQtyPcs = dtg_requestnotif.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        MGRTotalWeight = dtg_requestnotif.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        MGRTotalVolumem3 = dtg_requestnotif.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        MGRPackageType = dtg_requestnotif.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        MGRTypeOfInvoice = dtg_requestnotif.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        MGRCompanyInvoice = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        MGRAddressInvoice = dtg_requestnotif.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        MGRContactNumberInvoice = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        MGRContactPersonInvoice = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        MGRForEvaluation = dtg_requestnotif.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        MGRTotalAmount = dtg_requestnotif.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        MGRSpecialInstruction = dtg_requestnotif.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        MGRContainsDangerous = dtg_requestnotif.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        MGRIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.mgr_load_details();
                        //FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                }
            }
            catch
            {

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
