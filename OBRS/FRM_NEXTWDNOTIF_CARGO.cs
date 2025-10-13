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
    public partial class FRM_NEXTWDNOTIF_CARGO : Form
    {
        public FRM_NEXTWDNOTIF_CARGO()
        {
            InitializeComponent();
        }

        private void FRM_NEXTWDNOTIF_CARGO_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            load_nxtwd_cargo();
            cmbxShowEntries.SelectedIndex = 0;
        }

        //-----------------------------------------------------------------------------------> Select all from table Tbl_Masterlist_Request_Documents
        private void load_nxtwd_cargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_nxtwd_documents = "select * from [dbo].[Tbl_Cargo_NextWorkingDay] ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_nxtwdcargo, select_nxtwd_documents);
                this.dtg_nxtwdcargo.Columns["ID"].Visible = false;
            }
            else
            {
                string select_nxtwd_documents = "select * from [dbo].[Tbl_Cargo_NextWorkingDay] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_nxtwdcargo, select_nxtwd_documents);
                this.dtg_nxtwdcargo.Columns["ID"].Visible = false;
            }

          
        }

        private void dtg_nxtwdcargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_nxtwdcargo.Columns[2].Frozen = true;
            dtg_nxtwdcargo.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Coral;
        }

        public static string NXCTransnum;
        public static string NXCRequestType;
        public static string NXCShipmentMode;
        public static string NXCChargeTo;
        public static string NXCIncoterms;
        public static string NXCCostCenter;
        public static string NXCBudgetController;
        public static string NXCPayerAccountNo;
        public static string NXCCompanyName;
        public static string NXCCountry;
        public static string NXCAddress;
        public static string NXCCity;
        public static string NXCPostalCode;
        public static string NXCContactNumber;
        public static string NXCContactPerson;
        public static string NXCCompanyName3rdParty;
        public static string NXCCountry3rdParty;
        public static string NXCAddress3rdParty;
        public static string NXCCity3rdParty;
        public static string NXCPostalCode3rdParty;
        public static string NXCContactNumber3rdParty;
        public static string NXCContactPerson3rdParty;
        public static string NXCRemarks;
        public static string NXCRequestorEmail;
        public static string NXCSection;
        public static string NXCLocalNumber;
        public static string NXCDateReceived;
        public static string NXCTotalNoOfBox;
        public static string NXCTotalQtyPcs;
        public static string NXCTotalWeight;
        public static string NXCTotalVolumem3;
        public static string NXCPackageType;
        public static string NXCTypeOfInvoice;
        public static string NXCCompanyInvoice;
        public static string NXCAddressInvoice;
        public static string NXCContactNumberInvoice;
        public static string NXCContactPersonInvoice;
        public static string NXCForEvaluation;
        public static string NXCTotalAmount;
        public static string NXCSpecialInstruction;
        public static string NXCContainsDangerous;
        public static string NXCIdentification;

        private void dtg_nxtwdcargo_CellClick(object sender, DataGridViewCellEventArgs e)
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
                        NXCTransnum = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        NXCRequestType = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        NXCShipmentMode = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        NXCChargeTo = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        NXCIncoterms = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        NXCCostCenter = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        NXCBudgetController = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        NXCPayerAccountNo = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        NXCCompanyName = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        NXCCountry = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        NXCAddress = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        NXCCity = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        NXCPostalCode = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        NXCContactNumber = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        NXCContactPerson = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        NXCCompanyName3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        NXCCountry3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        NXCAddress3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        NXCCity3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        NXCPostalCode3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        NXCContactNumber3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        NXCContactPerson3rdParty = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        NXCRemarks = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        NXCRequestorEmail = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        NXCSection = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        NXCLocalNumber = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        NXCDateReceived = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        NXCTotalNoOfBox = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        NXCTotalQtyPcs = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        NXCTotalWeight = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        NXCTotalVolumem3 = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        NXCPackageType = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        NXCTypeOfInvoice = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        NXCCompanyInvoice = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        NXCAddressInvoice = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        NXCContactNumberInvoice = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        NXCContactPersonInvoice = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        NXCForEvaluation = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        NXCTotalAmount = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        NXCSpecialInstruction = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        NXCContainsDangerous = dtg_nxtwdcargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        NXCIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_nxtwd_cargonoloa();
                        // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                }
            }
            catch
            {

            }
        }

      
    }
}
