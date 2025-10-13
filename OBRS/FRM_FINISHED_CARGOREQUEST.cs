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
    public partial class FRM_FINISHED_CARGOREQUEST : Form
    {
        public FRM_FINISHED_CARGOREQUEST()
        {
            InitializeComponent();
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }




            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }

            
        }

        private void FRM_FINISHED_CARGOREQUEST_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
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

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_cargo.Columns[1].Width = 175;
            dtg_cargo.Columns[3].Frozen = true;
            dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }


        public static string FTransnum;
        public static string FRequestType;
        public static string FShipmentMode;
        public static string FChargeTo;
        public static string FIncoterms;
        public static string FCostCenter;
        public static string FBudgetController;
        public static string FPayerAccountNo;
        public static string FCompanyName;
        public static string FCountry;
        public static string FAddress;
        public static string FCity;
        public static string FPostalCode;
        public static string FContactNumber;
        public static string FContactPerson;
        public static string FCompanyName3rdParty;
        public static string FCountry3rdParty;
        public static string FAddress3rdParty;
        public static string FCity3rdParty;
        public static string FPostalCode3rdParty;
        public static string FContactNumber3rdParty;
        public static string FContactPerson3rdParty;
        public static string FRemarks;
        public static string FRequestorEmail;
        public static string FSection;
        public static string FLocalNumber;
        public static string FDateReceived;
        public static string FTotalNoOfBox;
        public static string FTotalQtyPcs;
        public static string FTotalWeight;
        public static string FTotalVolumem3;
        public static string FPackageType;
        public static string FTypeOfInvoice;
        public static string FCompanyInvoice;
        public static string FAddressInvoice;
        public static string FContactNumberInvoice;
        public static string FContactPersonInvoice;
        public static string FForEvaluation;
        public static string FTotalAmount;
        public static string FSpecialInstruction;
        public static string FContainsDangerous;
        public static string FIdentification;

        private void dtg_cargo_CellClick(object sender, DataGridViewCellEventArgs e)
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
                        FTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        FShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        FChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        FPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        FCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        FContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        FCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        FCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        FAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        FCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        FPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        FContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        FContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        FRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        FRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        FSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        FTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        FTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        FTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        FTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        FPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        FCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        FAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        FContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        FContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        FForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        FTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        FSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        FContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        FIdentification = label8.Text;

                        FRM_CARGO_EDITPAGE a = new FRM_CARGO_EDITPAGE();
                        FRM_CARGO_EDITPAGE._instance.load_forloa_details();
                        // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                }
            }
            catch
            {

            }
        }

        private void btnDownloadFinished_Click(object sender, EventArgs e)
        {
            FRM_DOWNLOAD_FINISHEDREQUEST a = new FRM_DOWNLOAD_FINISHEDREQUEST();
            //FRM_CARGO_EDITPAGE._instance.load_forloa_details();
            // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
            a.ShowDialog();
        }
    }
}
