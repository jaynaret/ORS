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
    public partial class FRM_FORPICKUP_CARGO : Form
    {
        public static FRM_FORPICKUP_CARGO _instance;
        public FRM_FORPICKUP_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_FORPICKUP_CARGO_Load(object sender, EventArgs e)
        {
            select_forpickup_cargo();
        }

        public void select_forpickup_cargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_forpickup = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FOR PICK UP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_forpickup);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_forpickup = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'FOR PICK UP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_forpickup);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
           
        }

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_cargo.Columns[1].Width = 175;
            //dtg_cargo.Columns[3].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }

        public static string FPTransnum;
        public static string FPRequestType;
        public static string FPShipmentMode;
        public static string FPChargeTo;
        public static string FPIncoterms;
        public static string FPCostCenter;
        public static string FPBudgetController;
        public static string FPPayerAccountNo;
        public static string FPCompanyName;
        public static string FPCountry;
        public static string FPAddress;
        public static string FPCity;
        public static string FPPostalCode;
        public static string FPContactNumber;
        public static string FPContactPerson;
        public static string FPCompanyName3rdParty;
        public static string FPCountry3rdParty;
        public static string FPAddress3rdParty;
        public static string FPCity3rdParty;
        public static string FPPostalCode3rdParty;
        public static string FPContactNumber3rdParty;
        public static string FPContactPerson3rdParty;
        public static string FPRemarks;
        public static string FPRequestorEmail;
        public static string FPSection;
        public static string FPLocalNumber;
        public static string FPDateReceived;
        public static string FPTotalNoOfBox;
        public static string FPTotalQtyPcs;
        public static string FPTotalWeight;
        public static string FPTotalVolumem3;
        public static string FPPackageType;
        public static string FPTypeOfInvoice;
        public static string FPCompanyInvoice;
        public static string FPAddressInvoice;
        public static string FPContactNumberInvoice;
        public static string FPContactPersonInvoice;
        public static string FPForEvaluation;
        public static string FPTotalAmount;
        public static string FPSpecialInstruction;
        public static string FPContainsDangerous;
        public static string FPIdentification;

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
                        FPTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FPRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        FPShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        FPChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FPIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FPCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FPBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        FPPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        FPCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FPCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FPAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FPCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FPPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FPContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        FPContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        FPCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        FPCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        FPAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        FPCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        FPPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        FPContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        FPContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        FPRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        FPRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        FPSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FPLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FPDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        FPTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        FPTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        FPTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        FPTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        FPPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FPTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        FPCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        FPAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        FPContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        FPContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        FPForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        FPTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        FPSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        FPContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        FPIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_forpickup();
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
