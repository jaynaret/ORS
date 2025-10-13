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
    public partial class FRM_FORPICKUP_DOCUMENT : Form
    {
        public static FRM_FORPICKUP_DOCUMENT _instance;
        public FRM_FORPICKUP_DOCUMENT()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_FORPICKUP_DOCUMENT_Load(object sender, EventArgs e)
        {
            select_forpickup();
        }

        public void select_forpickup()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_forpickup = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FOR PICK UP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_document, select_tbltransaction_forpickup);
                this.dtg_document.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_forpickup = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'FOR PICK UP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_document, select_tbltransaction_forpickup);
                this.dtg_document.Columns["ID"].Visible = false;
            }
          
        }

        private void dtg_document_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_document.Columns[1].Width = 200;
            //dtg_document.Columns[3].Frozen = true;
            //dtg_document.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }

        public static string FPTransacNum;
        public static string FPRequestType;
        public static string FPhipmentMode;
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

        private void dtg_document_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    FPTransacNum = dtg_document.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    FPRequestType = dtg_document.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    FPhipmentMode = dtg_document.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    FPChargeTo = dtg_document.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    FPIncoterms = dtg_document.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    FPCostCenter = dtg_document.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    FPBudgetController = dtg_document.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    FPPayerAccountNo = dtg_document.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    FPCompanyName = dtg_document.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    FPCountry = dtg_document.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    FPAddress = dtg_document.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    FPCity = dtg_document.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    FPPostalCode = dtg_document.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    FPContactNumber = dtg_document.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    FPContactPerson = dtg_document.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    FPCompanyName3rdParty = dtg_document.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    FPCountry3rdParty = dtg_document.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    FPAddress3rdParty = dtg_document.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    FPCity3rdParty = dtg_document.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    FPPostalCode3rdParty = dtg_document.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    FPContactNumber3rdParty = dtg_document.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    FPContactPerson3rdParty = dtg_document.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    FPRemarks = dtg_document.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    FPRequestorEmail = dtg_document.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    FPSection = dtg_document.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    FPLocalNumber = dtg_document.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    FPDateReceived = dtg_document.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_forpickup();
                    a.ShowDialog();

                }
                catch
                {

                }
            }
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
    }
}
