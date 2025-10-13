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
    public partial class FRM_ENDORSETOWH_DOCUMENT : Form
    {
        public static FRM_ENDORSETOWH_DOCUMENT _instance;
        public FRM_ENDORSETOWH_DOCUMENT()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_ENDORSETOWH_DOCUMENT_Load(object sender, EventArgs e)
        {
            select_endorsetowhdocs();
        }

        public void select_endorsetowhdocs()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_endorsetowh = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'ENDORSE TO WH' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_endorsetowh, select_tbltransaction_endorsetowh);
                this.dtg_endorsetowh.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_endorsetowh = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'ENDORSE TO WH' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_endorsetowh, select_tbltransaction_endorsetowh);
                this.dtg_endorsetowh.Columns["ID"].Visible = false;
            }
             
        }

        private void dtg_endorsetowh_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_endorsetowh.Columns[1].Width = 200;
            //dtg_endorsetowh.Columns[3].Frozen = true;
            //dtg_endorsetowh.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }


        public static string EWTransacNum;
        public static string EWRequestType;
        public static string EWhipmentMode;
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

        private void dtg_endorsetowh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    EWTransacNum = dtg_endorsetowh.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    EWRequestType = dtg_endorsetowh.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    EWhipmentMode = dtg_endorsetowh.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    EWChargeTo = dtg_endorsetowh.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    EWIncoterms = dtg_endorsetowh.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    EWCostCenter = dtg_endorsetowh.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    EWBudgetController = dtg_endorsetowh.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    EWPayerAccountNo = dtg_endorsetowh.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    EWCompanyName = dtg_endorsetowh.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    EWCountry = dtg_endorsetowh.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    EWAddress = dtg_endorsetowh.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    EWCity = dtg_endorsetowh.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    EWPostalCode = dtg_endorsetowh.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    EWContactNumber = dtg_endorsetowh.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    EWContactPerson = dtg_endorsetowh.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    EWCompanyName3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    EWCountry3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    EWAddress3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    EWCity3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    EWPostalCode3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    EWContactNumber3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    EWContactPerson3rdParty = dtg_endorsetowh.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    EWRemarks = dtg_endorsetowh.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    EWRequestorEmail = dtg_endorsetowh.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    EWSection = dtg_endorsetowh.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    EWLocalNumber = dtg_endorsetowh.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    EWDateReceived = dtg_endorsetowh.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_endorsetowh();
                    a.ShowDialog();

                }
                catch
                {

                }
            }
        }

        private void dtg_endorsetowh_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtg_endorsetowh.Columns[1].Width = 200;
            dtg_endorsetowh.Columns[3].Frozen = true;

            // Change row color based on specific value
            for (int i = 0; i < dtg_endorsetowh.RowCount; i++)
            {
                if (dtg_endorsetowh.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                {
                    dtg_endorsetowh.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                    dtg_endorsetowh.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                    dtg_endorsetowh.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                    dtg_endorsetowh.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                }
                if (dtg_endorsetowh.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                {
                    dtg_endorsetowh.Rows[i].DefaultCellStyle.BackColor = Color.White;
                    dtg_endorsetowh.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                }
            }
        }



    }
}
