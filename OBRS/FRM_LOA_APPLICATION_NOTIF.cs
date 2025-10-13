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
    public partial class FRM_LOA_APPLICATION_NOTIF : Form
    {
        public static FRM_LOA_APPLICATION_NOTIF _instance;
        public FRM_LOA_APPLICATION_NOTIF()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_LOA_APPLICATION_NOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;                      
            load_tbl_masterlist_cargo_loaapp();
            cmbxShowEntries.SelectedIndex = 0;
        }
        public void load_tbl_masterlist_cargo_loaapp()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_request_documents = "select *  from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_request_documents);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else
            {
                string select_request_documents = "select * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_request_documents);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
           
        }

        private void dtg_LoaApp_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_LoaApp.Columns[2].Frozen = true;
            //dtg_LoaApp.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Coral;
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
        public static string FUrgentRequest;
        public static string FURemarksbelow;

        private void dtg_LoaApp_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    
                }
                else
                {
                    if (e.ColumnIndex == 2)
                    {

                        FTransnum = dtg_LoaApp.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FRequestType = dtg_LoaApp.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        FShipmentMode = dtg_LoaApp.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        FChargeTo = dtg_LoaApp.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FIncoterms = dtg_LoaApp.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FCostCenter = dtg_LoaApp.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FBudgetController = dtg_LoaApp.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        FPayerAccountNo = dtg_LoaApp.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        FCompanyName = dtg_LoaApp.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FCountry = dtg_LoaApp.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FAddress = dtg_LoaApp.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FCity = dtg_LoaApp.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FPostalCode = dtg_LoaApp.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FContactNumber = dtg_LoaApp.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        FContactPerson = dtg_LoaApp.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        FCompanyName3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        FCountry3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        FAddress3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        FCity3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        FPostalCode3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        FContactNumber3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        FContactPerson3rdParty = dtg_LoaApp.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        FRemarks = dtg_LoaApp.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        FRequestorEmail = dtg_LoaApp.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        FSection = dtg_LoaApp.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FLocalNumber = dtg_LoaApp.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FDateReceived = dtg_LoaApp.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        FTotalNoOfBox = dtg_LoaApp.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        FTotalQtyPcs = dtg_LoaApp.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        FTotalWeight = dtg_LoaApp.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        FTotalVolumem3 = dtg_LoaApp.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        FPackageType = dtg_LoaApp.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FTypeOfInvoice = dtg_LoaApp.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        FCompanyInvoice = dtg_LoaApp.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        FAddressInvoice = dtg_LoaApp.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        FContactNumberInvoice = dtg_LoaApp.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        FContactPersonInvoice = dtg_LoaApp.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        FForEvaluation = dtg_LoaApp.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();

                        FTotalAmount = dtg_LoaApp.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        FSpecialInstruction = dtg_LoaApp.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        FContainsDangerous = dtg_LoaApp.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        FIdentification = label8.Text;
                        FUrgentRequest = dtg_LoaApp.Rows[e.RowIndex].Cells["Urgent Request"].Value.ToString();

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.load_forloa_details();
                        FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_forloa();
                        a.ShowDialog();

                        // FRM_DOCUMENTS_VIEWINGPAGE._instance.select_tbl_masterlistdocumentdetails();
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
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * from [dbo].[Tbl_Cargo_ForLoaApplication] ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
            }

            else
            {
                if (cmbxShowEntries.Text == "10")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "50")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "100")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "500")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "1000")
                {
                    string select_top_showentries = "select TOP (" + cmbxShowEntries.Text + ") * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxShowEntries.Text == "ALL")
                {
                    string select_top_showentries = "select * from [dbo].[Tbl_Cargo_ForLoaApplication] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_top_showentries);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxColumnName.Text == "TransacNum")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(TransacNum) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["TransacNum"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "RequestType")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(RequestType) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["RequestType"].ToString());
                }

            }
            else if (cmbxColumnName.Text == "Shipment Mode")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Shipment Mode]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Shipment Mode"].ToString());
                }

            }
            else if (cmbxColumnName.Text == "ChargeTo")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(ChargeTo) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ChargeTo"].ToString());
                }

            }
            else if (cmbxColumnName.Text == "Incoterms")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(Incoterms) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Incoterms"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "CostCenter")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(CostCenter) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["CostCenter"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Budget Controller")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Budget Controller]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Budget Controller"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Payer AccountNo")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Payer AccountNo]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Payer AccountNo"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "CompanyName")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(CompanyName) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["CompanyName"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Country")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(Country) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Country"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Address")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(Address) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Address"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "City")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(City) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["City"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "PostalCode")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(PostalCode) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["PostalCode"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Contact Number")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Contact Number]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Contact Number"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Contact Person")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Contact Person]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Contact Person"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "CompanyName 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([CompanyName 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["CompanyName 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Country 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Country 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Country 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Address 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([Address 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Address 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "City 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([City 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["City 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "PostalCode 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([PostalCode 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["PostalCode 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([ContactNumber 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ContactNumber 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([ContactPerson 3rdParty]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["ContactPerson 3rdParty"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "Remarks")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(Remarks) from [dbo].[Tbl_Cargo_ForLoaApplication]");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["Remarks"].ToString());
                }
            }
            else if (cmbxColumnName.Text == "DateReceived")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(DateReceived) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["DateReceived"].ToString());
                }
            }

            else if (cmbxColumnName.Text == "TypeOfInvoice")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT(TypeOfInvoice) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["TypeOfInvoice"].ToString());
                }
            }

            else if (cmbxColumnName.Text == "For Evaluation")
            {
                txtSearch.Enabled = true;
                cmbxSuggestedData.Items.Clear();
                CRUD.RETRIEVESINGLE("Select DISTINCT([For Evaluation]) from [dbo].[Tbl_Cargo_ForLoaApplication] ");
                foreach (DataRow itemrow in CRUD.dt.Rows)
                {
                    cmbxSuggestedData.Items.Add(itemrow["For Evaluation"].ToString());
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
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TransacNum = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "RequestType")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where RequestType = N'" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Shipment Mode")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Shipment Mode] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ChargeTo")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where ChargeTo = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Incoterms")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Incoterms = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "CostCenter")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CostCenter = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Budget Controller")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Budget Controller] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Payer AccountNo")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Payer AccountNo] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "CompanyName")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CompanyName = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Country")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Country = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Address")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Address = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "City")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where City = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "PostalCode")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where PostalCode = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Contact Number")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Number] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Contact Person")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Person] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "CompanyName 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [CompanyName 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Country 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Country 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Address 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Address 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "City 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [City 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "PostalCode 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [PostalCode 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactNumber 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactPerson 3rdParty] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "Remarks")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Remarks = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }
            else if (cmbxColumnName.Text == "DateReceived")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where DateReceived = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }

            else if (cmbxColumnName.Text == "TypeOfInvoice")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TypeOfInvoice = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
            }

            else if (cmbxColumnName.Text == "For Evaluation")
            {
                string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [For Evaluation] = '" + cmbxSuggestedData.Text + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TransacNum = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TransacNum = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where RequestType = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where RequestType = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Shipment Mode")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Shipment Mode] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Shipment Mode] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where ChargeTo = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where ChargeTo = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Incoterms = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Incoterms = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CostCenter = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CostCenter = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Budget Controller")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Budget Controller] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Budget Controller] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Payer AccountNo")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Payer AccountNo] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Payer AccountNo] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CompanyName = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CompanyName = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Country = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Country = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Address = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Address = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where City = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where City = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where PostalCode = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where PostalCode = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Contact Number")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Number] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Number] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Contact Person")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Person] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Person] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "CompanyName 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [CompanyName 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [CompanyName 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Country 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Country 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Country 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "Address 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Address 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Address 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "City 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [City 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [City 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "PostalCode 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [PostalCode 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [PostalCode 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactNumber 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactNumber 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }
            else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactPerson 3rdParty] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactPerson 3rdParty] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Remarks = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Remarks = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where DateReceived = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where DateReceived = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }

            else if (cmbxColumnName.Text == "TypeOfInvoice")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TypeOfInvoice = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TypeOfInvoice = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtSearch.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtSearch.Text = "";
                }
            }

            else if (cmbxColumnName.Text == "For Evaluation")
            {
                bool search_validation = false;
                string Validation = string.Empty;
                Validation = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [For Evaluation] = '" + txtSearch.Text + "'";
                search_validation = CRUD.RETRIEVESINGLE(Validation);
                if (search_validation == true)
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [For Evaluation] = '" + txtSearch.Text + "' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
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
                FRM_MOTHERFORM._instance.call_cargoLOA();
            }));
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (radbtnAlways.Checked == true)
            {
                if (cmbxColumnName.Text == "TransacNum")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TransacNum like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "RequestType")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where RequestType like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Shipment Mode")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Shipment Mode] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ChargeTo")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where ChargeTo like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Incoterms")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Incoterms like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CostCenter")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CostCenter like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Budget Controller")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Budget Controller] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Payer AccountNo")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Payer AccountNo] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where CompanyName like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Country like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Address like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where City like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where PostalCode like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Contact Number")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Number] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Contact Person")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Contact Person] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "CompanyName 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [CompanyName 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Country 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Country 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Address 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [Address 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "City 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [City 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "PostalCode 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [PostalCode 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactNumber 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactNumber 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "ContactPerson 3rdParty")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [ContactPerson 3rdParty] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "Remarks")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where Remarks like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }
                else if (cmbxColumnName.Text == "DateReceived")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where DateReceived like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }

                else if (cmbxColumnName.Text == "TypeOfInvoice")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where TypeOfInvoice like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }

                else if (cmbxColumnName.Text == "For Evaluation")
                {
                    string select_indexvalue = "Select * from [dbo].[Tbl_Cargo_ForLoaApplication] where [For Evaluation] like '%" + txtSearch.Text + "%' ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_LoaApp, select_indexvalue);
                    this.dtg_LoaApp.Columns["ID"].Visible = false;
                }

                else
                {

                }
            }
            else if (radbtnFindonEnter.Checked == false)
            {

            }
        }

        private void dtg_LoaApp_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtg_LoaApp.Columns[1].Width = 200;
            dtg_LoaApp.Columns[3].Frozen = true;

            // Change row color based on specific value
            for (int i = 0; i < dtg_LoaApp.RowCount; i++)
            {
                if (dtg_LoaApp.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                {

                    dtg_LoaApp.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                    dtg_LoaApp.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                    dtg_LoaApp.Rows[i].Cells[2].Style.BackColor = Color.Coral;
                    dtg_LoaApp.Rows[i].Cells[2].Style.ForeColor = Color.Black;
                }
                if (dtg_LoaApp.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                {

                    dtg_LoaApp.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    dtg_LoaApp.Rows[i].Cells[2].Style.BackColor = Color.Coral;
                }
            }
        }
    }
}
