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
    public partial class FRM_NEXTWDNOTIF : Form
    {
        public FRM_NEXTWDNOTIF()
        {
            InitializeComponent();
        }

        private void FRM_NEXTWDNOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
            load_nxtwd_documents();
            cmbxShowEntries.SelectedIndex = 0;
        }

        //-----------------------------------------------------------------------------------> Select all from table Tbl_Masterlist_Request_Documents
        private void load_nxtwd_documents()
        {
            if(FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_nxtwd_documents = "select * from [dbo].[Tbl_Documents_NextWorkingDay] ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_nxtwddocuments, select_nxtwd_documents);
                this.dtg_nxtwddocuments.Columns["ID"].Visible = false;
            }
            else
            {
                string select_nxtwd_documents = "select * from [dbo].[Tbl_Documents_NextWorkingDay] where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_nxtwddocuments, select_nxtwd_documents);
                this.dtg_nxtwddocuments.Columns["ID"].Visible = false;
            }

          
        }

        private void dtg_nxtwddocuments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_nxtwddocuments.Columns[2].Frozen = true;
            dtg_nxtwddocuments.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.MediumAquamarine;
        } 



        public static string NXTTransacNum;
        public static string NXTRequestType;
        public static string NXTShipmentMode;
        public static string NXTChargeTo;
        public static string NXTIncoterms;
        public static string NXTCostCenter;
        public static string NXTBudgetController;
        public static string NXTPayerAccountNo;
        public static string NXTCompanyName;
        public static string NXTCountry;
        public static string NXTAddress;
        public static string NXTCity;
        public static string NXTPostalCode;
        public static string NXTContactNumber;
        public static string NXTContactPerson;
        public static string NXTCompanyName3rdParty;
        public static string NXTCountry3rdParty;
        public static string NXTAddress3rdParty;
        public static string NXTCity3rdParty;
        public static string NXTPostalCode3rdParty;
        public static string NXTContactNumber3rdParty;
        public static string NXTContactPerson3rdParty;
        public static string NXTRemarks;
        public static string NXTRequestorEmail;
        public static string NXTSection;
        public static string NXTLocalNumber;
        public static string NXTDateReceived;
        
        private void dtg_nxtwddocuments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                try
                {
                    NXTTransacNum = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                    NXTRequestType = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                    NXTShipmentMode = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                    NXTChargeTo = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                    NXTIncoterms = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                    NXTCostCenter = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                    NXTBudgetController = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    NXTPayerAccountNo = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                    NXTCompanyName = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                    NXTCountry = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                    NXTAddress = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                    NXTCity = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["City"].Value.ToString();
                    NXTPostalCode = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                    NXTContactNumber = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                    NXTContactPerson = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                    NXTCompanyName3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                    NXTCountry3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                    NXTAddress3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                    NXTCity3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                    NXTPostalCode3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                    NXTContactNumber3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                    NXTContactPerson3rdParty = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                    NXTRemarks = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                    NXTRequestorEmail = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                    NXTSection = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    NXTLocalNumber = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                    NXTDateReceived = dtg_nxtwddocuments.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                    FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                    FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_nxtwd();
                    a.ShowDialog();

                }
                catch
                {

                }
            }
        }
    }
}
