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
    public partial class FRM_ORSDOC_PICAPPROVAL_NOTIF : Form
    {
        public FRM_ORSDOC_PICAPPROVAL_NOTIF()
        {
            InitializeComponent();
        }

        private void cmbxShowEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID]= 3 ORDER BY [TransacNum] DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_top_showentries);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }



        }

        private void FRM_ORSDOC_PICAPPROVAL_NOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            //load_tbl_masterlist_request_docu();
            cmbxShowEntries.SelectedIndex = 5;
        }

        private void dtg_requestnotif_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_requestnotif.Columns[1].Width = 200;
            //dtg_requestnotif.Columns[3].Frozen = true;
            //dtg_requestnotif.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }

        public static string PTransacNum;
        public static string PRequestType;
        public static string PShipmentMode;
        public static string PChargeTo;
        public static string PIncoterms;
        public static string PCostCenter;
        public static string PBudgetController;
        public static string PPayerAccountNo;
        public static string PCompanyName;
        public static string PCountry;
        public static string PAddress;
        public static string PCity;
        public static string PPostalCode;
        public static string PContactNumber;
        public static string PContactPerson;
        public static string PCompanyName3rdParty;
        public static string PCountry3rdParty;
        public static string PAddress3rdParty;
        public static string PCity3rdParty;
        public static string PPostalCode3rdParty;
        public static string PContactNumber3rdParty;
        public static string PContactPerson3rdParty;
        public static string PRemarks;
        public static string PRequestorEmail;
        public static string PSection;
        public static string PLocalNumber;
        public static string PDateReceived;

        private void dtg_requestnotif_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    PTransacNum = dtg_requestnotif.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    PRequestType = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    PShipmentMode = dtg_requestnotif.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    PChargeTo = dtg_requestnotif.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    PIncoterms = dtg_requestnotif.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    PCostCenter = dtg_requestnotif.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    PBudgetController = dtg_requestnotif.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    PPayerAccountNo = dtg_requestnotif.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    PCompanyName = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    PCountry = dtg_requestnotif.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    PAddress = dtg_requestnotif.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    PCity = dtg_requestnotif.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    PPostalCode = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    PContactNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    PContactPerson = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    PCompanyName3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    PCountry3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    PAddress3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    PCity3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    PPostalCode3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    PContactNumber3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    PContactPerson3rdParty = dtg_requestnotif.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    PRemarks = dtg_requestnotif.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    PRequestorEmail = dtg_requestnotif.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    PSection = dtg_requestnotif.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    PLocalNumber = dtg_requestnotif.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    PDateReceived = dtg_requestnotif.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();


                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_orspic();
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

        private void cmbxColumnName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(BPS_LOGIN.SECTION == "SHIP")
            {
                if (cmbxColumnName.Text == "TransacNum")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(TransacNum) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["TransacNum"].ToString());
                    }
                }

                else if (cmbxColumnName.Text == "RequestType")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(RequestType) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["RequestType"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "ShipmentMode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ShipmentMode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ShipmentMode"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ChargeTo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ChargeTo"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Incoterms) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Incoterms"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CostCenter) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CostCenter"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "BudgetController")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(BudgetController) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["BudgetController"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PayerAccountNo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PayerAccountNo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PayerAccountNo"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactNumber")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactNumber) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactNumber"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactPerson")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactPerson) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactPerson"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactNumber3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactNumber3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactNumber3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactPerson3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactPerson3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactPerson3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Remarks) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Remarks"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(DateReceived) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["DateReceived"].ToString());
                    }
                }
            }
            else //----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------->(NOT SHIPPING)
            {
                if (cmbxColumnName.Text == "TransacNum")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(TransacNum) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["TransacNum"].ToString());
                    }
                }

                else if (cmbxColumnName.Text == "RequestType")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(RequestType) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["RequestType"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "ShipmentMode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ShipmentMode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ShipmentMode"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ChargeTo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ChargeTo"].ToString());
                    }

                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Incoterms) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Incoterms"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CostCenter) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CostCenter"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "BudgetController")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(BudgetController) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["BudgetController"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PayerAccountNo")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PayerAccountNo) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PayerAccountNo"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactNumber")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactNumber) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactNumber"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactPerson")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactPerson) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactPerson"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "CompanyName3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(CompanyName3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["CompanyName3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Country3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Country3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Country3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Address3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Address3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Address3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "City3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(City3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["City3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "PostalCode3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(PostalCode3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["PostalCode3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactNumber3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactNumber3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactNumber3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "ContactPerson3rdParty")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(ContactPerson3rdParty) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["ContactPerson3rdParty"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(Remarks) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["Remarks"].ToString());
                    }
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    txtSearch.Enabled = true;
                    cmbxSuggestedData.Items.Clear();
                    BPS_LOGIN.RETRIEVESINGLE("Select DISTINCT(DateReceived) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'");
                    foreach (DataRow itemrow in BPS_LOGIN.dt.Rows)
                    {
                        cmbxSuggestedData.Items.Add(itemrow["DateReceived"].ToString());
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
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "RequestType")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = N'" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ShipmentMode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "BudgetController")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PayerAccountNo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + cmbxSuggestedData.Text + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
            }
            else
            {
                if (cmbxSuggestedData.SelectedIndex == -1)
                {

                }
                else if (cmbxColumnName.Text == "TransacNum")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + cmbxSuggestedData.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "RequestType")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = N'" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ShipmentMode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "BudgetController")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PayerAccountNo")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson3rdParty")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + cmbxSuggestedData.Text + "'and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                    BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                    this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "'AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
                    }
                    else
                    {
                        MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        txtSearch.Text = "";
                    }
                }
            }
            else
            {
                if (txtSearch.Text == "")
                {
                    //MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (cmbxColumnName.Text == "TransacNum")
                {
                    bool search_validation = false;
                    string Validation = string.Empty;
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where TransacNum = '" + txtSearch.Text + "'AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where RequestType = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ShipmentMode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ChargeTo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Incoterms = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CostCenter = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where BudgetController = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PayerAccountNo = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where CompanyName3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Country3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Address3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where City3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where PostalCode3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactNumber3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where ContactPerson3rdParty = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where Remarks = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                    Validation = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3'";
                    search_validation = BPS_LOGIN.RETRIEVESINGLE(Validation);
                    if (search_validation == true)
                    {
                        string select_indexvalue = "Select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where DateReceived = '" + txtSearch.Text + "' and section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = '3' ORDER BY TransacNum DESC";
                        BPS_LOGIN.RETRIEVEDTG(dtg_requestnotif, select_indexvalue);
                        this.dtg_requestnotif.Columns["ID"].Visible = false;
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
                FRM_ORSPIC_CATEGORY._instance.call_orspic_documents();
            }));
        }
    }
}
