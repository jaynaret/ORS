using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_DOCUMENTS_VIEWINGPAGE : Form
    {
        public static FRM_DOCUMENTS_VIEWINGPAGE _instance;

        
        public FRM_DOCUMENTS_VIEWINGPAGE()
        {
            _instance = this;
            InitializeComponent();
        }
        //-----------------------------------------------------------------------------------> Close function
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //-----------------------------------------------------------------------------------> View Document Details
        private void FRM_DOCUMENTS_VIEWINGPAGE_Load(object sender, EventArgs e)
        {
            select_reason_of_urgency();
            //select_approverstatus();
        }

        public void select_approverstatus()
        {
            bool hide_button = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_ApprovalTRANSACTION] where [APPROVER ID] = '1' AND [SYSTEM TRANSACTION] = '" + lblTransacNum .Text+ "'";
            hide_button = BPS_LOGIN.RETRIEVESINGLE(Validation);
            if (hide_button == true)
            {
                btnEditDoc.Visible = true;
            }
            else
            {
                btnEditDoc.Visible = false;
            }
        }

        public void select_reason_of_urgency()
        {
            bool hide_button = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_Urgent_Reason] where [TransacNum] = '" + lblTransacNum.Text + "'";
            hide_button = CRUD.RETRIEVESINGLE(Validation);
            if (hide_button == true)
            {
                btnUrgent.Visible = true;              
            }
            else
            {
               
            }
        }

        public void hide_button_NXTWDAY()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            //btnViewlabel.Visible = true;
            //btnViewBilling.Visible = true;
            //btnViewForCostApp.Visible = true;
        }


        public void hide_button_finisheddoc()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            btnViewBilling.Visible = true;
            btnViewForCostApp.Visible = true;
            btnRejectRequest.Visible = false;
        }

        public void hide_button()
        {
           
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            btnViewBilling.Visible = false;
            btnViewForCostApp.Visible = false;
        }

        public void hide_button_endorsetowh()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            lblendorse1.Visible = true;
            lblendorse2.Visible = true;
            btnConfirm.Visible = true;
            btnRejectRequest.Visible = false;
        }

        public void hide_button_endorsetowh1()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            lblendorse1.Visible = false;
            lblendorse2.Visible = false;
            btnConfirm.Visible = false;
            btnRejectRequest.Visible = false;
        }

        public void hide_button_forpickup()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;            
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            btnVerification.Visible = true;
            btnRejectRequest.Visible = false;
        }

        public void hide_button_forpickup1()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            btnVerification.Visible = false;
            btnRejectRequest.Visible = false;
        }

        public void hide_button_delivered()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            lblForpickup.Visible = true;
            picForpickup.Visible = true;          
           // btnViewBilling.Visible = true;
            btnUploadBilling.Visible = true;
            btnRejectRequest.Visible = false;
        }

        public void hide_button_delivered1()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            lblForpickup.Visible = true;
            picForpickup.Visible = true;
            // btnViewBilling.Visible = true;
            btnUploadBilling.Visible = false;
            btnRejectRequest.Visible = false;
        }

        public void hide_button_forcostapp()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            lblForpickup.Visible = true;
            picForpickup.Visible = true;
            picDelivered.Visible = true;
            lblDelivered.Visible = true;
            btnViewBilling.Visible = true;
            btnRejectRequest.Visible = false;

            bool hide_button = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + FRM_FORCOSTAPP_DOCUMENT.FCTransacNum + "'";
            hide_button = CRUD.RETRIEVESINGLE(Validation);
            if (hide_button == true)
            {
                btnUploadCostApplication.Visible = false;
                btnVerifyCostApp.Visible = true;
            }
            else
            {
                btnUploadCostApplication.Visible = true;
                btnVerifyCostApp.Visible = false;
            }          
        }

        public void hide_button_forcostapp1()
        {
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnViewlabel.Visible = true;
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            lblForpickup.Visible = true;
            picForpickup.Visible = true;
            picDelivered.Visible = true;
            lblDelivered.Visible = true;
            btnViewBilling.Visible = true;
            btnRejectRequest.Visible = false;

            btnUploadCostApplication.Visible = false;
            btnVerifyCostApp.Visible = false;
        }

        public void select_doc_finished()
        {
            lblTransacNum.Text = FRM_FINISHED_DOCUMENTREQUEST.M1TransacNum;
            lblDateReceived.Text = FRM_FINISHED_DOCUMENTREQUEST.M1DateReceived;
            txtShipment.Text = FRM_FINISHED_DOCUMENTREQUEST.M1ShipmentMode;
            txtChargeto.Text = FRM_FINISHED_DOCUMENTREQUEST.M1ChargeTo;
            txtIncoterms.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Incoterms;
            txtCostcenter.Text = FRM_FINISHED_DOCUMENTREQUEST.M1CostCenter;
            txtBudgetcontroller.Text = FRM_FINISHED_DOCUMENTREQUEST.M1BudgetController;
            txtPayeraccount.Text = FRM_FINISHED_DOCUMENTREQUEST.M1PayerAccountNo;
            txtCompanyname.Text = FRM_FINISHED_DOCUMENTREQUEST.M1CompanyName;
            txtCountry.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Country;
            txtAddress.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Address;
            txtCity.Text = FRM_FINISHED_DOCUMENTREQUEST.M1City;
            txtPostalcode.Text = FRM_FINISHED_DOCUMENTREQUEST.M1PostalCode;
            txtContactnumber.Text = FRM_FINISHED_DOCUMENTREQUEST.M1ContactNumber;
            txtContactperson.Text = FRM_FINISHED_DOCUMENTREQUEST.M1ContactPerson;
            txtCompanyname3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1CompanyName3rdParty;
            txtCountry3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Country3rdParty;
            txtAddress3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Address3rdParty;
            txtCity3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1City3rdParty;
            txtPostalcode3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1PostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1ContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_FINISHED_DOCUMENTREQUEST.M1ContactPerson3rdParty;
            txtEmailaddress.Text = FRM_FINISHED_DOCUMENTREQUEST.M1RequestorEmail;
            txtSection.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Section;
            txtLocalnumber.Text = FRM_FINISHED_DOCUMENTREQUEST.M1LocalNumber;
            txtComments.Text = FRM_FINISHED_DOCUMENTREQUEST.M1Remarks;

            select_finished();
            hide_button_finisheddoc();
        }

        public void select_doc_sectionspv()
        {
            lblTransacNum.Text = FRM_REQUESTNOTIF.MTransacNum;
            lblDateReceived.Text = FRM_REQUESTNOTIF.MDateReceived;
            txtShipment.Text = FRM_REQUESTNOTIF.MShipmentMode;
            txtChargeto.Text = FRM_REQUESTNOTIF.MChargeTo;
            txtIncoterms.Text = FRM_REQUESTNOTIF.MIncoterms;
            txtCostcenter.Text = FRM_REQUESTNOTIF.MCostCenter;
            txtBudgetcontroller.Text = FRM_REQUESTNOTIF.MBudgetController;
            txtPayeraccount.Text = FRM_REQUESTNOTIF.MPayerAccountNo;
            txtCompanyname.Text = FRM_REQUESTNOTIF.MCompanyName;
            txtCountry.Text = FRM_REQUESTNOTIF.MCountry;
            txtAddress.Text = FRM_REQUESTNOTIF.MAddress;
            txtCity.Text = FRM_REQUESTNOTIF.MCity;
            txtPostalcode.Text = FRM_REQUESTNOTIF.MPostalCode;
            txtContactnumber.Text = FRM_REQUESTNOTIF.MContactNumber;
            txtContactperson.Text = FRM_REQUESTNOTIF.MContactPerson;
            txtCompanyname3rd.Text = FRM_REQUESTNOTIF.MCompanyName3rdParty;
            txtCountry3rd.Text = FRM_REQUESTNOTIF.MCountry3rdParty;
            txtAddress3rd.Text = FRM_REQUESTNOTIF.MAddress3rdParty;
            txtCity3rd.Text = FRM_REQUESTNOTIF.MCity3rdParty;
            txtPostalcode3rd.Text = FRM_REQUESTNOTIF.MPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_REQUESTNOTIF.MContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_REQUESTNOTIF.MContactPerson3rdParty;
            txtEmailaddress.Text = FRM_REQUESTNOTIF.MRequestorEmail;
            txtSection.Text = FRM_REQUESTNOTIF.MSection;
            txtLocalnumber.Text = FRM_REQUESTNOTIF.MLocalNumber;
            txtComments.Text = FRM_REQUESTNOTIF.MRemarks;
            lblformname.Text = "SPV";
            btnEditDoc.Visible = true;

            select_tbl_masterlistdocumentdetails();
            hide_button();


        }

        public void select_doc_rejected()
        {
            lblTransacNum.Text = FRM_REJECTEDREQUEST_DOCUMENT.RTransacNum;
            lblDateReceived.Text = FRM_REJECTEDREQUEST_DOCUMENT.RDateReceived;
            txtShipment.Text = FRM_REJECTEDREQUEST_DOCUMENT.RShipmentMode;
            txtChargeto.Text = FRM_REJECTEDREQUEST_DOCUMENT.RChargeTo;
            txtIncoterms.Text = FRM_REJECTEDREQUEST_DOCUMENT.RIncoterms;
            txtCostcenter.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCostCenter;
            txtBudgetcontroller.Text = FRM_REJECTEDREQUEST_DOCUMENT.RBudgetController;
            txtPayeraccount.Text = FRM_REJECTEDREQUEST_DOCUMENT.RPayerAccountNo;
            txtCompanyname.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCompanyName;
            txtCountry.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCountry;
            txtAddress.Text = FRM_REJECTEDREQUEST_DOCUMENT.RAddress;
            txtCity.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCity;
            txtPostalcode.Text = FRM_REJECTEDREQUEST_DOCUMENT.RPostalCode;
            txtContactnumber.Text = FRM_REJECTEDREQUEST_DOCUMENT.RContactNumber;
            txtContactperson.Text = FRM_REJECTEDREQUEST_DOCUMENT.RContactPerson;
            txtCompanyname3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCompanyName3rdParty;
            txtCountry3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCountry3rdParty;
            txtAddress3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RAddress3rdParty;
            txtCity3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RCity3rdParty;
            txtPostalcode3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_REJECTEDREQUEST_DOCUMENT.RContactPerson3rdParty;
            txtEmailaddress.Text = FRM_REJECTEDREQUEST_DOCUMENT.RRequestorEmail;
            txtSection.Text = FRM_REJECTEDREQUEST_DOCUMENT.RSection;
            txtLocalnumber.Text = FRM_REJECTEDREQUEST_DOCUMENT.RLocalNumber;
            txtComments.Text = FRM_REJECTEDREQUEST_DOCUMENT.RRemarks;
            //lblformname.Text = "SPV";
            btnRejectRequest.Visible = false;
            select_tbl_masterlistdocumentdetails_rejected();
            hide_button();


        }

        public void select_doc_sectionspv1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.MTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.MDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.MShipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.MChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.MIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.MCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.MBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.MPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.MCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.MCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.MAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.MCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.MPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.MContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.MContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.MCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.MCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.MAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.MCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.MPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.MContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.MContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.MRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.MSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.MLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.MRemarks;

            select_tbl_masterlistdocumentdetails1();
            hide_button();
        }

        public void select_doc_sectionmgr()
        {
            lblTransacNum.Text = FRM_MGRDOCUMENTS_NOTIF.MGRTransacNum;
            lblDateReceived.Text = FRM_MGRDOCUMENTS_NOTIF.MGRDateReceived;
            txtShipment.Text = FRM_MGRDOCUMENTS_NOTIF.MGRShipmentMode;
            txtChargeto.Text = FRM_MGRDOCUMENTS_NOTIF.MGRChargeTo;
            txtIncoterms.Text = FRM_MGRDOCUMENTS_NOTIF.MGRIncoterms;
            txtCostcenter.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCostCenter;
            txtBudgetcontroller.Text = FRM_MGRDOCUMENTS_NOTIF.MGRBudgetController;
            txtPayeraccount.Text = FRM_MGRDOCUMENTS_NOTIF.MGRPayerAccountNo;
            txtCompanyname.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCompanyName;
            txtCountry.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCountry;
            txtAddress.Text = FRM_MGRDOCUMENTS_NOTIF.MGRAddress;
            txtCity.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCity;
            txtPostalcode.Text = FRM_MGRDOCUMENTS_NOTIF.MGRPostalCode;
            txtContactnumber.Text = FRM_MGRDOCUMENTS_NOTIF.MGRContactNumber;
            txtContactperson.Text = FRM_MGRDOCUMENTS_NOTIF.MGRContactPerson;
            txtCompanyname3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCompanyName3rdParty;
            txtCountry3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCountry3rdParty;
            txtAddress3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRAddress3rdParty;
            txtCity3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRCity3rdParty;
            txtPostalcode3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_MGRDOCUMENTS_NOTIF.MGRContactPerson3rdParty;
            txtEmailaddress.Text = FRM_MGRDOCUMENTS_NOTIF.MGRRequestorEmail;
            txtSection.Text = FRM_MGRDOCUMENTS_NOTIF.MGRSection;
            txtLocalnumber.Text = FRM_MGRDOCUMENTS_NOTIF.MGRLocalNumber;
            txtComments.Text = FRM_MGRDOCUMENTS_NOTIF.MGRRemarks;
            lblformname.Text = "MGR";

            select_tbl_mgrdocuments_details();
            hide_button();
        }

        public void select_doc_sectionmgr1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.MGRTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.MGRDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.MGRShipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.MGRChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.MGRIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.MGRCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.MGRBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.MGRPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.MGRCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.MGRCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.MGRAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.MGRCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.MGRPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.MGRRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.MGRSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.MGRLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.MGRRemarks;

            select_tbl_mgrdocuments_details1();
            hide_button();
        }

        public void select_doc_orspic()
        {
            lblTransacNum.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PTransacNum;
            lblDateReceived.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PDateReceived;
            txtShipment.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PShipmentMode;
            txtChargeto.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PChargeTo;
            txtIncoterms.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PIncoterms;
            txtCostcenter.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCostCenter;
            txtBudgetcontroller.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PBudgetController;
            txtPayeraccount.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PPayerAccountNo;
            txtCompanyname.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCompanyName;
            txtCountry.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCountry;
            txtAddress.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PAddress;
            txtCity.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCity;
            txtPostalcode.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PPostalCode;
            txtContactnumber.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PContactNumber;
            txtContactperson.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PContactPerson;
            txtCompanyname3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCompanyName3rdParty;
            txtCountry3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCountry3rdParty;
            txtAddress3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PAddress3rdParty;
            txtCity3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PCity3rdParty;
            txtPostalcode3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PContactPerson3rdParty;
            txtEmailaddress.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PRequestorEmail;
            txtSection.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PSection;
            txtLocalnumber.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PLocalNumber;
            txtComments.Text = FRM_ORSDOC_PICAPPROVAL_NOTIF.PRemarks;
            lblformname.Text = "ORS PIC";

            select_tbl_orspicdocuments_details();
            hide_button();
        }

        public void select_doc_orspic1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.PTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.PDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.PShipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.PChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.PIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.PCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.PBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.PPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.PCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.PCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.PAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.PCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.PPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.PContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.PContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.PCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.PCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.PAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.PCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.PPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.PContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.PContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.PRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.PSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.PLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.PRemarks;

            select_tbl_orspicdocuments_details1();
            hide_button();
        }

        public void select_doc_orsspv()
        {
            lblTransacNum.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.STransacNum;
            lblDateReceived.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SDateReceived;
            txtShipment.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SShipmentMode;
            txtChargeto.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SChargeTo;
            txtIncoterms.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SIncoterms;
            txtCostcenter.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCostCenter;
            txtBudgetcontroller.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SBudgetController;
            txtPayeraccount.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SPayerAccountNo;
            txtCompanyname.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCompanyName;
            txtCountry.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCountry;
            txtAddress.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SAddress;
            txtCity.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCity;
            txtPostalcode.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SPostalCode;
            txtContactnumber.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SContactNumber;
            txtContactperson.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SContactPerson;
            txtCompanyname3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCompanyName3rdParty;
            txtCountry3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCountry3rdParty;
            txtAddress3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SAddress3rdParty;
            txtCity3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SCity3rdParty;
            txtPostalcode3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SContactPerson3rdParty;
            txtEmailaddress.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SRequestorEmail;
            txtSection.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SSection;
            txtLocalnumber.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SLocalNumber;
            txtComments.Text = FRM_ORSDOC_SPVAPPROVAL_NOTIF.SRemarks;
            lblformname.Text = "ORS SPV";


            select_tbl_orsspvdocuments_details();
            hide_button();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_orsspv1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.STransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.SDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.SShipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.SChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.SIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.SCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.SBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.SPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.SCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.SCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.SAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.SCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.SPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.SContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.SContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.SCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.SCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.SAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.SCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.SPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.SContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.SContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.SRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.SSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.SLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.SRemarks;

            select_tbl_orsspvdocuments_details1();
            hide_button();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_nxtwd()
        {
            lblTransacNum.Text = FRM_NEXTWDNOTIF.NXTTransacNum;
            lblDateReceived.Text = FRM_NEXTWDNOTIF.NXTDateReceived;
            txtShipment.Text = FRM_NEXTWDNOTIF.NXTShipmentMode;
            txtChargeto.Text = FRM_NEXTWDNOTIF.NXTChargeTo;
            txtIncoterms.Text = FRM_NEXTWDNOTIF.NXTIncoterms;
            txtCostcenter.Text = FRM_NEXTWDNOTIF.NXTCostCenter;
            txtBudgetcontroller.Text = FRM_NEXTWDNOTIF.NXTBudgetController;
            txtPayeraccount.Text = FRM_NEXTWDNOTIF.NXTPayerAccountNo;
            txtCompanyname.Text = FRM_NEXTWDNOTIF.NXTCompanyName;
            txtCountry.Text = FRM_NEXTWDNOTIF.NXTCountry;
            txtAddress.Text = FRM_NEXTWDNOTIF.NXTAddress;
            txtCity.Text = FRM_NEXTWDNOTIF.NXTCity;
            txtPostalcode.Text = FRM_NEXTWDNOTIF.NXTPostalCode;
            txtContactnumber.Text = FRM_NEXTWDNOTIF.NXTContactNumber;
            txtContactperson.Text = FRM_NEXTWDNOTIF.NXTContactPerson;
            txtCompanyname3rd.Text = FRM_NEXTWDNOTIF.NXTCompanyName3rdParty;
            txtCountry3rd.Text = FRM_NEXTWDNOTIF.NXTCountry3rdParty;
            txtAddress3rd.Text = FRM_NEXTWDNOTIF.NXTAddress3rdParty;
            txtCity3rd.Text = FRM_NEXTWDNOTIF.NXTCity3rdParty;
            txtPostalcode3rd.Text = FRM_NEXTWDNOTIF.NXTPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_NEXTWDNOTIF.NXTContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_NEXTWDNOTIF.NXTContactPerson3rdParty;
            txtEmailaddress.Text = FRM_NEXTWDNOTIF.NXTRequestorEmail;
            txtSection.Text = FRM_NEXTWDNOTIF.NXTSection;
            txtLocalnumber.Text = FRM_NEXTWDNOTIF.NXTLocalNumber;
            txtComments.Text = FRM_NEXTWDNOTIF.NXTRemarks;

            select_nxtwddoc();
            hide_button_NXTWDAY();
        }

        public void select_doc_nxtwd1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.NXTTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.NXTDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.NXTShipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.NXTChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.NXTIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.NXTCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.NXTBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.NXTPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.NXTCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.NXTCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.NXTAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.NXTCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.NXTPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.NXTContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.NXTContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXTContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.NXTRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.NXTSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.NXTLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.NXTRemarks;

            select_nxtwddoc1();
            hide_button_NXTWDAY();
        }

        public void select_doc_endorsetowh()
        {
            lblTransacNum.Text = FRM_ENDORSETOWH_DOCUMENT.EWTransacNum; ;
            lblDateReceived.Text = FRM_ENDORSETOWH_DOCUMENT.EWDateReceived;
            txtShipment.Text = FRM_ENDORSETOWH_DOCUMENT.EWhipmentMode; ;
            txtChargeto.Text = FRM_ENDORSETOWH_DOCUMENT.EWChargeTo;
            txtIncoterms.Text = FRM_ENDORSETOWH_DOCUMENT.EWIncoterms;
            txtCostcenter.Text = FRM_ENDORSETOWH_DOCUMENT.EWCostCenter;
            txtBudgetcontroller.Text = FRM_ENDORSETOWH_DOCUMENT.EWBudgetController;
            txtPayeraccount.Text = FRM_ENDORSETOWH_DOCUMENT.EWPayerAccountNo;
            txtCompanyname.Text = FRM_ENDORSETOWH_DOCUMENT.EWCompanyName;
            txtCountry.Text = FRM_ENDORSETOWH_DOCUMENT.EWCountry;
            txtAddress.Text = FRM_ENDORSETOWH_DOCUMENT.EWAddress;
            txtCity.Text = FRM_ENDORSETOWH_DOCUMENT.EWCity;
            txtPostalcode.Text = FRM_ENDORSETOWH_DOCUMENT.EWPostalCode;
            txtContactnumber.Text = FRM_ENDORSETOWH_DOCUMENT.EWContactNumber;
            txtContactperson.Text = FRM_ENDORSETOWH_DOCUMENT.EWContactPerson;
            txtCompanyname3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWCompanyName3rdParty;
            txtCountry3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWCountry3rdParty;
            txtAddress3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWAddress3rdParty;
            txtCity3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWCity3rdParty;
            txtPostalcode3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_ENDORSETOWH_DOCUMENT.EWContactPerson3rdParty;
            txtEmailaddress.Text = FRM_ENDORSETOWH_DOCUMENT.EWRequestorEmail;
            txtSection.Text = FRM_ENDORSETOWH_DOCUMENT.EWSection;
            txtLocalnumber.Text = FRM_ENDORSETOWH_DOCUMENT.EWLocalNumber;
            txtComments.Text = FRM_ENDORSETOWH_DOCUMENT.EWRemarks;

            select_endorsetowh();
            hide_button_endorsetowh();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_endorsetowh1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.EWTransacNum; ;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.EWDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.EWhipmentMode; ;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.EWChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.EWIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.EWCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.EWBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.EWPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.EWCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.EWCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.EWAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.EWCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.EWPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.EWContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.EWContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.EWRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.EWSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.EWLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.EWRemarks;

            select_endorsetowh1();
            hide_button_endorsetowh1();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_forpickup()
        {
            lblTransacNum.Text = FRM_FORPICKUP_DOCUMENT.FPTransacNum; 
            lblDateReceived.Text = FRM_FORPICKUP_DOCUMENT.FPDateReceived;
            txtShipment.Text = FRM_FORPICKUP_DOCUMENT.FPhipmentMode; 
            txtChargeto.Text = FRM_FORPICKUP_DOCUMENT.FPChargeTo;
            txtIncoterms.Text = FRM_FORPICKUP_DOCUMENT.FPIncoterms;
            txtCostcenter.Text = FRM_FORPICKUP_DOCUMENT.FPCostCenter;
            txtBudgetcontroller.Text = FRM_FORPICKUP_DOCUMENT.FPBudgetController;
            txtPayeraccount.Text = FRM_FORPICKUP_DOCUMENT.FPPayerAccountNo;
            txtCompanyname.Text = FRM_FORPICKUP_DOCUMENT.FPCompanyName;
            txtCountry.Text = FRM_FORPICKUP_DOCUMENT.FPCountry;
            txtAddress.Text = FRM_FORPICKUP_DOCUMENT.FPAddress;
            txtCity.Text = FRM_FORPICKUP_DOCUMENT.FPCity;
            txtPostalcode.Text = FRM_FORPICKUP_DOCUMENT.FPPostalCode;
            txtContactnumber.Text = FRM_FORPICKUP_DOCUMENT.FPContactNumber;
            txtContactperson.Text = FRM_FORPICKUP_DOCUMENT.FPContactPerson;
            txtCompanyname3rd.Text = FRM_FORPICKUP_DOCUMENT.FPCompanyName3rdParty;
            txtCountry3rd.Text = FRM_FORPICKUP_DOCUMENT.FPCountry3rdParty;
            txtAddress3rd.Text = FRM_FORPICKUP_DOCUMENT.FPAddress3rdParty;
            txtCity3rd.Text = FRM_FORPICKUP_DOCUMENT.FPCity3rdParty;
            txtPostalcode3rd.Text = FRM_FORPICKUP_DOCUMENT.FPPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_FORPICKUP_DOCUMENT.FPContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_FORPICKUP_DOCUMENT.FPContactPerson3rdParty;
            txtEmailaddress.Text = FRM_FORPICKUP_DOCUMENT.FPRequestorEmail;
            txtSection.Text = FRM_FORPICKUP_DOCUMENT.FPSection;
            txtLocalnumber.Text = FRM_FORPICKUP_DOCUMENT.FPLocalNumber;
            txtComments.Text = FRM_FORPICKUP_DOCUMENT.FPRemarks;

            select_forpickup();
            hide_button_forpickup();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_forpickup1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.FPTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.FPDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.FPhipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.FPChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.FPIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.FPCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.FPBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.FPPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.FPCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.FPCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.FPAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.FPCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.FPPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.FPContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.FPContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.FPRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.FPSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.FPLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.FPRemarks;

            select_forpickup1();
            hide_button_forpickup1();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_delivered()
        {
            lblTransacNum.Text = FRM_DELIVERED_DOCUMENT.DDTransacNum;
            lblDateReceived.Text = FRM_DELIVERED_DOCUMENT.DDDateReceived;
            txtShipment.Text = FRM_DELIVERED_DOCUMENT.DDhipmentMode;
            txtChargeto.Text = FRM_DELIVERED_DOCUMENT.DDChargeTo;
            txtIncoterms.Text = FRM_DELIVERED_DOCUMENT.DDIncoterms;
            txtCostcenter.Text = FRM_DELIVERED_DOCUMENT.DDCostCenter;
            txtBudgetcontroller.Text = FRM_DELIVERED_DOCUMENT.DDBudgetController;
            txtPayeraccount.Text = FRM_DELIVERED_DOCUMENT.DDPayerAccountNo;
            txtCompanyname.Text = FRM_DELIVERED_DOCUMENT.DDCompanyName;
            txtCountry.Text = FRM_DELIVERED_DOCUMENT.DDCountry;
            txtAddress.Text = FRM_DELIVERED_DOCUMENT.DDAddress;
            txtCity.Text = FRM_DELIVERED_DOCUMENT.DDCity;
            txtPostalcode.Text = FRM_DELIVERED_DOCUMENT.DDPostalCode;
            txtContactnumber.Text = FRM_DELIVERED_DOCUMENT.DDContactNumber;
            txtContactperson.Text = FRM_DELIVERED_DOCUMENT.DDContactPerson;
            txtCompanyname3rd.Text = FRM_DELIVERED_DOCUMENT.DDCompanyName3rdParty;
            txtCountry3rd.Text = FRM_DELIVERED_DOCUMENT.DDCountry3rdParty;
            txtAddress3rd.Text = FRM_DELIVERED_DOCUMENT.DDAddress3rdParty;
            txtCity3rd.Text = FRM_DELIVERED_DOCUMENT.DDCity3rdParty;
            txtPostalcode3rd.Text = FRM_DELIVERED_DOCUMENT.DDPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_DELIVERED_DOCUMENT.DDContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_DELIVERED_DOCUMENT.DDContactPerson3rdParty;
            txtEmailaddress.Text = FRM_DELIVERED_DOCUMENT.DDRequestorEmail;
            txtSection.Text = FRM_DELIVERED_DOCUMENT.DDSection;
            txtLocalnumber.Text = FRM_DELIVERED_DOCUMENT.DDLocalNumber;
            txtComments.Text = FRM_DELIVERED_DOCUMENT.DDRemarks;

            select_delivered();
            hide_button_delivered();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_delivered1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.DDTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.DDDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.DDhipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.DDChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.DDIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.DDCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.DDBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.DDPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.DDCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.DDCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.DDAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.DDCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.DDPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.DDContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.DDContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.DDContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.DDRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.DDSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.DDLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.DDRemarks;

            select_delivered1();
            hide_button_delivered1();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_forcostapp()
        {
            lblTransacNum.Text = FRM_FORCOSTAPP_DOCUMENT.FCTransacNum;
            lblDateReceived.Text = FRM_FORCOSTAPP_DOCUMENT.FCDateReceived;
            txtShipment.Text = FRM_FORCOSTAPP_DOCUMENT.FChipmentMode;
            txtChargeto.Text = FRM_FORCOSTAPP_DOCUMENT.FCChargeTo;
            txtIncoterms.Text = FRM_FORCOSTAPP_DOCUMENT.FCIncoterms;
            txtCostcenter.Text = FRM_FORCOSTAPP_DOCUMENT.FCCostCenter;
            txtBudgetcontroller.Text = FRM_FORCOSTAPP_DOCUMENT.FCBudgetController;
            txtPayeraccount.Text = FRM_FORCOSTAPP_DOCUMENT.FCPayerAccountNo;
            txtCompanyname.Text = FRM_FORCOSTAPP_DOCUMENT.FCCompanyName;
            txtCountry.Text = FRM_FORCOSTAPP_DOCUMENT.FCCountry;
            txtAddress.Text = FRM_FORCOSTAPP_DOCUMENT.FCAddress;
            txtCity.Text = FRM_FORCOSTAPP_DOCUMENT.FCCity;
            txtPostalcode.Text = FRM_FORCOSTAPP_DOCUMENT.FCPostalCode;
            txtContactnumber.Text = FRM_FORCOSTAPP_DOCUMENT.FCContactNumber;
            txtContactperson.Text = FRM_FORCOSTAPP_DOCUMENT.FCContactPerson;
            txtCompanyname3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCCompanyName3rdParty;
            txtCountry3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCCountry3rdParty;
            txtAddress3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCAddress3rdParty;
            txtCity3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCCity3rdParty;
            txtPostalcode3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCPostalCode3rdParty;
            txtContactnumber3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCContactNumber3rdParty;
            txtContactperson3rd.Text = FRM_FORCOSTAPP_DOCUMENT.FCContactPerson3rdParty;
            txtEmailaddress.Text = FRM_FORCOSTAPP_DOCUMENT.FCRequestorEmail;
            txtSection.Text = FRM_FORCOSTAPP_DOCUMENT.FCSection;
            txtLocalnumber.Text = FRM_FORCOSTAPP_DOCUMENT.FCLocalNumber;
            txtComments.Text = FRM_FORCOSTAPP_DOCUMENT.FCRemarks;

            select_forcostapp();
            hide_button_forcostapp();
            btnORSPICFILES.Visible = true;
        }

        public void select_doc_forcostapp1()
        {
            lblTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.FCTransacNum;
            lblDateReceived.Text = CHILDFRM_SHIPMENTSTATUS.FCDateReceived;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.FChipmentMode;
            txtChargeto.Text = CHILDFRM_SHIPMENTSTATUS.FCChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.FCIncoterms;
            txtCostcenter.Text = CHILDFRM_SHIPMENTSTATUS.FCCostCenter;
            txtBudgetcontroller.Text = CHILDFRM_SHIPMENTSTATUS.FCBudgetController;
            txtPayeraccount.Text = CHILDFRM_SHIPMENTSTATUS.FCPayerAccountNo;
            txtCompanyname.Text = CHILDFRM_SHIPMENTSTATUS.FCCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.FCCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.FCAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.FCCity;
            txtPostalcode.Text = CHILDFRM_SHIPMENTSTATUS.FCPostalCode;
            txtContactnumber.Text = CHILDFRM_SHIPMENTSTATUS.FCContactNumber;
            txtContactperson.Text = CHILDFRM_SHIPMENTSTATUS.FCContactPerson;
            txtCompanyname3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCity3rdParty;
            txtPostalcode3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCPostalCode3rdParty;
            txtContactnumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCContactNumber3rdParty;
            txtContactperson3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCContactPerson3rdParty;
            txtEmailaddress.Text = CHILDFRM_SHIPMENTSTATUS.FCRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.FCSection;
            txtLocalnumber.Text = CHILDFRM_SHIPMENTSTATUS.FCLocalNumber;
            txtComments.Text = CHILDFRM_SHIPMENTSTATUS.FCRemarks;

            select_forcostapp1();
            hide_button_forcostapp1();
            btnORSPICFILES.Visible = true;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_forcostapp()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_FORCOSTAPP_DOCUMENT.FCBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_forcostapp1()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FCBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_delivered()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_DELIVERED_DOCUMENT.DDBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_delivered1()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.DDBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_forpickup()
        {           
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_FORPICKUP_DOCUMENT.FPBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_forpickup1()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FPBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }


        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_endorsetowh()
        {
            //btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_ENDORSETOWH_DOCUMENT.EWBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_endorsetowh1()
        {
            //btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.EWBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_nxtwddoc()
        {
            btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_NEXTWDNOTIF.NXTBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_nxtwddoc1()
        {
            btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.NXTBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_finished()
        {
            btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_FINISHED_DOCUMENTREQUEST.M1BudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }


        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_tbl_masterlistdocumentdetails()
        {
            //btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '"+ txtSection.Text+ "' AND BudgetController = '"+ FRM_REQUESTNOTIF.MBudgetController+ "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        public void select_tbl_masterlistdocumentdetails_rejected()
        {
            btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_REJECTEDREQUEST_DOCUMENT.RBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }


        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_tbl_masterlistdocumentdetails1()
        {
            btnEdit.Visible = true;
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.MBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }


        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_tbl_mgrdocuments_details()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_MGRDOCUMENTS_NOTIF.MGRBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_tbl_mgrdocuments_details1()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.MGRBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_tbl_orspicdocuments_details()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_ORSDOC_PICAPPROVAL_NOTIF.PBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> Select all Tbl_Masterlist_Document_Details base on transaction number
        public void select_tbl_orspicdocuments_details1()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.PBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        public void select_tbl_orsspvdocuments_details()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + FRM_ORSDOC_SPVAPPROVAL_NOTIF.SBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }

        public void select_tbl_orsspvdocuments_details1()
        {
            string Select_documentsdetails = "select * from [dbo].[Tbl_Masterlist_Document_Details] where TransacNum = '" + lblTransacNum.Text + "' AND Section = '" + txtSection.Text + "' AND BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.SBudgetController + "' ";
            CRUD.RETRIEVEDTG(dtg_document_view, Select_documentsdetails);
            this.dtg_document_view.Columns["ID"].Visible = false;
            this.dtg_document_view.Columns["Section"].Visible = false;
            this.dtg_document_view.Columns["BudgetController"].Visible = false;
            this.dtg_document_view.Columns["RequestType"].Visible = false;
            this.dtg_document_view.Columns["TransacNum"].Visible = false;
            this.dtg_document_view.Columns["Modify"].Visible = false;
        }



        //-----------------------------------------------------------------------------------> Able to move the form function
        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {      
            lblDpcumentviewingpage.Text = "EDIT DETAILS:";
            panelDocumentDetails.BackColor = Color.FromArgb(181,229,187);
            panelBottomdetails.BackColor = Color.FromArgb(181, 229, 187);
            btnSave.Visible = true;
            btnEdit.Visible = false;
            txtShipment.ReadOnly = false;
            txtChargeto.ReadOnly = false;
            txtIncoterms.ReadOnly = false;
            txtCostcenter.ReadOnly = false;
            txtBudgetcontroller.ReadOnly = false;
            txtPayeraccount.ReadOnly = false;
            txtCompanyname.ReadOnly = false;
            txtCountry.ReadOnly = false;
            txtCity.ReadOnly = false;
            txtPostalcode.ReadOnly = false;
            txtContactperson.ReadOnly = false;
            txtContactnumber.ReadOnly = false;
            txtAddress.ReadOnly = false;
            txtComments.ReadOnly = false;
            txtEmailaddress.ReadOnly = false;
            txtSection.ReadOnly = false;
            txtLocalnumber.ReadOnly = false;

            txtCompanyname3rd.ReadOnly = false;
            txtCountry3rd.ReadOnly = false;
            txtCity3rd.ReadOnly = false;
            txtPostalcode3rd.ReadOnly = false;
            txtAddress3rd.ReadOnly = false;
            txtContactperson3rd.ReadOnly = false;
            txtContactnumber3rd.ReadOnly = false;

            dtg_document_view.ReadOnly = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //  string edit_documentdetails = "update [dbo].[Tbl_Masterlist_Request_Documents] set ShipmentMode = '"+ txtShipment .Text+ "', ChargeTo = '"+ txtChargeto .Text+ "', Incoterms = '"+ txtIncoterms + "', CostCenter = '"+ txtCostcenter .Text+ "', BudgetController = '"+ txtBudgetcontroller .Text+ "', PayerAccountNo = '"+ txtPayeraccount.Text + "', CompanyName = '"+ txtCompanyname.Text + "', Country = '" + txtCountry.Text + "',Address = '" + txtAddress.Text + "', City = '" + txtCity.Text + "', PostalCode = '" + txtPostalcode.Text + "', ContactPerson = '" + txtContactperson.Text + "', ContactNumber = '" + txtContactnumber.Text + "', CompanyName3rdParty = '" + txtCompanyname3rd.Text + "', Country3rdParty = '" + txtCountry3rd.Text + "', Address3rdParty = '" + txtAddress3rd.Text + "', City3rdParty = '" + txtCity3rd.Text + "', PostalCode3rdParty = '" + txtPostalcode3rd.Text + "', ContactPerson3rdParty = '" + txtContactperson3rd.Text + "', ContactNumber3rdParty = '" + txtContactnumber3rd.Text + "', Remarks = '" + txtComments.Text + "', RequestorEmail = '" + txtEmailaddress.Text + "', LocalNumber = '" + txtLocalnumber.Text + "' where TransacNum = '"+ lblTransacNum .Text+ "' AND [Section] = '"+ txtSection.Text+ "'";
            //  CRUD.CUD(edit_documentdetails);
            //  MessageBox.Show("Successfully Save.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //  //FRM_REQUESTNOTIF._instance.
           
            if (txtComments.Text == "")
            {
                MessageBox.Show("Kindly input remarks.", "Confirmation.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (txtPayeraccount.Text == "N/A")
            {
                MessageBox.Show("Kindly input valid payer account number.", "Confirmation.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DialogResult dialogResult = MessageBox.Show(
                            "Notice: Do you want to update the data and file on it?",
                            "Confirmation",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information
                        );

                if (dialogResult == DialogResult.Yes)
                {
                    string update_documentdetails = "update [dbo].[Tbl_Masterlist_Request_Documents] set ShipmentMode = '" + txtShipment.Text + "', ChargeTo = '" + txtChargeto.Text + "', Incoterms = '" + txtIncoterms.Text + "', CostCenter = '" + txtCostcenter.Text + "', BudgetController = '" + txtBudgetcontroller.Text + "', PayerAccountNo = '" + txtPayeraccount.Text + "', CompanyName = '" + txtCompanyname.Text + "', Country = '" + txtCountry.Text + "',Address = '" + txtAddress.Text + "', City = '" + txtCity.Text + "', PostalCode = '" + txtPostalcode.Text + "', ContactPerson = '" + txtContactperson.Text + "', ContactNumber = '" + txtContactnumber.Text + "', CompanyName3rdParty = '" + txtCompanyname3rd.Text + "', Country3rdParty = '" + txtCountry3rd.Text + "', Address3rdParty = '" + txtAddress3rd.Text + "', City3rdParty = '" + txtCity3rd.Text + "', PostalCode3rdParty = '" + txtPostalcode3rd.Text + "', ContactPerson3rdParty = '" + txtContactperson3rd.Text + "', ContactNumber3rdParty = '" + txtContactnumber3rd.Text + "', Remarks = '" + txtComments.Text + "', RequestorEmail = '" + txtEmailaddress.Text + "', LocalNumber = '" + txtLocalnumber.Text + "' where TransacNum = '" + lblTransacNum.Text + "' AND [Section] = '" + txtSection.Text + "'";
                    CRUD.CUD(update_documentdetails);

                    this.Close();

                    attachment_document_label();

                    lblDpcumentviewingpage.Text = "DOCUMENT VIEWING PAGE:";
                    panelDocumentDetails.BackColor = Color.WhiteSmoke;
                    panelBottomdetails.BackColor = Color.WhiteSmoke;
                    btnSave.Visible = false;
                    btnEdit.Visible = true;
                    txtShipment.ReadOnly = true;
                    txtChargeto.ReadOnly = true;
                    txtIncoterms.ReadOnly = true;
                    txtCostcenter.ReadOnly = true;
                    txtBudgetcontroller.ReadOnly = true;
                    txtPayeraccount.ReadOnly = true;
                    txtCompanyname.ReadOnly = true;
                    txtCountry.ReadOnly = true;
                    txtCity.ReadOnly = true;
                    txtPostalcode.ReadOnly = true;
                    txtContactperson.ReadOnly = true;
                    txtContactnumber.ReadOnly = true;
                    txtAddress.ReadOnly = true;
                    txtComments.ReadOnly = true;
                    txtEmailaddress.ReadOnly = true;
                    txtSection.ReadOnly = true;
                    txtLocalnumber.ReadOnly = true;
                    txtCompanyname3rd.ReadOnly = true;
                    txtCountry3rd.ReadOnly = true;
                    txtCity3rd.ReadOnly = true;
                    txtPostalcode3rd.ReadOnly = true;
                    txtAddress3rd.ReadOnly = true;
                    txtContactperson3rd.ReadOnly = true;
                    txtContactnumber3rd.ReadOnly = true;
                }
                else
                {

                }
            }

        }

        string ollink_;
        string ollink_1;
        string filename;
        string Description;
        Microsoft.Office.Interop.Excel.Application oXL_;
        Microsoft.Office.Interop.Excel._Workbook oWB_;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1_;
        private void attachment_document_label()
        {
            // Get Description from DB
            string select_document_details = "SELECT TOP(1) * FROM Tbl_Masterlist_Document_Details WHERE [TransacNum] = '" + lblTransacNum.Text + "'";
            CRUD.RETRIEVESINGLE(select_document_details);
            Description = CRUD.dt.Rows[0]["Description/Items"].ToString();

            // Set base path and filenames
            ollink_ = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs Label\";
            System.IO.Directory.CreateDirectory(ollink_);

            string baseFileName = Description + "_" + lblTransacNum.Text;
            string excelPath = Path.Combine(ollink_, baseFileName + ".xlsx");
            string pdfPath = Path.Combine(ollink_, baseFileName + ".pdf");

            // Delete existing files if they exist
            if (System.IO.File.Exists(excelPath))
            {
                System.IO.File.Delete(excelPath);
            }

            if (System.IO.File.Exists(pdfPath))
            {
                System.IO.File.Delete(pdfPath);
            }

            // Start Excel automation
            oXL_ = new Microsoft.Office.Interop.Excel.Application();
            oXL_.Visible = false;

            oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Docs_Label.xlsx");
            oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

            // Fill in form fields
            oSheet1_.Cells[12, 2] = txtCompanyname.Text;
            oSheet1_.Cells[13, 2] = txtAddress.Text;
            oSheet1_.Cells[14, 2] = txtCity.Text;
            oSheet1_.Cells[15, 2] = txtCountry.Text;
            oSheet1_.Cells[17, 2] = txtContactperson.Text;
            oSheet1_.Cells[18, 2] = txtContactnumber3rd.Text;
            oSheet1_.Cells[20, 2] = txtSection.Text;

            // Fill in description items
            for (int i = 0; i < dtg_document_view.RowCount; i++)
            {
                oSheet1_.Cells[2 + i, 2] = dtg_document_view.Rows[i].Cells["Description/Items"].Value.ToString();
            }

            // Page setup
            oSheet1_.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

            // Save PDF
            oWB_.ExportAsFixedFormat(
                Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF,
                pdfPath
            );

            // Save Excel file
            oSheet1_.SaveAs(excelPath);

            // Insert into DB
            string document_label = "INSERT INTO Tbl_Document_Label (Transnum, Document_Fileno, Requestor, Date_Requested) " +
                                    "VALUES ('" + lblTransacNum.Text + "', '" + Path.Combine(ollink_, baseFileName) + Path.GetExtension(pdfPath) + "', '" + txtBudgetcontroller.Text + "', '" + DateTime.Now.ToString() + "')";
            CRUD.CUD(document_label);

            // Cleanup
            oWB_.Close(false);
            oXL_.Quit();

            //oXL_.Visible = true;
            oXL_.UserControl = true;
            MessageBox.Show("Outbound Request has successfully updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FRM_DOCUMENTS_VIEWINGPAGE._instance.refresh_modules();
        }


        private void dtg_document_view_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtg_document_view_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_document_view.Rows[e.RowIndex].Cells[11].Style.BackColor = Color.FromArgb(0, 135, 122);
            dtg_document_view.Rows[e.RowIndex].Cells[11].Style.ForeColor = Color.WhiteSmoke;
        }

        public static string Transactionno;
        public static string BudgetController;

        private void btnViewlabel_Click(object sender, EventArgs e)
        {
            Transactionno = lblTransacNum.Text;
            BudgetController = txtBudgetcontroller.Text;

            FRM_VIEWING_OF_FILE a = new FRM_VIEWING_OF_FILE();
            FRM_VIEWING_OF_FILE._instance.finished_FINISHED_REQUEST();
            a.ShowDialog();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            update_tbltrans_forpickup();
        }

        private void update_tbltrans_forpickup()
        {
            DialogResult dialogResult = MessageBox.Show("Confirmation: Are item/s already in WH? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                string update_status_forpickup = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FOR PICK UP' WHERE [SYSTEM TRANSACTION] = '" + lblTransacNum.Text + "'";
                BPS_LOGIN.CUD_Approval_Insert(update_status_forpickup);               
                FRM_ENDORSETOWH_DOCUMENT._instance.select_endorsetowhdocs();
                CHILDFRM_ENDORSETOWH_CATEGORY._instance.countall_tbl_masterlist_endorsetowh();
                endorse_to_wh_email();
                MessageBox.Show("Success, Item/s Already For Pick Up.", "Information.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }            
        }

        private string FormatMultipleEmailAddresses(string emailAddresses)
        {
            var delimiters = new[] { ',', ';' };

            var addresses = emailAddresses.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(",", addresses);
        }
     
        string innerStringx;
        string tempModel_tox;
        string emailtosx;
        string qty;
        string itemdesc;

        public void endorse_to_wh_email()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] DOCUMENT REQUEST FOR PICK UP</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Shipping ORS PIC,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that your shipment is now ready for pick up.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color = BLUE > " + lblTransacNum.Text + " </font> </b>  is pending For Pick Up. ");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder.Append("<br>");
            builder.Append("<br>");


            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Description/Items]</th>";
            mailBody += "</tr>";

            string select_qtydocument = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_Document_Details] where BudgetController = '" + txtBudgetcontroller.Text + "' AND Section = '" + txtSection.Text + "'  AND [TransacNum] = '" + lblTransacNum.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_qtydocument);
            qty = CRUD.dt.Rows[0]["Quantity"].ToString();
            itemdesc = CRUD.dt.Rows[0]["Description/Items"].ToString();

            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + qty + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";

            mailBody += "</table>";

            builder.Append("" + mailBody);
            builder.Append("<br>");
            builder.Append("<br>");           
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Thank you!<br>");
            builder.Append("Best Regards,");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b></font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("History");
            builder.Append("<br>");
            builder.Append("Requestor " + BPS_LOGIN.FullName + " submitted Document Request For Pick Up on " + DateTime.Now + "");
            builder.Append("<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. do not reply.</b><br></font>").AppendLine();
            innerStringx = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtox = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox = String.Join(", ", emailtox.ToArray());
            SENDEMAIL_URGENT_EW(tempModel_tox, "", "[BIPH_ORS] Document Request For Pick Up Notification");
        }

        void SENDEMAIL_URGENT_EW(string WhoToEmail2, string CC_to2, string subject2)
        {

            emailtosx = WhoToEmail2;

            if (emailtosx == "")
            {
                MessageBox.Show("Please type your email address!");
            }
            else
            {
                try
                {
                    //Email structure.
                    MailMessage mail = new MailMessage();
                    mail.Headers.Add("Importance", "High");
                    mail.From = new MailAddress("ORS@brother-biph.com.ph");
                    mail.To.Add(FormatMultipleEmailAddresses(emailtosx));
                    mail.CC.Add(txtEmailaddress.Text);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;
                    mail.Body = innerStringx;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }


        private void btnVerification_Click(object sender, EventArgs e)
        {
            VERIFICATION_FORPICKUP a = new VERIFICATION_FORPICKUP();         
            VERIFICATION_FORPICKUP._instance.transnum_doc();
            a.ShowDialog();
        }

        public static string transanum_to_uploadbilling = "";
        public static string uploadingbilling_incharge = "";
        public static string uploadingbilling_section = "";
        private void btnUploadBilling_Click(object sender, EventArgs e)
        {
            transanum_to_uploadbilling = lblTransacNum.Text;
            uploadingbilling_incharge = txtBudgetcontroller.Text;
            uploadingbilling_section = BPS_LOGIN.SECTION;

            FRM_UPLOAD_BILLINGDETAILS a = new FRM_UPLOAD_BILLINGDETAILS();
            FRM_UPLOAD_BILLINGDETAILS._instance.document_billing_details();
            a.ShowDialog();
        }

        public void doc_close_me()
        {
            this.Close();
        }

        public static string Transactionno_billing;
        public static string BudgetController_billing;

        private void btnViewBilling_Click(object sender, EventArgs e)
        {
            Transactionno_billing = lblTransacNum.Text;
            BudgetController_billing = txtBudgetcontroller.Text;

            FRM_VIEWING_DOC_BILLING a = new FRM_VIEWING_DOC_BILLING();
            
            a.ShowDialog();
        }

        public static string transanum_to_uploadforcostapp = "";
        public static string uploadforcostapp_incharge = "";
        private void btnUploadCostApplication_Click(object sender, EventArgs e)
        {
            transanum_to_uploadforcostapp = lblTransacNum.Text;
            uploadforcostapp_incharge = txtBudgetcontroller.Text;

            FRM_UPLOAD_FORCOST_APP a = new FRM_UPLOAD_FORCOST_APP();
            FRM_UPLOAD_FORCOST_APP._instance.document_forcostapp_details();
            a.ShowDialog();
        }

        public static string transanum_to_verifyforcostapp = "";
        public static string verifyforcostapp_incharge = "";
        private void btnVerifyCostApp_Click(object sender, EventArgs e)
        {
            transanum_to_verifyforcostapp = lblTransacNum.Text;
            verifyforcostapp_incharge = txtBudgetcontroller.Text;

            FRM_VIEWING_DOC_FORCOSTAPP a = new FRM_VIEWING_DOC_FORCOSTAPP();
            FRM_VIEWING_DOC_FORCOSTAPP._instance.viewing_of_forcostapp();
            a.ShowDialog();
        }

        public static string transanum_to_verifyfinished = "";
        public static string verifyfinished_incharge = "";
        private void btnViewForCostApp_Click(object sender, EventArgs e)
        {
            transanum_to_verifyfinished = lblTransacNum.Text;
            verifyfinished_incharge = txtBudgetcontroller.Text;

            FRM_VIEWING_DOC_FORCOSTAPP a = new FRM_VIEWING_DOC_FORCOSTAPP();
            FRM_VIEWING_DOC_FORCOSTAPP._instance.viewing_of_finished_forcostapp();
            a.ShowDialog();
        }


        public static string transanum_to_verifyreason = "";
        
        private void btnUrgent_Click(object sender, EventArgs e)
        {
            transanum_to_verifyreason = lblTransacNum.Text;

            FRM_VIEWING_URGENTREASON a = new FRM_VIEWING_URGENTREASON();
            FRM_VIEWING_URGENTREASON._instance.select_reason_document();
            a.ShowDialog();
        }

        public static string TRN_Transnum;
        public static string TransID;
        private void btnORSPICFILES_Click(object sender, EventArgs e)
        {
            string select_webtransnum = "SELECT * FROM [dbo].[Tbl_Attachment] WHERE [SYSTEM TRANSACTION NUMBER] = '" + lblTransacNum.Text + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_webtransnum);
            TRN_Transnum = BPS_LOGIN.dt.Rows[0]["TRANSACTION NUMBER"].ToString();

            string select_TRN_Transnum = "SELECT * FROM [dbo].[Tbl_Attachment] WHERE [TRANSACTION NUMBER] = '" + TRN_Transnum + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_TRN_Transnum);

            string folderPath = @"\\apbiphbpswb01\file_attachment\" + TRN_Transnum + ""; // Replace with your actual folder path

            // Get all file paths
            string[] filePaths = Directory.GetFiles(folderPath);

            // Extract file names
            List<string> fileNames = new List<string>();
            foreach (string filePath in filePaths)
            {
                fileNames.Add(Path.GetFileName(filePath));
            }

            // Print file names (optional)

            string select_tblviewcargofiles = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + TRN_Transnum + "'";
            bool validation = CRUD.RETRIEVESINGLE(select_tblviewcargofiles);
            if (validation == true)
            {
                TransID = TRN_Transnum;
                FRM_VIEWINGOFFILES_DOCUMENT a = new FRM_VIEWINGOFFILES_DOCUMENT();
                FRM_VIEWINGOFFILES_DOCUMENT._instance.select_tbl_tempfileallocation();
                a.ShowDialog();
            }
            else
            {
                foreach (string fileName in fileNames)
                {
                    string cargo_request = "Insert into [dbo].[Tbl_Temporary_FileAllocation] (Transnum,FileLink,FileName,[View])values('" + TRN_Transnum + "','" + folderPath + @"\" + fileName + "','" + fileName + "',N'👁️')";
                    CRUD.CUD(cargo_request);
                }
                TransID = TRN_Transnum;
                FRM_VIEWINGOFFILES_DOCUMENT a = new FRM_VIEWINGOFFILES_DOCUMENT();
                FRM_VIEWINGOFFILES_DOCUMENT._instance.select_tbl_tempfileallocation();
                a.ShowDialog();
            }
        }

        private void btnCAS_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://apbiphbpswb01:8080/approval-system/index.php?systemID=0&systemNo=0&linktype=login");
        }
    

        string conString = "Data Source=APBIPHBPSDB02;Initial Catalog=Centralized_LOGIN_DB;Integrated Security=False ;User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;";
        private void btnRejectRequest_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Warning: Canceling this request will not be retract again. Are you sure you want to Reject the Document Request? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(conString))
                {
                    try
                    {
                        conn.Open();
                        string sql = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'CANCELLED',[APPROVER ID] = '99' WHERE [SYSTEM TRANSACTION] = '" + lblTransacNum.Text + "'";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }


                }
                MessageBox.Show("Request Cancelled Successfully.", "Information.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                refresh_modules();
            }
            else if (dialogResult == DialogResult.No)
            {

            }
        }

        public void refresh_modules()
        {
            if(lblformname.Text == "SPV")
            {              
                CHILDFRM_REQUEST_CATEGORY._instance.click_SPV_button_docs();
                CHILDFRM_REQUEST_CATEGORY._instance.countall_tbl_masterlist_request_documentscargo();
                this.Close();
            }
            else if(lblformname.Text == "MGR")
            {
                FRM_MGRAPPROVAL_CATEGORY._instance.click_SPV_button_docs();
                FRM_MGRAPPROVAL_CATEGORY._instance.countall_tbl_masterlist_mgrrequest_documentscargo();
                this.Close();
            }
            else if(lblformname.Text == "ORS PIC")
            {
                FRM_ORSPIC_CATEGORY._instance.click_SPV_button_docs();
                FRM_ORSPIC_CATEGORY._instance.countall_tbl_masterlist_request_documentscargo();
                this.Close();
            }
            else if (lblformname.Text == "ORS SPV")
            {
                FRM_ORSSPV_CATEGORY._instance.click_SPV_button_docs();
                FRM_ORSSPV_CATEGORY._instance.countall_tbl_masterlist_request_documentscargo();
                this.Close();
            }
            FRM_MOTHERFORM._instance.Selectallnotiffromrequest();        
        }


        public static string bugdetcontrollpic;
        public static string invoicedocs;
        public static string shipmentmdx;
        public static string chargetox;
        public static string incotermsx;
        public static string costcenterx;
        public static string payeraccnox;

        public static string compnynamex;
        public static string countryx;
        public static string cityx;
        public static string cntctprsonx;
        public static string postalcdex;
        public static string cntctnox;
        public static string addressx;

        public static string compnynamex3rd;
        public static string countryx3rd;
        public static string cityx3rd;
        public static string cntctprsonx3rd;
        public static string postalcdex3rd;
        public static string cntctnox3rd;
        public static string addressx3rd;

        public static string cmmentsx;
        public static string reqemailaddx;
        public static string dateRecx;
        public static string sectionx;
        public static string localnumx;
      


        private void btnEditDoc_Click(object sender, EventArgs e)
        {
            //bugdetcontrollpic = txtBudgetcontroller.Text;
            //invoicedocs = lblTransacNum.Text;
            //shipmentmdx = txtShipment.Text;
            //chargetox = txtChargeto.Text;
            //incotermsx = txtIncoterms.Text;
            //costcenterx = txtCostcenter.Text;
            //payeraccnox = txtPayeraccount.Text;
            //compnynamex = txtCompanyname.Text;
            //countryx = txtCountry.Text;
            //cityx = txtCity.Text;
            //cntctprsonx = txtContactperson.Text;
            //postalcdex = txtPostalcode.Text;
            //cntctnox = txtContactnumber.Text;
            //addressx = txtAddress.Text;
            //compnynamex3rd = txtCompanyname3rd.Text;
            //countryx3rd = txtCountry3rd.Text;
            //cityx3rd = txtCity3rd.Text;
            //cntctprsonx3rd = txtContactperson3rd.Text;
            //postalcdex3rd = txtPostalcode3rd.Text;
            //cntctnox3rd = txtContactnumber3rd.Text;
            //addressx3rd = txtAddress3rd.Text;
            //cmmentsx = txtComments.Text;
            //reqemailaddx = txtEmailaddress.Text;
            //dateRecx = lblDateReceived.Text;
            //sectionx = txtSection.Text;
            //localnumx = txtLocalnumber.Text;

            //Hide();
            //RevisionHistory_EditDocs a = new RevisionHistory_EditDocs();
            //a.ShowDialog();
            //this.Close();

            lblDpcumentviewingpage.Text = "EDIT DETAILS:";
            panelDocumentDetails.BackColor = Color.FromArgb(181, 229, 187);
            panelBottomdetails.BackColor = Color.FromArgb(181, 229, 187);
            btnSave.Visible = true;
            btnEditDoc.Visible = false;
            txtShipment.ReadOnly = false;
            txtChargeto.ReadOnly = false;
            txtIncoterms.ReadOnly = false;
            txtCostcenter.ReadOnly = false;
            //txtBudgetcontroller.ReadOnly = false;
            txtPayeraccount.ReadOnly = false;
            txtCompanyname.ReadOnly = false;
            txtCountry.ReadOnly = false;
            txtCity.ReadOnly = false;
            txtPostalcode.ReadOnly = false;
            txtContactperson.ReadOnly = false;
            txtContactnumber.ReadOnly = false;
            txtAddress.ReadOnly = false;
            txtComments.ReadOnly = false;
            //txtEmailaddress.ReadOnly = false;
            //txtSection.ReadOnly = false;
            txtLocalnumber.ReadOnly = false;

            txtCompanyname3rd.ReadOnly = false;
            txtCountry3rd.ReadOnly = false;
            txtCity3rd.ReadOnly = false;
            txtPostalcode3rd.ReadOnly = false;
            txtAddress3rd.ReadOnly = false;
            txtContactperson3rd.ReadOnly = false;
            txtContactnumber3rd.ReadOnly = false;

            dtg_document_view.ReadOnly = false;
        }

        private void btnApproval_Click(object sender, EventArgs e)
        {
            Hide();
            FRM_CENTRALIZEDAPPROVAL a = new FRM_CENTRALIZEDAPPROVAL();
            a.ShowDialog();
            this.Close();
        }

        private void dtg_document_view_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Get the row and column index of the cell that was edited
            int rowIndex = e.RowIndex;
            int columnIndex = e.ColumnIndex;

            // Get the new value of the cell
            var newValue = dtg_document_view.Rows[rowIndex].Cells[columnIndex].Value?.ToString();

            // Commit the current cell edit (in case it wasn't already committed)
            dtg_document_view.EndEdit();

            // Optionally, update your database or data source here
            // Example: update a list or call your SQL update here
            UpdateCellData(rowIndex, columnIndex, newValue);
        }

        private void UpdateCellData(int rowIndex, int columnIndex, string newValue)
        {
            // Get the column name you're updating
            string columnName = dtg_document_view.Columns[columnIndex].Name;

            // Skip updating if the column is "Description" or "Items"
            if (columnName == "Description/Items")
            {
                MessageBox.Show($"Updating the '{columnName}' column is not allowed.", "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the primary key (e.g., "ID") of the row for WHERE clause
            string idValue = dtg_document_view.Rows[rowIndex].Cells["ID"].Value.ToString();

            // Prepare the UPDATE query
            string query = $"UPDATE [dbo].[Tbl_Masterlist_Document_Details] SET [{columnName}] = @newValue WHERE ID = @id";

            using (SqlConnection conn = new SqlConnection(connection.conString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@newValue", newValue);
                cmd.Parameters.AddWithValue("@id", idValue);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Update failed: " + ex.Message);
                }
            }

        }




    }
}
