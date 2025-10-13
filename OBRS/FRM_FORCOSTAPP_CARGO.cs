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
    public partial class FRM_FORCOSTAPP_CARGO : Form
    {
        public static FRM_FORCOSTAPP_CARGO _instance;
        public FRM_FORCOSTAPP_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_FORCOSTAPP_CARGO_Load(object sender, EventArgs e)
        {
            select_forcostapp_cargo();
        }

        public void select_forcostapp_cargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FOR COST APP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_delivered);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'FOR COST APP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_delivered);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }

          
        }




        public static string FCCTransnum;
        public static string FCCRequestType;
        public static string FCCShipmentMode;
        public static string FCCChargeTo;
        public static string FCCIncoterms;
        public static string FCCCostCenter;
        public static string FCCBudgetController;
        public static string FCCPayerAccountNo;
        public static string FCCCompanyName;
        public static string FCCCountry;
        public static string FCCAddress;
        public static string FCCCity;
        public static string FCCPostalCode;
        public static string FCCContactNumber;
        public static string FCCContactPerson;
        public static string FCCCompanyName3rdParty;
        public static string FCCCountry3rdParty;
        public static string FCCAddress3rdParty;
        public static string FCCCity3rdParty;
        public static string FCCPostalCode3rdParty;
        public static string FCCContactNumber3rdParty;
        public static string FCCContactPerson3rdParty;
        public static string FCCRemarks;
        public static string FCCRequestorEmail;
        public static string FCCSection;
        public static string FCCLocalNumber;
        public static string FCCDateReceived;
        public static string FCCTotalNoOfBox;
        public static string FCCTotalQtyPcs;
        public static string FCCTotalWeight;
        public static string FCCTotalVolumem3;
        public static string FCCPackageType;
        public static string FCCTypeOfInvoice;
        public static string FCCCompanyInvoice;
        public static string FCCAddressInvoice;
        public static string FCCContactNumberInvoice;
        public static string FCCContactPersonInvoice;
        public static string FCCForEvaluation;
        public static string FCCTotalAmount;
        public static string FCCSpecialInstruction;
        public static string FCCContainsDangerous;
        public static string FCCIdentification;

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
                        FCCTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FCCRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        FCCShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        FCCChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FCCIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FCCCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FCCBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        FCCPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        FCCCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FCCCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FCCAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FCCCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FCCPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FCCContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        FCCContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        FCCCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        FCCCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        FCCAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        FCCCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        FCCPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        FCCContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        FCCContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        FCCRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        FCCRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        FCCSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FCCLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FCCDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        FCCTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        FCCTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        FCCTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        FCCTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        FCCPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FCCTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        FCCCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        FCCAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        FCCContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        FCCContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        FCCForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        FCCTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        FCCSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        FCCContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        FCCIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_forcostapp();
                        // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                }
            }
            catch
            {

            }
        }

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_cargo.Columns[1].Width = 175;
            //dtg_cargo.Columns[3].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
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
