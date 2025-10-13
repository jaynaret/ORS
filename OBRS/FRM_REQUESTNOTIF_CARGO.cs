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
    public partial class FRM_REQUESTNOTIF_CARGO : Form
    {
        public static FRM_REQUESTNOTIF_CARGO _instance;
        public FRM_REQUESTNOTIF_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        //-----------------------------------------------------------------------------------> Select all from table Tbl_Masterlist_Request_Documents
        public void load_tbl_masterlist_request_docu()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_request_documents = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                CRUD.RETRIEVEDTG(dtg_cargo, select_request_documents);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else
            {
                string select_request_documents = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                CRUD.RETRIEVEDTG(dtg_cargo, select_request_documents);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }

           
        }

        private void FRM_REQUESTNOTIF_CARGO_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;           
            cmbxShowEntries.SelectedIndex = 0;
        }

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_cargo.Columns[1].Width = 175;
            //dtg_cargo.Columns[3].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }

           
        public static string CTransnum;
        public static string CRequestType;
        public static string CShipmentMode;
        public static string CChargeTo;
        public static string CIncoterms;
        public static string CCostCenter;
        public static string CBudgetController;
        public static string CPayerAccountNo;
        public static string CCompanyName;
        public static string CCountry;
        public static string CAddress;
        public static string CCity;
        public static string CPostalCode;
        public static string CContactNumber;
        public static string CContactPerson;
        public static string CCompanyName3rdParty;
        public static string CCountry3rdParty;
        public static string CAddress3rdParty;
        public static string CCity3rdParty;
        public static string CPostalCode3rdParty;
        public static string CContactNumber3rdParty;
        public static string CContactPerson3rdParty;
        public static string CRemarks;
        public static string CRequestorEmail;
        public static string CSection;
        public static string CLocalNumber;
        public static string CDateReceived;
        public static string CTotalNoOfBox;
        public static string CTotalQtyPcs;
        public static string CTotalWeight;
        public static string CTotalVolumem3;
        public static string CPackageType;
        public static string CTypeOfInvoice;
        public static string CCompanyInvoice;
        public static string CAddressInvoice;
        public static string CContactNumberInvoice;
        public static string CContactPersonInvoice;
        public static string CForEvaluation;
        public static string CTotalAmount;
        public static string CSpecialInstruction;
        public static string CContainsDangerous;
        public static string CIdentification;

        private void dtg_cargo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex <0)
                {

                }
                else
                {
                    if (e.ColumnIndex == 3)
                    {
                        CTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        CRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        CShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        CChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        CIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        CCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        CBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        CPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        CCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        CCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        CAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        CCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        CPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        CContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        CContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        CCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        CCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        CAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        CCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        CPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        CContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        CContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        CRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        CRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        CSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        CLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        CDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();
                        CTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        CTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        CTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        CTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        CPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        CTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        CCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        CAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        CContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        CContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        CForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        CTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        CSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        CContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        CIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.load_cargosectiospv_approval();
                       // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                }
            }
            catch
            {

            }
          
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }
        
        }

        private void cmbxColumnName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxColumnName.Text == "TransacNum")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(TransacNum) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["TransacNum"].ToString());
                }
            }

            else if (cmbxColumnName.Text == "RequestType")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(RequestType) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["RequestType"].ToString());
                }

            }
            else if (cmbxColumnName.Text == "ShipmentMode")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ShipmentMode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ShipmentMode"].ToString());
                }

            }
            else if (cmbxColumnName.Text == "ChargeTo")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ChargeTo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ChargeTo"].ToString());
                }

            }
            else if (cmbxColumnName.Text == "Incoterms")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Incoterms) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Incoterms"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "CostCenter")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CostCenter) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["CostCenter"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "BudgetController")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(BudgetController) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["BudgetController"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "PayerAccountNo")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PayerAccountNo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["PayerAccountNo"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "CompanyName")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["CompanyName"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Country")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Country"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Address")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Address"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "City")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["City"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "PostalCode")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["PostalCode"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "ContactNumber")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactNumber) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ContactNumber"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "ContactPerson")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactPerson) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ContactPerson"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "CompanyName3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["CompanyName3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Country3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Country3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Address3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Address3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "City3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["City3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "PostalCode3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["PostalCode3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "ContactNumber3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactNumber3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ContactNumber3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "ContactPerson3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactPerson3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ContactPerson3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Remarks")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Remarks) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1'");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Remarks"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "DateReceived")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(DateReceived) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1'");
                foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["DateReceived"].ToString());
                }
            }
        }
        
        private void btnCheckSuggestedData_Click(object sender, EventArgs e)
        {
            if (cmbxSuggestedData.SelectedIndex == -1)
            {

            }
            else if (cmbxColumnName.Text == "TransacNum")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + cmbxSuggestedData.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "RequestType")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = N'" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ShipmentMode")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ChargeTo")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Incoterms")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "CostCenter")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "BudgetController")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "PayerAccountNo")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "CompanyName")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Country")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Address")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "City")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "PostalCode")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ContactNumber")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ContactPerson")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "CompanyName3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Country3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Address3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "City3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "PostalCode3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ContactNumber3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ContactPerson3rdParty")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Remarks")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "DateReceived")
            {
                string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (radbtnAlways.Checked == true)
            {
                if (cmbxColumnName.Text == "TransacNum")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "RequestType")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ShipmentMode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "BudgetController")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PayerAccountNo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived like '%" + txtSearch.Text + "%'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {

                }
            }
            else if (radbtnFindonEnter.Checked == false)
            {

            }
        }

        private void btnGoSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                //MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else if (cmbxColumnName.Text == "TransacNum")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "' AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "RequestType")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ShipmentMode")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ChargeTo")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Incoterms")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "CostCenter")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "BudgetController")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "PayerAccountNo")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "CompanyName")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Country")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Address")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "City")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "PostalCode")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ContactNumber")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ContactPerson")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "CompanyName3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Country3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Address3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "City3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "PostalCode3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ContactNumber3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ContactPerson3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Remarks")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "DateReceived")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "'AND [APPROVER ID] = '1'";
                search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "'AND [APPROVER ID] = '1' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                CHILDFRM_REQUEST_CATEGORY._instance.call_cargonotif();
            }));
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
