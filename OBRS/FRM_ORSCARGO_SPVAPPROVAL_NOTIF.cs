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
    public partial class FRM_ORSCARGO_SPVAPPROVAL_NOTIF : Form
    {
        public FRM_ORSCARGO_SPVAPPROVAL_NOTIF()
        {
            InitializeComponent();
        }

        private void FRM_ORSCARGO_SPVAPPROVAL_NOTIF_Load(object sender, EventArgs e)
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
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '4' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }

            
        }

        private void dtg_requestnotif_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_cargo.Columns[1].Width = 200;
            //dtg_cargo.Columns[3].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }



        public static string ORSSPVTransnum;
        public static string ORSSPVRequestType;
        public static string ORSSPVShipmentMode;
        public static string ORSSPVChargeTo;
        public static string ORSSPVIncoterms;
        public static string ORSSPVCostCenter;
        public static string ORSSPVBudgetController;
        public static string ORSSPVPayerAccountNo;
        public static string ORSSPVCompanyName;
        public static string ORSSPVCountry;
        public static string ORSSPVAddress;
        public static string ORSSPVCity;
        public static string ORSSPVPostalCode;
        public static string ORSSPVContactNumber;
        public static string ORSSPVContactPerson;
        public static string ORSSPVCompanyName3rdParty;
        public static string ORSSPVCountry3rdParty;
        public static string ORSSPVAddress3rdParty;
        public static string ORSSPVCity3rdParty;
        public static string ORSSPVPostalCode3rdParty;
        public static string ORSSPVContactNumber3rdParty;
        public static string ORSSPVContactPerson3rdParty;
        public static string ORSSPVRemarks;
        public static string ORSSPVRequestorEmail;
        public static string ORSSPVSection;
        public static string ORSSPVLocalNumber;
        public static string ORSSPVDateReceived;
        public static string ORSSPVTotalNoOfBox;
        public static string ORSSPVTotalQtyPcs;
        public static string ORSSPVTotalWeight;
        public static string ORSSPVTotalVolumem3;
        public static string ORSSPVPackageType;
        public static string ORSSPVTypeOfInvoice;
        public static string ORSSPVCompanyInvoice;
        public static string ORSSPVAddressInvoice;
        public static string ORSSPVContactNumberInvoice;
        public static string ORSSPVContactPersonInvoice;
        public static string ORSSPVForEvaluation;
        public static string ORSSPVTotalAmount;
        public static string ORSSPVSpecialInstruction;
        public static string ORSSPVContainsDangerous;
        public static string ORSSPVIdentification;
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
                        ORSSPVTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        ORSSPVRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        ORSSPVShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        ORSSPVChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        ORSSPVIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        ORSSPVCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        ORSSPVBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        ORSSPVPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        ORSSPVCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        ORSSPVCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        ORSSPVAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        ORSSPVCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        ORSSPVPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        ORSSPVContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        ORSSPVContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        ORSSPVCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        ORSSPVCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        ORSSPVAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        ORSSPVCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        ORSSPVPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        ORSSPVContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        ORSSPVContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        ORSSPVRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        ORSSPVRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        ORSSPVSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        ORSSPVLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        ORSSPVDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        ORSSPVTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        ORSSPVTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        ORSSPVTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        ORSSPVTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        ORSSPVPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        ORSSPVTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        ORSSPVCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        ORSSPVAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        ORSSPVContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        ORSSPVContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        ORSSPVForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        ORSSPVTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        ORSSPVSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        ORSSPVContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        ORSSPVIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.orsspv_load_details();
                        // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                }
            }
            catch
            {

            }
        }

        private void dtg_cargo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtg_cargo.Columns[1].Width = 200;
            dtg_cargo.Columns[3].Frozen = true;


            // Change row color based on specific value
            for (int i = 0; i < dtg_cargo.RowCount; i++)
            {
                if (dtg_cargo.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                {

                    dtg_cargo.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                    dtg_cargo.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                    dtg_cargo.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                    dtg_cargo.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                }
                if (dtg_cargo.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                {

                    dtg_cargo.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    dtg_cargo.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                }
            }
        }
    }
}
