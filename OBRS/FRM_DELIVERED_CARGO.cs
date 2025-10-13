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
    public partial class FRM_DELIVERED_CARGO : Form
    {
        public static FRM_DELIVERED_CARGO _instance;
        public FRM_DELIVERED_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_DELIVERED_CARGO_Load(object sender, EventArgs e)
        {
            select_delivered_cargo();
        }

        public void select_delivered_cargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'DELIVERED' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_delivered);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'DELIVERED' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_delivered);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }

            
        }

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_cargo.Columns[1].Width = 175;
            //dtg_cargo.Columns[3].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }


        public static string DCTransnum;
        public static string DCRequestType;
        public static string DCShipmentMode;
        public static string DCChargeTo;
        public static string DCIncoterms;
        public static string DCCostCenter;
        public static string DCBudgetController;
        public static string DCPayerAccountNo;
        public static string DCCompanyName;
        public static string DCCountry;
        public static string DCAddress;
        public static string DCCity;
        public static string DCPostalCode;
        public static string DCContactNumber;
        public static string DCContactPerson;
        public static string DCCompanyName3rdParty;
        public static string DCCountry3rdParty;
        public static string DCAddress3rdParty;
        public static string DCCity3rdParty;
        public static string DCPostalCode3rdParty;
        public static string DCContactNumber3rdParty;
        public static string DCContactPerson3rdParty;
        public static string DCRemarks;
        public static string DCRequestorEmail;
        public static string DCSection;
        public static string DCLocalNumber;
        public static string DCDateReceived;
        public static string DCTotalNoOfBox;
        public static string DCTotalQtyPcs;
        public static string DCTotalWeight;
        public static string DCTotalVolumem3;
        public static string DCPackageType;
        public static string DCTypeOfInvoice;
        public static string DCCompanyInvoice;
        public static string DCAddressInvoice;
        public static string DCContactNumberInvoice;
        public static string DCContactPersonInvoice;
        public static string DCForEvaluation;
        public static string DCTotalAmount;
        public static string DCSpecialInstruction;
        public static string DCContainsDangerous;
        public static string DCIdentification;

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
                        DCTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        DCRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        DCShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        DCChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        DCIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        DCCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        DCBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        DCPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        DCCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        DCCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        DCAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        DCCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        DCPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        DCContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        DCContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        DCCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        DCCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        DCAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        DCCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        DCPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        DCContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        DCContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        DCRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        DCRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        DCSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        DCLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        DCDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();
                        DCTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        DCTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        DCTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        DCTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        DCPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        DCTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        DCCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        DCAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        DCContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        DCContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        DCForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        DCTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        DCSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        DCContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        DCIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_delivered();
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
