using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;

namespace OBRS
{
    public partial class FRM_UPDATE_CARGOREQUEST : Form
    {
        public static FRM_UPDATE_CARGOREQUEST _instance;
        public FRM_UPDATE_CARGOREQUEST()
        {
            _instance = this;
            InitializeComponent();
        }

        public void close_this_form()
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void lblDpcumentviewingpage_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }
        string identification_validation;
        public void load_cargosectiospv_approval()
        {
            txtTransacNum.Text = FRM_REQUESTNOTIF_CARGO.CTransnum;
            txtShipment.Text = FRM_REQUESTNOTIF_CARGO.CShipmentMode;
            txtChargeTo.Text = FRM_REQUESTNOTIF_CARGO.CChargeTo;
            txtIncoterms.Text = FRM_REQUESTNOTIF_CARGO.CIncoterms;
            txtCostCenter.Text = FRM_REQUESTNOTIF_CARGO.CCostCenter;
            txtBudgetController.Text = FRM_REQUESTNOTIF_CARGO.CBudgetController;
            txtPayerAccountNo.Text = FRM_REQUESTNOTIF_CARGO.CPayerAccountNo;
            txtContactPerson.Text = FRM_REQUESTNOTIF_CARGO.CContactPerson;
            txtCompanyName.Text = FRM_REQUESTNOTIF_CARGO.CCompanyName;
            txtCountry.Text = FRM_REQUESTNOTIF_CARGO.CCountry;
            txtAddress.Text = FRM_REQUESTNOTIF_CARGO.CAddress;
            txtCity.Text = FRM_REQUESTNOTIF_CARGO.CCity;
            txtPostalCode.Text = FRM_REQUESTNOTIF_CARGO.CPostalCode;
            txtContactNumber.Text = FRM_REQUESTNOTIF_CARGO.CContactNumber;
            txtContactPerson3rd.Text = FRM_REQUESTNOTIF_CARGO.CContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_REQUESTNOTIF_CARGO.CCompanyName3rdParty;
            txtCountry3rd.Text = FRM_REQUESTNOTIF_CARGO.CCountry3rdParty;
            txtAddress3rd.Text = FRM_REQUESTNOTIF_CARGO.CAddress3rdParty;
            txtCity3rd.Text = FRM_REQUESTNOTIF_CARGO.CCity3rdParty;
            txtPostalCode3rd.Text = FRM_REQUESTNOTIF_CARGO.CPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_REQUESTNOTIF_CARGO.CContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_REQUESTNOTIF_CARGO.CTotalNoOfBox;
            txtTotalQty.Text = FRM_REQUESTNOTIF_CARGO.CTotalQtyPcs;
            txtTotalWeight.Text = FRM_REQUESTNOTIF_CARGO.CTotalWeight;
            txtTotalVolumem3.Text = FRM_REQUESTNOTIF_CARGO.CTotalVolumem3;
            txtPackageType.Text = FRM_REQUESTNOTIF_CARGO.CPackageType;

            txtFullDescription.Text = FRM_REQUESTNOTIF_CARGO.CRemarks;
            txtTypeofInvoice.Text = FRM_REQUESTNOTIF_CARGO.CTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_REQUESTNOTIF_CARGO.CCompanyInvoice;
            txtAddressInvoice.Text = FRM_REQUESTNOTIF_CARGO.CAddressInvoice;

            txtContactNumberInvoice.Text = FRM_REQUESTNOTIF_CARGO.CContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_REQUESTNOTIF_CARGO.CContactPersonInvoice;
            txtForEvaluation.Text = FRM_REQUESTNOTIF_CARGO.CForEvaluation;
            txtSpecialInstruction.Text = FRM_REQUESTNOTIF_CARGO.CSpecialInstruction;
            txtYesorNo.Text = FRM_REQUESTNOTIF_CARGO.CContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_REQUESTNOTIF_CARGO.CRequestorEmail;
            txtSection.Text = FRM_REQUESTNOTIF_CARGO.CSection;
            txtLocalNumber.Text = FRM_REQUESTNOTIF_CARGO.CLocalNumber;
            txtTotalAmount.Text = FRM_REQUESTNOTIF_CARGO.CTotalAmount;
            identification_validation = FRM_REQUESTNOTIF_CARGO.CIdentification;
            lblformname.Text = "SPV";
            btnEdit.Visible = true;

            fortransfer_toexcel();
            fortransferPL();
            fortransferCargodetails();
            select_itemdescription();          
            select_cargodetails();
            check_loa_app();
            
        }

        public void load_cargosectiospv_approval1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.CTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.CShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.CChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.CIncoterms;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.CCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.CBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.CPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.CContactPerson;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.CCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.CCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.CAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.CCity;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.CPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.CContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.CContactPerson3rdParty;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.CCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.CCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.CAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.CCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.CPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.CContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.CTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.CTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.CTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.CTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.CPackageType;

            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.CRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.CTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.CCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.CAddressInvoice;

            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.CContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.CContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.CForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.CSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.CContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.CRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.CSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.CLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.CTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.CIdentification;

            select_itemdescription1();
            select_cargodetails1();
            check_loa_app();
        }

        public void load_forloa_details()
        {       
            txtTransacNum.Text = FRM_LOA_APPLICATION_NOTIF.FTransnum;
            txtShipment.Text = FRM_LOA_APPLICATION_NOTIF.FShipmentMode;
            txtChargeTo.Text = FRM_LOA_APPLICATION_NOTIF.FChargeTo;
            txtIncoterms.Text = FRM_LOA_APPLICATION_NOTIF.FIncoterms;
            txtCostCenter.Text = FRM_LOA_APPLICATION_NOTIF.FCostCenter;
            txtBudgetController.Text = FRM_LOA_APPLICATION_NOTIF.FBudgetController;
            txtPayerAccountNo.Text = FRM_LOA_APPLICATION_NOTIF.FPayerAccountNo;
            txtContactPerson.Text = FRM_LOA_APPLICATION_NOTIF.FContactPerson;
            txtCompanyName.Text = FRM_LOA_APPLICATION_NOTIF.FCompanyName;
            txtCountry.Text = FRM_LOA_APPLICATION_NOTIF.FCountry;
            txtAddress.Text = FRM_LOA_APPLICATION_NOTIF.FAddress;
            txtCity.Text = FRM_LOA_APPLICATION_NOTIF.FCity;
            txtPostalCode.Text = FRM_LOA_APPLICATION_NOTIF.FPostalCode;
            txtContactNumber.Text = FRM_LOA_APPLICATION_NOTIF.FContactNumber;
            txtContactPerson3rd.Text = FRM_LOA_APPLICATION_NOTIF.FContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_LOA_APPLICATION_NOTIF.FCompanyName3rdParty;
            txtCountry3rd.Text = FRM_LOA_APPLICATION_NOTIF.FCountry3rdParty;
            txtAddress3rd.Text = FRM_LOA_APPLICATION_NOTIF.FAddress3rdParty;
            txtCity3rd.Text = FRM_LOA_APPLICATION_NOTIF.FCity3rdParty;
            txtPostalCode3rd.Text = FRM_LOA_APPLICATION_NOTIF.FPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_LOA_APPLICATION_NOTIF.FContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_LOA_APPLICATION_NOTIF.FTotalNoOfBox;
            txtTotalQty.Text = FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs;
            txtTotalWeight.Text = FRM_LOA_APPLICATION_NOTIF.FTotalWeight;
            txtTotalVolumem3.Text = FRM_LOA_APPLICATION_NOTIF.FTotalVolumem3;
            txtPackageType.Text = FRM_LOA_APPLICATION_NOTIF.FPackageType;
            txtFullDescription.Text = FRM_LOA_APPLICATION_NOTIF.FRemarks;
            txtTypeofInvoice.Text = FRM_LOA_APPLICATION_NOTIF.FTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_LOA_APPLICATION_NOTIF.FCompanyInvoice;
            txtAddressInvoice.Text = FRM_LOA_APPLICATION_NOTIF.FAddressInvoice;
            txtContactNumberInvoice.Text = FRM_LOA_APPLICATION_NOTIF.FContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_LOA_APPLICATION_NOTIF.FContactPersonInvoice;
            txtForEvaluation.Text = FRM_LOA_APPLICATION_NOTIF.FForEvaluation;
            txtSpecialInstruction.Text = FRM_LOA_APPLICATION_NOTIF.FSpecialInstruction;
            txtYesorNo.Text = FRM_LOA_APPLICATION_NOTIF.FContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_LOA_APPLICATION_NOTIF.FRequestorEmail;
            txtSection.Text = FRM_LOA_APPLICATION_NOTIF.FSection;
            txtLocalNumber.Text = FRM_LOA_APPLICATION_NOTIF.FLocalNumber;
            txtTotalAmount.Text = FRM_LOA_APPLICATION_NOTIF.FTotalAmount;
            identification_validation = FRM_LOA_APPLICATION_NOTIF.FIdentification;
            lblformname.Text = "LOA";

            select_cargodetails_LOA();
            select_itemdescription_LOA();
            
        }

        public void load_forloa_details1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.FTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.FShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.FChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.FIncoterms;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.FCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.FBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.FPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.FContactPerson;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.FCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.FCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.FAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.FCity;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.FPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.FContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.FContactPerson3rdParty;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.FAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.FContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.FTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.FTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.FTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.FTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.FPackageType;

            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.FRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FAddressInvoice;

            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.FForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.FSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.FContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.FRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.FSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.FLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.FTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.FIdentification;

            select_cargodetails_LOA1();
            select_itemdescription_LOA1();

        }

        public void load_rejected_details()
        {
            txtTransacNum.Text = FRM_REJECTEDREQUEST_CARGO.RTransnum;
            txtShipment.Text = FRM_REJECTEDREQUEST_CARGO.RShipmentMode;
            txtChargeTo.Text = FRM_REJECTEDREQUEST_CARGO.RChargeTo;
            txtIncoterms.Text = FRM_REJECTEDREQUEST_CARGO.RIncoterms;
            txtCostCenter.Text = FRM_REJECTEDREQUEST_CARGO.RCostCenter;
            txtBudgetController.Text = FRM_REJECTEDREQUEST_CARGO.RBudgetController;
            txtPayerAccountNo.Text = FRM_REJECTEDREQUEST_CARGO.RPayerAccountNo;
            txtContactPerson.Text = FRM_REJECTEDREQUEST_CARGO.RContactPerson;
            txtCompanyName.Text = FRM_REJECTEDREQUEST_CARGO.RCompanyName;
            txtCountry.Text = FRM_REJECTEDREQUEST_CARGO.RCountry;
            txtAddress.Text = FRM_REJECTEDREQUEST_CARGO.RAddress;
            txtCity.Text = FRM_REJECTEDREQUEST_CARGO.RCity;
            txtPostalCode.Text = FRM_REJECTEDREQUEST_CARGO.RPostalCode;
            txtContactNumber.Text = FRM_REJECTEDREQUEST_CARGO.RContactNumber;
            txtContactPerson3rd.Text = FRM_REJECTEDREQUEST_CARGO.RContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_REJECTEDREQUEST_CARGO.RCompanyName3rdParty;
            txtCountry3rd.Text = FRM_REJECTEDREQUEST_CARGO.RCountry3rdParty;
            txtAddress3rd.Text = FRM_REJECTEDREQUEST_CARGO.RAddress3rdParty;
            txtCity3rd.Text = FRM_REJECTEDREQUEST_CARGO.RCity3rdParty;
            txtPostalCode3rd.Text = FRM_REJECTEDREQUEST_CARGO.RPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_REJECTEDREQUEST_CARGO.RContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_REJECTEDREQUEST_CARGO.RTotalNoOfBox;
            txtTotalQty.Text = FRM_REJECTEDREQUEST_CARGO.RTotalQtyPcs;
            txtTotalWeight.Text = FRM_REJECTEDREQUEST_CARGO.RTotalWeight;
            txtTotalVolumem3.Text = FRM_REJECTEDREQUEST_CARGO.RTotalVolumem3;
            txtPackageType.Text = FRM_REJECTEDREQUEST_CARGO.RPackageType;
            txtFullDescription.Text = FRM_REJECTEDREQUEST_CARGO.RRemarks;
            txtTypeofInvoice.Text = FRM_REJECTEDREQUEST_CARGO.FRTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_REJECTEDREQUEST_CARGO.RCompanyInvoice;
            txtAddressInvoice.Text = FRM_REJECTEDREQUEST_CARGO.RAddressInvoice;
            txtContactNumberInvoice.Text = FRM_REJECTEDREQUEST_CARGO.RContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_REJECTEDREQUEST_CARGO.RContactPersonInvoice;
            txtForEvaluation.Text = FRM_REJECTEDREQUEST_CARGO.RForEvaluation;
            txtSpecialInstruction.Text = FRM_REJECTEDREQUEST_CARGO.RSpecialInstruction;
            txtYesorNo.Text = FRM_REJECTEDREQUEST_CARGO.RContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_REJECTEDREQUEST_CARGO.RRequestorEmail;
            txtSection.Text = FRM_REJECTEDREQUEST_CARGO.RSection;
            txtLocalNumber.Text = FRM_REJECTEDREQUEST_CARGO.RLocalNumber;
            txtTotalAmount.Text = FRM_REJECTEDREQUEST_CARGO.RTotalAmount;
            identification_validation = FRM_REJECTEDREQUEST_CARGO.RIdentification;
            //lblformname.Text = "LOA";

            btnRejectRequest.Visible = false;

            select_cargodetails_rejected();
            select_itemdescription_rejected();

        }


        public void mgr_load_details()
        {
            txtTransacNum.Text = FRM_MGRCARGO_NOTIF.MGRTransnum;
            txtShipment.Text = FRM_MGRCARGO_NOTIF.MGRShipmentMode;
            txtChargeTo.Text = FRM_MGRCARGO_NOTIF.MGRChargeTo;
            txtIncoterms.Text = FRM_MGRCARGO_NOTIF.MGRIncoterms;
            txtCostCenter.Text = FRM_MGRCARGO_NOTIF.MGRCostCenter;
            txtBudgetController.Text = FRM_MGRCARGO_NOTIF.MGRBudgetController;
            txtPayerAccountNo.Text = FRM_MGRCARGO_NOTIF.MGRPayerAccountNo;
            txtContactPerson.Text = FRM_MGRCARGO_NOTIF.MGRContactPerson;
            txtCompanyName.Text = FRM_MGRCARGO_NOTIF.MGRCompanyName;
            txtCountry.Text = FRM_MGRCARGO_NOTIF.MGRCountry;
            txtAddress.Text = FRM_MGRCARGO_NOTIF.MGRAddress;
            txtCity.Text = FRM_MGRCARGO_NOTIF.MGRCity;
            txtPostalCode.Text = FRM_MGRCARGO_NOTIF.MGRPostalCode;
            txtContactNumber.Text = FRM_MGRCARGO_NOTIF.MGRContactNumber;
            txtContactPerson3rd.Text = FRM_MGRCARGO_NOTIF.MGRContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_MGRCARGO_NOTIF.MGRCompanyName3rdParty;
            txtCountry3rd.Text = FRM_MGRCARGO_NOTIF.MGRCountry3rdParty;
            txtAddress3rd.Text = FRM_MGRCARGO_NOTIF.MGRAddress3rdParty;
            txtCity3rd.Text = FRM_MGRCARGO_NOTIF.MGRCity3rdParty;
            txtPostalCode3rd.Text = FRM_MGRCARGO_NOTIF.MGRPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_MGRCARGO_NOTIF.MGRContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_MGRCARGO_NOTIF.MGRTotalNoOfBox;
            txtTotalQty.Text = FRM_MGRCARGO_NOTIF.MGRTotalQtyPcs;
            txtTotalWeight.Text = FRM_MGRCARGO_NOTIF.MGRTotalWeight;
            txtTotalVolumem3.Text = FRM_MGRCARGO_NOTIF.MGRTotalVolumem3;
            txtPackageType.Text = FRM_MGRCARGO_NOTIF.MGRPackageType;

            txtFullDescription.Text = FRM_MGRCARGO_NOTIF.MGRRemarks;
            txtTypeofInvoice.Text = FRM_MGRCARGO_NOTIF.MGRTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_MGRCARGO_NOTIF.MGRCompanyInvoice;
            txtAddressInvoice.Text = FRM_MGRCARGO_NOTIF.MGRAddressInvoice;

            txtContactNumberInvoice.Text = FRM_MGRCARGO_NOTIF.MGRContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_MGRCARGO_NOTIF.MGRContactPersonInvoice;
            txtForEvaluation.Text = FRM_MGRCARGO_NOTIF.MGRForEvaluation;
            txtSpecialInstruction.Text = FRM_MGRCARGO_NOTIF.MGRSpecialInstruction;
            txtYesorNo.Text = FRM_MGRCARGO_NOTIF.MGRContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_MGRCARGO_NOTIF.MGRRequestorEmail;
            txtSection.Text = FRM_MGRCARGO_NOTIF.MGRSection;
            txtLocalNumber.Text = FRM_MGRCARGO_NOTIF.MGRLocalNumber;
            txtTotalAmount.Text = FRM_MGRCARGO_NOTIF.MGRTotalAmount;
            identification_validation = FRM_MGRCARGO_NOTIF.MGRIdentification;
            lblformname.Text = "MGR";

            mgr_select_itemdescription();
            mgr_select_cargodetails();
            check_loa_app();
        }

        public void mgr_load_details1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.MGRTransnum1;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.MGRShipmentMode1;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.MGRChargeTo1;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.MGRIncoterms1;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.MGRCostCenter1;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.MGRBudgetController1;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.MGRPayerAccountNo1;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactPerson1;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.MGRCompanyName1;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.MGRCountry1;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.MGRAddress1;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.MGRCity1;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.MGRPostalCode1;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactNumber1;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactPerson3rdParty1;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRCompanyName3rdParty1;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRCountry3rdParty1;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRAddress3rdParty1;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRCity3rdParty1;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRPostalCode3rdParty1;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactNumber3rdParty1;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.MGRTotalNoOfBox1;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.MGRTotalQtyPcs1;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.MGRTotalWeight1;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.MGRTotalVolumem31;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.MGRPackageType1;

            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.MGRRemarks1;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.MGRTypeOfInvoice1;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.MGRCompanyInvoice1;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.MGRAddressInvoice1;

            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactNumberInvoice1;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.MGRContactPersonInvoice1;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.MGRForEvaluation1;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.MGRSpecialInstruction1;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.MGRContainsDangerous1;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.MGRRequestorEmail1;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.MGRSection1;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.MGRLocalNumber1;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.MGRTotalAmount1;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.MGRIdentification1;

            mgr_select_itemdescription1();
            mgr_select_cargodetails1();
            check_loa_app();
        }

        public void orspic_load_details()
        {
            txtTransacNum.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTransnum;
            txtShipment.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICShipmentMode;
            txtChargeTo.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICChargeTo;
            txtIncoterms.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICIncoterms;
            txtCostCenter.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCostCenter;
            txtBudgetController.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICBudgetController;
            txtPayerAccountNo.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICPayerAccountNo;
            txtContactPerson.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContactPerson;
            txtCompanyName.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCompanyName;
            txtCountry.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCountry;
            txtAddress.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICAddress;
            txtCity.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCity;
            txtPostalCode.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICPostalCode;
            txtContactNumber.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContactNumber;
            txtContactPerson3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCompanyName3rdParty;
            txtCountry3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCountry3rdParty;
            txtAddress3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICAddress3rdParty;
            txtCity3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCity3rdParty;
            txtPostalCode3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTotalNoOfBox;
            txtTotalQty.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTotalQtyPcs;
            txtTotalWeight.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTotalWeight;
            txtTotalVolumem3.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTotalVolumem3;
            txtPackageType.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICPackageType;

            txtFullDescription.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICRemarks;
            txtTypeofInvoice.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICCompanyInvoice;
            txtAddressInvoice.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICAddressInvoice;

            txtContactNumberInvoice.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContactPersonInvoice;
            txtForEvaluation.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICForEvaluation;
            txtSpecialInstruction.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICSpecialInstruction;
            txtYesorNo.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICRequestorEmail;
            txtSection.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICSection;
            txtLocalNumber.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICLocalNumber;
            txtTotalAmount.Text = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICTotalAmount;
            identification_validation = FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICIdentification;
            lblformname.Text = "ORS PIC";
            btnORSPICFILES.Visible = true;


            ORSPIC_select_cargodetails();
            ORSPIC_select_itemdescription();
            check_loa_app();
        }

        public void orspic_load_details1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICIncoterms;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContactPerson;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCity;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContactPerson3rdParty;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICPackageType;

            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICAddressInvoice;

            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.ORSPICTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.ORSPICIdentification;

            ORSPIC_select_cargodetails1();
            ORSPIC_select_itemdescription1();
            check_loa_app();
        }

        public void orsspv_load_details()
        {
            txtTransacNum.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTransnum; 
            txtShipment.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVShipmentMode; 
            txtChargeTo.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVChargeTo; ;
            txtIncoterms.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVIncoterms; 
            txtCostCenter.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCostCenter;  
            txtBudgetController.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVBudgetController; 
            txtPayerAccountNo.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVPayerAccountNo; 
            txtContactPerson.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContactPerson; ; 
            txtCompanyName.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCompanyName; 
            txtCountry.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCountry; 
            txtAddress.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVAddress; 
            txtCity.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCity; ;
            txtPostalCode.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVPostalCode; 
            txtContactNumber.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContactNumber; 
            txtContactPerson3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContactPerson; 
            txtCompanyName3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCompanyName3rdParty; 
            txtCountry3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCountry3rdParty; 
            txtAddress3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVAddress3rdParty; 
            txtCity3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCity3rdParty; 
            txtPostalCode3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVPostalCode3rdParty; 
            txtContactNumber3rd.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTotalNoOfBox; 
            txtTotalQty.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTotalQtyPcs; 
            txtTotalWeight.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTotalWeight; 
            txtTotalVolumem3.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTotalVolumem3; 
            txtPackageType.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVPackageType; 

            txtFullDescription.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVRemarks; 
            txtTypeofInvoice.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTypeOfInvoice; 
            txtCompanyNameInvoice.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVCompanyInvoice; 
            txtAddressInvoice.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVAddressInvoice; 

            txtContactNumberInvoice.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContactNumberInvoice; 
            txtContactPersonInvoice.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContactPersonInvoice; 
            txtForEvaluation.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVForEvaluation;
            txtSpecialInstruction.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVSpecialInstruction; 
            txtYesorNo.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVContainsDangerous; 
            txtRequestorEmailAddress.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVRequestorEmail; 
            txtSection.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVSection; 
            txtLocalNumber.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVLocalNumber; 
            txtTotalAmount.Text = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVTotalAmount; 
            identification_validation = FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVIdentification;
            lblformname.Text = "ORS SPV";
            

            ORSSPV_select_cargodetails();
            ORSSPV_select_itemdescription();
            check_loa_app();

            btnORSPICFILES.Visible = true;
        }

        public void orsspv_load_details1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVChargeTo; ;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVIncoterms;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContactPerson; ;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCity; ;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContactPerson;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVPackageType;

            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVAddressInvoice;

            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.ORSSPVTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.ORSSPVIdentification;

            ORSSPV_select_cargodetails1();
            ORSSPV_select_itemdescription1();
            check_loa_app();

            btnORSPICFILES.Visible = true;
        }

        public void ors_nxtwd_cargowithloa()
        {
            txtTransacNum.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTransnum;
            txtShipment.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCShipmentMode;
            txtChargeTo.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCChargeTo; ;
            txtIncoterms.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCIncoterms; ;
            txtCostCenter.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCostCenter;
            txtBudgetController.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCBudgetController; 
            txtPayerAccountNo.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCPayerAccountNo; 
            txtContactPerson.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCChargeTo; ; 
            txtCompanyName.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCompanyName; 
            txtCountry.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCountry;
            txtAddress.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCAddress;
            txtCity.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCity;
            txtPostalCode.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCPostalCode; 
            txtContactNumber.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCContactNumber; 
            txtContactPerson3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCContactPerson3rdParty; 
            txtCompanyName3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCompanyName3rdParty; 
            txtCountry3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCountry3rdParty; 
            txtAddress3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCAddress3rdParty; 
            txtCity3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCity3rdParty; 
            txtPostalCode3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCPostalCode3rdParty; 
            txtContactNumber3rd.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTotalNoOfBox; 
            txtTotalQty.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTotalQtyPcs; 
            txtTotalWeight.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTotalWeight; 
            txtTotalVolumem3.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTotalVolumem3; 
            txtPackageType.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCPackageType; 

            txtFullDescription.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCRemarks; 
            txtTypeofInvoice.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTypeOfInvoice; 
            txtCompanyNameInvoice.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCCompanyInvoice; 
            txtAddressInvoice.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCAddressInvoice; 

            txtContactNumberInvoice.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCContactNumberInvoice; 
            txtContactPersonInvoice.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCContactPersonInvoice; 
            txtForEvaluation.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCForEvaluation; 
            txtSpecialInstruction.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCSpecialInstruction; 
            txtYesorNo.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCContainsDangerous; 
            txtRequestorEmailAddress.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCRequestorEmail; 
            txtSection.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCSection; 
            txtLocalNumber.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCLocalNumber; 
            txtTotalAmount.Text = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCTotalAmount; 
            identification_validation = FRM_NEXTWDNOTIF_CARGOWLOA.NXTCIdentification;

            nxtwdcargo_withloa_details();
            nxtwdcargo_withloa_itemdesc();
            check_loa_app();
        }

        public void ors_nxtwd_cargonoloa()
        {
            txtTransacNum.Text = FRM_NEXTWDNOTIF_CARGO.NXCTransnum;
            txtShipment.Text = FRM_NEXTWDNOTIF_CARGO.NXCShipmentMode;
            txtChargeTo.Text = FRM_NEXTWDNOTIF_CARGO.NXCChargeTo; ;
            txtIncoterms.Text = FRM_NEXTWDNOTIF_CARGO.NXCIncoterms; ;
            txtCostCenter.Text = FRM_NEXTWDNOTIF_CARGO.NXCCostCenter;
            txtBudgetController.Text = FRM_NEXTWDNOTIF_CARGO.NXCBudgetController;
            txtPayerAccountNo.Text = FRM_NEXTWDNOTIF_CARGO.NXCPayerAccountNo;
            txtContactPerson.Text = FRM_NEXTWDNOTIF_CARGO.NXCChargeTo; ;
            txtCompanyName.Text = FRM_NEXTWDNOTIF_CARGO.NXCCompanyName;
            txtCountry.Text = FRM_NEXTWDNOTIF_CARGO.NXCCountry;
            txtAddress.Text = FRM_NEXTWDNOTIF_CARGO.NXCAddress;
            txtCity.Text = FRM_NEXTWDNOTIF_CARGO.NXCCity;
            txtPostalCode.Text = FRM_NEXTWDNOTIF_CARGO.NXCPostalCode;
            txtContactNumber.Text = FRM_NEXTWDNOTIF_CARGO.NXCContactNumber;
            txtContactPerson3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCCompanyName3rdParty;
            txtCountry3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCCountry3rdParty;
            txtAddress3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCAddress3rdParty;
            txtCity3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCCity3rdParty;
            txtPostalCode3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_NEXTWDNOTIF_CARGO.NXCContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_NEXTWDNOTIF_CARGO.NXCTotalNoOfBox;
            txtTotalQty.Text = FRM_NEXTWDNOTIF_CARGO.NXCTotalQtyPcs;
            txtTotalWeight.Text = FRM_NEXTWDNOTIF_CARGO.NXCTotalWeight;
            txtTotalVolumem3.Text = FRM_NEXTWDNOTIF_CARGO.NXCTotalVolumem3;
            txtPackageType.Text = FRM_NEXTWDNOTIF_CARGO.NXCPackageType;

            txtFullDescription.Text = FRM_NEXTWDNOTIF_CARGO.NXCRemarks;
            txtTypeofInvoice.Text = FRM_NEXTWDNOTIF_CARGO.NXCTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_NEXTWDNOTIF_CARGO.NXCCompanyInvoice;
            txtAddressInvoice.Text = FRM_NEXTWDNOTIF_CARGO.NXCAddressInvoice;

            txtContactNumberInvoice.Text = FRM_NEXTWDNOTIF_CARGO.NXCContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_NEXTWDNOTIF_CARGO.NXCContactPersonInvoice;
            txtForEvaluation.Text = FRM_NEXTWDNOTIF_CARGO.NXCForEvaluation;
            txtSpecialInstruction.Text = FRM_NEXTWDNOTIF_CARGO.NXCSpecialInstruction;
            txtYesorNo.Text = FRM_NEXTWDNOTIF_CARGO.NXCContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_NEXTWDNOTIF_CARGO.NXCRequestorEmail;
            txtSection.Text = FRM_NEXTWDNOTIF_CARGO.NXCSection;
            txtLocalNumber.Text = FRM_NEXTWDNOTIF_CARGO.NXCLocalNumber;
            txtTotalAmount.Text = FRM_NEXTWDNOTIF_CARGO.NXCTotalAmount;
            identification_validation = FRM_NEXTWDNOTIF_CARGO.NXCIdentification;

            nxtwdcargo_noloa_details();
            nxtwdcargo_noloa_itemdesc();
            check_loa_app();
            hide_button_NXTWD();
        }

        private void hide_button_NXTWD()
        {
            btnViewInvoicePacking.Visible = false;
            btnViewlabel.Visible = false;
        }

        public void ors_nxtwd_cargonoloa1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.NXCTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.NXCShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.NXCChargeTo; ;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.NXCIncoterms; ;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.NXCCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.NXCBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.NXCPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.NXCChargeTo; ;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.NXCCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.NXCCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.NXCAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.NXCCity;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.NXCPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.NXCContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCContactPerson3rdParty;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.NXCContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.NXCTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.NXCTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.NXCTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.NXCTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.NXCPackageType;

            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.NXCRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.NXCTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.NXCCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.NXCAddressInvoice;

            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.NXCContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.NXCContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.NXCForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.NXCSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.NXCContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.NXCRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.NXCSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.NXCLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.NXCTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.NXCIdentification;

            nxtwdcargo_noloa_details1();
            nxtwdcargo_noloa_itemdesc1();
            check_loa_app();
            hide_button_NXTWD();
        }

        public void ors_endorsetowh()
        {
            txtTransacNum.Text = FRM_ENDORSETOWH_CARGO.EWTransnum;
            txtShipment.Text = FRM_ENDORSETOWH_CARGO.EWShipmentMode;
            txtChargeTo.Text = FRM_ENDORSETOWH_CARGO.EWChargeTo; ;
            txtIncoterms.Text = FRM_ENDORSETOWH_CARGO.EWIncoterms; ;
            txtCostCenter.Text = FRM_ENDORSETOWH_CARGO.EWCostCenter;
            txtBudgetController.Text = FRM_ENDORSETOWH_CARGO.EWBudgetController;
            txtPayerAccountNo.Text = FRM_ENDORSETOWH_CARGO.EWPayerAccountNo;
            txtContactPerson.Text = FRM_ENDORSETOWH_CARGO.EWContactPerson; ;
            txtCompanyName.Text = FRM_ENDORSETOWH_CARGO.EWCompanyName;
            txtCountry.Text = FRM_ENDORSETOWH_CARGO.EWCountry;
            txtAddress.Text = FRM_ENDORSETOWH_CARGO.EWAddress;
            txtCity.Text = FRM_ENDORSETOWH_CARGO.EWCity;
            txtPostalCode.Text = FRM_ENDORSETOWH_CARGO.EWPostalCode;
            txtContactNumber.Text = FRM_ENDORSETOWH_CARGO.EWContactNumber;
            txtContactPerson3rd.Text = FRM_ENDORSETOWH_CARGO.EWContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_ENDORSETOWH_CARGO.EWCompanyName3rdParty;
            txtCountry3rd.Text = FRM_ENDORSETOWH_CARGO.EWCountry3rdParty;
            txtAddress3rd.Text = FRM_ENDORSETOWH_CARGO.EWAddress3rdParty;
            txtCity3rd.Text = FRM_ENDORSETOWH_CARGO.EWCity3rdParty;
            txtPostalCode3rd.Text = FRM_ENDORSETOWH_CARGO.EWPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_ENDORSETOWH_CARGO.EWContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_ENDORSETOWH_CARGO.EWTotalNoOfBox;
            txtTotalQty.Text = FRM_ENDORSETOWH_CARGO.EWTotalQtyPcs;
            txtTotalWeight.Text = FRM_ENDORSETOWH_CARGO.EWTotalWeight;
            txtTotalVolumem3.Text = FRM_ENDORSETOWH_CARGO.EWTotalVolumem3;
            txtPackageType.Text = FRM_ENDORSETOWH_CARGO.EWPackageType;
            txtFullDescription.Text = FRM_ENDORSETOWH_CARGO.EWRemarks;
            txtTypeofInvoice.Text = FRM_ENDORSETOWH_CARGO.EWTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_ENDORSETOWH_CARGO.EWCompanyInvoice;
            txtAddressInvoice.Text = FRM_ENDORSETOWH_CARGO.EWAddressInvoice;
            txtContactNumberInvoice.Text = FRM_ENDORSETOWH_CARGO.EWContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_ENDORSETOWH_CARGO.EWContactPersonInvoice;
            txtForEvaluation.Text = FRM_ENDORSETOWH_CARGO.EWForEvaluation;
            txtSpecialInstruction.Text = FRM_ENDORSETOWH_CARGO.EWSpecialInstruction;
            txtYesorNo.Text = FRM_ENDORSETOWH_CARGO.EWContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_ENDORSETOWH_CARGO.EWRequestorEmail;
            txtSection.Text = FRM_ENDORSETOWH_CARGO.EWSection;
            txtLocalNumber.Text = FRM_ENDORSETOWH_CARGO.EWLocalNumber;
            txtTotalAmount.Text = FRM_ENDORSETOWH_CARGO.EWTotalAmount;
            identification_validation = FRM_ENDORSETOWH_CARGO.EWIdentification;

            endorsetowh_details();
            endorsetowh_itemdesc();
            check_loa_app();
            lblendorse1.Visible = true;
            btnConfirm.Visible = true;
            btnORSPICFILES.Visible = true;
        }

        public void ors_endorsetowh1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.EWTransnum1;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.EWShipmentMode1;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.EWChargeTo1; 
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.EWIncoterms1; 
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.EWCostCenter1;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.EWBudgetController1;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.EWPayerAccountNo1;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.EWContactPerson1; 
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.EWCompanyName1;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.EWCountry1;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.EWAddress1;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.EWCity1;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.EWPostalCode1;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.EWContactNumber1;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWContactPerson3rdParty1;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWCompanyName3rdParty1;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWCountry3rdParty1;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWAddress3rdParty1;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWCity3rdParty1;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWPostalCode3rdParty1;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.EWContactNumber3rdParty1;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.EWTotalNoOfBox1;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.EWTotalQtyPcs1;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.EWTotalWeight1;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.EWTotalVolumem31;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.EWPackageType1;
            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.EWRemarks1;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.EWTypeOfInvoice1;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.EWCompanyInvoice1;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.EWAddressInvoice1;
            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.EWContactNumberInvoice1;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.EWContactPersonInvoice1;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.EWForEvaluation1;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.EWSpecialInstruction1;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.EWContainsDangerous1;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.EWRequestorEmail1;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.EWSection1;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.EWLocalNumber1;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.EWTotalAmount1;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.EWIdentification1;

            endorsetowh_details1();
            endorsetowh_itemdesc1();
            check_loa_app();
            lblendorse1.Visible = false;
            btnConfirm.Visible = false;
            btnORSPICFILES.Visible = true;
        }

        public void ors_forpickup()
        {
            txtTransacNum.Text = FRM_FORPICKUP_CARGO.FPTransnum;
            txtShipment.Text = FRM_FORPICKUP_CARGO.FPShipmentMode;
            txtChargeTo.Text = FRM_FORPICKUP_CARGO.FPChargeTo; ;
            txtIncoterms.Text = FRM_FORPICKUP_CARGO.FPIncoterms; ;
            txtCostCenter.Text = FRM_FORPICKUP_CARGO.FPCostCenter;
            txtBudgetController.Text = FRM_FORPICKUP_CARGO.FPBudgetController;
            txtPayerAccountNo.Text = FRM_FORPICKUP_CARGO.FPPayerAccountNo;
            txtContactPerson.Text = FRM_FORPICKUP_CARGO.FPContactPerson; ;
            txtCompanyName.Text = FRM_FORPICKUP_CARGO.FPCompanyName;
            txtCountry.Text = FRM_FORPICKUP_CARGO.FPCountry;
            txtAddress.Text = FRM_FORPICKUP_CARGO.FPAddress;
            txtCity.Text = FRM_FORPICKUP_CARGO.FPCity;
            txtPostalCode.Text = FRM_FORPICKUP_CARGO.FPPostalCode;
            txtContactNumber.Text = FRM_FORPICKUP_CARGO.FPContactNumber;
            txtContactPerson3rd.Text = FRM_FORPICKUP_CARGO.FPContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_FORPICKUP_CARGO.FPCompanyName3rdParty;
            txtCountry3rd.Text = FRM_FORPICKUP_CARGO.FPCountry3rdParty;
            txtAddress3rd.Text = FRM_FORPICKUP_CARGO.FPAddress3rdParty;
            txtCity3rd.Text = FRM_FORPICKUP_CARGO.FPCity3rdParty;
            txtPostalCode3rd.Text = FRM_FORPICKUP_CARGO.FPPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_FORPICKUP_CARGO.FPContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_FORPICKUP_CARGO.FPTotalNoOfBox;
            txtTotalQty.Text = FRM_FORPICKUP_CARGO.FPTotalQtyPcs;
            txtTotalWeight.Text = FRM_FORPICKUP_CARGO.FPTotalWeight;
            txtTotalVolumem3.Text = FRM_FORPICKUP_CARGO.FPTotalVolumem3;
            txtPackageType.Text = FRM_FORPICKUP_CARGO.FPPackageType;
            txtFullDescription.Text = FRM_FORPICKUP_CARGO.FPRemarks;
            txtTypeofInvoice.Text = FRM_FORPICKUP_CARGO.FPTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_FORPICKUP_CARGO.FPCompanyInvoice;
            txtAddressInvoice.Text = FRM_FORPICKUP_CARGO.FPAddressInvoice;
            txtContactNumberInvoice.Text = FRM_FORPICKUP_CARGO.FPContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_FORPICKUP_CARGO.FPContactPersonInvoice;
            txtForEvaluation.Text = FRM_FORPICKUP_CARGO.FPForEvaluation;
            txtSpecialInstruction.Text = FRM_FORPICKUP_CARGO.FPSpecialInstruction;
            txtYesorNo.Text = FRM_FORPICKUP_CARGO.FPContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_FORPICKUP_CARGO.FPRequestorEmail;
            txtSection.Text = FRM_FORPICKUP_CARGO.FPSection;
            txtLocalNumber.Text = FRM_FORPICKUP_CARGO.FPLocalNumber;
            txtTotalAmount.Text = FRM_FORPICKUP_CARGO.FPTotalAmount;
            identification_validation = FRM_FORPICKUP_CARGO.FPIdentification;

            forpickup_details();
            forpickup_itemdesc();
            check_loa_app();
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            btnVerification.Visible = true;
            btnORSPICFILES.Visible = true;
        }

        public void ors_forpickup1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.FPTransnum1;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.FPShipmentMode1;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.FPChargeTo1; 
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.FPIncoterms1; 
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.FPCostCenter1;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.FPBudgetController1;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.FPPayerAccountNo1;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.FPContactPerson1; 
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.FPCompanyName1;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.FPCountry1;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.FPAddress1;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.FPCity1;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.FPPostalCode1;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.FPContactNumber1;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPContactPerson3rdParty1;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPCompanyName3rdParty1;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPCountry3rdParty1;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPAddress3rdParty1;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPCity3rdParty1;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPPostalCode3rdParty1;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.FPContactNumber3rdParty1;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.FPTotalNoOfBox1;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.FPTotalQtyPcs1;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.FPTotalWeight1;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.FPTotalVolumem31;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.FPPackageType1;
            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.FPRemarks1;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FPTypeOfInvoice1;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FPCompanyInvoice1;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FPAddressInvoice1;
            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FPContactNumberInvoice1;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FPContactPersonInvoice1;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.FPForEvaluation1;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.FPSpecialInstruction1;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.FPContainsDangerous1;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.FPRequestorEmail1;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.FPSection1;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.FPLocalNumber1;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.FPTotalAmount1;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.FPIdentification1;

            forpickup_details1();
            forpickup_itemdesc1();
            check_loa_app();
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            btnVerification.Visible = false;
            btnORSPICFILES.Visible = true;
        }

        public void ors_delivered()
        {
            txtTransacNum.Text = FRM_DELIVERED_CARGO.DCTransnum;
            txtShipment.Text = FRM_DELIVERED_CARGO.DCShipmentMode;
            txtChargeTo.Text = FRM_DELIVERED_CARGO.DCChargeTo; ;
            txtIncoterms.Text = FRM_DELIVERED_CARGO.DCIncoterms; ;
            txtCostCenter.Text = FRM_DELIVERED_CARGO.DCCostCenter;
            txtBudgetController.Text = FRM_DELIVERED_CARGO.DCBudgetController;
            txtPayerAccountNo.Text = FRM_DELIVERED_CARGO.DCPayerAccountNo;
            txtContactPerson.Text = FRM_DELIVERED_CARGO.DCContactPerson; ;
            txtCompanyName.Text = FRM_DELIVERED_CARGO.DCCompanyName;
            txtCountry.Text = FRM_DELIVERED_CARGO.DCCountry;
            txtAddress.Text = FRM_DELIVERED_CARGO.DCAddress;
            txtCity.Text = FRM_DELIVERED_CARGO.DCCity;
            txtPostalCode.Text = FRM_DELIVERED_CARGO.DCPostalCode;
            txtContactNumber.Text = FRM_DELIVERED_CARGO.DCContactNumber;
            txtContactPerson3rd.Text = FRM_DELIVERED_CARGO.DCContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_DELIVERED_CARGO.DCCompanyName3rdParty;
            txtCountry3rd.Text = FRM_DELIVERED_CARGO.DCCountry3rdParty;
            txtAddress3rd.Text = FRM_DELIVERED_CARGO.DCAddress3rdParty;
            txtCity3rd.Text = FRM_DELIVERED_CARGO.DCCity3rdParty;
            txtPostalCode3rd.Text = FRM_DELIVERED_CARGO.DCPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_DELIVERED_CARGO.DCContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_DELIVERED_CARGO.DCTotalNoOfBox;
            txtTotalQty.Text = FRM_DELIVERED_CARGO.DCTotalQtyPcs;
            txtTotalWeight.Text = FRM_DELIVERED_CARGO.DCTotalWeight;
            txtTotalVolumem3.Text = FRM_DELIVERED_CARGO.DCTotalVolumem3;
            txtPackageType.Text = FRM_DELIVERED_CARGO.DCPackageType;
            txtFullDescription.Text = FRM_DELIVERED_CARGO.DCRemarks;
            txtTypeofInvoice.Text = FRM_DELIVERED_CARGO.DCTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_DELIVERED_CARGO.DCCompanyInvoice;
            txtAddressInvoice.Text = FRM_DELIVERED_CARGO.DCAddressInvoice;
            txtContactNumberInvoice.Text = FRM_DELIVERED_CARGO.DCContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_DELIVERED_CARGO.DCContactPersonInvoice;
            txtForEvaluation.Text = FRM_DELIVERED_CARGO.DCForEvaluation;
            txtSpecialInstruction.Text = FRM_DELIVERED_CARGO.DCSpecialInstruction;
            txtYesorNo.Text = FRM_DELIVERED_CARGO.DCContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_DELIVERED_CARGO.DCRequestorEmail;
            txtSection.Text = FRM_DELIVERED_CARGO.DCSection;
            txtLocalNumber.Text = FRM_DELIVERED_CARGO.DCLocalNumber;
            txtTotalAmount.Text = FRM_DELIVERED_CARGO.DCTotalAmount;
            identification_validation = FRM_DELIVERED_CARGO.DCIdentification;

            delivered_details();
            delivered_itemdesc();
            check_loa_app();
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            picForpickup.Visible = true;
            lblForpickup.Visible = true;
            btnUploadBilling.Visible = true;
            btnORSPICFILES.Visible = true;
        }

        public void ors_delivered1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.DCTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.DCShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.DCChargeTo;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.DCIncoterms; ;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.DCCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.DCBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.DCPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.DCContactPerson; ;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.DCCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.DCCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.DCAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.DCCity;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.DCPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.DCContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCContactPerson3rdParty;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.DCContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.DCTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.DCTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.DCTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.DCTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.DCPackageType;
            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.DCRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.DCTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.DCCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.DCAddressInvoice;
            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.DCContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.DCContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.DCForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.DCSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.DCContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.DCRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.DCSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.DCLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.DCTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.DCIdentification;

            delivered_details1();
            delivered_itemdesc1();
            check_loa_app();
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            picForpickup.Visible = true;
            lblForpickup.Visible = true;
            btnUploadBilling.Visible = false;
            btnORSPICFILES.Visible = true;
        }

        public void ors_forcostapp()
        {
            txtTransacNum.Text = FRM_FORCOSTAPP_CARGO.FCCTransnum;
            txtShipment.Text = FRM_FORCOSTAPP_CARGO.FCCShipmentMode;
            txtChargeTo.Text = FRM_FORCOSTAPP_CARGO.FCCChargeTo; ;
            txtIncoterms.Text = FRM_FORCOSTAPP_CARGO.FCCIncoterms; ;
            txtCostCenter.Text = FRM_FORCOSTAPP_CARGO.FCCCostCenter;
            txtBudgetController.Text = FRM_FORCOSTAPP_CARGO.FCCBudgetController;
            txtPayerAccountNo.Text = FRM_FORCOSTAPP_CARGO.FCCPayerAccountNo;
            txtContactPerson.Text = FRM_FORCOSTAPP_CARGO.FCCContactPerson; ;
            txtCompanyName.Text = FRM_FORCOSTAPP_CARGO.FCCCompanyName;
            txtCountry.Text = FRM_FORCOSTAPP_CARGO.FCCCountry;
            txtAddress.Text = FRM_FORCOSTAPP_CARGO.FCCAddress;
            txtCity.Text = FRM_FORCOSTAPP_CARGO.FCCCity;
            txtPostalCode.Text = FRM_FORCOSTAPP_CARGO.FCCPostalCode;
            txtContactNumber.Text = FRM_FORCOSTAPP_CARGO.FCCContactNumber;
            txtContactPerson3rd.Text = FRM_FORCOSTAPP_CARGO.FCCContactPerson3rdParty;
            txtCompanyName3rd.Text = FRM_FORCOSTAPP_CARGO.FCCCompanyName3rdParty;
            txtCountry3rd.Text = FRM_FORCOSTAPP_CARGO.FCCCountry3rdParty;
            txtAddress3rd.Text = FRM_FORCOSTAPP_CARGO.FCCAddress3rdParty;
            txtCity3rd.Text = FRM_FORCOSTAPP_CARGO.FCCCity3rdParty;
            txtPostalCode3rd.Text = FRM_FORCOSTAPP_CARGO.FCCPostalCode3rdParty;
            txtContactNumber3rd.Text = FRM_FORCOSTAPP_CARGO.FCCContactNumber3rdParty;
            txtTotalNoofBox.Text = FRM_FORCOSTAPP_CARGO.FCCTotalNoOfBox;
            txtTotalQty.Text = FRM_FORCOSTAPP_CARGO.FCCTotalQtyPcs;
            txtTotalWeight.Text = FRM_FORCOSTAPP_CARGO.FCCTotalWeight;
            txtTotalVolumem3.Text = FRM_FORCOSTAPP_CARGO.FCCTotalVolumem3;
            txtPackageType.Text = FRM_FORCOSTAPP_CARGO.FCCPackageType;
            txtFullDescription.Text = FRM_FORCOSTAPP_CARGO.FCCRemarks;
            txtTypeofInvoice.Text = FRM_FORCOSTAPP_CARGO.FCCTypeOfInvoice;
            txtCompanyNameInvoice.Text = FRM_FORCOSTAPP_CARGO.FCCCompanyInvoice;
            txtAddressInvoice.Text = FRM_FORCOSTAPP_CARGO.FCCAddressInvoice;
            txtContactNumberInvoice.Text = FRM_FORCOSTAPP_CARGO.FCCContactNumberInvoice;
            txtContactPersonInvoice.Text = FRM_FORCOSTAPP_CARGO.FCCContactPersonInvoice;
            txtForEvaluation.Text = FRM_FORCOSTAPP_CARGO.FCCForEvaluation;
            txtSpecialInstruction.Text = FRM_FORCOSTAPP_CARGO.FCCSpecialInstruction;
            txtYesorNo.Text = FRM_FORCOSTAPP_CARGO.FCCContainsDangerous;
            txtRequestorEmailAddress.Text = FRM_FORCOSTAPP_CARGO.FCCRequestorEmail;
            txtSection.Text = FRM_FORCOSTAPP_CARGO.FCCSection;
            txtLocalNumber.Text = FRM_FORCOSTAPP_CARGO.FCCLocalNumber;
            txtTotalAmount.Text = FRM_FORCOSTAPP_CARGO.FCCTotalAmount;
            identification_validation = FRM_FORCOSTAPP_CARGO.FCCIdentification;

            forcostapp_details();
            forcostapp_itemdesc();
            check_loa_app();
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            picForpickup.Visible = true;
            lblForpickup.Visible = true;
            btnViewBilling.Visible = true;
            picDelivered.Visible = true;
            lblDelivered.Visible = true;
            btnORSPICFILES.Visible = true;

            bool hide_button = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_For_Cost_Application] where [Transnum] = '" + FRM_FORCOSTAPP_CARGO.FCCTransnum + "'";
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

        public void ors_forcostapp1()
        {
            txtTransacNum.Text = CHILDFRM_SHIPMENTSTATUS.FCCTransnum;
            txtShipment.Text = CHILDFRM_SHIPMENTSTATUS.FCCShipmentMode;
            txtChargeTo.Text = CHILDFRM_SHIPMENTSTATUS.FCCChargeTo; ;
            txtIncoterms.Text = CHILDFRM_SHIPMENTSTATUS.FCCIncoterms; ;
            txtCostCenter.Text = CHILDFRM_SHIPMENTSTATUS.FCCCostCenter;
            txtBudgetController.Text = CHILDFRM_SHIPMENTSTATUS.FCCBudgetController;
            txtPayerAccountNo.Text = CHILDFRM_SHIPMENTSTATUS.FCCPayerAccountNo;
            txtContactPerson.Text = CHILDFRM_SHIPMENTSTATUS.FCCContactPerson; ;
            txtCompanyName.Text = CHILDFRM_SHIPMENTSTATUS.FCCCompanyName;
            txtCountry.Text = CHILDFRM_SHIPMENTSTATUS.FCCCountry;
            txtAddress.Text = CHILDFRM_SHIPMENTSTATUS.FCCAddress;
            txtCity.Text = CHILDFRM_SHIPMENTSTATUS.FCCCity;
            txtPostalCode.Text = CHILDFRM_SHIPMENTSTATUS.FCCPostalCode;
            txtContactNumber.Text = CHILDFRM_SHIPMENTSTATUS.FCCContactNumber;
            txtContactPerson3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCContactPerson3rdParty;
            txtCompanyName3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCCompanyName3rdParty;
            txtCountry3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCCountry3rdParty;
            txtAddress3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCAddress3rdParty;
            txtCity3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCCity3rdParty;
            txtPostalCode3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCPostalCode3rdParty;
            txtContactNumber3rd.Text = CHILDFRM_SHIPMENTSTATUS.FCCContactNumber3rdParty;
            txtTotalNoofBox.Text = CHILDFRM_SHIPMENTSTATUS.FCCTotalNoOfBox;
            txtTotalQty.Text = CHILDFRM_SHIPMENTSTATUS.FCCTotalQtyPcs;
            txtTotalWeight.Text = CHILDFRM_SHIPMENTSTATUS.FCCTotalWeight;
            txtTotalVolumem3.Text = CHILDFRM_SHIPMENTSTATUS.FCCTotalVolumem3;
            txtPackageType.Text = CHILDFRM_SHIPMENTSTATUS.FCCPackageType;
            txtFullDescription.Text = CHILDFRM_SHIPMENTSTATUS.FCCRemarks;
            txtTypeofInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FCCTypeOfInvoice;
            txtCompanyNameInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FCCCompanyInvoice;
            txtAddressInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FCCAddressInvoice;
            txtContactNumberInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FCCContactNumberInvoice;
            txtContactPersonInvoice.Text = CHILDFRM_SHIPMENTSTATUS.FCCContactPersonInvoice;
            txtForEvaluation.Text = CHILDFRM_SHIPMENTSTATUS.FCCForEvaluation;
            txtSpecialInstruction.Text = CHILDFRM_SHIPMENTSTATUS.FCCSpecialInstruction;
            txtYesorNo.Text = CHILDFRM_SHIPMENTSTATUS.FCCContainsDangerous;
            txtRequestorEmailAddress.Text = CHILDFRM_SHIPMENTSTATUS.FCCRequestorEmail;
            txtSection.Text = CHILDFRM_SHIPMENTSTATUS.FCCSection;
            txtLocalNumber.Text = CHILDFRM_SHIPMENTSTATUS.FCCLocalNumber;
            txtTotalAmount.Text = CHILDFRM_SHIPMENTSTATUS.FCCTotalAmount;
            identification_validation = CHILDFRM_SHIPMENTSTATUS.FCCIdentification;

            forcostapp_details1();
            forcostapp_itemdesc1();
            check_loa_app();
            picEndorse.Visible = true;
            lblendorse.Visible = true;
            picForpickup.Visible = true;
            lblForpickup.Visible = true;
            btnViewBilling.Visible = true;
            btnORSPICFILES.Visible = true;


        }

        private void forcostapp_details()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_FORCOSTAPP_CARGO.FCCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void forcostapp_details1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FCCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void forcostapp_itemdesc()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_FORCOSTAPP_CARGO.FCCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;           
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void forcostapp_itemdesc1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FCCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void delivered_details()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_DELIVERED_CARGO.DCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void delivered_details1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.DCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void delivered_itemdesc()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_DELIVERED_CARGO.DCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
           // this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void delivered_itemdesc1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.DCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void forpickup_details()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_FORPICKUP_CARGO.FPBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void forpickup_details1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FPBudgetController1 + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void forpickup_itemdesc()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_FORPICKUP_CARGO.FPBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
           // this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void forpickup_itemdesc1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FPBudgetController1 + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void endorsetowh_details()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_ENDORSETOWH_CARGO.EWBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void endorsetowh_details1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.EWBudgetController1 + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void endorsetowh_itemdesc()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_ENDORSETOWH_CARGO.EWBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void endorsetowh_itemdesc1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.EWBudgetController1 + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void nxtwdcargo_noloa_details()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_NEXTWDNOTIF_CARGO.NXCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void nxtwdcargo_noloa_details1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.NXCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;


        }

        private void nxtwdcargo_noloa_itemdesc()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_NEXTWDNOTIF_CARGO.NXCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void nxtwdcargo_noloa_itemdesc1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.NXCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;           
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }


        private void nxtwdcargo_withloa_details()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_NEXTWDNOTIF_CARGOWLOA.NXTCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void nxtwdcargo_withloa_itemdesc()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_NEXTWDNOTIF_CARGOWLOA.NXTCBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void ORSSPV_select_cargodetails()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void ORSSPV_select_cargodetails1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.ORSSPVBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void ORSSPV_select_itemdescription()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_ORSCARGO_SPVAPPROVAL_NOTIF.ORSSPVBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
           // this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void ORSSPV_select_itemdescription1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.ORSSPVBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void ORSPIC_select_cargodetails()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void ORSPIC_select_cargodetails1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.ORSPICBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void ORSPIC_select_itemdescription()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_ORSCARGO_PICAPPROVAL_NOTIF.ORSPICBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void ORSPIC_select_itemdescription1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.ORSPICBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void mgr_select_cargodetails()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_MGRCARGO_NOTIF.MGRBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void mgr_select_cargodetails1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.MGRBudgetController1 + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void mgr_select_itemdescription()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_MGRCARGO_NOTIF.MGRBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;


        }

        private void mgr_select_itemdescription1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.MGRBudgetController1 + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void select_cargodetails()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;        
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void select_cargodetails1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.CBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void select_itemdescription()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void select_itemdescription1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.CBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
           // this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void select_cargodetails_LOA()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void select_cargodetails_rejected()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_REJECTEDREQUEST_CARGO.RBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
        }

        private void select_cargodetails_LOA1()
        {
            string select_cargodetails = "select * from Tbl_Masterlist_CargoDetails where Section = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["TransacNum"].Visible = false;
            this.dtg_LoaAppdetails.Columns["RequestType"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Weight"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;

        }

        private void select_itemdescription_LOA()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
           // this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void select_itemdescription_rejected()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + FRM_REJECTEDREQUEST_CARGO.RBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            // this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }

        private void select_itemdescription_LOA1()
        {
            string select_itemdescription = "select * from Tbl_Masterlist_ItemDescription where SECTION = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "' and BudgetController = '" + CHILDFRM_SHIPMENTSTATUS.FBudgetController + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["TransacNum"].Visible = false;
            this.dtg_itemdescription.Columns["RequestType"].Visible = false;
            this.dtg_itemdescription.Columns["Sales Order"].Visible = false;
            //this.dtg_itemdescription.Columns["Description of Goods"].Visible = false;
            //this.dtg_itemdescription.Columns["Country of Origin"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Currency"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["Modify"].Visible = false;
        }


        public void show_hide_buttons_spvapproval()
        {
            btnViewLoa.Visible = true;
            btnUploadLoa.Visible = false;
            btnEdit.Visible = true;
        }

        public void show_hide_buttons_forloa()
        {
            btnViewLoa.Visible = false;
            btnUploadLoa.Visible = true;
            btnEdit.Visible = false;

            btnViewInvoicePacking.Visible = false;
            btnViewlabel.Visible = false;

            btnRejectRequest.Visible = false;
            btnCancelLoa.Visible = true;
        }

        public void show_hide_buttons_forloa1()
        {
            btnViewLoa.Visible = false;
            btnUploadLoa.Visible = false;
            //btnEdit.Visible = true;

            btnViewInvoicePacking.Visible = false;
            btnViewlabel.Visible = false;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            lblDpcumentviewingpage.Text = "EDIT DETAILS:";
            panel4.BackColor = Color.FromArgb(181, 229, 187);
            panel5.BackColor = Color.FromArgb(181, 229, 187);
            btnSave.Visible = true;
            btnEdit.Visible = false;
            txtShipment.ReadOnly = false;
            txtChargeTo.ReadOnly = false;
            txtIncoterms.ReadOnly = false;
            txtCostCenter.ReadOnly = false;
            //txtBudgetController.ReadOnly = false;
            txtPayerAccountNo.ReadOnly = false;
            txtContactPerson.ReadOnly = false;
            txtCompanyName.ReadOnly = false;
            txtCountry.ReadOnly = false;
            txtAddress.ReadOnly = false;
            txtCity.ReadOnly = false;
            txtPostalCode.ReadOnly = false;
            txtContactNumber.ReadOnly = false;
            txtContactPerson3rd.ReadOnly = false;
            txtCompanyName3rd.ReadOnly = false;
            txtCountry3rd.ReadOnly = false;
            txtAddress3rd.ReadOnly = false;
            txtCity3rd.ReadOnly = false;
            txtPostalCode3rd.ReadOnly = false;
            txtContactNumber3rd.ReadOnly = false;
            txtFullDescription.ReadOnly = false;
            txtTypeofInvoice.ReadOnly = false;
            txtCompanyNameInvoice.ReadOnly = false;
            txtAddressInvoice.ReadOnly = false;
            txtContactNumberInvoice.ReadOnly = false;
            txtContactPersonInvoice.ReadOnly = false;
            txtForEvaluation.ReadOnly = false;
            txtSpecialInstruction.ReadOnly = false;
            txtYesorNo.ReadOnly = false;
            //txtRequestorEmailAddress.ReadOnly = false;
            txtLocalNumber.ReadOnly = false;
            txtTotalNoofBox.ReadOnly = false;
            txtTotalQty.ReadOnly = false;
            txtTotalWeight.ReadOnly = false;
            txtTotalVolumem3.ReadOnly = false;
            txtPackageType.ReadOnly = false;
            txtTotalAmount.ReadOnly = false;
            txtYesorNo.ReadOnly = false;

            btnCargoDetails.Visible = true;
            btnItemDescription.Visible = true;

            dtg_LoaAppdetails.ReadOnly = false;
            dtg_itemdescription.ReadOnly = false;
        }

        private void dtg_LoaAppdetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_LoaAppdetails.Rows[e.RowIndex].Cells[10].Style.BackColor = Color.FromArgb(0, 135, 122);
            dtg_LoaAppdetails.Rows[e.RowIndex].Cells[10].Style.ForeColor = Color.WhiteSmoke;
        }

        private void dtg_itemdescription_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_itemdescription.Rows[e.RowIndex].Cells[14].Style.BackColor = Color.FromArgb(0, 135, 122);
            dtg_itemdescription.Rows[e.RowIndex].Cells[14].Style.ForeColor = Color.WhiteSmoke;
        }

        public static string Update_NoofPackage;
        public static string Update_Weight;
        public static string Update_Length;
        public static string Update_Width;
        public static string Update_Height;
        public static string Update_NoofPackage2;
        public static string Update_Weight2;
        public static string Update_Length2;
        public static string Update_Width2;
        public static string Update_Height2;
        private void dtg_LoaAppdetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(identification_validation == FRM_REQUESTNOTIF_CARGO.CIdentification)
            {
                if (e.ColumnIndex == 10)
                {
                    try
                    {
                        if (panel5.BackColor == Color.Silver)
                        {

                        }
                        else
                        {
                            Update_NoofPackage = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["No. of Packages"].Value.ToString();
                            Update_Weight = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Weight"].Value.ToString();
                            Update_Length = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Length"].Value.ToString();
                            Update_Width = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Width"].Value.ToString();
                            Update_Height = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Height"].Value.ToString();
                            FRM_UPDATE_CARGODETAILS a = new FRM_UPDATE_CARGODETAILS();
                            a.ShowDialog();
                        }
                    }
                    catch
                    {

                    }
                }
            }
            else if(identification_validation == FRM_LOA_APPLICATION_NOTIF.FIdentification)
            {
                if (e.ColumnIndex == 10)
                {
                    try
                    {
                        if (panel5.BackColor == Color.Silver)
                        {

                        }
                        else
                        {
                            Update_NoofPackage2 = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["No. of Packages"].Value.ToString();
                            Update_Weight2 = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Weight"].Value.ToString();
                            Update_Length2 = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Length"].Value.ToString();
                            Update_Width2 = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Width"].Value.ToString();
                            Update_Height2 = dtg_LoaAppdetails.Rows[e.RowIndex].Cells["Height"].Value.ToString();
                            FRM_UPDATE_LOACARGODETAILS a = new FRM_UPDATE_LOACARGODETAILS();
                            a.ShowDialog();
                        }
                    }
                    catch
                    {

                    }
                }
            }

          
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            load_Cargo_Viewing_Page();
        }

       
        private void load_Cargo_Viewing_Page()
        {          
                string edit_cargoform = "update [dbo].[Tbl_Cargo_SectionSpvApproval] set [Shipment Mode] = '" + txtShipment.Text + "', ChargeTo = '" + txtChargeTo.Text + "', Incoterms = '" + txtIncoterms.Text + "', CostCenter = '" + txtCostCenter.Text + "', [Budget Controller] = '" + txtBudgetController.Text + "', [Payer AccountNo] = '" + txtPayerAccountNo.Text + "', CompanyName = '" + txtCompanyName.Text + "', Country = '" + txtCountry.Text + "',Address = '" + txtAddress.Text + "', City = '" + txtCity.Text + "', PostalCode = '" + txtPostalCode.Text + "', [Contact Person] = '" + txtContactPerson.Text + "', [Contact Number] = '" + txtContactNumber.Text + "', [CompanyName 3rdParty] = '" + txtCompanyName3rd.Text + "', [Country 3rdParty] = '" + txtCountry3rd.Text + "', [Address 3rdParty] = '" + txtAddress3rd.Text + "', [City 3rdParty] = '" + txtCity3rd.Text + "', [PostalCode 3rdParty] = '" + txtPostalCode3rd.Text + "', [ContactPerson 3rdParty] = '" + txtContactPerson3rd.Text + "', [ContactNumber 3rdParty] = '" + txtContactNumber3rd.Text + "', [CompanyName Invoice] = '" + txtCompanyNameInvoice.Text + "', [Address Invoice] = '" + txtAddressInvoice.Text + "', [ContactNumber Invoice] = '" + txtContactNumberInvoice.Text + "', [ContactPerson Invoice] = '" + txtContactPersonInvoice.Text + "', [For Evaluation] = '" + txtForEvaluation.Text + "', [Special Instructions] = '" + txtSpecialInstruction.Text + "', [Contains Dangerous] = '" + txtYesorNo.Text + "', [Remarks] = '" + txtFullDescription.Text + "', [Requestor Email] = '" + txtRequestorEmailAddress.Text + "', [LocalNumber] = '" + txtLocalNumber.Text + "', [Total Amount] = '" + txtTotalAmount.Text + "', [TotalQtyPcs] = '" + txtTotalQty.Text + "', [TotalNo.OfBox] = '" + txtTotalNoofBox.Text + "', [TotalWeight] = '" + txtTotalWeight.Text + "', [TotalVolume/m3] = '" + txtTotalVolumem3.Text + "' where TransacNum = '" + txtTransacNum.Text + "' and Section = '" + BPS_LOGIN.SECTION + "'";
                CRUD.CUD(edit_cargoform);

                string edit_cargo_masterlist = "update [dbo].[Tbl_Masterlist_Request_Cargo] set [Shipment Mode] = '" + txtShipment.Text + "', ChargeTo = '" + txtChargeTo.Text + "', Incoterms = '" + txtIncoterms.Text + "', CostCenter = '" + txtCostCenter.Text + "', [Budget Controller] = '" + txtBudgetController.Text + "', [Payer AccountNo] = '" + txtPayerAccountNo.Text + "', CompanyName = '" + txtCompanyName.Text + "', Country = '" + txtCountry.Text + "',Address = '" + txtAddress.Text + "', City = '" + txtCity.Text + "', PostalCode = '" + txtPostalCode.Text + "', [Contact Person] = '" + txtContactPerson.Text + "', [Contact Number] = '" + txtContactNumber.Text + "', [CompanyName 3rdParty] = '" + txtCompanyName3rd.Text + "', [Country 3rdParty] = '" + txtCountry3rd.Text + "', [Address 3rdParty] = '" + txtAddress3rd.Text + "', [City 3rdParty] = '" + txtCity3rd.Text + "', [PostalCode 3rdParty] = '" + txtPostalCode3rd.Text + "', [ContactPerson 3rdParty] = '" + txtContactPerson3rd.Text + "', [ContactNumber 3rdParty] = '" + txtContactNumber3rd.Text + "', [CompanyName Invoice] = '" + txtCompanyNameInvoice.Text + "', [Address Invoice] = '" + txtAddressInvoice.Text + "', [ContactNumber Invoice] = '" + txtContactNumberInvoice.Text + "', [ContactPerson Invoice] = '" + txtContactPersonInvoice.Text + "', [For Evaluation] = '" + txtForEvaluation.Text + "', [Special Instructions] = '" + txtSpecialInstruction.Text + "', [Contains Dangerous] = '" + txtYesorNo.Text + "', [Remarks] = '" + txtFullDescription.Text + "', [Requestor Email] = '" + txtRequestorEmailAddress.Text + "', [LocalNumber] = '" + txtLocalNumber.Text + "', [Total Amount] = '" + txtTotalAmount.Text + "', [TotalQtyPcs] = '" + txtTotalQty.Text + "', [TotalNo.OfBox] = '" + txtTotalNoofBox.Text + "', [TotalWeight] = '" + txtTotalWeight.Text + "', [TotalVolume/m3] = '" + txtTotalVolumem3.Text + "' where TransacNum = '" + txtTransacNum.Text + "' and Section = '" + BPS_LOGIN.SECTION + "' ";
                CRUD.CUD(edit_cargo_masterlist);              
                MessageBox.Show("Successfully, Generating file..", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lblDpcumentviewingpage.Text = "CARGO VIEWING PAGE:";

                panel4.BackColor = Color.Silver;
                panel5.BackColor = Color.Silver;

                btnSave.Visible = false;
                //btnEdit.Visible = true;

                txtShipment.ReadOnly = true;
                txtChargeTo.ReadOnly = true;
                txtIncoterms.ReadOnly = true;
                txtCostCenter.ReadOnly = true;
                txtBudgetController.ReadOnly = true;
                txtPayerAccountNo.ReadOnly = true;
                txtContactPerson.ReadOnly = true;
                txtCompanyName.ReadOnly = true;
                txtCountry.ReadOnly = true;
                txtAddress.ReadOnly = true;
                txtCity.ReadOnly = true;
                txtPostalCode.ReadOnly = true;
                txtContactNumber.ReadOnly = true;
                txtContactPerson3rd.ReadOnly = true;
                txtCompanyName3rd.ReadOnly = true;
                txtCountry3rd.ReadOnly = true;
                txtAddress3rd.ReadOnly = true;
                txtCity3rd.ReadOnly = true;
                txtPostalCode3rd.ReadOnly = true;
                txtContactNumber3rd.ReadOnly = true;
                txtFullDescription.ReadOnly = true;
                txtTypeofInvoice.ReadOnly = true;
                txtCompanyNameInvoice.ReadOnly = true;
                txtAddressInvoice.ReadOnly = true;
                txtContactNumberInvoice.ReadOnly = true;
                txtContactPersonInvoice.ReadOnly = true;
                txtForEvaluation.ReadOnly = true;
                txtSpecialInstruction.ReadOnly = true;
                txtYesorNo.ReadOnly = true;
                txtRequestorEmailAddress.ReadOnly = true;
                txtLocalNumber.ReadOnly = true;
                attachment_document_label();
                attachment_document();
                MessageBox.Show("Successfully Updated.", "Notification.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //FRM_REQUESTNOTIF_CARGO._instance.load_tbl_masterlist_request_docu();
                FRM_UPDATE_CARGOREQUEST._instance.refresh_modules();                           
        }

        string ollink;
        string ollink_2;              
        Microsoft.Office.Interop.Excel._Worksheet oSheet1;       

        private void attachment_document()
        {
            string countofitems;
            string Validation = "select count(*) as result from [dbo].[Tbl_Masterlist_ItemDescription] where [Section] = '" + txtSection.Text + "' and [TransacNum] = '"+txtTransacNum.Text+"'";
            CRUD.RETRIEVESINGLE(Validation);
            countofitems = CRUD.dt.Rows[0]["result"].ToString();
            if (Convert.ToInt32(countofitems) >= 31)

            {
                // copyAlltoClipboardsss(); // - DTG PASTE
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;

                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo_31to80 - Copy.xlsx");
             
                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
                oSheet1 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
               
                string select_itemdesc = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where [TransacNum] = '" + txtTransacNum.Text + "' and BudgetController = '" + txtBudgetController.Text + "' AND Section = '" + txtSection.Text + "'";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_itemdesc);
                string country_origin = CRUD.dt.Rows[0]["Country of Origin"].ToString();
                string description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                string select_masterlist = "SELECT * FROM [dbo].[Tbl_Masterlist_Request_Cargo] where [TransacNum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVESINGLE(select_masterlist);
                string dateReceived = Convert.ToDateTime(CRUD.dt.Rows[0]["Date Received"]).ToString("dd-MMM-yy");

                oSheet1.Cells[3, 6] = txtTransacNum.Text;// 2nd Floor 
                oSheet1.Cells[3, 7] = dateReceived;
                oSheet1.Cells[9, 2] = txtCompanyName.Text;
                oSheet1.Cells[10, 2] = txtAddress.Text;
                oSheet1.Cells[11, 2] = txtCity.Text;
                oSheet1.Cells[12, 2] = txtCountry.Text;
                oSheet1.Cells[5, 6] = txtTypeofInvoice.Text;
                oSheet1.Cells[13, 2] = "Contact no:" + "  " + txtContactNumber.Text;
                oSheet1.Cells[14, 2] = "Attention to:" + "  " + txtContactPerson.Text;
                oSheet1.Cells[24, 1] = txtShipment.Text;
                if (txtShipment.Text == "Courier via DHL")
                {
                    oSheet1.Cells[30, 1] = "DHL";
                    oSheet1.Cells[30, 6] = "DHL";
                }
                else if (txtShipment.Text == "Courier via Fed Ex")
                {
                    oSheet1.Cells[30, 1] = "Fed Ex";
                    oSheet1.Cells[30, 6] = "Fed Ex";
                }
                else if (txtShipment.Text == "Domestic via OCS")
                {
                    oSheet1.Cells[30, 1] = "OCS";
                    oSheet1.Cells[30, 6] = "OCS";
                }
                else if (txtShipment.Text == "Sea Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 6] = "-";
                }
                else if (txtShipment.Text == "Air Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 6] = "-";
                }
                oSheet1.Cells[27, 3] = txtCountry.Text;

                for (int i = 0; dtg_fortransfer_toexcel.RowCount > i; i++)
                {
                    oSheet1.Cells[35 + i, 2] = dtg_fortransfer_toexcel.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet1.Cells[35 + i, 3] = dtg_fortransfer_toexcel.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet1.Cells[35 + i, 5] = dtg_fortransfer_toexcel.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet1.Cells[35 + i, 6] = dtg_fortransfer_toexcel.Rows[i].Cells["UOM"].Value.ToString();
                    oSheet1.Cells[35 + i, 7] = dtg_fortransfer_toexcel.Rows[i].Cells["Unit Value"].Value.ToString();
                    
                }

                oSheet1.Cells[122, 1] = txtIncoterms.Text;
                oSheet1.Cells[115, 8] = "$" + txtTotalAmount.Text;
                oSheet1.Cells[115, 5] = txtTotalQty.Text;
                oSheet1.Cells[121, 3] = country_origin;
                oSheet1.Cells[123, 1] = txtFullDescription.Text;

                // Set the page setup to A4
                oSheet1.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

                oSheet2.Cells[3, 7] = txtTransacNum.Text;// 2nd Floor 
                oSheet2.Cells[3, 8] = dateReceived;
                oSheet2.Cells[9, 2] = txtCompanyName.Text;
                oSheet2.Cells[10, 2] = txtAddress.Text;
                oSheet2.Cells[11, 2] = txtCity.Text;
                oSheet2.Cells[12, 2] = txtCountry.Text;
                oSheet2.Cells[5, 7] = txtTypeofInvoice.Text;
                oSheet2.Cells[13, 2] = "Contact no:" + "  " + txtContactNumber.Text;
                oSheet2.Cells[14, 2] = "Attention to:" + "  " + txtContactPerson.Text;
                oSheet2.Cells[24, 1] = txtShipment.Text;
                if (txtShipment.Text == "Courier via DHL")
                {
                    oSheet2.Cells[30, 1] = "DHL";
                    oSheet2.Cells[30, 7] = "DHL";
                }
                else if (txtShipment.Text == "Courier via Fed Ex")
                {
                    oSheet2.Cells[30, 1] = "Fed Ex";
                    oSheet2.Cells[30, 7] = "Fed Ex";
                }
                else if (txtShipment.Text == "Domestic via OCS")
                {
                    oSheet2.Cells[30, 1] = "OCS";
                    oSheet2.Cells[30, 7] = "OCS";
                }
                else if (txtShipment.Text == "Sea Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 7] = "-";
                }
                else if (txtShipment.Text == "Air Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 7] = "-";
                }

                oSheet2.Cells[27, 3] = txtCountry.Text;
                oSheet2.Cells[35, 8] = txtTotalWeight.Text;

                for (int i = 0; dtg_fortransferPL.RowCount > i; i++)
                {
                    oSheet2.Cells[35 + i, 2] = dtg_fortransferPL.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet2.Cells[35 + i, 3] = dtg_fortransferPL.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet2.Cells[35 + i, 6] = dtg_fortransferPL.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet2.Cells[35 + i, 7] = dtg_fortransferPL.Rows[i].Cells["UOM"].Value.ToString();
                }


                for (int i = 0; dtg_fortransferCargodetails.RowCount > i; i++)
                {
                    oSheet2.Cells[118 + i, 2] = dtg_fortransferCargodetails.Rows[i].Cells["No. of Packages"].Value.ToString();
                    oSheet2.Cells[118 + i, 3] = dtg_fortransferCargodetails.Rows[i].Cells["Length"].Value.ToString();
                    oSheet2.Cells[118 + i, 4] = dtg_fortransferCargodetails.Rows[i].Cells["Width"].Value.ToString();
                    oSheet2.Cells[118 + i, 5] = dtg_fortransferCargodetails.Rows[i].Cells["Height"].Value.ToString();
                }

                oSheet2.Cells[117, 9] = txtTotalQty.Text;
                oSheet2.Cells[118, 9] = txtTotalWeight.Text;
                oSheet2.Cells[119, 9] = txtTotalNoofBox.Text;
                oSheet2.Cells[120, 9] = txtTotalVolumem3.Text;
                oSheet2.Cells[130, 1] = txtIncoterms.Text;
                oSheet2.Cells[129, 3] = country_origin;
                oSheet2.Cells[131, 1] = txtFullDescription.Text;

                // Set the page setup to A4
                oSheet2.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
             

                oXL.Visible = true;
                oXL.UserControl = true;   

                ollink = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\";


                System.IO.Directory.CreateDirectory(ollink);
                //ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
                ollink = ollink + description + "_" + txtTransacNum.Text + "";

                string pdfPath = Path.Combine(ollink + ".pdf");
                string excelPath = Path.Combine(ollink + ".xlsx");

                // Delete old files if they exist
                if (File.Exists(pdfPath)) File.Delete(pdfPath);
                if (File.Exists(excelPath)) File.Delete(excelPath);


                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\17_Installer\ORS\ORS Template\Cargo Request\" + description + "_" + txtTransacNum.Text + ".pdf");

                ollink_2 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + txtTransacNum.Text + ".pdf";

                string fileName1 = "" + ollink_2 + "";
                string filename = Path.GetFileName(fileName1);


                //string cargo_request = "Insert into Tbl_Cargo_Label_InvoicePacking (Transnum,Cargo_Filelink,Requestor,Date_Requested)values('" + txtTransacNum.Text + "','" + ollink + Path.GetExtension(fileName1) + "','" + txtBudgetController.Text + "', '" + DateTime.Now.ToString() + "')";
                //CRUD.CUD(cargo_request);

                oSheet2.SaveAs(ollink);
                oWB.Close();
                oXL.Quit();

            
            }
            else
            {
                // copyAlltoClipboardsss(); // - DTG PASTE
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;

                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\ORS_Template_30.xlsx");

               
                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
                oSheet1 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
           

                string select_itemdesc = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where BudgetController = '" + txtBudgetController.Text + "' AND Section = '" + txtSection.Text + "' and [TransacNum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVESINGLE(select_itemdesc);
                string country_origin = CRUD.dt.Rows[0]["Country of Origin"].ToString();
                string description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                string select_masterlist = "SELECT * FROM [dbo].[Tbl_Masterlist_Request_Cargo] where [TransacNum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVESINGLE(select_masterlist);
                string dateReceived = Convert.ToDateTime(CRUD.dt.Rows[0]["Date Received"]).ToString("dd-MMM-yy");
              
                oSheet2.Cells[3, 6] = txtTransacNum.Text;// 2nd Floor 
                oSheet2.Cells[3, 7] = dateReceived;
                oSheet2.Cells[9, 2] = txtCompanyName.Text;
                oSheet2.Cells[10, 2] = txtAddress.Text;
                oSheet2.Cells[11, 2] = txtCity.Text;
                oSheet2.Cells[12, 2] = txtCountry.Text;
                oSheet2.Cells[5, 6] = txtTypeofInvoice.Text;
                oSheet2.Cells[13, 2] = "Contact no:" + "  " + txtContactNumber.Text;
                oSheet2.Cells[14, 2] = "Attention to:" + "  " + txtContactPerson.Text;
                oSheet2.Cells[24, 1] = txtShipment.Text;
                if (txtShipment.Text == "Courier via DHL")
                {
                    oSheet2.Cells[30, 1] = "DHL";
                    oSheet2.Cells[30, 6] = "DHL";
                }
                else if (txtShipment.Text == "Courier via Fed Ex")
                {
                    oSheet2.Cells[30, 1] = "Fed Ex";
                    oSheet2.Cells[30, 6] = "Fed Ex";
                }
                else if (txtShipment.Text == "Domestic via OCS")
                {
                    oSheet2.Cells[30, 1] = "OCS";
                    oSheet2.Cells[30, 6] = "OCS";
                }
                else if (txtShipment.Text == "Sea Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 6] = "-";
                }
                else if (txtShipment.Text == "Air Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 6] = "-";
                }
                oSheet2.Cells[27, 3] = txtCountry.Text;
                oSheet2.Cells[72, 1] = txtIncoterms.Text;
                oSheet2.Cells[65, 8] = "$" + txtTotalAmount.Text;
                oSheet2.Cells[65, 5] = txtTotalQty.Text;
                oSheet2.Cells[71, 3] = country_origin;
                oSheet2.Cells[73, 1] = txtFullDescription.Text;

                oSheet1.Cells[3, 7] = txtTransacNum.Text;//2nd Floor 
                oSheet1.Cells[3, 8] = dateReceived;
                oSheet1.Cells[9, 2] = txtCompanyName.Text;
                oSheet1.Cells[10, 2] = txtAddress.Text;
                oSheet1.Cells[11, 2] = txtCity.Text;
                oSheet1.Cells[12, 2] = txtCountry.Text;
                oSheet1.Cells[5, 7] = txtTypeofInvoice.Text;
                oSheet1.Cells[13, 2] = "Contact no:" + "  " + txtContactNumber.Text;
                oSheet1.Cells[14, 2] = "Attention to:" + "  " + txtContactPerson.Text;
                oSheet1.Cells[24, 1] = txtShipment.Text;

                if (txtShipment.Text == "Courier via DHL")
                {
                    oSheet1.Cells[30, 1] = "DHL";
                    oSheet1.Cells[30, 7] = "DHL";
                }
                else if (txtShipment.Text == "Courier via Fed Ex")
                {
                    oSheet1.Cells[30, 1] = "Fed Ex";
                    oSheet1.Cells[30, 7] = "Fed Ex";
                }
                else if (txtShipment.Text == "Domestic via OCS")
                {
                    oSheet1.Cells[30, 1] = "OCS";
                    oSheet1.Cells[30, 7] = "OCS";
                }
                else if (txtShipment.Text == "Sea Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 7] = "-";
                }
                else if (txtShipment.Text == "Air Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 7] = "-";
                }

                oSheet1.Cells[27, 3] = txtCountry.Text;
                oSheet1.Cells[35, 8] = txtTotalWeight.Text;
                oSheet1.Cells[69, 9] = txtTotalQty.Text;
                oSheet1.Cells[70, 9] = txtTotalWeight.Text;
                oSheet1.Cells[71, 9] = txtTotalNoofBox.Text;
                oSheet1.Cells[72, 9] = txtTotalVolumem3.Text;
                oSheet1.Cells[82, 1] = txtIncoterms.Text;
                oSheet1.Cells[81, 3] = country_origin;
                //oSheet1.Cells[83, 1] = txtFullDescription.Text;


                for (int i = 0; dtg_fortransfer_toexcel.RowCount > i; i++)
                {
                    oSheet2.Cells[35 + i, 2] = dtg_fortransfer_toexcel.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet2.Cells[35 + i, 3] = dtg_fortransfer_toexcel.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet2.Cells[35 + i, 5] = dtg_fortransfer_toexcel.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet2.Cells[35 + i, 6] = dtg_fortransfer_toexcel.Rows[i].Cells["UOM"].Value.ToString();
                    oSheet2.Cells[35 + i, 7] = dtg_fortransfer_toexcel.Rows[i].Cells["Unit Value"].Value.ToString();
                    oSheet2.Cells[35 + i, 8] = dtg_fortransfer_toexcel.Rows[i].Cells["Total Amount"].Value.ToString();
                }

                for (int i = 0; dtg_fortransferPL.RowCount > i; i++)
                {
                    oSheet1.Cells[35 + i, 2] = dtg_fortransferPL.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet1.Cells[35 + i, 3] = dtg_fortransferPL.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet1.Cells[35 + i, 6] = dtg_fortransferPL.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet1.Cells[35 + i, 7] = dtg_fortransferPL.Rows[i].Cells["UOM"].Value.ToString();
                }

                //for (int i = 0; dtg_fortransferCargodetails.RowCount > i; i++)
                //{
                //    oSheet1.Cells[68 + i, 2] = dtg_fortransferCargodetails.Rows[i].Cells["No. of Packages"].Value.ToString();
                //    oSheet1.Cells[68 + i, 3] = dtg_fortransferCargodetails.Rows[i].Cells["Length"].Value.ToString();
                //    oSheet1.Cells[68 + i, 4] = dtg_fortransferCargodetails.Rows[i].Cells["Width"].Value.ToString();
                //    oSheet1.Cells[68 + i, 5] = dtg_fortransferCargodetails.Rows[i].Cells["Height"].Value.ToString();
                //}
                //when it reach 7 items it will stop inserting data
                for (int i = 0; i < dtg_fortransferCargodetails.RowCount && i < 7; i++)
                {
                    oSheet1.Cells[68 + i, 2] = dtg_fortransferCargodetails.Rows[i].Cells["No. of Packages"].Value.ToString();
                    oSheet1.Cells[68 + i, 3] = dtg_fortransferCargodetails.Rows[i].Cells["Length"].Value.ToString();
                    oSheet1.Cells[68 + i, 4] = dtg_fortransferCargodetails.Rows[i].Cells["Width"].Value.ToString();
                    oSheet1.Cells[68 + i, 5] = dtg_fortransferCargodetails.Rows[i].Cells["Height"].Value.ToString();
                }



                // Set the page setup to A4
                oSheet1.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
                // Set the page setup to A4
                oSheet2.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

                oXL.Visible = true;
                oXL.UserControl = true;

                ollink = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\";
                System.IO.Directory.CreateDirectory(ollink);
                //ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
                ollink = ollink + description + "_" + txtTransacNum.Text + "";
                string pdfPath = Path.Combine(ollink + ".pdf");
                string excelPath = Path.Combine(ollink + ".xlsx");

                // Delete old files if they exist
                if (File.Exists(pdfPath)) File.Delete(pdfPath);
                if (File.Exists(excelPath)) File.Delete(excelPath);

                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + txtTransacNum.Text + ".pdf");

                ollink_2 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + txtTransacNum.Text + ".pdf";

                string fileName1 = "" + ollink_2 + "";
                string filename = Path.GetFileName(fileName1);

                //string cargo_request = "Insert into Tbl_Cargo_Label_InvoicePacking (Transnum,Cargo_Filelink,Requestor,Date_Requested)values('" + txtTransacNum.Text + "','" + ollink + Path.GetExtension(fileName1) + "','" + txtBudgetController.Text + "', '" + DateTime.Now.ToString() + "')";
                //CRUD.CUD(cargo_request);

                oSheet2.SaveAs(ollink);
                oWB.Close();
                oXL.Quit();
            }
        }

        private void itemdescription_computations()
        {
            
        }


        string ollink_1;
        string ollink_;
        Microsoft.Office.Interop.Excel.Application oXL_;
        Microsoft.Office.Interop.Excel._Workbook oWB_;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1_;
        private void attachment_document_label()
        {
            string basePath = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\";
            string fileNameWithoutExtension = "Cargo_Label_" + txtTransacNum.Text;
            string excelPath = Path.Combine(basePath, fileNameWithoutExtension + ".xlsx");
            string pdfPath = Path.Combine(basePath, fileNameWithoutExtension + ".pdf");

            // Ensure directory exists
            System.IO.Directory.CreateDirectory(basePath);

            // Delete existing files if they exist
            if (File.Exists(excelPath))
            {
                File.Delete(excelPath);
            }

            if (File.Exists(pdfPath))
            {
                File.Delete(pdfPath);
            }

            oXL_ = new Microsoft.Office.Interop.Excel.Application();
            oXL_.Visible = false;

            oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo_Label.xlsx");
            oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

            oSheet1_.Cells[1, 10] = txtPackageType.Text;
            oSheet1_.Cells[12, 2] = txtCompanyName.Text;
            oSheet1_.Cells[13, 2] = txtAddress.Text;
            oSheet1_.Cells[14, 2] = txtCity.Text;
            oSheet1_.Cells[15, 2] = txtCountry.Text;
            oSheet1_.Cells[17, 2] = txtContactPerson.Text;
            oSheet1_.Cells[18, 2] = txtContactNumber.Text;
            oSheet1_.Cells[20, 2] = txtSection.Text;
            oSheet1_.Cells[1, 7] = txtTotalNoofBox.Text;
            oSheet1_.Cells[1, 9] = txtTotalNoofBox.Text;

            for (int i = 0; i < dtg_itemdescription.RowCount; i++)
            {
                oSheet1_.Cells[2 + i, 2] = dtg_itemdescription.Rows[i].Cells["Description of Goods"].Value?.ToString();
            }

            oSheet1_.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

            // Export to PDF
            oWB_.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, pdfPath);

            // Save new Excel file
            oSheet1_.SaveAs(excelPath);

            // Record to DB
            string insertQuery = "INSERT INTO Tbl_Cargo_Label (Transnum, Cargo_Fileno, Requestor, Date_Requested) " +
                                 "VALUES (@Transnum, @CargoFileno, @Requestor, @DateRequested)";
            using (SqlConnection conn = new SqlConnection(connection.conString))
            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@Transnum", txtTransacNum.Text);
                cmd.Parameters.AddWithValue("@CargoFileno", excelPath);
                cmd.Parameters.AddWithValue("@Requestor", txtBudgetController.Text);
                cmd.Parameters.AddWithValue("@DateRequested", DateTime.Now);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            // Cleanup
            oWB_.Close(false);
            oXL_.Quit();
        }



        public void load_result_cargodetails_computations()
        {            
            string cargo_sectionspvapproval = "Update [dbo].[Tbl_Cargo_SectionSpvApproval] set [TotalNo.OfBox] = '" + FRM_UPDATE_CARGODETAILS.update_totalpackages + "' , [TotalWeight] = '" + FRM_UPDATE_CARGODETAILS.update_totalgrossweight + "', [TotalVolume/m3] = '" + FRM_UPDATE_CARGODETAILS.update_totalvolumem3 + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_sectionspvapproval);

            string cargo_masterlist = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [TotalNo.OfBox] = '" + FRM_UPDATE_CARGODETAILS.update_totalpackages + "' , [TotalWeight] = '" + FRM_UPDATE_CARGODETAILS.update_totalgrossweight + "', [TotalVolume/m3] = '" + FRM_UPDATE_CARGODETAILS.update_totalvolumem3 + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_masterlist);

            txtTotalNoofBox.Text = FRM_UPDATE_CARGODETAILS.update_totalpackages;
            txtTotalVolumem3.Text = FRM_UPDATE_CARGODETAILS.update_totalvolumem3;
            txtTotalWeight.Text = FRM_UPDATE_CARGODETAILS.update_totalgrossweight;

            select_cargodetails();
            FRM_REQUESTNOTIF_CARGO._instance.load_tbl_masterlist_request_docu();
        }

        public static string Update_Sales_Order;
        public static string Update_Part_Code;
        public static string Update_Description_of_Goods;
        public static string Update_Quantity;
        public static string Update_UOM;
        public static string Update_Unit_Value;
        public static string Update_Currency;
        public static string Update_Country_Origin;

        public static string Update_Sales_Order2;
        public static string Update_Part_Code2;
        public static string Update_Description_of_Goods2;
        public static string Update_Quantity2;
        public static string Update_UOM2;
        public static string Update_Unit_Value2;
        public static string Update_Currency2;
        public static string Update_Country_Origin2;
        private void dtg_itemdescription_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (identification_validation == FRM_REQUESTNOTIF_CARGO.CIdentification)
            {
                if (e.ColumnIndex == 14)
                {
                    try
                    {
                        if (panel5.BackColor == Color.Silver)
                        {

                        }
                        else
                        {
                            Update_Sales_Order = dtg_itemdescription.Rows[e.RowIndex].Cells["Sales Order"].Value.ToString();
                            Update_Part_Code = dtg_itemdescription.Rows[e.RowIndex].Cells["Part Code"].Value.ToString();
                            Update_Description_of_Goods = dtg_itemdescription.Rows[e.RowIndex].Cells["Description of Goods"].Value.ToString();
                            Update_Quantity = dtg_itemdescription.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                            Update_UOM = dtg_itemdescription.Rows[e.RowIndex].Cells["UOM"].Value.ToString();
                            Update_Unit_Value = dtg_itemdescription.Rows[e.RowIndex].Cells["Unit Value"].Value.ToString();
                            Update_Currency = dtg_itemdescription.Rows[e.RowIndex].Cells["Currency"].Value.ToString();
                            Update_Country_Origin = dtg_itemdescription.Rows[e.RowIndex].Cells["Country of Origin"].Value.ToString();
                            FRM_UPDATE_ITEMDESC a = new FRM_UPDATE_ITEMDESC();
                            a.ShowDialog();
                        }
                    }
                    catch
                    {

                    }
                }
            }
            else if(identification_validation == FRM_LOA_APPLICATION_NOTIF.FIdentification)
            {
                if (e.ColumnIndex == 14)
                {
                    try
                    {
                        if (panel5.BackColor == Color.Silver)
                        {

                        }
                        else
                        {
                            Update_Sales_Order2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Sales Order"].Value.ToString();
                            Update_Part_Code2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Part Code"].Value.ToString();
                            Update_Description_of_Goods2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Description of Goods"].Value.ToString();
                            Update_Quantity2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                            Update_UOM2 = dtg_itemdescription.Rows[e.RowIndex].Cells["UOM"].Value.ToString();
                            Update_Unit_Value2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Unit Value"].Value.ToString();
                            Update_Currency2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Currency"].Value.ToString();
                            Update_Country_Origin2 = dtg_itemdescription.Rows[e.RowIndex].Cells["Country of Origin"].Value.ToString();
                            FRM_UPDATE_LOAITEMDESC a = new FRM_UPDATE_LOAITEMDESC();
                            a.ShowDialog();
                        }
                    }
                    catch
                    {

                    }
                }
            }

           
        }

        public void load_result_itemdescription_computations()
        {
            string cargo_sectionspvapproval = "Update [dbo].[Tbl_Cargo_SectionSpvApproval] set [TotalQtyPcs] = '" + FRM_UPDATE_ITEMDESC.Itemdesc_Qty + "' , [Total Amount] = '" + FRM_UPDATE_ITEMDESC.Itemdesc_TotalAmount + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_sectionspvapproval);

            string cargo_masterlist = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [TotalQtyPcs] = '" + FRM_UPDATE_ITEMDESC.Itemdesc_Qty + "' , [Total Amount] = '" + FRM_UPDATE_ITEMDESC.Itemdesc_TotalAmount + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_masterlist);

            txtTotalQty.Text = FRM_UPDATE_ITEMDESC.Itemdesc_Qty;
            txtTotalAmount.Text = FRM_UPDATE_ITEMDESC.Itemdesc_TotalAmount;
           
            select_itemdescription();
            FRM_REQUESTNOTIF_CARGO._instance.load_tbl_masterlist_request_docu();
        }

        public void load_result_cargodetails_computations_loa()
        {
            string cargo_forloaapp = "Update [dbo].[Tbl_Cargo_ForLoaApplication] set [TotalNo.OfBox] = '" + FRM_UPDATE_LOACARGODETAILS.update_totalpackages2 + "' , [TotalWeight] = '" + FRM_UPDATE_LOACARGODETAILS.update_totalgrossweight2 + "', [TotalVolume/m3] = '" + FRM_UPDATE_LOACARGODETAILS.update_totalvolumem32 + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_forloaapp);

            string cargo_masterlist = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [TotalNo.OfBox] = '" + FRM_UPDATE_LOACARGODETAILS.update_totalpackages2 + "' , [TotalWeight] = '" + FRM_UPDATE_LOACARGODETAILS.update_totalgrossweight2 + "', [TotalVolume/m3] = '" + FRM_UPDATE_LOACARGODETAILS.update_totalvolumem32 + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_masterlist);

            txtTotalNoofBox.Text = FRM_UPDATE_LOACARGODETAILS.update_totalpackages2;
            txtTotalVolumem3.Text = FRM_UPDATE_LOACARGODETAILS.update_totalvolumem32;
            txtTotalWeight.Text = FRM_UPDATE_LOACARGODETAILS.update_totalgrossweight2;

            select_cargodetails_LOA();
            FRM_LOA_APPLICATION_NOTIF._instance.load_tbl_masterlist_cargo_loaapp();
        }

        public void load_result_itemdescription_computations_loa()
        {
            string cargo_sectionspvapproval = "Update [dbo].[Tbl_Cargo_ForLoaApplication] set [TotalQtyPcs] = '" + FRM_UPDATE_LOAITEMDESC.Itemdesc_Qty2 + "' , [Total Amount] = '" + FRM_UPDATE_LOAITEMDESC.Itemdesc_TotalAmount2 + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_sectionspvapproval);

            string cargo_masterlist = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [TotalQtyPcs] = '" + FRM_UPDATE_LOAITEMDESC.Itemdesc_Qty2 + "' , [Total Amount] = '" + FRM_UPDATE_LOAITEMDESC.Itemdesc_TotalAmount2 + "' where TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.CUD(cargo_masterlist);

            txtTotalQty.Text = FRM_UPDATE_LOAITEMDESC.Itemdesc_Qty2;
            txtTotalAmount.Text = FRM_UPDATE_LOAITEMDESC.Itemdesc_TotalAmount2;

            select_itemdescription_LOA();
            FRM_LOA_APPLICATION_NOTIF._instance.load_tbl_masterlist_cargo_loaapp();
        }
        public static string transanum_to_uploadloa = "";
        public static string name_to_uploadloa = "";
        public static string requestoremail = "";
        private void btnUploadLoa_Click(object sender, EventArgs e)
        {
            transanum_to_uploadloa = txtTransacNum.Text;
            name_to_uploadloa = BPS_LOGIN.FullName;
            requestoremail = txtRequestorEmailAddress.Text;
            FRM_UPLOAD_LOA a = new FRM_UPLOAD_LOA();
            a.ShowDialog();
        }

        public static string transanum_to_viewloa = "";
        public static string pezaincharge_to_viewloa = "";
        private void btnViewLoa_Click(object sender, EventArgs e)
        {
            pezaincharge_to_viewloa = txtBudgetController.Text;
            transanum_to_viewloa = txtTransacNum.Text;
            FRM_VIEWING_OF_LOA a = new FRM_VIEWING_OF_LOA();
            FRM_VIEWING_OF_LOA._instance.sectionspv_loa_viewing();
            a.ShowDialog();
        }

        private void FRM_UPDATE_CARGOREQUEST_Load(object sender, EventArgs e)
        {
            select_reason_of_urgency();
        }

        public void select_reason_of_urgency()
        {
            bool hide_button = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_Urgent_Reason] where [TransacNum] = '" + txtTransacNum.Text + "'";
            hide_button = CRUD.RETRIEVESINGLE(Validation);
            if (hide_button == true)
            {
                btnUrgent.Visible = true;
            }
            else
            {

            }
        }


        private void check_loa_app()
        {
            bool btn_viewloa = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_LOA_Application where Transnum = '" + txtTransacNum.Text + "'";
            btn_viewloa = CRUD.RETRIEVESINGLE(Validation);
            if (btn_viewloa == true)
            {
                btnViewLoa.Visible = true;
            }
            else
            {
                btnViewLoa.Visible = false;
            }
        }
        public static string Transactionno1;
        public static string BudgetController1;
        public static string TotalNoOfBoxQty;

        private void btnViewlabel_Click(object sender, EventArgs e)
        {
            TotalNoOfBoxQty = txtTotalNoofBox.Text;
            Transactionno1 = txtTransacNum.Text;
            BudgetController1 = txtBudgetController.Text;

            FRM_VIEWING_OF_FILE_CARGO a = new FRM_VIEWING_OF_FILE_CARGO();
            FRM_VIEWING_OF_FILE_CARGO._instance.finished_FINISHED_REQUEST_Cargo();
            a.ShowDialog();
        }

        public static string Transactionno2;
        public static string BudgetController2;
        public static string Section2;
        public static string totalqty;

        private void btnViewInvoicePacking_Click(object sender, EventArgs e)
        {
            Section2 = txtSection.Text;
            Transactionno1 = txtTransacNum.Text;
            BudgetController1 = txtBudgetController.Text;
            totalqty = txtTotalQty.Text;

            FRM_VIEWING_OF_CARGOPDF a = new FRM_VIEWING_OF_CARGOPDF();
            FRM_VIEWING_OF_CARGOPDF._instance.finished_FINISHED_REQUEST_Cargo_file();
            a.ShowDialog();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            update_tbltrans_forpickup_cargo();
        }

        private void update_tbltrans_forpickup_cargo()
        {
            DialogResult dialogResult = MessageBox.Show("Confirmation: Are item/s already in WH? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                string update_status_forpickup = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'FOR PICK UP' WHERE [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "'";
                BPS_LOGIN.CUD_Approval_Insert(update_status_forpickup);
                FRM_ENDORSETOWH_CARGO._instance.select_endorsetowh_cargo();
                CHILDFRM_ENDORSETOWH_CATEGORY._instance.countall_tbl_masterlist_endorsetowh();
                endorse_to_wh();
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

        private void endorse_to_wh()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] CARGO REQUEST FOR PICK UP</h2>");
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
            builder.Append("Shipment No: <b><font color=blue>" + txtTransacNum.Text + "</font></b>  is pending For Pick Up. <br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + txtBudgetController.Text + " " + "(" + BPS_LOGIN.SECTION + "," + txtLocalNumber.Text + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM [dbo].[Tbl_Masterlist_ItemDescription] where BudgetController = '" + txtBudgetController.Text + "' AND Section = '" + txtSection.Text + "' AND [TransacNum] = '" + txtTransacNum.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc = CRUD.dt.Rows[0]["Description of Goods"].ToString();
            //foreach (DataRow rows in CRUD.dt.Rows)
            //{
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + txtTotalNoofBox.Text + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";

            mailBody += "</tr>";
            //}
            mailBody += "</table>";

            builder.Append("" + mailBody);
            builder.Append("<br>");
            builder.Append("<br>");          
            builder.Append("<br>");
            builder.Append("<br>Thank you.<br>");
            builder.Append("Best Regards.<br>");
            builder.Append("<br><b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b><br></font>");
            builder.Append("<br>History :<br>");
            builder.Append("" + txtBudgetController.Text + " submitted Cargo Request For Pick Up on " + DateTime.Now.ToString() + "<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

            innerStringx = builder.ToString();

            string selectRecipientTo = "SELECT DISTINCT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailtosx = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_tox = String.Join(", ", emailtosx.ToArray());


            SENDEMAIL_URGENT2(tempModel_tox, "", "[BIPH_ORS]  - Cargo Request For Pick Up Notification");
        }

        void SENDEMAIL_URGENT2(string WhoToEmail2, string CC_to2, string subject2)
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
                    mail.CC.Add(txtRequestorEmailAddress.Text);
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
            VERIFICATION_FORPICKUP._instance.transnum_cargo();
            a.ShowDialog();
        }

        public void cargo_close_me()
        {
            this.Close();
        }

        public static string transanum_to_uploadbilling = "";
        public static string uploadingbilling_incharge = "";
        public static string uploadingbilling_section = "";
        private void btnUploadBilling_Click(object sender, EventArgs e)
        {
            transanum_to_uploadbilling = txtTransacNum.Text;
            uploadingbilling_incharge = txtBudgetController.Text;
            uploadingbilling_section = BPS_LOGIN.SECTION;

            FRM_UPLOAD_BILLINGDETAILS a = new FRM_UPLOAD_BILLINGDETAILS();
            FRM_UPLOAD_BILLINGDETAILS._instance.cargo_billing_details();
            a.ShowDialog();
        }

        public static string transanum_to_uploadforcostapp = "";
        public static string uploadforcostapp_incharge = "";
        private void btnUploadCostApplication_Click(object sender, EventArgs e)
        {
            transanum_to_uploadforcostapp = txtTransacNum.Text;
            uploadforcostapp_incharge = txtBudgetController.Text;

            FRM_UPLOAD_FORCOST_APP_CARGO a = new FRM_UPLOAD_FORCOST_APP_CARGO();
            FRM_UPLOAD_FORCOST_APP_CARGO._instance.cargo_forcostapp_details();
            a.ShowDialog();
        }

        public static string Transactionno_billing_cargo;
        public static string BudgetController_billing_cargo;
        private void btnViewBilling_Click(object sender, EventArgs e)
        {
            Transactionno_billing_cargo = txtTransacNum.Text;
            BudgetController_billing_cargo = txtBudgetController.Text;

            FRM_VIEWING_CARGO_BILLING a = new FRM_VIEWING_CARGO_BILLING();
            FRM_VIEWING_CARGO_BILLING._instance.select_billings();
            a.ShowDialog();
        }

        public static string transanum_to_verifyforcostapp = "";
        public static string verifyforcostapp_incharge = "";
        private void btnVerifyCostApp_Click(object sender, EventArgs e)
        {
            transanum_to_verifyforcostapp = txtTransacNum.Text;
            verifyforcostapp_incharge = txtBudgetController.Text;

            FRM_VIEWING_CARGO_FORCOSTAPP a = new FRM_VIEWING_CARGO_FORCOSTAPP();
            FRM_VIEWING_CARGO_FORCOSTAPP._instance.viewing_of_forcostapp_cargo();
            a.ShowDialog();
        }

        public static string transanum_to_verifyreason = "";
        private void btnUrgent_Click(object sender, EventArgs e)
        {
            transanum_to_verifyreason = txtTransacNum.Text;

            FRM_VIEWING_URGENTREASON a = new FRM_VIEWING_URGENTREASON();
            FRM_VIEWING_URGENTREASON._instance.select_reason_cargo();
            a.ShowDialog();
        }

        public static string TransID;
        string TRN_Transnum;
        private void btnORSPICFILES_Click(object sender, EventArgs e)
        {
            string select_webtransnum = "SELECT * FROM [dbo].[Tbl_Attachment] WHERE [SYSTEM TRANSACTION NUMBER] = '" + txtTransacNum.Text + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_webtransnum);
            TRN_Transnum = BPS_LOGIN.dt.Rows[0]["TRANSACTION NUMBER"].ToString();

            bool bill = false;
            string Validation = string.Empty;
            Validation = "SELECT * FROM [dbo].[Tbl_Temporary_FileAllocation] WHERE [Transnum] = '" + TRN_Transnum + "'";
            bill = CRUD.RETRIEVESINGLE(Validation);
            if (bill == true)
            {
                TransID = TRN_Transnum;
                FRM_VIEWINGOFILES_CARGO a = new FRM_VIEWINGOFILES_CARGO();
                FRM_VIEWINGOFILES_CARGO._instance.select_tbl_tempfileallocation();
                a.ShowDialog();
            }
            else
            {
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
                    FRM_VIEWINGOFILES_CARGO a = new FRM_VIEWINGOFILES_CARGO();
                    FRM_VIEWINGOFILES_CARGO._instance.select_tbl_tempfileallocation();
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
                    FRM_VIEWINGOFILES_CARGO a = new FRM_VIEWINGOFILES_CARGO();
                    FRM_VIEWINGOFILES_CARGO._instance.select_tbl_tempfileallocation();
                    a.ShowDialog();
                }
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
                        string sql = "UPDATE [dbo].[Tbl_ApprovalTRANSACTION] SET [STATUS] = 'CANCELLED',[APPROVER ID] = '99' WHERE [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "'";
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
            if (lblformname.Text == "SPV")
            {          
                CHILDFRM_REQUEST_CATEGORY._instance.click_SPV_button_cargo();
                CHILDFRM_REQUEST_CATEGORY._instance.countall_tbl_masterlist_request_documentscargo();
                this.Close();
            }
            else if (lblformname.Text == "MGR")
            {
                FRM_MGRAPPROVAL_CATEGORY._instance.click_SPV_button_cargo();
                FRM_MGRAPPROVAL_CATEGORY._instance.countall_tbl_masterlist_mgrrequest_documentscargo();
                this.Close();
            }
            else if (lblformname.Text == "ORS PIC")
            {
                FRM_ORSPIC_CATEGORY._instance.click_SPV_button_cargo();
                FRM_ORSPIC_CATEGORY._instance.countall_tbl_masterlist_request_documentscargo();
                this.Close();
            }
            else if (lblformname.Text == "ORS SPV")
            {
                FRM_ORSSPV_CATEGORY._instance.click_SPV_button_cargo();
                FRM_ORSSPV_CATEGORY._instance.countall_tbl_masterlist_request_documentscargo();
                this.Close();
            }
            else if (lblformname.Text == "LOA")
            {
                FRM_MOTHERFORM._instance.click_button_LOA();
                this.Close();
            }
            FRM_MOTHERFORM._instance.Selectallnotiffromrequest();
        }

        private void btnCancelLoa_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Warning: Rejecting this request will not be retract again. Are you sure you want to Reject the Cargo Request? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(conString))
                {
                    try
                    {
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Rejected_LOA_request
                        string cargo_document_ForLoaApplication = "Insert into [dbo].[Tbl_Rejected_LOA_request] ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Total Amount],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Date Received],[Section],[LocalNumber],[Urgent Request]) values ('" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "',N'CARGO 👁️','" + FRM_LOA_APPLICATION_NOTIF.FShipmentMode + "','" + FRM_LOA_APPLICATION_NOTIF.FChargeTo + "','" + FRM_LOA_APPLICATION_NOTIF.FIncoterms + "','" + FRM_LOA_APPLICATION_NOTIF.FCostCenter + "','" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "','" + FRM_LOA_APPLICATION_NOTIF.FPayerAccountNo + "','" + FRM_LOA_APPLICATION_NOTIF.FCompanyName + "','" + FRM_LOA_APPLICATION_NOTIF.FCountry + "','" + FRM_LOA_APPLICATION_NOTIF.FAddress + "','" + FRM_LOA_APPLICATION_NOTIF.FCity + "','" + FRM_LOA_APPLICATION_NOTIF.FPostalCode + "','" + FRM_LOA_APPLICATION_NOTIF.FContactNumber + "','" + FRM_LOA_APPLICATION_NOTIF.FContactPerson + "','" + FRM_LOA_APPLICATION_NOTIF.FCompanyName3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FCountry3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FAddress3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FCity3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FPostalCode3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FContactNumber3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FContactPerson3rdParty + "','" + FRM_LOA_APPLICATION_NOTIF.FTotalNoOfBox + "','" + FRM_LOA_APPLICATION_NOTIF.FTotalQtyPcs + "','" + FRM_LOA_APPLICATION_NOTIF.FTotalWeight + "','" + FRM_LOA_APPLICATION_NOTIF.FTotalVolumem3 + "','" + FRM_LOA_APPLICATION_NOTIF.FPackageType + "','" + FRM_LOA_APPLICATION_NOTIF.FTypeOfInvoice + "','" + FRM_LOA_APPLICATION_NOTIF.FCompanyInvoice + "','" + FRM_LOA_APPLICATION_NOTIF.FAddressInvoice + "','" + FRM_LOA_APPLICATION_NOTIF.FContactNumberInvoice + "','" + FRM_LOA_APPLICATION_NOTIF.FContactPersonInvoice + "','" + FRM_LOA_APPLICATION_NOTIF.FForEvaluation + "','" + FRM_LOA_APPLICATION_NOTIF.FTotalAmount + "','" + FRM_LOA_APPLICATION_NOTIF.FSpecialInstruction + "','" + FRM_LOA_APPLICATION_NOTIF.FContainsDangerous + "','" + FRM_LOA_APPLICATION_NOTIF.FRemarks + "','" + FRM_LOA_APPLICATION_NOTIF.FRequestorEmail + "','" + FRM_LOA_APPLICATION_NOTIF.FDateReceived + "','" + FRM_LOA_APPLICATION_NOTIF.FSection + "','" + FRM_LOA_APPLICATION_NOTIF.FLocalNumber + "','" + FRM_LOA_APPLICATION_NOTIF.FUrgentRequest + "')";
                        CRUD.CUD(cargo_document_ForLoaApplication);

                        //-----------------------------------------------------------------------------------> Update function Tbl_Cargo_ForLoaApplication
                        string update_masterlist = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status]= 'CANCELLED' WHERE [TransacNum] = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "'";
                        CRUD.CUD(update_masterlist);


                        //-----------------------------------------------------------------------------------> Delete function Tbl_Cargo_ForLoaApplication
                        string delete_rejectedrequest = "DELETE FROM [dbo].[Tbl_Cargo_ForLoaApplication] WHERE [TransacNum] = '"+ FRM_LOA_APPLICATION_NOTIF.FTransnum + "'";
                        CRUD.CUD(delete_rejectedrequest);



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

        public Image ConvertByteArrayToImage(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }

        string oilink;
        Microsoft.Office.Interop.Excel.Application oXL;
        Microsoft.Office.Interop.Excel._Workbook oWB;
        Microsoft.Office.Interop.Excel._Worksheet oSheet;
        Microsoft.Office.Interop.Excel._Worksheet oSheet2;
        string approvedby;
        string employeename;
        string description;
        public void autogenerate_esignature()
        {
            //string select_itemdescription = "SELECT TOP(1) * FROM [dbo].[Tbl_Masterlist_ItemDescription] WHERE [TransacNum] = '" + txtTransacNum.Text + "'";
            //CRUD.RETRIEVESINGLE(select_itemdescription);
            //description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

            //oXL = new Microsoft.Office.Interop.Excel.Application();
            //oXL.Visible = false;
            //oWB = oXL.Workbooks.Open(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\" + description + "_" + txtTransacNum.Text + ".xlsx");

            //oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2];
            //oSheet = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1];
            //int intRow = 0;



            //dtg_esignature.DataSource = null;
            //DataSet ds = new DataSet();
            //using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;"))
            //{
            //    string sql = "Select TOP(1) * from V_ORS_ft_AprvSystem where [SYSTEM TRANSACTION] = '" + txtTransacNum.Text + "' order by approvalseq desc";
            //    SqlCommand cmd = new SqlCommand(sql, conn);
            //    cmd.CommandType = CommandType.Text;
            //    SqlDataAdapter sda = new SqlDataAdapter(cmd);
            //    DataTable dt = new DataTable();
            //    sda.Fill(ds);
            //    dtg_esignature.DataSource = ds.Tables[0];
            //    dtg_esignature.AllowUserToResizeColumns = true;
            //    dtg_esignature.AllowUserToOrderColumns = true;
            //    dtg_esignature.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //    dtg_esignature.DefaultCellStyle.Font = new Font("Calibri", 13, FontStyle.Regular);
            //    dtg_esignature.EnableHeadersVisualStyles = false;
            //    dtg_esignature.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //    DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
            //    dtg_esignature.AllowUserToAddRows = false;
            //    dtg_esignature.DataSource = ds.Tables[0];
            //}
            //approvedby = dtg_esignature.Rows[0].Cells["Approve_By"].Value.ToString();
            //pictureBox2.Image = ConvertByteArrayToImage((byte[])dtg_esignature.Rows[0].Cells["ESignature"].Value);

            //{
            //    //string select_tbl_esignature = "select * from V_ORS_ft_AprvSystem";
            //    //CRUD.RETRIEVESINGLE(select_tbl_esignature);
            //    //employeename =CRUD.dt.Rows[0][""]

            //    Microsoft.Office.Interop.Excel.Range oRangesss = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[80, 7];
            //    float Leftsss = (float)((double)oRangesss.Left) + 30;
            //    float Topsss = (float)((double)oRangesss.Top);
            //    const float ImageSizesss = 80;

            //    Microsoft.Office.Interop.Excel.Range oRangesss2 = (Microsoft.Office.Interop.Excel.Range)oSheet2.Cells[74, 7];
            //    float Leftsss2 = (float)((double)oRangesss2.Left) + 30;
            //    float Topsss2 = (float)((double)oRangesss2.Top);
            //    const float ImageSizesss2 = 80;

            //    pictureBox2.Image.Save(@"C:\OBRS\TEMP\" + approvedby + ".png", ImageFormat.Png);
            //    oSheet.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss, Topsss, ImageSizesss, ImageSizesss);
            //    oSheet2.Shapes.AddPicture(@"C:\OBRS\TEMP\" + approvedby + ".png", Microsoft.Office.Core.MsoTriState.msoFalse, Microsoft.Office.Core.MsoTriState.msoCTrue, Leftsss2, Topsss2, ImageSizesss2, ImageSizesss2);
            //    oSheet.Cells[83, 7] = approvedby;
            //    oSheet2.Cells[77, 7] = approvedby;

            //    File.Delete(@"C:\OBRS\TEMP\" + approvedby + ".png");
            //    oWB.SaveAs(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\" + "F_Cargo_" + txtTransacNum.Text + ".xlsx");

            //    oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\" + "F_Cargo_" + txtTransacNum.Text + ".pdf");

            //    oilink = @"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\01_Hashira Activity\IT Hashira\FY2023\12_Outbound Request System\ORS Template\Cargo Request\" + "F_Cargo_" + txtTransacNum.Text + "";

            //    oWB.Close();
            //    oXL.Quit();
            //}
        }

        public static string Transactionno_photo_cargo;
        public static string BudgetController_photo_cargo;
        private void btnViewPhotoFile_Click(object sender, EventArgs e)
        {
            Transactionno_photo_cargo = txtTransacNum.Text;
            BudgetController_photo_cargo = txtBudgetController.Text;

            FRM_VIEWINGOFPHOTO_CARGO a = new FRM_VIEWINGOFPHOTO_CARGO();
            FRM_VIEWINGOFPHOTO_CARGO._instance.viewing_of_uploadedphoto();
            a.ShowDialog();
        }

        private void btnApproval_Click(object sender, EventArgs e)
        {           
            FRM_CENTRALIZEDAPPROVAL a = new FRM_CENTRALIZEDAPPROVAL();
            a.ShowDialog();
        }

        private void dtg_LoaAppdetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if(panel4.BackColor == Color.FromArgb(181, 229, 187))
            {
                // Get the row and column index of the cell that was edited
                int rowIndex = e.RowIndex;
                int columnIndex = e.ColumnIndex;

                // Get the new value of the cell
                var newValue = dtg_LoaAppdetails.Rows[rowIndex].Cells[columnIndex].Value?.ToString();

                // Commit the current cell edit (in case it wasn't already committed)
                dtg_LoaAppdetails.EndEdit();

                // Optionally, update your database or data source here
                // Example: update a list or call your SQL update here
                UpdateCellData(rowIndex, columnIndex, newValue);
            }
            else
            {

            }
        }

        private void dtg_itemdescription_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (panel4.BackColor == Color.FromArgb(181, 229, 187))
            {
                // Get the row and column index of the cell that was edited
                int rowIndex = e.RowIndex;
                int columnIndex = e.ColumnIndex;

                // Get the new value of the cell
                var newValue = dtg_itemdescription.Rows[rowIndex].Cells[columnIndex].Value?.ToString();

                // Commit the current cell edit (in case it wasn't already committed)
                dtg_itemdescription.EndEdit();

                // Optionally, update your database or data source here
                // Example: update a list or call your SQL update here
                UpdateCellData_ItemDesc(rowIndex, columnIndex, newValue);
            }
            else
            {

            }
        }


        private void UpdateCellData(int rowIndex, int columnIndex, string newValue)
        {
            //// Get the column name you're updating
            //string columnName = dtg_LoaAppdetails.Columns[columnIndex].Name;

            //// Skip updating if the column is "Description" or "Items"
            ////if (columnName == "TransacNum")
            ////{
            ////    MessageBox.Show($"Updating the '{columnName}' column is not allowed.", "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            ////    return;
            ////}

            //// Get the primary key (e.g., "ID") of the row for WHERE clause
            //string idValue = dtg_LoaAppdetails.Rows[rowIndex].Cells["ID"].Value.ToString();

            //// Prepare the UPDATE query
            //string query = $"UPDATE [dbo].[Tbl_Masterlist_CargoDetails] SET [{columnName}] = @newValue WHERE ID = @id";

            //using (SqlConnection conn = new SqlConnection(connection.conString))
            //using (SqlCommand cmd = new SqlCommand(query, conn))
            //{
            //    cmd.Parameters.AddWithValue("@newValue", newValue);
            //    cmd.Parameters.AddWithValue("@id", idValue);

            //    try
            //    {
            //        conn.Open();
            //        cmd.ExecuteNonQuery();
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show("Update failed: " + ex.Message);
            //    }
            //}

            // Get the column name
            string columnName = dtg_LoaAppdetails.Columns[columnIndex].Name;

            // Example: Only allow numeric input for a specific column
            if (columnName == "No. of Packages" || columnName == "Length" || columnName == "Width" || columnName == "Height") // Replace with your actual column name
            {
                int _;
                if (!int.TryParse(newValue, out _)) // or double.TryParse if decimals are allowed
                {
                    MessageBox.Show("Only numeric values are allowed in this column.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Get the primary key (e.g., "ID") of the row for WHERE clause
            string idValue = dtg_LoaAppdetails.Rows[rowIndex].Cells["ID"].Value.ToString();

            // Prepare the UPDATE query
            string query = $"UPDATE [dbo].[Tbl_Masterlist_CargoDetails] SET [{columnName}] = @newValue WHERE ID = @id";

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

        private void UpdateCellData_ItemDesc(int rowIndex, int columnIndex, string newValue)
        {
            // Get the column name you're updating
            string columnName = dtg_itemdescription.Columns[columnIndex].Name;

            // Skip updating if the column is "Description" or "Items"
            if (columnName == "Description of Goods")
            {
                MessageBox.Show($"Updating the '{columnName}' column is not allowed.", "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the primary key (e.g., "ID") of the row for WHERE clause
            string idValue = dtg_itemdescription.Rows[rowIndex].Cells["ID"].Value.ToString();

            // Prepare the UPDATE query
            string query = $"UPDATE [dbo].[Tbl_Masterlist_ItemDescription] SET [{columnName}] = @newValue WHERE ID = @id";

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

        private void dtg_LoaAppdetails_KeyPress(object sender, KeyPressEventArgs e)
        {
          
        }

        private void txtTotalNoofBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTotalQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTotalWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTotalVolumem3_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtTotalAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void btnCargoDetails_Click(object sender, EventArgs e)
        {
            panelCargoDetails.Visible = true;
        }

        private void btnItemDescription_Click(object sender, EventArgs e)
        {
            panelItemdescription.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panelCargoDetails.Visible = false;
            string selectallitemdesctbl = "SELECT * FROM Tbl_Masterlist_CargoDetails WHERE [TransacNum] = '" + txtTransacNum.Text + "' AND [BudgetController] = '" + txtBudgetController.Text + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, selectallitemdesctbl);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panelItemdescription.Visible = false;
            string selectallitemdesctbl = "SELECT * FROM [dbo].[Tbl_Masterlist_ItemDescription] WHERE [TransacNum] = '"+txtTransacNum.Text+ "' AND [BudgetController] = '"+txtBudgetController.Text+"'";
            CRUD.RETRIEVEDTG(dtg_itemdescription,selectallitemdesctbl);
        }

        private void btnInsertItemdescription_Click(object sender, EventArgs e)
        {
            if (txtSalesOrder.Text == "" || txtPartcode.Text == "" || txtDescriptionofGoods.Text == "" || txtQuantity.Text == "" || txtUOM.Text == "" || txtUnitValue.Text == "" || txtCurrency.Text == "" || txtCountryofOrigin.Text == "" || txtWeightItem.Text == "")
            {
                MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else
            {
                if (txtTotalQty.Text == "")
                {
                    txtTotalQty.Text = txtQuantity.Text;
                }
                else
                {
                    int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
                    int TotalNumberOfQty = Convert.ToInt32(txtTotalQty.Text);
                    txtTotalQty.Text = (NumberOfQty + TotalNumberOfQty).ToString();
                }

                if (txtTotalAmount.Text == "")
                {
                    int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
                    Decimal NumberofUnitValue = Convert.ToDecimal(txtUnitValue.Text);
                    txtTotalAmount.Text = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue)), 2).ToString();
                }
                else
                {
                    int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
                    Decimal NumberofUnitValue = Convert.ToDecimal(txtUnitValue.Text);
                    Decimal TotalProduct = Convert.ToDecimal(txtTotalAmount.Text);
                    string TotalAmount2;
                    txtTotalAmount.Text = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue) + TotalProduct), 2).ToString();
                    TotalAmount2 = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue)), 2).ToString();

                    string document_details = "Insert into [dbo].[Tbl_Masterlist_ItemDescription] ([TransacNum],[RequestType],[Sales Order],[Part Code],[Description of Goods],Quantity,[UOM],[Unit Value],[Weight],Currency,[Country of Origin],Section,BudgetController,Modify,[Total Amount]) values ('" + txtTransacNum.Text + "','-','" + txtSalesOrder.Text + "','" + txtPartcode.Text + "','" + txtDescriptionofGoods.Text + "','" + txtQuantity.Text + "','" + txtUOM.Text + "','" + txtUnitValue.Text + "','" + txtWeightItem.Text + "','" + txtCurrency.Text + "','" + txtCountryofOrigin.Text + "','" + txtSection.Text + "','" + txtBudgetController.Text + "','EDIT','" + TotalAmount2 + "')";
                    CRUD.CUD(document_details);
                    itemdescription_computations();
                    MessageBox.Show("Successfully Added.", "Notification.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fortransfer_toexcel();
                    fortransferPL();
                    fortransferCargodetails();
                    txtSalesOrder.Text = "N/A";
                    txtPartcode.Text = "-";
                    txtDescriptionofGoods.Text = "";
                    txtQuantity.Text = "";
                    txtUOM.Text = "";
                    txtUnitValue.Text = "";
                    txtCurrency.Text = "USD";
                    txtCountryofOrigin.Text = "Philippines";
                    txtWeightItem.Text = "";
                    //string document_details = "Update [dbo].[Tbl_Masterlist_ItemDescription] set [Total Amount] = '" + TotalAmount2 + "' where [TransacNum] = '" + txtTransacNum.Text + "' ";
                    //CRUD.CUD(document_details);
                }


               
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtUnitValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtWeightItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtNoofPackage_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtLength_KeyPress(object sender, KeyPressEventArgs e)
        {

            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtWidth_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtHeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (e.g., backspace)
            // Allow digits
            //Allow point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void btnInsertCargoDetails_Click(object sender, EventArgs e)
        {          
            if (txtNoofPackage.Text == "" || txtWeight.Text == "" || txtLength.Text == "" || txtWidth.Text == "" || txtHeight.Text == "")
            {
                MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else
            {
                string cargo_details = "Insert into [dbo].[Tbl_Masterlist_CargoDetails] ([TransacNum],[RequestType],[No. of Packages],[Weight],[Length],Width,[Height],[Section],BudgetController,Modify,Million) values ('" + txtTransacNum.Text + "','-','" + txtNoofPackage.Text + "','" + txtWeight.Text + "','" + txtLength.Text + "','" + txtWidth.Text + "','" + txtHeight.Text + "','" + BPS_LOGIN.SECTION + "','" + txtBudgetController.Text + "','EDIT','1000000')";
                CRUD.CUD(cargo_details);
                cargo_details_computations();
                MessageBox.Show("Successfully Added.", "Notification.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fortransfer_toexcel();
                fortransferPL();
                fortransferCargodetails();
                txtNoofPackage.Text = "";
                txtWeight.Text = "";
                txtLength.Text = "";
                txtWidth.Text = "";
                txtHeight.Text = "";
            }
        }

        private void cargo_details_computations()
        {
            if (txtTotalNoofBox.Text == "")
            {
                txtTotalNoofBox.Text = txtNoofPackage.Text;
            }
            else
            {
                int NumberOfBox = Convert.ToInt32(txtNoofPackage.Text);
                int TotalNumberOfBox = Convert.ToInt32(txtTotalNoofBox.Text);
                txtTotalNoofBox.Text = (NumberOfBox + TotalNumberOfBox).ToString();
            }

            if (txtTotalWeight.Text == "")
            {
                txtTotalWeight.Text = txtWeight.Text;
            }
            else
            {
                Decimal NumberOfWeight = Convert.ToDecimal(txtWeight.Text);
                Decimal TotalNumberOfBox = Convert.ToDecimal(txtTotalWeight.Text);
                txtTotalWeight.Text = (NumberOfWeight + TotalNumberOfBox).ToString();
            }

            if (txtTotalVolumem3.Text == "")
            {
                int million = Convert.ToInt32(1000000);
                Decimal Width = Convert.ToDecimal(txtWidth.Text);
                Decimal Length = Convert.ToDecimal(txtLength.Text);
                Decimal Height = Convert.ToDecimal(txtHeight.Text);
                int NoOfBoxx = Convert.ToInt32(txtNoofPackage.Text);
                txtTotalVolumem3.Text = Math.Round(Convert.ToDecimal((Width * Length * Height) * NoOfBoxx / million), 4).ToString();
            }
            else
            {
                int million = Convert.ToInt32(1000000);
                Decimal Width = Convert.ToDecimal(txtWidth.Text);
                Decimal Length = Convert.ToDecimal(txtLength.Text);
                Decimal Height = Convert.ToDecimal(txtHeight.Text);
                int NoOfBoxx = Convert.ToInt32(txtNoofPackage.Text);
                Decimal Total = Convert.ToDecimal(txtTotalVolumem3.Text);
                txtTotalVolumem3.Text = Math.Round(Convert.ToDecimal((Width * Length * Height) * NoOfBoxx / million + Total), 4).ToString();
            }
        }

        public void fortransfer_toexcel()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Masterlist_ItemDescription] where SECTION = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVEDTG(dtg_fortransfer_toexcel, Select_itemdescription);
            //  this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Sales Order"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Currency"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Country of Origin"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Section"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["BudgetController"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Modify"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Weight"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["RequestType"].Visible = false;
            //this.dtg_fortransfer_toexcel.Columns["ComputerNumber"].Visible = false;
            //this.dtg_fortransfer_toexcel.Columns["UniqueCode"].Visible = false;
        }

        public void fortransferPL()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Masterlist_ItemDescription] where SECTION = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVEDTG(dtg_fortransferPL, Select_itemdescription);
            //this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransferPL.Columns["Unit Value"].Visible = false;
            this.dtg_fortransferPL.Columns["Total Amount"].Visible = false;
            this.dtg_fortransferPL.Columns["Sales Order"].Visible = false;
            this.dtg_fortransferPL.Columns["Currency"].Visible = false;
            this.dtg_fortransferPL.Columns["Country of Origin"].Visible = false;
            this.dtg_fortransferPL.Columns["Section"].Visible = false;
            this.dtg_fortransferPL.Columns["BudgetController"].Visible = false;
            this.dtg_fortransferPL.Columns["Modify"].Visible = false;
            this.dtg_fortransferPL.Columns["Weight"].Visible = false;
            this.dtg_fortransferPL.Columns["RequestType"].Visible = false;
            //this.dtg_fortransferPL.Columns["ComputerNumber"].Visible = false;
            //this.dtg_fortransferPL.Columns["UniqueCode"].Visible = false;
        }

        public void fortransferCargodetails()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Masterlist_CargoDetails] where SECTION = '" + txtSection.Text + "' and TransacNum = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVEDTG(dtg_fortransferCargodetails, Select_itemdescription);
            //this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Weight"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Modify"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Million"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Section"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["BudgetController"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["RequestType"].Visible = false;
            //this.dtg_fortransferCargodetails.Columns["ComputerNumber"].Visible = false;
        }

        private void txtTotalWeight_TextChanged(object sender, EventArgs e)
        {

        }

        private void WebViewFileDisplay_Click(object sender, EventArgs e)
        {
            FilesDisplay filesDisplay = new FilesDisplay(txtTransacNum.Text);
            filesDisplay.Show();
        }
    }
}
