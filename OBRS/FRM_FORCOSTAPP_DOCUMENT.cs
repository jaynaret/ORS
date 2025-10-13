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
    public partial class FRM_FORCOSTAPP_DOCUMENT : Form
    {
        public static FRM_FORCOSTAPP_DOCUMENT _instance;
        public FRM_FORCOSTAPP_DOCUMENT()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_FORCOSTAPP_DOCUMENT_Load(object sender, EventArgs e)
        {
            select_forcostapp();
        }

        private void dtg_document_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_document.Columns[1].Width = 200;
            //dtg_document.Columns[3].Frozen = true;
            //dtg_document.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }

        public void select_forcostapp()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where  [STATUS] = 'FOR COST APP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_document, select_tbltransaction_delivered);
                this.dtg_document.Columns["ID"].Visible = false;
            }
            else
            {
                string select_tbltransaction_delivered = "SELECT * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND  [STATUS] = 'FOR COST APP' ORDER BY [TransacNum] DESC";
                BPS_LOGIN.RETRIEVEDTG(dtg_document, select_tbltransaction_delivered);
                this.dtg_document.Columns["ID"].Visible = false;
            }          
        }

        public static string FCTransacNum;
        public static string FCRequestType;
        public static string FChipmentMode;
        public static string FCChargeTo;
        public static string FCIncoterms;
        public static string FCCostCenter;
        public static string FCBudgetController;
        public static string FCPayerAccountNo;
        public static string FCCompanyName;
        public static string FCCountry;
        public static string FCAddress;
        public static string FCCity;
        public static string FCPostalCode;
        public static string FCContactNumber;
        public static string FCContactPerson;
        public static string FCCompanyName3rdParty;
        public static string FCCountry3rdParty;
        public static string FCAddress3rdParty;
        public static string FCCity3rdParty;
        public static string FCPostalCode3rdParty;
        public static string FCContactNumber3rdParty;
        public static string FCContactPerson3rdParty;
        public static string FCRemarks;
        public static string FCRequestorEmail;
        public static string FCSection;
        public static string FCLocalNumber;
        public static string FCDateReceived;


        private void dtg_document_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                try
                {
                    FCTransacNum = dtg_document.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    FCRequestType = dtg_document.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    FChipmentMode = dtg_document.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    FCChargeTo = dtg_document.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    FCIncoterms = dtg_document.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    FCCostCenter = dtg_document.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    FCBudgetController = dtg_document.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    FCPayerAccountNo = dtg_document.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    FCCompanyName = dtg_document.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    FCCountry = dtg_document.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    FCAddress = dtg_document.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    FCCity = dtg_document.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    FCPostalCode = dtg_document.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    FCContactNumber = dtg_document.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    FCContactPerson = dtg_document.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    FCCompanyName3rdParty = dtg_document.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    FCCountry3rdParty = dtg_document.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    FCAddress3rdParty = dtg_document.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    FCCity3rdParty = dtg_document.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    FCPostalCode3rdParty = dtg_document.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    FCContactNumber3rdParty = dtg_document.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    FCContactPerson3rdParty = dtg_document.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    FCRemarks = dtg_document.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    FCRequestorEmail = dtg_document.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    FCSection = dtg_document.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    FCLocalNumber = dtg_document.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    FCDateReceived = dtg_document.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_forcostapp();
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
