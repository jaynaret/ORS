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
    public partial class FRM_ORSCARGO_PICAPPROVAL_NOTIF : Form
    {
        public FRM_ORSCARGO_PICAPPROVAL_NOTIF()
        {
            InitializeComponent();
        }

        private void FRM_ORSCARGO_PICAPPROVAL_NOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            cmbxShowEntries.SelectedIndex = 5;
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_top_showentries);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY [TransacNum] DESC";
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

        public static string ORSPICTransnum;
        public static string ORSPICRequestType;
        public static string ORSPICShipmentMode;
        public static string ORSPICChargeTo;
        public static string ORSPICIncoterms;
        public static string ORSPICCostCenter;
        public static string ORSPICBudgetController;
        public static string ORSPICPayerAccountNo;
        public static string ORSPICCompanyName;
        public static string ORSPICCountry;
        public static string ORSPICAddress;
        public static string ORSPICCity;
        public static string ORSPICPostalCode;
        public static string ORSPICContactNumber;
        public static string ORSPICContactPerson;
        public static string ORSPICCompanyName3rdParty;
        public static string ORSPICCountry3rdParty;
        public static string ORSPICAddress3rdParty;
        public static string ORSPICCity3rdParty;
        public static string ORSPICPostalCode3rdParty;
        public static string ORSPICContactNumber3rdParty;
        public static string ORSPICContactPerson3rdParty;
        public static string ORSPICRemarks;
        public static string ORSPICRequestorEmail;
        public static string ORSPICSection;
        public static string ORSPICLocalNumber;
        public static string ORSPICDateReceived;
        public static string ORSPICTotalNoOfBox;
        public static string ORSPICTotalQtyPcs;
        public static string ORSPICTotalWeight;
        public static string ORSPICTotalVolumem3;
        public static string ORSPICPackageType;
        public static string ORSPICTypeOfInvoice;
        public static string ORSPICCompanyInvoice;
        public static string ORSPICAddressInvoice;
        public static string ORSPICContactNumberInvoice;
        public static string ORSPICContactPersonInvoice;
        public static string ORSPICForEvaluation;
        public static string ORSPICTotalAmount;
        public static string ORSPICSpecialInstruction;
        public static string ORSPICContainsDangerous;
        public static string ORSPICIdentification;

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
                        ORSPICTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        ORSPICRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        ORSPICShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        ORSPICChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        ORSPICIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        ORSPICCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        ORSPICBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        ORSPICPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        ORSPICCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        ORSPICCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        ORSPICAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        ORSPICCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        ORSPICPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        ORSPICContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        ORSPICContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        ORSPICCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        ORSPICCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        ORSPICAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        ORSPICCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        ORSPICPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        ORSPICContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        ORSPICContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        ORSPICRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        ORSPICRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        ORSPICSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        ORSPICLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        ORSPICDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        ORSPICTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        ORSPICTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        ORSPICTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        ORSPICTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        ORSPICPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        ORSPICTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        ORSPICCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        ORSPICAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        ORSPICContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        ORSPICContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        ORSPICForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        ORSPICTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        ORSPICSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        ORSPICContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        ORSPICIdentification = label8.Text;
                        


                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.orspic_load_details();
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

        private void cmbxColumnName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(BPS_LOGIN.SECTION == "SHIP")
            {
                if (cmbxColumnName.Text == "TransacNum")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(TransacNum) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["TransacNum"].ToString());
                    }
                }

                else if (cmbxColumnName.Text == "Request Type")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Request Type) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Request Type"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "Shipment Mode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Shipment Mode]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Shipment Mode"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ChargeTo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ChargeTo"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Incoterms) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Incoterms"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CostCenter) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CostCenter"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Budget Controller")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Budget Controller]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Budget Controller"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Payer AccountNo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Payer AccountNo]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Payer AccountNo"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Contact Number")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Contact Number]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Contact Number"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Contact Person")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Contact Person]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Contact Person"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([CompanyName 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Country 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Address 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([City 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([PostalCode 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([ContactNumber 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactNumber 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([ContactPerson 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactPerson 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Remarks) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Remarks"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Date Received")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Date Received]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Date Received"].ToString());
                    }
                }
            }
        
            else
            {
                if (cmbxColumnName.Text == "TransacNum")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(TransacNum) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["TransacNum"].ToString());
                    }
                }

                else if (cmbxColumnName.Text == "Request Type")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Request Type]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Request Type"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "Shipment Mode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Shipment Mode]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Shipment Mode"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ChargeTo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ChargeTo"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Incoterms) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Incoterms"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CostCenter) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CostCenter"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Budget Controller")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Budget Controller]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Budget Controller"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Payer AccountNo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Payer AccountNo]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Payer AccountNo"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Contact Number")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Contact Number) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Contact Number"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Contact Person")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Contact Person) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Contact Person"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([CompanyName 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Country 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Address 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([City 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([PostalCode 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([ContactNumber 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactNumber 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([ContactPerson 3rdParty]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactPerson 3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Remarks) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Remarks"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Date Received")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT([Date Received]) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Date yReceived"].ToString());
                    }
                }
            }


            
        }

        private void btnCheckSuggestedData_Click(object sender, EventArgs e)
        {
            if(BPS_LOGIN.SECTION == "SHIP")
            {
                if (cmbxSuggestedData.SelectedIndex == -1)
                {

                }
                else if (cmbxColumnName.Text == "TransacNum")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "RequestType")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = N'" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Shipment Mode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Shipment Mode] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Budget Controller")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Budget Controller] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Payer AccountNo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Payer AccountNo] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Contact Number")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Contact Number] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Contact Person")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Contact Person] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [CompanyName3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Country 3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Address 3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [City 3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [PostalCode 3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [ContactNumber 3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [ContactPerson 3rdParty] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Date Received")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Date Received] = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxSuggestedData.SelectedIndex == -1)
                {

                }
                else if (cmbxColumnName.Text == "TransacNum")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + cmbxSuggestedData.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Request Type")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Request Type] = N'" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Shipment Mode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Shipment Mode] = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Budget Controller")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Budget Controller] = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Payer AccountNo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [Payer AccountNo] = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_indexvalue);
                    this.dtg_cargo.Columns["ID"].Visible = false;
                }
            }           
        }

        private void btnGoSearch_Click(object sender, EventArgs e)
        {
            if(BPS_LOGIN.SECTION == "SHIP")
            {
                if (txtSearch.Text == "")
                {
                    //MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (cmbxColumnName.Text == "TransacNum")
                {
                    bool search_validation = false;
                    string Validation = string.Empty;
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
            else //-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------->(NOT SHIP)
            {
                if (txtSearch.Text == "")
                {
                    //MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (cmbxColumnName.Text == "TransacNum")
                {
                    bool search_validation = false;
                    string Validation = string.Empty;
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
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


            
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_ORSPIC_CATEGORY._instance.call_orspic_cargo();
            }));
        }

        private void cmbxSuggestedData_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
