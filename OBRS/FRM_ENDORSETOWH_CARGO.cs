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
    public partial class FRM_ENDORSETOWH_CARGO : Form
    {
        public static FRM_ENDORSETOWH_CARGO _instance;
        public FRM_ENDORSETOWH_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void dtg_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_cargo.Columns[1].Width = 175;
            //dtg_cargo.Columns[3].Frozen = true;
            //dtg_cargo.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }

        private void FRM_ENDORSETOWH_CARGO_Load(object sender, EventArgs e)
        {
            select_endorsetowh_cargo();
        }

        public void select_endorsetowh_cargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_endorsetowh = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'ENDORSE TO WH' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_endorsetowh);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_endorsetowh = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'ENDORSE TO WH' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_cargo, select_tbltransaction_endorsetowh);
                this.dtg_cargo.Columns["ID"].Visible = false;
            }

           
        }

        public static string EWTransnum;
        public static string EWRequestType;
        public static string EWShipmentMode;
        public static string EWChargeTo;
        public static string EWIncoterms;
        public static string EWCostCenter;
        public static string EWBudgetController;
        public static string EWPayerAccountNo;
        public static string EWCompanyName;
        public static string EWCountry;
        public static string EWAddress;
        public static string EWCity;
        public static string EWPostalCode;
        public static string EWContactNumber;
        public static string EWContactPerson;
        public static string EWCompanyName3rdParty;
        public static string EWCountry3rdParty;
        public static string EWAddress3rdParty;
        public static string EWCity3rdParty;
        public static string EWPostalCode3rdParty;
        public static string EWContactNumber3rdParty;
        public static string EWContactPerson3rdParty;
        public static string EWRemarks;
        public static string EWRequestorEmail;
        public static string EWSection;
        public static string EWLocalNumber;
        public static string EWDateReceived;
        public static string EWTotalNoOfBox;
        public static string EWTotalQtyPcs;
        public static string EWTotalWeight;
        public static string EWTotalVolumem3;
        public static string EWPackageType;
        public static string EWTypeOfInvoice;
        public static string EWCompanyInvoice;
        public static string EWAddressInvoice;
        public static string EWContactNumberInvoice;
        public static string EWContactPersonInvoice;
        public static string EWForEvaluation;
        public static string EWTotalAmount;
        public static string EWSpecialInstruction;
        public static string EWContainsDangerous;
        public static string EWIdentification;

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
                        EWTransnum = dtg_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        EWRequestType = dtg_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        EWShipmentMode = dtg_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        EWChargeTo = dtg_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        EWIncoterms = dtg_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        EWCostCenter = dtg_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        EWBudgetController = dtg_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        EWPayerAccountNo = dtg_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        EWCompanyName = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        EWCountry = dtg_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        EWAddress = dtg_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        EWCity = dtg_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        EWPostalCode = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        EWContactNumber = dtg_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        EWContactPerson = dtg_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        EWCompanyName3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        EWCountry3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        EWAddress3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        EWCity3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        EWPostalCode3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        EWContactNumber3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        EWContactPerson3rdParty = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        EWRemarks = dtg_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        EWRequestorEmail = dtg_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        EWSection = dtg_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        EWLocalNumber = dtg_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        EWDateReceived = dtg_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();
                        EWTotalNoOfBox = dtg_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        EWTotalQtyPcs = dtg_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        EWTotalWeight = dtg_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        EWTotalVolumem3 = dtg_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        EWPackageType = dtg_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        EWTypeOfInvoice = dtg_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        EWCompanyInvoice = dtg_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        EWAddressInvoice = dtg_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        EWContactNumberInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        EWContactPersonInvoice = dtg_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        EWForEvaluation = dtg_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        EWTotalAmount = dtg_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        EWSpecialInstruction = dtg_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        EWContainsDangerous = dtg_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        EWIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_endorsetowh();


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
