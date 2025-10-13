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
    public partial class FRM_REJECTEDREQUEST_CARGO : Form
    {
        public FRM_REJECTEDREQUEST_CARGO()
        {
            InitializeComponent();
        }

        private void FRM_REJECTEDREQUEST_CARGO_Load(object sender, EventArgs e)
        {
            load_rejected_data();
        }

        private void load_rejected_data()
        {
            string select_top_showentries = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '99' AND [STATUS] IN ('REJECTED','CANCELLED') ORDER BY [TransacNum] DESC";
            BPS_LOGIN.RETRIEVEDTG(dtg_document, select_top_showentries);
            this.dtg_document.Columns["ID"].Visible = false;
        }

        private void dtg_document_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtg_document.Columns[1].Width = 200;
            dtg_document.Columns[3].Frozen = true;


            // Change row color based on specific value
            for (int i = 0; i < dtg_document.RowCount; i++)
            {
                if (dtg_document.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                {

                    dtg_document.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                    dtg_document.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                    dtg_document.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                    dtg_document.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                }
                if (dtg_document.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                {

                    dtg_document.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    dtg_document.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                }
            }
        }





        public static string RTransnum;
        public static string RRequestType;
        public static string RShipmentMode;
        public static string RChargeTo;

        public static string RIncoterms;
        public static string RCostCenter;
        public static string RBudgetController;

        public static string RPayerAccountNo;
        public static string RCompanyName;
        public static string RCountry;
        public static string RAddress;
        public static string RCity;

        public static string RPostalCode;
        public static string RContactNumber;
        public static string RContactPerson;
        public static string RCompanyName3rdParty;

        public static string RCountry3rdParty;
        public static string RAddress3rdParty;
        public static string RCity3rdParty;
        public static string RPostalCode3rdParty;
        public static string RContactNumber3rdParty;
        public static string RContactPerson3rdParty;
        public static string RRemarks;
        public static string RRequestorEmail;
        public static string RSection;
        public static string RLocalNumber;
        public static string RDateReceived;

        public static string RTotalNoOfBox;
        public static string RTotalQtyPcs;
        public static string RTotalWeight;
        public static string RTotalVolumem3;
        public static string RPackageType;
        public static string FRTypeOfInvoice;
        public static string RCompanyInvoice;

        public static string RAddressInvoice;
        public static string RContactNumberInvoice;
        public static string RContactPersonInvoice;
        public static string RForEvaluation;
        public static string RTotalAmount;
        public static string RSpecialInstruction;
        public static string RContainsDangerous;
        public static string RIdentification;
        public static string RUrgentRequest;


        private void dtg_document_CellClick(object sender, DataGridViewCellEventArgs e)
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

                        RTransnum = dtg_document.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        RRequestType = dtg_document.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        RShipmentMode = dtg_document.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        RChargeTo = dtg_document.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        RIncoterms = dtg_document.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        RCostCenter = dtg_document.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        RBudgetController = dtg_document.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        RPayerAccountNo = dtg_document.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        RCompanyName = dtg_document.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        RCountry = dtg_document.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        RAddress = dtg_document.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        RCity = dtg_document.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        RPostalCode = dtg_document.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        RContactNumber = dtg_document.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        RContactPerson = dtg_document.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        RCompanyName3rdParty = dtg_document.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        RCountry3rdParty = dtg_document.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        RAddress3rdParty = dtg_document.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        RCity3rdParty = dtg_document.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        RPostalCode3rdParty = dtg_document.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        RContactNumber3rdParty = dtg_document.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        RContactPerson3rdParty = dtg_document.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        RRemarks = dtg_document.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        RRequestorEmail = dtg_document.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        RSection = dtg_document.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        RLocalNumber = dtg_document.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        RDateReceived = dtg_document.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        RTotalNoOfBox = dtg_document.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        RTotalQtyPcs = dtg_document.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        RTotalWeight = dtg_document.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        RTotalVolumem3 = dtg_document.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        RPackageType = dtg_document.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FRTypeOfInvoice = dtg_document.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        RCompanyInvoice = dtg_document.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        RAddressInvoice = dtg_document.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        RContactNumberInvoice = dtg_document.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        RContactPersonInvoice = dtg_document.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        RForEvaluation = dtg_document.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();

                        RTotalAmount = dtg_document.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        RSpecialInstruction = dtg_document.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        RContainsDangerous = dtg_document.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        RIdentification = label8.Text;
                        RUrgentRequest = dtg_document.Rows[e.RowIndex].Cells["Urgent Request"].Value.ToString();

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.load_rejected_details();                      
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
