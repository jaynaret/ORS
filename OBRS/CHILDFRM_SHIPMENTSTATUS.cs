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
    public partial class CHILDFRM_SHIPMENTSTATUS : Form
    {
        public CHILDFRM_SHIPMENTSTATUS()
        {
            InitializeComponent();
        }

        private void CHILDFRM_SHIPMENTSTATUS_Load(object sender, EventArgs e)
        {
            load_tbl_masterlist_request_docu();
            load_tbl_masterlist_request_cargo();
        }

        private void load_tbl_masterlist_request_docu()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_request_documents = "select * from Tbl_Masterlist_Request_Documents where [Request Status] != 'FINISHED' AND [Request Status] != 'REJECTED' AND [Request Status] != 'CANCELLED' ORDER BY ID DESC ";
                CRUD.RETRIEVEDTG(dtg_masterlist_documents, select_request_documents);
                this.dtg_masterlist_documents.Columns["ID"].Visible = false;
                //this.dtg_masterlist_documents.Columns["ShipmentMode"].Visible = false;
                //this.dtg_masterlist_documents.Columns["ChargeTo"].Visible = false;
                //this.dtg_masterlist_documents.Columns["Incoterms"].Visible = false;
                //this.dtg_masterlist_documents.Columns["PayerAccountNo"].Visible = false;
                this.dtg_masterlist_documents.Columns["CompanyName"].Visible = false;
                this.dtg_masterlist_documents.Columns["Country"].Visible = false;
                this.dtg_masterlist_documents.Columns["Address"].Visible = false;
                this.dtg_masterlist_documents.Columns["City"].Visible = false;
                this.dtg_masterlist_documents.Columns["PostalCode"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactNumber"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactPerson"].Visible = false;
                this.dtg_masterlist_documents.Columns["CompanyName3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["Country3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["Address3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["City3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["PostalCode3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactNumber3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactPerson3rdParty"].Visible = false;
            }
            else
            {
                string select_request_documents = "select * from Tbl_Masterlist_Request_Documents where SECTION IN (SELECT DISTINCT SECTION FROM Tbl_Account_Access WHERE [EMPLOYEE NUMBER] = '"+BPS_LOGIN.EmpNo+"') AND [Request Status] != 'FINISHED' AND [Request Status] != 'REJECTED' AND [Request Status] != 'CANCELLED' ORDER BY ID DESC ";
                CRUD.RETRIEVEDTG(dtg_masterlist_documents, select_request_documents);
                this.dtg_masterlist_documents.Columns["ID"].Visible = false;               
                //this.dtg_masterlist_documents.Columns["ShipmentMode"].Visible = false;
                //this.dtg_masterlist_documents.Columns["ChargeTo"].Visible = false;
                //this.dtg_masterlist_documents.Columns["Incoterms"].Visible = false;
                this.dtg_masterlist_documents.Columns["PayerAccountNo"].Visible = false;
                this.dtg_masterlist_documents.Columns["CompanyName"].Visible = false;
                this.dtg_masterlist_documents.Columns["Country"].Visible = false;
                this.dtg_masterlist_documents.Columns["Address"].Visible = false;
                this.dtg_masterlist_documents.Columns["City"].Visible = false;
                this.dtg_masterlist_documents.Columns["PostalCode"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactNumber"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactPerson"].Visible = false;
                this.dtg_masterlist_documents.Columns["CompanyName3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["Country3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["Address3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["City3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["PostalCode3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactNumber3rdParty"].Visible = false;
                this.dtg_masterlist_documents.Columns["ContactPerson3rdParty"].Visible = false;
            }

            
        }

        private void load_tbl_masterlist_request_cargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_request_documents = "select * from Tbl_Masterlist_Request_Cargo where [Request Status] != 'FINISHED' AND [Request Status] != 'REJECTED' AND [Request Status] != 'CANCELLED'  ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_masterlist_cargo, select_request_documents);
                this.dtg_masterlist_cargo.Columns["ID"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Shipment Mode"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ChargeTo"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Incoterms"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Payer AccountNo"].Visible = false;
                this.dtg_masterlist_cargo.Columns["CompanyName"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Country"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Address"].Visible = false;
                this.dtg_masterlist_cargo.Columns["City"].Visible = false;
                this.dtg_masterlist_cargo.Columns["PostalCode"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Contact Number"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Contact Person"].Visible = false;
                this.dtg_masterlist_cargo.Columns["CompanyName 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Country 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Address 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["City 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["PostalCode 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactNumber 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactPerson 3rdParty"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalNo.OfBox"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalQtyPcs"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalWeight"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalVolume/m3"].Visible = false;
                this.dtg_masterlist_cargo.Columns["PackageType"].Visible = false;
                this.dtg_masterlist_cargo.Columns["TypeOfInvoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["CompanyName Invoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Address Invoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactNumber Invoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactPerson Invoice"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["For Evaluation"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["Total Amount"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["Special Instructions"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Contains Dangerous"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Remarks"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Requestor Email"].Visible = false;
                
            }
            else
            {
                string select_request_documents = "select * from Tbl_Masterlist_Request_Cargo where SECTION IN (SELECT DISTINCT SECTION FROM Tbl_Account_Access WHERE [EMPLOYEE NUMBER] = '" + BPS_LOGIN.EmpNo + "') AND [Request Status] != 'FINISHED' AND [Request Status] != 'REJECTED' AND [Request Status] != 'CANCELLED'  ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_masterlist_cargo, select_request_documents);
                this.dtg_masterlist_cargo.Columns["ID"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Shipment Mode"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ChargeTo"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Incoterms"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Payer AccountNo"].Visible = false;
                this.dtg_masterlist_cargo.Columns["CompanyName"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Country"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Address"].Visible = false;
                this.dtg_masterlist_cargo.Columns["City"].Visible = false;
                this.dtg_masterlist_cargo.Columns["PostalCode"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Contact Number"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Contact Person"].Visible = false;
                this.dtg_masterlist_cargo.Columns["CompanyName 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Country 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Address 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["City 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["PostalCode 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactNumber 3rdParty"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactPerson 3rdParty"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalNo.OfBox"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalQtyPcs"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalWeight"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["TotalVolume/m3"].Visible = false;
                this.dtg_masterlist_cargo.Columns["PackageType"].Visible = false;
                this.dtg_masterlist_cargo.Columns["TypeOfInvoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["CompanyName Invoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Address Invoice"].Visible = false;
                this.dtg_masterlist_cargo.Columns["ContactNumber Invoice"].Visible = false;
               this.dtg_masterlist_cargo.Columns["ContactPerson Invoice"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["For Evaluation"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["Total Amount"].Visible = false;
                //this.dtg_masterlist_cargo.Columns["Special Instructions"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Contains Dangerous"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Remarks"].Visible = false;
                this.dtg_masterlist_cargo.Columns["Requestor Email"].Visible = false;
            }          
        }

        private void dtg_masterlist_cargo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
           
                   
        }

        private void dtg_masterlist_documents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            
            

        }

        private void btnAutoRefresh_Click(object sender, EventArgs e)
        {
            if (btnAutoRefresh.Text == "ENABLE AUTO REFRESH")
            {
                btnAutoRefresh.Text = "DISABLE AUTO REFRESH";
                btnAutoRefresh.BackColor = Color.LightCoral;
                timerautorefresh.Start();
                pictureBox1.Visible = true;
            }
            else
            {
                btnAutoRefresh.Text = "ENABLE AUTO REFRESH";
                btnAutoRefresh.BackColor = Color.FromArgb(0, 150, 136);
                timerautorefresh.Stop();
                pictureBox1.Visible = false;
            }
        }

        private void timerautorefresh_Tick(object sender, EventArgs e)
        {
            load_tbl_masterlist_request_docu();
            load_tbl_masterlist_request_cargo();
        }

        //--------------------------------------------------->SECTION SPV APPROVAL
        public static string MTransacNum;
        public static string MRequestType;
        public static string MShipmentMode;
        public static string MChargeTo;
        public static string MIncoterms;
        public static string MCostCenter;
        public static string MBudgetController;
        public static string MPayerAccountNo;
        public static string MCompanyName;
        public static string MCountry;
        public static string MAddress;
        public static string MCity;
        public static string MPostalCode;
        public static string MContactNumber;
        public static string MContactPerson;
        public static string MCompanyName3rdParty;
        public static string MCountry3rdParty;
        public static string MAddress3rdParty;
        public static string MCity3rdParty;
        public static string MPostalCode3rdParty;
        public static string MContactNumber3rdParty;
        public static string MContactPerson3rdParty;
        public static string MRemarks;
        public static string MRequestorEmail;
        public static string MSection;
        public static string MLocalNumber;
        public static string MDateReceived;
        //--------------------------------------------------->SECTION MGR APPROVAL
        public static string MGRTransacNum;
        public static string MGRRequestType;
        public static string MGRShipmentMode;
        public static string MGRChargeTo;
        public static string MGRIncoterms;
        public static string MGRCostCenter;
        public static string MGRBudgetController;
        public static string MGRPayerAccountNo;
        public static string MGRCompanyName;
        public static string MGRCountry;
        public static string MGRAddress;
        public static string MGRCity;
        public static string MGRPostalCode;
        public static string MGRContactNumber;
        public static string MGRContactPerson;
        public static string MGRCompanyName3rdParty;
        public static string MGRCountry3rdParty;
        public static string MGRAddress3rdParty;
        public static string MGRCity3rdParty;
        public static string MGRPostalCode3rdParty;
        public static string MGRContactNumber3rdParty;
        public static string MGRContactPerson3rdParty;
        public static string MGRRemarks;
        public static string MGRRequestorEmail;
        public static string MGRSection;
        public static string MGRLocalNumber;
        public static string MGRDateReceived;
        //--------------------------------------------------->ORS PIC APPROVAL
        public static string PTransacNum;
        public static string PRequestType;
        public static string PShipmentMode;
        public static string PChargeTo;
        public static string PIncoterms;
        public static string PCostCenter;
        public static string PBudgetController;
        public static string PPayerAccountNo;
        public static string PCompanyName;
        public static string PCountry;
        public static string PAddress;
        public static string PCity;
        public static string PPostalCode;
        public static string PContactNumber;
        public static string PContactPerson;
        public static string PCompanyName3rdParty;
        public static string PCountry3rdParty;
        public static string PAddress3rdParty;
        public static string PCity3rdParty;
        public static string PPostalCode3rdParty;
        public static string PContactNumber3rdParty;
        public static string PContactPerson3rdParty;
        public static string PRemarks;
        public static string PRequestorEmail;
        public static string PSection;
        public static string PLocalNumber;
        public static string PDateReceived;
        //--------------------------------------------------->ORS SPV APPROVAL
        public static string STransacNum;
        public static string SRequestType;
        public static string SShipmentMode;
        public static string SChargeTo;
        public static string SIncoterms;
        public static string SCostCenter;
        public static string SBudgetController;
        public static string SPayerAccountNo;
        public static string SCompanyName;
        public static string SCountry;
        public static string SAddress;
        public static string SCity;
        public static string SPostalCode;
        public static string SContactNumber;
        public static string SContactPerson;
        public static string SCompanyName3rdParty;
        public static string SCountry3rdParty;
        public static string SAddress3rdParty;
        public static string SCity3rdParty;
        public static string SPostalCode3rdParty;
        public static string SContactNumber3rdParty;
        public static string SContactPerson3rdParty;
        public static string SRemarks;
        public static string SRequestorEmail;
        public static string SSection;
        public static string SLocalNumber;
        public static string SDateReceived;
        //--------------------------------------------------->NXT WD DOCUMENTS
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
        //--------------------------------------------------->ENDORSE TO WH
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
        //--------------------------------------------------->FOR PICKUP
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
        //--------------------------------------------------->DELIVERED
        public static string DDTransacNum;
        public static string DDRequestType;
        public static string DDhipmentMode;
        public static string DDChargeTo;
        public static string DDIncoterms;
        public static string DDCostCenter;
        public static string DDBudgetController;
        public static string DDPayerAccountNo;
        public static string DDCompanyName;
        public static string DDCountry;
        public static string DDAddress;
        public static string DDCity;
        public static string DDPostalCode;
        public static string DDContactNumber;
        public static string DDContactPerson;
        public static string DDCompanyName3rdParty;
        public static string DDCountry3rdParty;
        public static string DDAddress3rdParty;
        public static string DDCity3rdParty;
        public static string DDPostalCode3rdParty;
        public static string DDContactNumber3rdParty;
        public static string DDContactPerson3rdParty;
        public static string DDRemarks;
        public static string DDRequestorEmail;
        public static string DDSection;
        public static string DDLocalNumber;
        public static string DDDateReceived;
        //--------------------------------------------------->FOR COSTAPP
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





        string value;
        private void dtg_masterlist_documents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                value = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                string select_request_status = "SELECT * FROM [dbo].[Tbl_Masterlist_Request_Documents] WHERE [TransacNum] = '"+ value + "'";
                CRUD.RETRIEVESINGLE(select_request_status);

                if (CRUD.dt.Rows[0]["Request Status"].ToString() == "SECTION SPV APPROVAL")
                {
                    try
                    {
                        MTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        MRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        MShipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        MChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        MIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        MCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        MBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        MPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        MCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        MCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        MAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        MCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        MPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        MContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        MContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        MCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        MCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        MAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        MCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        MPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        MContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        MContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        MRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        MRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        MSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        MLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        MDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_sectionspv1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if(CRUD.dt.Rows[0]["Request Status"].ToString() == "SECTION MGR APPROVAL")
                {
                    try
                    {
                        MGRTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        MGRRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        MGRShipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        MGRChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        MGRIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        MGRCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        MGRBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        MGRPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        MGRCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        MGRCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        MGRAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        MGRCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        MGRPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        MGRContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        MGRContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        MGRCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        MGRCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        MGRAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        MGRCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        MGRPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        MGRContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        MGRContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        MGRRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        MGRRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        MGRSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        MGRLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        MGRDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();


                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_sectionmgr1();
                        a.ShowDialog();
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "ORS PIC APPROVAL")
                {
                    try
                    {
                        PTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        PRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        PShipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        PChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        PIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        PCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        PBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        PPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        PCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        PCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        PAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        PCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        PPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        PContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        PContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        PCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        PCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        PAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        PCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        PPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        PContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        PContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        PRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        PRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        PSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        PLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        PDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();


                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_orspic1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "ORS SPV APPROVAL")
                {
                    try
                    {
                        STransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        SRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        SShipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        SChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        SIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        SCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        SBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        SPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        SCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        SCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        SAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        SCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        SPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        SContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        SContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        SCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        SCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        SAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        SCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        SPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        SContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        SContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        SRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        SRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        SSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        SLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        SDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_orsspv1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "NEXT WORKING DAYS")
                {
                    try
                    {
                        NXTTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        NXTRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        NXTShipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        NXTChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        NXTIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        NXTCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        NXTBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        NXTPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        NXTCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        NXTCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        NXTAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        NXTCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        NXTPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        NXTContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        NXTContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        NXTCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        NXTCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        NXTAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        NXTCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        NXTPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        NXTContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        NXTContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        NXTRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        NXTRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        NXTSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        NXTLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        NXTDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_nxtwd1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "ENDORSE TO WH")
                {
                    try
                    {
                        EWTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        EWRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        EWhipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        EWChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        EWIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        EWCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        EWBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        EWPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        EWCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        EWCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        EWAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        EWCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        EWPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        EWContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        EWContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        EWCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        EWCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        EWAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        EWCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        EWPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        EWContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        EWContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        EWRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        EWRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        EWSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        EWLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        EWDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_endorsetowh1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "FOR PICK UP")
                {
                    try
                    {
                        FPTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FPRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        FPhipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        FPChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FPIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FPCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FPBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        FPPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        FPCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FPCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FPAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FPCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FPPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FPContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        FPContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        FPCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        FPCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        FPAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        FPCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        FPPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        FPContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        FPContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        FPRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        FPRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        FPSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FPLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FPDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_forpickup1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "DELIVERED")
                {
                    try
                    {
                        DDTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        DDRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        DDhipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        DDChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        DDIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        DDCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        DDBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        DDPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        DDCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        DDCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        DDAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        DDCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        DDPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        DDContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        DDContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        DDCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        DDCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        DDAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        DDCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        DDPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        DDContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        DDContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        DDRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        DDRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        DDSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        DDLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        DDDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_delivered1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "FOR COST APP")
                {
                    try
                    {
                        FCTransacNum = dtg_masterlist_documents.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FCRequestType = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestType"].Value.ToString();
                        FChipmentMode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ShipmentMode"].Value.ToString();
                        FCChargeTo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FCIncoterms = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FCCostCenter = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FCBudgetController = dtg_masterlist_documents.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                        FCPayerAccountNo = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PayerAccountNo"].Value.ToString();
                        FCCompanyName = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FCCountry = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FCAddress = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FCCity = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FCPostalCode = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FCContactNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber"].Value.ToString();
                        FCContactPerson = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson"].Value.ToString();
                        FCCompanyName3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["CompanyName3rdParty"].Value.ToString();
                        FCCountry3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Country3rdParty"].Value.ToString();
                        FCAddress3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Address3rdParty"].Value.ToString();
                        FCCity3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["City3rdParty"].Value.ToString();
                        FCPostalCode3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["PostalCode3rdParty"].Value.ToString();
                        FCContactNumber3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactNumber3rdParty"].Value.ToString();
                        FCContactPerson3rdParty = dtg_masterlist_documents.Rows[e.RowIndex].Cells["ContactPerson3rdParty"].Value.ToString();
                        FCRemarks = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                        FCRequestorEmail = dtg_masterlist_documents.Rows[e.RowIndex].Cells["RequestorEmail"].Value.ToString();
                        FCSection = dtg_masterlist_documents.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FCLocalNumber = dtg_masterlist_documents.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FCDateReceived = dtg_masterlist_documents.Rows[e.RowIndex].Cells["DateReceived"].Value.ToString();

                        FRM_DOCUMENTS_VIEWINGPAGE a = new FRM_DOCUMENTS_VIEWINGPAGE();
                        FRM_DOCUMENTS_VIEWINGPAGE._instance.select_doc_forcostapp1();
                        a.ShowDialog();

                    }
                    catch
                    {

                    }
                }



            }                     
        }


        //-------------------------------------------------->SECTION SPV APPROVAL
        public static string CTransnum;
        public static string CRequestType;
        public static string CShipmentMode;
        public static string CChargeTo;
        public static string CIncoterms;
        public static string CCostCenter;
        public static string CBudgetController;
        public static string CPayerAccountNo;
        public static string CCompanyName;
        public static string CCountry;
        public static string CAddress;
        public static string CCity;
        public static string CPostalCode;
        public static string CContactNumber;
        public static string CContactPerson;
        public static string CCompanyName3rdParty;
        public static string CCountry3rdParty;
        public static string CAddress3rdParty;
        public static string CCity3rdParty;
        public static string CPostalCode3rdParty;
        public static string CContactNumber3rdParty;
        public static string CContactPerson3rdParty;
        public static string CRemarks;
        public static string CRequestorEmail;
        public static string CSection;
        public static string CLocalNumber;
        public static string CDateReceived;
        public static string CTotalNoOfBox;
        public static string CTotalQtyPcs;
        public static string CTotalWeight;
        public static string CTotalVolumem3;
        public static string CPackageType;
        public static string CTypeOfInvoice;
        public static string CCompanyInvoice;
        public static string CAddressInvoice;
        public static string CContactNumberInvoice;
        public static string CContactPersonInvoice;
        public static string CForEvaluation;
        public static string CTotalAmount;
        public static string CSpecialInstruction;
        public static string CContainsDangerous;
        public static string CIdentification;
        //-------------------------------------------------->SECTION MGR APPROVAL
        public static string MGRTransnum1;
        public static string MGRRequestType1;
        public static string MGRShipmentMode1;
        public static string MGRChargeTo1;
        public static string MGRIncoterms1;
        public static string MGRCostCenter1;
        public static string MGRBudgetController1;
        public static string MGRPayerAccountNo1;
        public static string MGRCompanyName1;
        public static string MGRCountry1;
        public static string MGRAddress1;
        public static string MGRCity1;
        public static string MGRPostalCode1;
        public static string MGRContactNumber1;
        public static string MGRContactPerson1;
        public static string MGRCompanyName3rdParty1;
        public static string MGRCountry3rdParty1;
        public static string MGRAddress3rdParty1;
        public static string MGRCity3rdParty1;
        public static string MGRPostalCode3rdParty1;
        public static string MGRContactNumber3rdParty1;
        public static string MGRContactPerson3rdParty1;
        public static string MGRRemarks1;
        public static string MGRRequestorEmail1;
        public static string MGRSection1;
        public static string MGRLocalNumber1;
        public static string MGRDateReceived1;
        public static string MGRTotalNoOfBox1;
        public static string MGRTotalQtyPcs1;
        public static string MGRTotalWeight1;
        public static string MGRTotalVolumem31;
        public static string MGRPackageType1;
        public static string MGRTypeOfInvoice1;
        public static string MGRCompanyInvoice1;
        public static string MGRAddressInvoice1;
        public static string MGRContactNumberInvoice1;
        public static string MGRContactPersonInvoice1;
        public static string MGRForEvaluation1;
        public static string MGRTotalAmount1;
        public static string MGRSpecialInstruction1;
        public static string MGRContainsDangerous1;
        public static string MGRIdentification1;
        //-------------------------------------------------->ORS PIC APPROVAL
        public static string ORSPICTransnum;
        public static string ORSPICRequestType;
        public static string ORSPICShipmentMode;
        public static string ORSPICChargeTo;
        public static string ORSPICIncoterms;
        public static string ORSPICCostCenter;
        public static string ORSPICBudgetController;
        public static string ORSPICPayerAccountNo;
        public static string ORSPICCompanyName;
        public static string ORSPICCountry;
        public static string ORSPICAddress;
        public static string ORSPICCity;
        public static string ORSPICPostalCode;
        public static string ORSPICContactNumber;
        public static string ORSPICContactPerson;
        public static string ORSPICCompanyName3rdParty;
        public static string ORSPICCountry3rdParty;
        public static string ORSPICAddress3rdParty;
        public static string ORSPICCity3rdParty;
        public static string ORSPICPostalCode3rdParty;
        public static string ORSPICContactNumber3rdParty;
        public static string ORSPICContactPerson3rdParty;
        public static string ORSPICRemarks;
        public static string ORSPICRequestorEmail;
        public static string ORSPICSection;
        public static string ORSPICLocalNumber;
        public static string ORSPICDateReceived;
        public static string ORSPICTotalNoOfBox;
        public static string ORSPICTotalQtyPcs;
        public static string ORSPICTotalWeight;
        public static string ORSPICTotalVolumem3;
        public static string ORSPICPackageType;
        public static string ORSPICTypeOfInvoice;
        public static string ORSPICCompanyInvoice;
        public static string ORSPICAddressInvoice;
        public static string ORSPICContactNumberInvoice;
        public static string ORSPICContactPersonInvoice;
        public static string ORSPICForEvaluation;
        public static string ORSPICTotalAmount;
        public static string ORSPICSpecialInstruction;
        public static string ORSPICContainsDangerous;
        public static string ORSPICIdentification;
        //-------------------------------------------------->ORS SPV APPROVAL
        public static string ORSSPVTransnum;
        public static string ORSSPVRequestType;
        public static string ORSSPVShipmentMode;
        public static string ORSSPVChargeTo;
        public static string ORSSPVIncoterms;
        public static string ORSSPVCostCenter;
        public static string ORSSPVBudgetController;
        public static string ORSSPVPayerAccountNo;
        public static string ORSSPVCompanyName;
        public static string ORSSPVCountry;
        public static string ORSSPVAddress;
        public static string ORSSPVCity;
        public static string ORSSPVPostalCode;
        public static string ORSSPVContactNumber;
        public static string ORSSPVContactPerson;
        public static string ORSSPVCompanyName3rdParty;
        public static string ORSSPVCountry3rdParty;
        public static string ORSSPVAddress3rdParty;
        public static string ORSSPVCity3rdParty;
        public static string ORSSPVPostalCode3rdParty;
        public static string ORSSPVContactNumber3rdParty;
        public static string ORSSPVContactPerson3rdParty;
        public static string ORSSPVRemarks;
        public static string ORSSPVRequestorEmail;
        public static string ORSSPVSection;
        public static string ORSSPVLocalNumber;
        public static string ORSSPVDateReceived;
        public static string ORSSPVTotalNoOfBox;
        public static string ORSSPVTotalQtyPcs;
        public static string ORSSPVTotalWeight;
        public static string ORSSPVTotalVolumem3;
        public static string ORSSPVPackageType;
        public static string ORSSPVTypeOfInvoice;
        public static string ORSSPVCompanyInvoice;
        public static string ORSSPVAddressInvoice;
        public static string ORSSPVContactNumberInvoice;
        public static string ORSSPVContactPersonInvoice;
        public static string ORSSPVForEvaluation;
        public static string ORSSPVTotalAmount;
        public static string ORSSPVSpecialInstruction;
        public static string ORSSPVContainsDangerous;
        public static string ORSSPVIdentification;
        //-------------------------------------------------->NXT WORKING DAYS
        public static string NXCTransnum;
        public static string NXCRequestType;
        public static string NXCShipmentMode;
        public static string NXCChargeTo;
        public static string NXCIncoterms;
        public static string NXCCostCenter;
        public static string NXCBudgetController;
        public static string NXCPayerAccountNo;
        public static string NXCCompanyName;
        public static string NXCCountry;
        public static string NXCAddress;
        public static string NXCCity;
        public static string NXCPostalCode;
        public static string NXCContactNumber;
        public static string NXCContactPerson;
        public static string NXCCompanyName3rdParty;
        public static string NXCCountry3rdParty;
        public static string NXCAddress3rdParty;
        public static string NXCCity3rdParty;
        public static string NXCPostalCode3rdParty;
        public static string NXCContactNumber3rdParty;
        public static string NXCContactPerson3rdParty;
        public static string NXCRemarks;
        public static string NXCRequestorEmail;
        public static string NXCSection;
        public static string NXCLocalNumber;
        public static string NXCDateReceived;
        public static string NXCTotalNoOfBox;
        public static string NXCTotalQtyPcs;
        public static string NXCTotalWeight;
        public static string NXCTotalVolumem3;
        public static string NXCPackageType;
        public static string NXCTypeOfInvoice;
        public static string NXCCompanyInvoice;
        public static string NXCAddressInvoice;
        public static string NXCContactNumberInvoice;
        public static string NXCContactPersonInvoice;
        public static string NXCForEvaluation;
        public static string NXCTotalAmount;
        public static string NXCSpecialInstruction;
        public static string NXCContainsDangerous;
        public static string NXCIdentification;

        //-------------------------------------------------->ENDORSE TO WAREHOUSE
        public static string EWTransnum1;
        public static string EWRequestType1;
        public static string EWShipmentMode1;
        public static string EWChargeTo1;
        public static string EWIncoterms1;
        public static string EWCostCenter1;
        public static string EWBudgetController1;
        public static string EWPayerAccountNo1;
        public static string EWCompanyName1;
        public static string EWCountry1;
        public static string EWAddress1;
        public static string EWCity1;
        public static string EWPostalCode1;
        public static string EWContactNumber1;
        public static string EWContactPerson1;
        public static string EWCompanyName3rdParty1;
        public static string EWCountry3rdParty1;
        public static string EWAddress3rdParty1;
        public static string EWCity3rdParty1;
        public static string EWPostalCode3rdParty1;
        public static string EWContactNumber3rdParty1;
        public static string EWContactPerson3rdParty1;
        public static string EWRemarks1;
        public static string EWRequestorEmail1;
        public static string EWSection1;
        public static string EWLocalNumber1;
        public static string EWDateReceived1;
        public static string EWTotalNoOfBox1;
        public static string EWTotalQtyPcs1;
        public static string EWTotalWeight1;
        public static string EWTotalVolumem31;
        public static string EWPackageType1;
        public static string EWTypeOfInvoice1;
        public static string EWCompanyInvoice1;
        public static string EWAddressInvoice1;
        public static string EWContactNumberInvoice1;
        public static string EWContactPersonInvoice1;
        public static string EWForEvaluation1;
        public static string EWTotalAmount1;
        public static string EWSpecialInstruction1;
        public static string EWContainsDangerous1;
        public static string EWIdentification1;
        //-------------------------------------------------->FOR PICK UP
        public static string FPTransnum1;
        public static string FPRequestType1;
        public static string FPShipmentMode1;
        public static string FPChargeTo1;
        public static string FPIncoterms1;
        public static string FPCostCenter1;
        public static string FPBudgetController1;
        public static string FPPayerAccountNo1;
        public static string FPCompanyName1;
        public static string FPCountry1;
        public static string FPAddress1;
        public static string FPCity1;
        public static string FPPostalCode1;
        public static string FPContactNumber1;
        public static string FPContactPerson1;
        public static string FPCompanyName3rdParty1;
        public static string FPCountry3rdParty1;
        public static string FPAddress3rdParty1;
        public static string FPCity3rdParty1;
        public static string FPPostalCode3rdParty1;
        public static string FPContactNumber3rdParty1;
        public static string FPContactPerson3rdParty1;
        public static string FPRemarks1;
        public static string FPRequestorEmail1;
        public static string FPSection1;
        public static string FPLocalNumber1;
        public static string FPDateReceived1;
        public static string FPTotalNoOfBox1;
        public static string FPTotalQtyPcs1;
        public static string FPTotalWeight1;
        public static string FPTotalVolumem31;
        public static string FPPackageType1;
        public static string FPTypeOfInvoice1;
        public static string FPCompanyInvoice1;
        public static string FPAddressInvoice1;
        public static string FPContactNumberInvoice1;
        public static string FPContactPersonInvoice1;
        public static string FPForEvaluation1;
        public static string FPTotalAmount1;
        public static string FPSpecialInstruction1;
        public static string FPContainsDangerous1;
        public static string FPIdentification1;

        //--------------------------------------------------->DELIVERED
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

        //--------------------------------------------------->FOR COST APP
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

        //--------------------------------------------------->PENDING FOR LOA
        public static string FTransnum;
        public static string FRequestType;
        public static string FShipmentMode;
        public static string FChargeTo;
        public static string FIncoterms;
        public static string FCostCenter;
        public static string FBudgetController;
        public static string FPayerAccountNo;
        public static string FCompanyName;
        public static string FCountry;
        public static string FAddress;
        public static string FCity;
        public static string FPostalCode;
        public static string FContactNumber;
        public static string FContactPerson;
        public static string FCompanyName3rdParty;
        public static string FCountry3rdParty;
        public static string FAddress3rdParty;
        public static string FCity3rdParty;
        public static string FPostalCode3rdParty;
        public static string FContactNumber3rdParty;
        public static string FContactPerson3rdParty;
        public static string FRemarks;
        public static string FRequestorEmail;
        public static string FSection;
        public static string FLocalNumber;
        public static string FDateReceived;
        public static string FTotalNoOfBox;
        public static string FTotalQtyPcs;
        public static string FTotalWeight;
        public static string FTotalVolumem3;
        public static string FPackageType;
        public static string FTypeOfInvoice;
        public static string FCompanyInvoice;
        public static string FAddressInvoice;
        public static string FContactNumberInvoice;
        public static string FContactPersonInvoice;
        public static string FForEvaluation;
        public static string FTotalAmount;
        public static string FSpecialInstruction;
        public static string FContainsDangerous;
        public static string FIdentification;


        string value_cargo;
        private void dtg_masterlist_cargo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                value_cargo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                string select_request_status = "SELECT * FROM Tbl_Masterlist_Request_Cargo WHERE [TransacNum] = '" + value_cargo + "'";
                CRUD.RETRIEVESINGLE(select_request_status);

                if (CRUD.dt.Rows[0]["Request Status"].ToString() == "SECTION SPV APPROVAL")
                {
                    try
                    {
                                CTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                CRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                CShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                CChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                CIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                CCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                CBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                CPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                CCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                CCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                CAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                CCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                CPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                CContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                CContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                CCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                CCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                CAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                CCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                CPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                CContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                CContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                CRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                                CRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                CSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                CLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                CDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                                CTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                CTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                CTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                CTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                CPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                CTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                CCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                CAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                CContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                CContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                CForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                CTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                CSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                CContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                CIdentification = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.load_cargosectiospv_approval1();                              
                                a.ShowDialog();                       
                    }

                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "SECTION MGR APPROVAL")
                {
                    try
                    {
                        MGRTransnum1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        MGRRequestType1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        MGRShipmentMode1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        MGRChargeTo1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        MGRIncoterms1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        MGRCostCenter1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        MGRBudgetController1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        MGRPayerAccountNo1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        MGRCompanyName1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        MGRCountry1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        MGRAddress1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        MGRCity1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        MGRPostalCode1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        MGRContactNumber1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        MGRContactPerson1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        MGRCompanyName3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        MGRCountry3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        MGRAddress3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        MGRCity3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        MGRPostalCode3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        MGRContactNumber3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        MGRContactPerson3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        MGRRemarks1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        MGRRequestorEmail1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        MGRSection1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        MGRLocalNumber1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        MGRDateReceived1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        MGRTotalNoOfBox1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        MGRTotalQtyPcs1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        MGRTotalWeight1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        MGRTotalVolumem31 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        MGRPackageType1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        MGRTypeOfInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        MGRCompanyInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        MGRAddressInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        MGRContactNumberInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        MGRContactPersonInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        MGRForEvaluation1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        MGRTotalAmount1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        MGRSpecialInstruction1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        MGRContainsDangerous1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        MGRIdentification1 = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.mgr_load_details1();
                        //FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                        a.ShowDialog();
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "ORS PIC APPROVAL")
                {
                    try
                    {                      
                                ORSPICTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                ORSPICRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                ORSPICShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                ORSPICChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                ORSPICIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                ORSPICCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                ORSPICBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                ORSPICPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                ORSPICCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                ORSPICCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                ORSPICAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                ORSPICCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                ORSPICPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                ORSPICContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                ORSPICContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                ORSPICCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                ORSPICCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                ORSPICAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                ORSPICCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                ORSPICPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                ORSPICContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                ORSPICContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                ORSPICRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                                ORSPICRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                ORSPICSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                ORSPICLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                ORSPICDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                                ORSPICTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                ORSPICTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                ORSPICTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                ORSPICTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                ORSPICPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                ORSPICTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                ORSPICCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                ORSPICAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                ORSPICContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                ORSPICContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                ORSPICForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                ORSPICTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                ORSPICSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                ORSPICContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                ORSPICIdentification = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.orspic_load_details1();                              
                                a.ShowDialog();                       
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "ORS SPV APPROVAL")
                {
                    try
                    {
                        
                                ORSSPVTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                ORSSPVRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                ORSSPVShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                ORSSPVChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                ORSSPVIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                ORSSPVCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                ORSSPVBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                ORSSPVPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                ORSSPVCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                ORSSPVCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                ORSSPVAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                ORSSPVCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                ORSSPVPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                ORSSPVContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                ORSSPVContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                ORSSPVCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                ORSSPVCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                ORSSPVAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                ORSSPVCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                ORSSPVPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                ORSSPVContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                ORSSPVContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                ORSSPVRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                                ORSSPVRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                ORSSPVSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                ORSSPVLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                ORSSPVDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                                ORSSPVTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                ORSSPVTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                ORSSPVTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                ORSSPVTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                ORSSPVPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                ORSSPVTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                ORSSPVCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                ORSSPVAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                ORSSPVContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                ORSSPVContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                ORSSPVForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                ORSSPVTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                ORSSPVSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                ORSSPVContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                ORSSPVIdentification = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.orsspv_load_details1();                               
                                a.ShowDialog();
                      
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "NEXT WORKING DAYS")
                {
                    try
                    {                     
                                NXCTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                NXCRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                NXCShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                NXCChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                NXCIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                NXCCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                NXCBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                NXCPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                NXCCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                NXCCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                NXCAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                NXCCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                NXCPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                NXCContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                NXCContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                NXCCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                NXCCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                NXCAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                NXCCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                NXCPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                NXCContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                NXCContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                NXCRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                                NXCRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                NXCSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                NXCLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                NXCDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                                NXCTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                NXCTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                NXCTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                NXCTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                NXCPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                NXCTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                NXCCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                NXCAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                NXCContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                NXCContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                NXCForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                NXCTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                NXCSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                NXCContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                NXCIdentification = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.ors_nxtwd_cargonoloa1();
                                a.ShowDialog();                      
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "ENDORSE TO WH")
                {
                    try
                    {                    
                                EWTransnum1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                EWRequestType1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                EWShipmentMode1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                EWChargeTo1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                EWIncoterms1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                EWCostCenter1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                EWBudgetController1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                EWPayerAccountNo1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                EWCompanyName1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                EWCountry1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                EWAddress1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                EWCity1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                EWPostalCode1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                EWContactNumber1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                EWContactPerson1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                EWCompanyName3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                EWCountry3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                EWAddress3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                EWCity3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                EWPostalCode3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                EWContactNumber3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                EWContactPerson3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                EWRemarks1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                                EWRequestorEmail1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                EWSection1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                EWLocalNumber1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                EWDateReceived1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                                EWTotalNoOfBox1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                EWTotalQtyPcs1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                EWTotalWeight1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                EWTotalVolumem31 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                EWPackageType1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                EWTypeOfInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                EWCompanyInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                EWAddressInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                EWContactNumberInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                EWContactPersonInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                EWForEvaluation1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                EWTotalAmount1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                EWSpecialInstruction1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                EWContainsDangerous1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                EWIdentification1 = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.ors_endorsetowh1();                            
                                a.ShowDialog();
                      
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "FOR PICK UP")
                {
                    try
                    {
                        FPTransnum1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FPRequestType1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        FPShipmentMode1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        FPChargeTo1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FPIncoterms1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FPCostCenter1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FPBudgetController1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        FPPayerAccountNo1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        FPCompanyName1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FPCountry1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FPAddress1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FPCity1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FPPostalCode1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FPContactNumber1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        FPContactPerson1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        FPCompanyName3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        FPCountry3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        FPAddress3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        FPCity3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        FPPostalCode3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        FPContactNumber3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        FPContactPerson3rdParty1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        FPRemarks1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        FPRequestorEmail1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        FPSection1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FPLocalNumber1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FPDateReceived1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        FPTotalNoOfBox1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        FPTotalQtyPcs1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        FPTotalWeight1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        FPTotalVolumem31 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        FPPackageType1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FPTypeOfInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        FPCompanyInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        FPAddressInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        FPContactNumberInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        FPContactPersonInvoice1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        FPForEvaluation1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        FPTotalAmount1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        FPSpecialInstruction1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        FPContainsDangerous1 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        FPIdentification1 = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.ors_forpickup1();
                        a.ShowDialog();
                    }
                    catch
                    {

                    }
                    
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "DELIVERED")
                {
                    try
                    {                                              
                                DCTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                DCRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                DCShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                DCChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                DCIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                DCCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                DCBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                DCPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                DCCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                DCCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                DCAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                DCCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                DCPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                DCContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                DCContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                DCCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                DCCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                DCAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                DCCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                DCPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                DCContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                DCContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                DCRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();
                                DCRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                DCSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                DCLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                DCDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();
                                DCTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                DCTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                DCTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                DCTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                DCPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                DCTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                DCCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                DCAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                DCContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                DCContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                DCForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                DCTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                DCSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                DCContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                DCIdentification = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.ors_delivered1();
                                // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                                a.ShowDialog();                                                  
                    }
                    catch
                    {

                    }

                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "FOR COST APP")
                {
                    try
                    {                      
                                FCCTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                                FCCRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                                FCCShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                                FCCChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                                FCCIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                                FCCCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                                FCCBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                                FCCPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                                FCCCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                                FCCCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                                FCCAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                                FCCCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                                FCCPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                                FCCContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                                FCCContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                                FCCCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                                FCCCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                                FCCAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                                FCCCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                                FCCPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                                FCCContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                                FCCContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                                FCCRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                                FCCRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                                FCCSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                                FCCLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                                FCCDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                                FCCTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                                FCCTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                                FCCTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                                FCCTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                                FCCPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                                FCCTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                                FCCCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                                FCCAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                                FCCContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                                FCCContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                                FCCForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                                FCCTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                                FCCSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                                FCCContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                                FCCIdentification = label8.Text;

                                FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                                FRM_UPDATE_CARGOREQUEST._instance.ors_forcostapp1();
                                // FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_spvapproval();
                                a.ShowDialog();                                                
                    }
                    catch
                    {

                    }
                }

                else if (CRUD.dt.Rows[0]["Request Status"].ToString() == "PENDING FOR LOA APPLICATION")
                {
                    try
                    {
                        FTransnum = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TransacNum"].Value.ToString();
                        FRequestType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Request Type"].Value.ToString();
                        FShipmentMode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Shipment Mode"].Value.ToString();
                        FChargeTo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ChargeTo"].Value.ToString();
                        FIncoterms = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Incoterms"].Value.ToString();
                        FCostCenter = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CostCenter"].Value.ToString();
                        FBudgetController = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Budget Controller"].Value.ToString();
                        FPayerAccountNo = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Payer AccountNo"].Value.ToString();
                        FCompanyName = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName"].Value.ToString();
                        FCountry = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country"].Value.ToString();
                        FAddress = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                        FCity = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City"].Value.ToString();
                        FPostalCode = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode"].Value.ToString();
                        FContactNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Number"].Value.ToString();
                        FContactPerson = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                        FCompanyName3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName 3rdParty"].Value.ToString();
                        FCountry3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Country 3rdParty"].Value.ToString();
                        FAddress3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address 3rdParty"].Value.ToString();
                        FCity3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["City 3rdParty"].Value.ToString();
                        FPostalCode3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PostalCode 3rdParty"].Value.ToString();
                        FContactNumber3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber 3rdParty"].Value.ToString();
                        FContactPerson3rdParty = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson 3rdParty"].Value.ToString();
                        FRemarks = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Remarks"].Value.ToString();

                        FRequestorEmail = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Requestor Email"].Value.ToString();
                        FSection = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                        FLocalNumber = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["LocalNumber"].Value.ToString();
                        FDateReceived = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Date Received"].Value.ToString();

                        FTotalNoOfBox = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalNo.OfBox"].Value.ToString();
                        FTotalQtyPcs = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalQtyPcs"].Value.ToString();
                        FTotalWeight = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalWeight"].Value.ToString();
                        FTotalVolumem3 = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TotalVolume/m3"].Value.ToString();
                        FPackageType = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["PackageType"].Value.ToString();
                        FTypeOfInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["TypeOfInvoice"].Value.ToString();
                        FCompanyInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["CompanyName Invoice"].Value.ToString();
                        FAddressInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Address Invoice"].Value.ToString();
                        FContactNumberInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactNumber Invoice"].Value.ToString();
                        FContactPersonInvoice = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["ContactPerson Invoice"].Value.ToString();
                        FForEvaluation = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["For Evaluation"].Value.ToString();
                        FTotalAmount = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Total Amount"].Value.ToString();
                        FSpecialInstruction = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Special Instructions"].Value.ToString();
                        FContainsDangerous = dtg_masterlist_cargo.Rows[e.RowIndex].Cells["Contains Dangerous"].Value.ToString();
                        FIdentification = label8.Text;

                        FRM_UPDATE_CARGOREQUEST a = new FRM_UPDATE_CARGOREQUEST();
                        FRM_UPDATE_CARGOREQUEST._instance.load_forloa_details1();
                        FRM_UPDATE_CARGOREQUEST._instance.show_hide_buttons_forloa1();
                        a.ShowDialog();
                    }
                    catch
                    {

                    }
                }

            }





        }

        private void dtg_masterlist_cargo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                dtg_masterlist_cargo.Columns[1].Width = 200;
                dtg_masterlist_cargo.Columns[3].Frozen = true;

                // Change row color based on specific value
                for (int i = 0; i < dtg_masterlist_cargo.RowCount; i++)
                {
                    if (dtg_masterlist_cargo.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                    {

                        dtg_masterlist_cargo.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                        dtg_masterlist_cargo.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                        dtg_masterlist_cargo.Rows[i].Cells[3].Style.BackColor = Color.Coral;
                        dtg_masterlist_cargo.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                    }
                    if (dtg_masterlist_cargo.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                    {

                        dtg_masterlist_cargo.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        dtg_masterlist_cargo.Rows[i].Cells[3].Style.BackColor = Color.Coral;
                    }
                }
            }
            catch
            {

            }

           

           
        }

        private void dtg_masterlist_documents_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                dtg_masterlist_documents.Columns[1].Width = 200;
                dtg_masterlist_documents.Columns[3].Frozen = true;


                // Change row color based on specific value
                for (int i = 0; i < dtg_masterlist_documents.RowCount; i++)
                {
                    if (dtg_masterlist_documents.Rows[i].Cells["Urgent Request"].Value.ToString() == "YES")
                    {

                        dtg_masterlist_documents.Rows[i].DefaultCellStyle.BackColor = Color.Red;
                        dtg_masterlist_documents.Rows[i].DefaultCellStyle.ForeColor = Color.Yellow;
                        dtg_masterlist_documents.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                        dtg_masterlist_documents.Rows[i].Cells[3].Style.ForeColor = Color.Black;
                    }
                    if (dtg_masterlist_documents.Rows[i].Cells["Urgent Request"].Value.ToString() == "NO")
                    {

                        dtg_masterlist_documents.Rows[i].DefaultCellStyle.BackColor = Color.White;
                        dtg_masterlist_documents.Rows[i].Cells[3].Style.BackColor = Color.MediumAquamarine;
                    }
                }
            }
            catch
            {

            }          
        }


    }
}
