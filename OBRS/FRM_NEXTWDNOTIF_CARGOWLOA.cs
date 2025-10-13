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
    public partial class FRM_NEXTWDNOTIF_CARGOWLOA : Form
    {
        public FRM_NEXTWDNOTIF_CARGOWLOA()
        {
            InitializeComponent();
        }

        private void FRM_NEXTWDNOTIF_CARGOWLOA_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            load_nxtwd_cargo_loa();
            cmbxShowEntries.SelectedIndex = 0;
        }

        private void load_nxtwd_cargo_loa()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_nxtwd_cargoloa = "select * from [dbo].[Tbl_Cargo_NextWorkingDay_LOA] ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_nxtwdcargoLOA, select_nxtwd_cargoloa);
                this.dtg_nxtwdcargoLOA.Columns["ID"].Visible = false;
            }
            else
            {
                string select_nxtwd_cargoloa = "select * from [dbo].[Tbl_Cargo_NextWorkingDay_LOA] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_nxtwdcargoLOA, select_nxtwd_cargoloa);
                this.dtg_nxtwdcargoLOA.Columns["ID"].Visible = false;
            }

            
        }

        private void dtg_nxtwdcargoLOA_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_nxtwdcargoLOA.Columns[2].Frozen = true;
            dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.Coral;
        }

        public static string NXTCTransnum;
        public static string NXTCRequestType;
        public static string NXTCShipmentMode;
        public static string NXTCChargeTo;
        public static string NXTCIncoterms;
        public static string NXTCCostCenter;
        public static string NXTCBudgetController;
        public static string NXTCPayerAccountNo;
        public static string NXTCCompanyName;
        public static string NXTCCountry;
        public static string NXTCAddress;
        public static string NXTCCity;
        public static string NXTCPostalCode;
        public static string NXTCContactNumber;
        public static string NXTCContactPerson;
        public static string NXTCCompanyName3rdParty;
        public static string NXTCCountry3rdParty;
        public static string NXTCAddress3rdParty;
        public static string NXTCCity3rdParty;
        public static string NXTCPostalCode3rdParty;
        public static string NXTCContactNumber3rdParty;
        public static string NXTCContactPerson3rdParty;
        public static string NXTCRemarks;
        public static string NXTCRequestorEmail;
        public static string NXTCSection;
        public static string NXTCLocalNumber;
        public static string NXTCDateReceived;
        public static string NXTCTotalNoOfBox;
        public static string NXTCTotalQtyPcs;
        public static string NXTCTotalWeight;
        public static string NXTCTotalVolumem3;
        public static string NXTCPackageType;
        public static string NXTCTypeOfInvoice;
        public static string NXTCCompanyInvoice;
        public static string NXTCAddressInvoice;
        public static string NXTCContactNumberInvoice;
        public static string NXTCContactPersonInvoice;
        public static string NXTCForEvaluation;
        public static string NXTCTotalAmount;
        public static string NXTCSpecialInstruction;
        public static string NXTCContainsDangerous;
        public static string NXTCIdentification;

        private void dtg_nxtwdcargoLOA_CellClick(object sender, DataGridViewCellEventArgs e)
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
                        NXTCTransnum = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        NXTCRequestType = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        NXTCShipmentMode = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        NXTCChargeTo = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        NXTCIncoterms = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        NXTCCostCenter = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        NXTCBudgetController = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        NXTCPayerAccountNo = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        NXTCCompanyName = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        NXTCCountry = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        NXTCAddress = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        NXTCCity = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        NXTCPostalCode = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        NXTCContactNumber = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        NXTCContactPerson = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        NXTCCompanyName3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        NXTCCountry3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        NXTCAddress3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        NXTCCity3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        NXTCPostalCode3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        NXTCContactNumber3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        NXTCContactPerson3rdParty = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        NXTCRemarks = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        NXTCRequestorEmail = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        NXTCSection = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        NXTCLocalNumber = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        NXTCDateReceived = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        NXTCTotalNoOfBox = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        NXTCTotalQtyPcs = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        NXTCTotalWeight = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        NXTCTotalVolumem3 = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        NXTCPackageType = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        NXTCTypeOfInvoice = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        NXTCCompanyInvoice = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        NXTCAddressInvoice = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        NXTCContactNumberInvoice = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        NXTCContactPersonInvoice = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        NXTCForEvaluation = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        NXTCTotalAmount = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        NXTCSpecialInstruction = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        NXTCContainsDangerous = dtg_nxtwdcargoLOA.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        NXTCIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_nxtwd_cargowithloa();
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
