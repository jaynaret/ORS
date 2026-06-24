using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_CARGO_VIEWPAGE : Form
    {
        public static FRM_CARGO_VIEWPAGE _instance;

        private string checklistPath;
        private string[] others;
        public FRM_CARGO_VIEWPAGE(string checklistPath, string[] others)
        {
            _instance = this;
            InitializeComponent();

            this.checklistPath = checklistPath;
            this.others = others;
        }
        string computername;
        string transactionnumber;
        private void FRM_CARGO_VIEWPAGE_Load(object sender, EventArgs e)
        {

            computername = Environment.MachineName;
            lblShipment.Text = CHILDFRM_REQUESTCARGO.Shipmentmode;
            lblChargeto.Text = CHILDFRM_REQUESTCARGO.Chargeto;
            lblIncoterms.Text = CHILDFRM_REQUESTCARGO.Incoterms;
            lblCostCenter.Text = CHILDFRM_REQUESTCARGO.Costcenter;
            lblBudgetController.Text = CHILDFRM_REQUESTCARGO.Budgetcontroller;
            lblPayerAccount.Text = CHILDFRM_REQUESTCARGO.Payeraccountno;

            lblContactPerson.Text = CHILDFRM_REQUESTCARGO.Contactperson;
            lblCompanyName.Text = CHILDFRM_REQUESTCARGO.Companyname;
            lblCountry.Text = CHILDFRM_REQUESTCARGO.Country;
            lblAddress.Text = CHILDFRM_REQUESTCARGO.Address;
            lblCity.Text = CHILDFRM_REQUESTCARGO.City;
            lblPostalCode.Text = CHILDFRM_REQUESTCARGO.Postalcode;
            lblContactNumber.Text = CHILDFRM_REQUESTCARGO.Contactnumber;

            lblContactPerson3rd.Text = CHILDFRM_REQUESTCARGO.Contactperson3rd;
            lblCompanyName3rd.Text = CHILDFRM_REQUESTCARGO.Companyname3rd;
            lblCountry3rd.Text = CHILDFRM_REQUESTCARGO.Country3rd;
            lblAddress3rd.Text = CHILDFRM_REQUESTCARGO.Address3rd;
            lblCity3rd.Text = CHILDFRM_REQUESTCARGO.City3rd;
            lblPostalCode3rd.Text = CHILDFRM_REQUESTCARGO.Postalcode3rd;
            lblContactNumber3rd.Text = CHILDFRM_REQUESTCARGO.Contactnumber3rd;

            lblTotalNoOfBox.Text = CHILDFRM_REQUESTCARGO.TotalBox; 
            lblTotalQtypcs.Text = CHILDFRM_REQUESTCARGO.TotalQtyPcs;
            lblTotalWeight.Text = CHILDFRM_REQUESTCARGO.TotalWeight;
            lblTotalVolume.Text = CHILDFRM_REQUESTCARGO.TotalVolume;
            lblPackageType.Text = CHILDFRM_REQUESTCARGO.PackageType;


            lblRemarks.Text = CHILDFRM_REQUESTCARGO.Remarks;
            lblTypeofInvoice.Text = CHILDFRM_REQUESTCARGO.TypeOfInvoice;
            lblCompanyNameInvoice.Text = CHILDFRM_REQUESTCARGO.CompanyNameInvoice;
            lblContactNumberInvoice.Text = CHILDFRM_REQUESTCARGO.ContactNumberInvoice;
            lblContactPersonInvoice.Text = CHILDFRM_REQUESTCARGO.ContactPersonInvoice;
            lblAddressInvoice.Text = CHILDFRM_REQUESTCARGO.AddressInvoice;

            lblForEvalution.Text = CHILDFRM_REQUESTCARGO.ForEvaluation;
            lblSpecialInstruction.Text = CHILDFRM_REQUESTCARGO.SpecialInstruction;
            lblYesorNo.Text = CHILDFRM_REQUESTCARGO.YesorNo;
            lblRequestorsEmail.Text = CHILDFRM_REQUESTCARGO.Requestemail;
            lblSection.Text = CHILDFRM_REQUESTCARGO.Section;
            lblLocalNumber.Text = CHILDFRM_REQUESTCARGO.Localnumber;
            lblTotalAmount.Text = CHILDFRM_REQUESTCARGO.TotalAmount;

            txtUrgentResult.Text = CHILDFRM_REQUESTCARGO.UrgentRequest;
            txtUploadFileLink.Text = CHILDFRM_REQUESTCARGO.UploadFile;

            

            if (txtUrgentResult.Text == "YES")
            {
                lblReason.Visible = true;
                txtReasonUrgency.Visible = true;
            }
            else
            {

            }

            select_all_from_description_of_goods();
            select_all_from_temporarytable_cargosdetails();
            select_all_from_temporarytable_itemdescription();
            select_all_from_temporarytable_fortransfer();
            select_all_from_temporarytable_fortransferPL();
            select_all_from_temporarytable_fortransferCargodetails();

           
        }

        public void select_all_from_description_of_goods()
        {
            string Select_descriptionofgoods = "select top(9) * from [dbo].[Tbl_Temporary_ItemDescription] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
            CRUD.RETRIEVEDTG(dtg_DescriptionofGoods, Select_descriptionofgoods);

            this.dtg_DescriptionofGoods.Columns["ID"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Sales Order"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Section"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Part Code"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Quantity"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["UOM"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Unit Value"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Currency"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Country of Origin"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Modify"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["BudgetController"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["Total Amount"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["ComputerNumber"].Visible = false;
            this.dtg_DescriptionofGoods.Columns["UniqueCode"].Visible = false;
        }

        public void select_all_from_temporarytable_cargosdetails()
        {
            string Select_cargodetails = "select * from [dbo].[Tbl_Temporary_CargoDetails] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "'";
            CRUD.RETRIEVEDTG(dtg_LoaAppdetails, Select_cargodetails);
            this.dtg_LoaAppdetails.Columns["ID"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Section"].Visible = false;
            this.dtg_LoaAppdetails.Columns["BudgetController"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Modify"].Visible = false;
            this.dtg_LoaAppdetails.Columns["Million"].Visible = false;
            this.dtg_LoaAppdetails.Columns["ComputerNumber"].Visible = false;
        }

        public void select_all_from_temporarytable_itemdescription()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Temporary_ItemDescription] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
            CRUD.RETRIEVEDTG(dtg_Itemdescription, Select_itemdescription);
          this.dtg_Itemdescription.Columns["ID"].Visible = false;
          this.dtg_Itemdescription.Columns["Section"].Visible = false;
          this.dtg_Itemdescription.Columns["BudgetController"].Visible = false;
          this.dtg_Itemdescription.Columns["Modify"].Visible = false;
          this.dtg_Itemdescription.Columns["ComputerNumber"].Visible = false;
          this.dtg_Itemdescription.Columns["UniqueCode"].Visible = false;
            //this.dtg_Itemdescription.Columns["Weight"].Visible = false;
        }

        public void select_all_from_temporarytable_fortransfer()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Temporary_ItemDescription] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
            CRUD.RETRIEVEDTG(dtg_fortransfer_toexcel, Select_itemdescription);
          //  this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Sales Order"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Currency"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Country of Origin"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Section"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["BudgetController"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Modify"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["Weight"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["ComputerNumber"].Visible = false;
            this.dtg_fortransfer_toexcel.Columns["UniqueCode"].Visible = false;
        }

        public void select_all_from_temporarytable_fortransferPL()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Temporary_ItemDescription] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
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
            this.dtg_fortransferPL.Columns["ComputerNumber"].Visible = false;
            this.dtg_fortransferPL.Columns["UniqueCode"].Visible = false;
        }

        public void select_all_from_temporarytable_fortransferCargodetails()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Temporary_CargoDetails] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "'";
            CRUD.RETRIEVEDTG(dtg_fortransferCargodetails, Select_itemdescription);
            //this.dtg_fortransfer_toexcel.Columns["ID"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Weight"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Modify"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Million"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["Section"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["BudgetController"].Visible = false;
            this.dtg_fortransferCargodetails.Columns["ComputerNumber"].Visible = false;
        }

        private void lblCompanyName_Click(object sender, EventArgs e)
        {

        }
     
        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel3_MouseDown_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label61_MouseDown_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        static string ReplaceSpecialCharacters(string input)
        {
            return Regex.Replace(input, @"[^a-zA-Z0-9]", "_");
        }

        
        private void btnSend_Click(object sender, EventArgs e)
        {
            //Modified by Lemy 07/28/25
            transactionnumber = BPS_LOGIN.TransNUMCargo_();
            if (txtUrgentResult.Text == "YES")
            {
                if (txtReasonUrgency.Text == "")
                {
                    MessageBox.Show("Input Reason of Urgency First.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (lblLOA.Visible == true)
                    {
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Temporary_ForLoaApplication
                        string cargo_document_ForLoaApplication = "Insert into [dbo].[Tbl_Cargo_ForLoaApplication] ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_ForLoaApplication);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist = "Insert into Tbl_Masterlist_Request_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','PENDING FOR LOA APPLICATION','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist_transaction = "Insert into Tbl_TransactionLogs_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[DateTime Progress],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','PENDING FOR LOA APPLICATION','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist_transaction);
                        FRM_MOTHERFORM._instance.countall_tbl_masterlist_forloa(); // select all table masterlist_requestdocuments

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
                        string cargo_details = "Insert into [dbo].[Tbl_Masterlist_CargoDetails] (TransacNum,RequestType,[No. of Packages],[Weight],[Length],[Width],[Height],[Section],BudgetController,Modify,Million)(SELECT '" + transactionnumber + "',N'CARGO',[No. of Packages],[Weight],[Length],[Width],[Height],[Section],'" + lblBudgetController.Text + "','EDIT','1000000' from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_details);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_ItemDescription
                        string cargo_itemdescription = "Insert into [dbo].[Tbl_Masterlist_ItemDescription] (TransacNum,[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],[BudgetController],[Total Amount],Modify,Weight)(SELECT '" + transactionnumber + "',[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],'" + lblBudgetController.Text + "',[Total Amount],'EDIT',Weight from Tbl_Temporary_ItemDescription where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and ComputerNumber = '" + CHILDFRM_REQUESTCARGO.computerno + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_itemdescription);

                        //-----------------------------------------------------------------------------------> Insert in Reason of Urgency
                        string caargo_reason_urgency = "Insert into Tbl_Urgent_Reason ([TransacNum],[Reason]) values ('" + transactionnumber + "','" + txtReasonUrgency.Text + "')";
                        CRUD.CUD(caargo_reason_urgency);

                        upload_file_documents();
                        generate_email_forloaappllication();
                       
                        MessageBox.Show("Success, Transfer for LOA application.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CHILDFRM_REQUESTCARGO._instance.refresh_cargo_form(); //reload form       
                        this.Close();
                        btnSend.Enabled = false;
                    }
                    else
                    {
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Cargo_SectionSpvApproval
                        string cargo_document_SectionSpvApproval = "Insert into [dbo].[Tbl_Cargo_SectionSpvApproval] ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "')";
                        CRUD.CUD(cargo_document_SectionSpvApproval);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist = "Insert into Tbl_Masterlist_Request_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','SECTION SPV APPROVAL','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist_transaction = "Insert into Tbl_TransactionLogs_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[DateTime Progress],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','SECTION SPV APPROVAL','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist_transaction);
                        FRM_MOTHERFORM._instance.Selectallnotiffromrequest(); // select all table masterlist_requestdocuments

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
                        string cargo_details = "Insert into [dbo].[Tbl_Masterlist_CargoDetails] (TransacNum,RequestType,[No. of Packages],[Weight],[Length],[Width],[Height],[Section],BudgetController,Modify,Million)(SELECT '" + transactionnumber + "',N'CARGO',[No. of Packages],[Weight],[Length],[Width],[Height],[Section],'" + lblBudgetController.Text + "','EDIT','1000000' from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_details);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_ItemDescription
                        string cargo_itemdescription = "Insert into [dbo].[Tbl_Masterlist_ItemDescription] (TransacNum,[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],[BudgetController],[Total Amount],Modify,Weight)(SELECT '" + transactionnumber + "',[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],'" + lblBudgetController.Text + "',[Total Amount],'EDIT',Weight from Tbl_Temporary_ItemDescription where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and ComputerNumber = '" + CHILDFRM_REQUESTCARGO.computerno + "'  and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_itemdescription);

                        //-----------------------------------------------------------------------------------> Insert in Reason of Urgency
                        string caargo_reason_urgency = "Insert into Tbl_Urgent_Reason ([TransacNum],[Reason]) values ('" + transactionnumber + "','" + txtReasonUrgency.Text + "')";
                        CRUD.CUD(caargo_reason_urgency);

                        attachment_document();
                        attachment_document_label();
                        function_Centralized_Approval();
                        upload_file_documents();
                        generate_folder();
                        insert_targetdate();
                        FRM_MOTHERFORM._instance.Selectallnotiffromrequest();
                        FRM_MOTHERFORM._instance.update_all_status();
                        MessageBox.Show("Request Cargo Successfully Sent.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CHILDFRM_REQUESTCARGO._instance.refresh_cargo_form(); //reload form

                        this.Close();
                        btnSend.Enabled = false;
                    }
                }             
            }

            else //---------------------------------------------------------------------------------------------------------------------------@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@ >>> FOR NEXT WORKING DAYS
            {
               
                    if (lblLOA.Visible == true)
                    {
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Temporary_ForLoaApplication
                        string cargo_document_ForLoaApplication = "Insert into [dbo].[Tbl_Cargo_ForLoaApplication] ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_ForLoaApplication);
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist = "Insert into Tbl_Masterlist_Request_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','PENDING FOR LOA APPLICATION','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist);
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist_transaction = "Insert into Tbl_TransactionLogs_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[DateTime Progress],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','PENDING FOR LOA APPLICATION','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist_transaction);
                        FRM_MOTHERFORM._instance.countall_tbl_masterlist_forloa(); // select all table masterlist_requestdocuments

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
                        string cargo_details = "Insert into [dbo].[Tbl_Masterlist_CargoDetails] (TransacNum,RequestType,[No. of Packages],[Weight],[Length],[Width],[Height],[Section],BudgetController,Modify,Million)(SELECT '" + transactionnumber + "',N'CARGO',[No. of Packages],[Weight],[Length],[Width],[Height],[Section],'" + lblBudgetController.Text + "','EDIT','1000000' from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_details);
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_ItemDescription
                        string cargo_itemdescription = "Insert into [dbo].[Tbl_Masterlist_ItemDescription] (TransacNum,[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],[BudgetController],[Total Amount],Modify,Weight)(SELECT '" + transactionnumber + "',[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],'" + lblBudgetController.Text + "',[Total Amount],'EDIT',Weight from Tbl_Temporary_ItemDescription where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and ComputerNumber = '" + CHILDFRM_REQUESTCARGO.computerno + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_itemdescription);

                        //attachment_document();
                        //function_Centralized_Approval();
                        upload_file_documents();

                        generate_email_forloaappllication();
                        MessageBox.Show("Success, Transfer for LOA application.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CHILDFRM_REQUESTCARGO._instance.refresh_cargo_form(); //reload form       
                        this.Close();
                        btnSend.Enabled = false;
                    }
                    else
                    {
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Cargo_SectionSpvApproval
                        string cargo_document_SectionSpvApproval = "Insert into [dbo].[Tbl_Cargo_SectionSpvApproval] ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "')";
                        CRUD.CUD(cargo_document_SectionSpvApproval);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist = "Insert into Tbl_Masterlist_Request_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','SECTION SPV APPROVAL','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist);

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Request_Cargo
                        string cargo_document_masterlist_transaction = "Insert into Tbl_TransactionLogs_Cargo ([TransacNum],[Request Type],[Shipment Mode],[ChargeTo],[Incoterms],[CostCenter],[Budget Controller],[Payer AccountNo],[CompanyName],[Country],[Address],[City],[PostalCode],[Contact Number],[Contact Person],[CompanyName 3rdParty],[Country 3rdParty],[Address 3rdParty],[City 3rdParty],[PostalCode 3rdParty],[ContactNumber 3rdParty],[ContactPerson 3rdParty],[TotalNo.OfBox],[TotalQtyPcs],[TotalWeight],[TotalVolume/m3],[Total Amount],[PackageType],[TypeOfInvoice],[CompanyName Invoice],[Address Invoice],[ContactNumber Invoice],[ContactPerson Invoice],[For Evaluation],[Special Instructions],[Contains Dangerous],[Remarks],[Requestor Email],[Section],[LocalNumber],[Date Received],[Request Status],[DateTime Progress],[Urgent Request]) values ('" + transactionnumber + "',N'CARGO 👁️','" + lblShipment.Text + "','" + lblChargeto.Text + "','" + lblIncoterms.Text + "','" + lblCostCenter.Text + "','" + lblBudgetController.Text + "','" + lblPayerAccount.Text + "','" + lblCompanyName.Text + "','" + lblCountry.Text + "','" + lblAddress.Text + "','" + lblCity.Text + "','" + lblPostalCode.Text + "','" + lblContactNumber.Text + "','" + lblContactPerson.Text + "','" + lblCompanyName3rd.Text + "','" + lblCountry3rd.Text + "','" + lblAddress3rd.Text + "','" + lblCity3rd.Text + "','" + lblPostalCode3rd.Text + "','" + lblContactNumber3rd.Text + "','" + lblContactPerson3rd.Text + "','" + lblTotalNoOfBox.Text + "','" + lblTotalQtypcs.Text + "','" + lblTotalWeight.Text + "','" + lblTotalVolume.Text + "','" + lblTotalAmount.Text + "','" + lblPackageType.Text + "','" + lblTypeofInvoice.Text + "','" + lblCompanyNameInvoice.Text + "','" + lblAddressInvoice.Text + "','" + lblContactNumberInvoice.Text + "','" + lblContactPersonInvoice.Text + "','" + lblForEvalution.Text + "','" + lblSpecialInstruction.Text + "','" + lblYesorNo.Text + "','" + lblRemarks.Text + "','" + lblRequestorsEmail.Text + "','" + lblSection.Text + "','" + lblLocalNumber.Text + "','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','SECTION SPV APPROVAL','" + DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "','" + txtUrgentResult.Text + "')";
                        CRUD.CUD(cargo_document_masterlist_transaction);
                        FRM_MOTHERFORM._instance.Selectallnotiffromrequest(); // select all table masterlist_requestdocuments

                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_Document_Details
                        string cargo_details = "Insert into [dbo].[Tbl_Masterlist_CargoDetails] (TransacNum,RequestType,[No. of Packages],[Weight],[Length],[Width],[Height],[Section],BudgetController,Modify,Million)(SELECT '" + transactionnumber + "',N'CARGO',[No. of Packages],[Weight],[Length],[Width],[Height],[Section],'" + lblBudgetController.Text + "','EDIT','1000000' from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_details);
                        //-----------------------------------------------------------------------------------> Submit function Insert in Tbl_Masterlist_ItemDescription
                        string cargo_itemdescription = "Insert into [dbo].[Tbl_Masterlist_ItemDescription] (TransacNum,[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],[BudgetController],[Total Amount],Modify,Weight)(SELECT '" + transactionnumber + "',[Sales Order],[Part Code],[Description of Goods],[Quantity],[UOM],[Unit Value],Currency,[Country of Origin],[Section],'" + lblBudgetController.Text + "',[Total Amount],'EDIT',Weight from Tbl_Temporary_ItemDescription where Section = '" + BPS_LOGIN.SECTION + "' and BudgetController = '" + lblBudgetController.Text + "' and ComputerNumber = '" + CHILDFRM_REQUESTCARGO.computerno + "'  and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "')";
                        CRUD.CUD(cargo_itemdescription);

                        //-----------------------------------------------------------------------------------> Insert in Reason of Urgency
                        //string caargo_reason_urgency = "Insert into Tbl_Urgent_Reason ([TransacNum],[Reason]) values ('" + transactionnumber + "','" + txtReasonUrgency.Text + "')";
                        //CRUD.CUD(caargo_reason_urgency);

                        attachment_document();
                        attachment_document_label();
                        function_Centralized_Approval();
                        upload_file_documents();
                        generate_folder();
                        insert_targetdate();
                        FRM_MOTHERFORM._instance.Selectallnotiffromrequest();
                        FRM_MOTHERFORM._instance.update_all_status();
                        MessageBox.Show("Request Cargo Successfully Sent.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CHILDFRM_REQUESTCARGO._instance.refresh_cargo_form();
                        this.Close();
                    }              
                btnSend.Enabled = false;
            }           
        }

        public void insert_targetdate()
        {   
                string insert_intotbltargetdate = "INSERT INTO [dbo].[Tbl_Additional_Target_Date] ([TargetDate],[TransacNum]) VALUES ('"+CHILDFRM_REQUESTCARGO.targetdate+"','"+transactionnumber+"')";
            CRUD.CUD(insert_intotbltargetdate);
        }

        private void upload_file_documents()
        {
            if (txtUploadFileLink.Text == "")
            {

            }
            else
            {
                string input = txtUploadFileLink.Text;
                int index = input.LastIndexOf("\\");
                if (index > 0)
                {
                    input = input.Substring(0, index);
                }
                string fileName1 = "" + txtUploadFileLink.Text + "";
                string filename = Path.GetFileName(fileName1);

                string source1Path = @"" + input + "";
                string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOADED FILES REQUEST\" + transactionnumber + @"\";
                //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
                //Use Path class to manipulate file and directory paths.

                string source1File = System.IO.Path.Combine(source1Path, filename);
                string destFile = System.IO.Path.Combine(targetPath, filename);

                // To copy a folder's contents to a new location:
                // Create a new target folder.
                // If the directory already exists, this method does not create a new directory.
                System.IO.Directory.CreateDirectory(targetPath);

                string upload_file_docs = "Insert into [dbo].[Tbl_UploadFile_Cargo] (Transnum,[UploadBy],FileLink,[Date Uploaded]) values ('" + transactionnumber + "','" + CHILDFRM_REQUESTCARGO.Budgetcontroller + "','" + targetPath + filename.Replace(".pdf", "") + Path.GetExtension(fileName1) + "','" + DateTime.Now.ToString() + "')";
                CRUD.CUD(upload_file_docs);

                //To copy a file to another location and
                //overwrite the destination file if it already exists.
                System.IO.File.Copy(source1File, destFile, true);
                //comboBox1.Text = "";

                string countofitems;
                string Validation = "select count(*) as result from [dbo].[Tbl_Temporary_ItemDescription] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
                CRUD.RETRIEVESINGLE(Validation);
                countofitems = CRUD.dt.Rows[0]["result"].ToString();
                if (Convert.ToInt32(countofitems) >= 80)
                {
                    //--INSERT VALIDATION
                    string insert_rowcount = "INSERT INTO Tbl_Templateformat_Identification ([Transnum],[RowCount],[Section],[RemarksInput]) VALUES ('" + transactionnumber + "','80','" + lblSection.Text + "','" + txtRemarksinput.Text + "')";
                    CRUD.CUD(insert_rowcount);
                }
                else
                {
                    //--INSERT VALIDATION
                    string insert_rowcount = "INSERT INTO Tbl_Templateformat_Identification ([Transnum],[RowCount],[Section],[RemarksInput]) VALUES ('" + transactionnumber + "','30','" + lblSection.Text + "','" + txtRemarksinput.Text + "')";
                    CRUD.CUD(insert_rowcount);
                }

                //ADDITIONALS
                string checklistPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\CHECKLIST\" + transactionnumber + @"\";
                //Get file name and file path
                string checklistFileName = Path.GetFileName(this.checklistPath);
                string checklistFileExtension = Path.GetExtension(this.checklistPath);

                if (!System.IO.Directory.Exists(checklistPath))
                    System.IO.Directory.CreateDirectory(checklistPath);

                System.IO.File.Copy(this.checklistPath, checklistPath + checklistFileName.Replace(".pdf", "") + Path.GetExtension(checklistFileExtension), true);

                string insertChecklist = "Insert into ChecklistUploads (Transnum,[UploadBy],FileLink,[Date Uploaded]) values ('" + transactionnumber + "','" + CHILDFRM_REQUESTCARGO.Budgetcontroller + "','" + checklistPath + checklistFileName.Replace(".pdf", "") + Path.GetExtension(checklistFileExtension) + "','" + DateTime.Now.ToString() + "')";
                CRUD.CUD(insertChecklist);

                string othersPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\OTHERS\" + transactionnumber + @"\";
                foreach (string file in this.others)
                {
                    string othersFileName = Path.GetFileName(file);
                    string othersFileExtension = Path.GetExtension(file);

                    //Create a new target folder.
                    //If the directory already exists, this method does not create a new directory.
                    if (!System.IO.Directory.Exists(othersPath))
                        System.IO.Directory.CreateDirectory(othersPath);

                    //To copy a file to another location and
                    //overwrite the destination file if it already exists.
                    System.IO.File.Copy(file, othersPath + othersFileName, true);

                    string insertOthers = "Insert into OtherFilesUploads (Transnum,[UploadBy],FileLink,[Date Uploaded]) values ('" + transactionnumber + "','" + CHILDFRM_REQUESTCARGO.Budgetcontroller + "','" + othersPath + othersFileName.Replace(".pdf", "") + Path.GetExtension(othersFileExtension) + "','" + DateTime.Now.ToString() + "')";
                    CRUD.CUD(insertOthers);
                }

                //MessageBox.Show("File Uploaded Successfully!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //this.Close();
            }
        }

        string tempModel_to;
        string emailtos;
        string itemdescxxx;
        string APPROVETRANS;
        


        void function_Centralized_Approval()
        {
            try
            {               
                string select_cargodetailsxxx = "SELECT top 1  * FROM Tbl_Temporary_ItemDescription where BudgetController = '" + lblBudgetController.Text + "' AND Section = '" + lblSection.Text + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetailsxxx);
                itemdescxxx = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                //---> CENTRALIZED LOGIN AND APPROVAL HANDLING  <---           
                string Insert_Approval = "INSERT INTO Tbl_ApprovalTRANSACTION([TRANSACTION NUMBER],[SYSTEM ID],[SYSTEM TRANSACTION],[CASE],[DETAILS],[REQUESTOR],[REQUESTOR EMAIL],[REMARKS],[REQUEST SECTION]) " +
                                         " VALUES ('" + BPS_LOGIN.TransNUM_ApprovalHub() + "', " +
                                         " '" + 15 + "' , " +
                                         "  '" + transactionnumber + "' , " +
                                         " '2','"+ itemdescxxx + "','" + BPS_LOGIN.FullName + "','" + BPS_LOGIN.Email + "','"+CHILDFRM_REQUESTCARGO.Remarks+"','"+BPS_LOGIN.SECTION+"' ) ";
                BPS_LOGIN.CUD_Approval_Insert(Insert_Approval);

                //string select_tblApprovalHub = "Select max([TRANSACTION NUMBER]) AS TRANSNO from  Tbl_ApprovalTRANSACTION where [SYSTEM ID] = '15'";
                //BPS_LOGIN.RETRIEVESINGLE(select_tblApprovalHub);

                string select_tblApprovalHub = "Select [TRANSACTION NUMBER] AS TRANSNO from  Tbl_ApprovalTRANSACTION where [SYSTEM TRANSACTION] = '"+ transactionnumber + "'";
                BPS_LOGIN.RETRIEVESINGLE(select_tblApprovalHub);

                APPROVETRANS = BPS_LOGIN.dt.Rows[0]["TRANSNO"].ToString();

                // ---> SEND AN EMAIL OF 'FOR APPROVAL'
                StringBuilder builder2 = new StringBuilder();
                builder2.AppendLine();
                builder2.Append("<h2>[ORS] CARGO REQUEST</h2>");
                builder2.Append("<br>" + DateTime.Now);
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<font color = BLUE >Dear: Requestor's SPV,</font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Good day!<br>");
                builder2.Append("<br>");
                builder2.Append("Please view Shipment Request in ORS.<br>");
                builder2.Append("Please login to your ORS account to view the request.<br>");
                builder2.Append("<br>");
                builder2.Append("Shipment No: <b><font color = BLUE > " + transactionnumber + " </font> </b>  is now for your approval. ");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("Requested by: " + BPS_LOGIN.FullName + " (" + BPS_LOGIN.SECTION + ", " + BPS_LOGIN.COSTCODE + ") "); builder2.Append("<br>");              
                builder2.Append("<br>");
                builder2.Append("<br>");

                string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
                mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
                mailBody += "</tr>";

                string select_cargodetails = "SELECT top 1  * FROM Tbl_Temporary_ItemDescription where BudgetController = '" + lblBudgetController.Text + "' AND Section = '" + lblSection.Text + "' ";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
                itemdesc = CRUD.dt.Rows[0]["Description of Goods"].ToString();
                //foreach (DataRow rows in CRUD.dt.Rows)
                //{
                mailBody += "<tr align='Center'>";
                mailBody += "<td stlye='color:blue;'>" + lblTotalNoOfBox.Text + "</td>";
                mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";

                mailBody += "</tr>";
                //}
                mailBody += "</table>";
                builder2.Append("" + mailBody);
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("APPROVAL LINK: <a href='http://apbiphbpswb01:8080//approval-system/index.php?systemID=" + 15 + "&systemNo=" + APPROVETRANS + "&linktype=approval' > ORS APPROVAL </a> ");
                builder2.Append("<br>");
                builder2.Append("<br>");                
                builder2.Append("<br>");
                builder2.Append("Thank you!<br>");
                builder2.Append("Best Regards,");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b></font>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("History");
                builder2.Append("<br>");
                builder2.Append("Requestor "+ BPS_LOGIN.FullName + " submitted Shipment request on "+ DateTime.Now + "");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br>");
                builder2.Append("<br><b><font color=red><h4>This is an auto generated email, Do not reply!</b><br></font>");
                builder2.Append("<br>");               
                builder2.Append("<br>");
                builder2.Append("<br>").AppendLine();
                innerString = builder2.ToString();

                string selectRecipientTo = "SELECT [EMAIL ADDRESS] from [dbo].[Tbl_System_Approver_list] where [APPROVER NUMBER] = 1  AND [SYSTEM ID] = '15' AND [SECTION] = '" + lblSection.Text + "' ";
                BPS_LOGIN.RETRIEVESINGLE(selectRecipientTo);

                var emailto = BPS_LOGIN.dt.AsEnumerable().Select(row => row["EMAIL ADDRESS"].ToString());
                tempModel_to = String.Join(", ", emailto.ToArray());
                SENDEMAIL_URGENT(tempModel_to, "", "[BIPH_ORS]  - Section SPV Approval Notification");
            }

            catch (Exception Ex)
            {
                MessageBox.Show(Ex.ToString());
            }
        }

        void SENDEMAIL_URGENT(string WhoToEmail, string CC_to, string subject)
        {
            emailtos = WhoToEmail;

            if (emailtos == "")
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
                    mail.To.Add(FormatMultipleEmailAddresses(emailtos));
                    mail.CC.Add(lblRequestorsEmail.Text);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject;
                    mail.Attachments.Add(new Attachment(ollink + ".xlsx"));
                    mail.Attachments.Add(new Attachment(ollink_ + ".xlsx"));
                    mail.Body = innerString;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }

        private string FormatMultipleEmailAddresses(string emailAddresses)
        {
            var delimiters = new[] { ',', ';' };

            var addresses = emailAddresses.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            return string.Join(",", addresses);
        }


        private void lblTotalAmount_TextChanged(object sender, EventArgs e)
        {
            decimal count = Convert.ToDecimal(lblTotalAmount.Text);

            if (count > 100 && lblForEvalution.Text == "Sample")
            {
                lblLOA.Visible = true;
                lblPending.Visible = true;
            }
            else if (count > 5000 && lblForEvalution.Text == "Back to Origin")
            {
                lblLOA.Visible = true;
                lblPending.Visible = true;
            }
            else
            {
                lblLOA.Visible = false;
                lblPending.Visible = false;
            }
        }

        MailMessage mail;
        //Microsoft.Office.Interop.Excel.Application oXL;
        //Microsoft.Office.Interop.Excel._Workbook oWB;
        //Microsoft.Office.Interop.Excel._Worksheet oSheet;
        string mailBody2;
        string mailBody1;
        string innerString;
        string innerString2;
        string itemdesc;
        string tempModel_to2;
        string tempModel_to3;
        string emailtos2;
        string emailtos3;
        
        private void generate_email_forloaappllication()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<font color = BLUE >Dear: Local Group,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            // builder.Append("Please view Shipment Request in ORS.<br>");
            // builder.Append("<br>");
            builder.Append("Kindly login to your ORS account for the pending LOA application. <br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color=blue>" + transactionnumber + "</font></b>  <br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + lblBudgetController.Text + " " + "(" + BPS_LOGIN.SECTION + "," + lblLocalNumber.Text + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";



            string select_cargodetails = "SELECT top 1  * FROM Tbl_Temporary_ItemDescription where BudgetController = '" + lblBudgetController.Text + "' AND Section = '" + lblSection.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc = CRUD.dt.Rows[0]["Description of Goods"].ToString();
            //foreach (DataRow rows in CRUD.dt.Rows)
            //{
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + lblTotalNoOfBox.Text + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc + "</td>";
           
            mailBody += "</tr>";
            //}
            mailBody += "</table>";



            builder.Append("" + mailBody);
           

            builder.Append("<br>");
            //builder.Append("<br>Please print document in below link :<br>");
            //builder.Append("Link here<br>");
            builder.Append("<br>Thank you.<br>");
            builder.Append("Best Regards.<br>");
            builder.Append("<br><b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b><br></font>");
            builder.Append("<br>History :<br>");
            builder.Append("" + lblBudgetController.Text + " submitted Shipment request on " + DateTime.Now.ToString() + "<br>");                   
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();

            innerString2 = builder.ToString();

            //string selectRecipientTo1 = "SELECT [PIC Email] from Tbl_Pezagroup_LOA_Email_Masterlist";
            //CRUD.RETRIEVESINGLE(selectRecipientTo1);

            //var emailto3 = CRUD.dt.AsEnumerable().Select(row => row["EMAIL ADDRESS"].ToString());

            string selectRecipientTo = "SELECT [PIC Email] from [dbo].[Tbl_Pezagroup_LOA_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailto2 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_to2 = String.Join(", ", emailto2.ToArray());

            string selectRecipientTo2 = "SELECT [PIC Email] from [dbo].[Tbl_Admin_Email_Masterlist]";
            CRUD.RETRIEVESINGLE(selectRecipientTo2);

            var emailto3 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_to3 = String.Join(", ", emailto3.ToArray());

            SENDEMAIL_URGENT2(tempModel_to2, tempModel_to3, "[BIPH_ORS]  - Cargo Request for LOA Application Notification");
        }

        void SENDEMAIL_URGENT2(string WhoToEmail2, string CC_to2, string subject2)
        {

            emailtos2 = WhoToEmail2;
            emailtos3 = CC_to2;

            if (emailtos2 == "")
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
                    mail.To.Add(FormatMultipleEmailAddresses(emailtos2));
                    mail.CC.Add(FormatMultipleEmailAddresses(emailtos3));
                    mail.CC.Add(lblRequestorsEmail.Text);
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject2;                 
                    mail.Body = innerString2;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }

        //string mailBody2;
        //string mailBody1;
        string innerString1;
        string itemdesc1;
        string tempModel_to1;
        string emailtos1;
        private void generate_email_fornxtwd()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine();
            builder.Append("<h2>[ORS] CARGO REQUEST FOR NEXT WORKING DAYS</h2>");
            builder.Append("<br>" + DateTime.Now);
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("<font color = BLUE >Dear: Section Requestor,</font>");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("Good day!");
            builder.Append("<br>");
            builder.Append("<br>");
            builder.Append("This is to inform you that this request is for Next Working Days.<br>");
            builder.Append("Also, kindly login to your ORS account if you want to view the request.<br>");
            builder.Append("<br>");
            builder.Append("Shipment No: <b><font color=blue>" + transactionnumber + "</font></b>  <br>");
            builder.Append("<br>");
            builder.Append("Requested by: " + lblBudgetController.Text + " " + "(" + BPS_LOGIN.SECTION + "," + lblLocalNumber.Text + ")" + "  <br>");
            builder.Append("<br>");

            string mailBody = "<table width='100%' style='border:Solid 1px Black;'>";
            mailBody += "<tr style = 'background-color: #C6E0B4'> <th>[Quantity]</th> <th>[Item Description]</th>";
            mailBody += "</tr>";

            string select_cargodetails = "SELECT top 1  * FROM Tbl_Temporary_ItemDescription where BudgetController = '" + lblBudgetController.Text + "' AND Section = '" + lblSection.Text + "' ";
            CRUD.RETRIEVESINGLE_Bgw1_1(select_cargodetails);
            itemdesc1 = CRUD.dt.Rows[0]["Description of Goods"].ToString();
          
            mailBody += "<tr align='Center'>";
            mailBody += "<td stlye='color:blue;'>" + lblTotalNoOfBox.Text + "</td>";
            mailBody += "<td stlye='color:blue;'>" + itemdesc1 + "</td>";
            mailBody += "</tr>";   
            mailBody += "</table>";

            builder.Append("" + mailBody);
           
            builder.Append("<br>");
            builder.Append("<br>Thank you.<br>");
            builder.Append("Best Regards.<br>");
            builder.Append("<br><b><font color=blue>[OUTBOUND REQUEST SYSTEM]</b><br></font>");
            builder.Append("<br>History :<br>");
            builder.Append("" + lblBudgetController.Text + " submitted Shipment request on " + DateTime.Now.ToString() + "<br>");
            builder.Append("<br><b><font color=red><h4>Note : This is system generated. Do not reply.</b><br></font>").AppendLine();
            innerString1 = builder.ToString();

            string selectRecipientTo = "SELECT [PIC Email] from Tbl_Admin_Email_Masterlist";
            CRUD.RETRIEVESINGLE(selectRecipientTo);

            var emailto1 = CRUD.dt.AsEnumerable().Select(row => row["PIC Email"].ToString());
            tempModel_to1 = String.Join(", ", emailto1.ToArray());
            SENDEMAIL_URGENT1(tempModel_to1, "", "[BIPH_ORS - TEST]  - Cargo Request for Next Working Days");
        }

        void SENDEMAIL_URGENT1(string WhoToEmail1, string CC_to1, string subject1)
        {

            emailtos1 = WhoToEmail1;

            if (emailtos1 == "")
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
                    mail.To.Add(lblRequestorsEmail.Text);
                    mail.CC.Add(FormatMultipleEmailAddresses(emailtos1));                                
                    SmtpClient client = new SmtpClient();
                    client.Port = 25;
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.UseDefaultCredentials = false;
                    client.Host = "10.113.10.1";
                    mail.Subject = subject1;                   
                    mail.Body = innerString1;
                    mail.IsBodyHtml = true;
                    client.Send(mail);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error " + ex.Message);
                }

            }
        }



        private void copyAlltoClipboardsss()
        {

            //dgvComponentList.SelectAll();
            //DataObject dataObj = dgvComponentList.GetClipboardContent();
            //if (dataObj != null)
            //    Clipboard.SetDataObject(dataObj);
            dtg_fortransfer_toexcel.SelectAll();
            //Copy to clipboard
            dtg_Itemdescription.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            DataObject dataObj = dtg_fortransfer_toexcel.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        string ollink;
        string ollink_2;
        string country_origin;
        string description;
        Microsoft.Office.Interop.Excel.Application oXL;
        Microsoft.Office.Interop.Excel._Workbook oWB;      
        Microsoft.Office.Interop.Excel._Worksheet oSheet1;
        Microsoft.Office.Interop.Excel._Worksheet oSheet2;
        
        private void attachment_document()
        {

            string countofitems;
            string Validation = "select count(*) as result from [dbo].[Tbl_Temporary_ItemDescription] where SECTION = '" + BPS_LOGIN.SECTION + "' and ComputerNumber = '" + computername + "' and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
            CRUD.RETRIEVESINGLE(Validation);
            countofitems = CRUD.dt.Rows[0]["result"].ToString();
            if (Convert.ToInt32(countofitems) >= 31)

            {
                // copyAlltoClipboardsss(); // - DTG PASTE
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;

                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\ORS_Template_80.xlsx");
                

                //string currentSheet = "Sheet1";
                //Microsoft.Office.Interop.Excel.Worksheet excelWorksheet =(Microsoft.Office.Interop.Excel.Worksheet)excelSheet.get_Item(currentSheet);
                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2]; //PL
                oSheet1 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1]; //INV
                //Microsoft.Office.Interop.Excel.Range items = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[35, 2]; // - DTG PASTE
                //oSheet.Cells[4, 24] = Home.ratesss;// sum 

                string select_itemdesc = "SELECT top 1  * FROM Tbl_Temporary_ItemDescription where BudgetController = '" + lblBudgetController.Text + "' AND Section = '" + lblSection.Text + "'  and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_itemdesc);
                country_origin = CRUD.dt.Rows[0]["Country of Origin"].ToString();
                description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                oSheet1.Cells[3, 6] = transactionnumber;// 2nd Floor 
                oSheet1.Cells[3, 7] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet1.Cells[9, 2] = CHILDFRM_REQUESTCARGO.Companyname;
                oSheet1.Cells[10, 2] = CHILDFRM_REQUESTCARGO.Address;
                oSheet1.Cells[11, 2] = CHILDFRM_REQUESTCARGO.City;
                oSheet1.Cells[12, 2] = CHILDFRM_REQUESTCARGO.Country;
                oSheet1.Cells[5, 6] = CHILDFRM_REQUESTCARGO.TypeOfInvoice;
                oSheet1.Cells[13, 2] = "Contact no:" + "  " + CHILDFRM_REQUESTCARGO.Contactnumber;
                oSheet1.Cells[14, 2] = "Attention to:" + "  " + CHILDFRM_REQUESTCARGO.Contactperson;
                oSheet1.Cells[24, 1] = CHILDFRM_REQUESTCARGO.Shipmentmode;
                if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via DHL")
                {
                    oSheet1.Cells[30, 1] = "DHL";
                    oSheet1.Cells[30, 6] = "DHL";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via Fed Ex")
                {
                    oSheet1.Cells[30, 1] = "Fed Ex";
                    oSheet1.Cells[30, 6] = "Fed Ex";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Domestic via OCS")
                {
                    oSheet1.Cells[30, 1] = "OCS";
                    oSheet1.Cells[30, 6] = "OCS";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Sea Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 6] = "-";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Air Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 6] = "-";
                }
                oSheet1.Cells[27, 3] = CHILDFRM_REQUESTCARGO.Country;

                for (int i = 0; dtg_fortransfer_toexcel.RowCount > i; i++)
                {
                    oSheet1.Cells[35 + i, 2] = dtg_fortransfer_toexcel.Rows[i].Cells["Part Code"].Value.ToString();
                    oSheet1.Cells[35 + i, 3] = dtg_fortransfer_toexcel.Rows[i].Cells["Description of Goods"].Value.ToString();
                    oSheet1.Cells[35 + i, 5] = dtg_fortransfer_toexcel.Rows[i].Cells["Quantity"].Value.ToString();
                    oSheet1.Cells[35 + i, 6] = dtg_fortransfer_toexcel.Rows[i].Cells["UOM"].Value.ToString();
                    oSheet1.Cells[35 + i, 7] = dtg_fortransfer_toexcel.Rows[i].Cells["Unit Value"].Value.ToString();
                    //oSheet1.Cells[35 + i, 8] = dtg_fortransfer_toexcel.Rows[i].Cells["Total Amount"].Value.ToString();
                }

                oSheet1.Cells[122, 1] = CHILDFRM_REQUESTCARGO.Incoterms;
                oSheet1.Cells[115, 8] = "$" + CHILDFRM_REQUESTCARGO.TotalAmount;
                oSheet1.Cells[115, 5] = CHILDFRM_REQUESTCARGO.TotalQtyPcs;
                oSheet1.Cells[121, 3] = country_origin;
                oSheet1.Cells[123, 1] = txtRemarksinput.Text;

                // Set the page setup to A4
                oSheet1.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;

                oSheet2.Cells[3, 7] = transactionnumber;// 2nd Floor 
                oSheet2.Cells[3, 8] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet2.Cells[9, 2] = CHILDFRM_REQUESTCARGO.Companyname;
                oSheet2.Cells[10, 2] = CHILDFRM_REQUESTCARGO.Address;
                oSheet2.Cells[11, 2] = CHILDFRM_REQUESTCARGO.City;
                oSheet2.Cells[12, 2] = CHILDFRM_REQUESTCARGO.Country;
                oSheet2.Cells[5, 7] = CHILDFRM_REQUESTCARGO.TypeOfInvoice;
                oSheet2.Cells[13, 2] = "Contact no:" + "  " + CHILDFRM_REQUESTCARGO.Contactnumber;
                oSheet2.Cells[14, 2] = "Attention to:" + "  " + CHILDFRM_REQUESTCARGO.Contactperson;
                oSheet2.Cells[24, 1] = CHILDFRM_REQUESTCARGO.Shipmentmode;
                if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via DHL")
                {
                    oSheet2.Cells[30, 1] = "DHL";
                    oSheet2.Cells[30, 7] = "DHL";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via Fed Ex")
                {
                    oSheet2.Cells[30, 1] = "Fed Ex";
                    oSheet2.Cells[30, 7] = "Fed Ex";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Domestic via OCS")
                {
                    oSheet2.Cells[30, 1] = "OCS";
                    oSheet2.Cells[30, 7] = "OCS";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Sea Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 7] = "-";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Air Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 7] = "-";
                }

                oSheet2.Cells[27, 3] = CHILDFRM_REQUESTCARGO.Country;
                oSheet2.Cells[35, 8] = CHILDFRM_REQUESTCARGO.TotalWeight;
                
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

                oSheet2.Cells[117, 9] = CHILDFRM_REQUESTCARGO.TotalQtyPcs;
                oSheet2.Cells[118, 9] = CHILDFRM_REQUESTCARGO.TotalWeight;
                oSheet2.Cells[119, 9] = CHILDFRM_REQUESTCARGO.TotalBox;
                oSheet2.Cells[120, 9] = CHILDFRM_REQUESTCARGO.TotalVolume;
                oSheet2.Cells[130, 1] = CHILDFRM_REQUESTCARGO.Incoterms;
                oSheet2.Cells[129, 3] = country_origin;
                oSheet2.Cells[131, 1] = txtRemarksinput.Text;

                // Set the page setup to A4
                oSheet2.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
                //items.Select(); // - DTG PASTE
                //oSheet.PasteSpecial(items, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true); // - DTG PASTE
                //oSheet.Columns.AutoFit(); // - DTG PASTE

                oXL.Visible = true;
                oXL.UserControl = true;



                //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
                //oSheet.PrintOutEx();

                ollink = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\";
                

                System.IO.Directory.CreateDirectory(ollink);
                //ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
                ollink = ollink + description + "_" + transactionnumber + "";

                

                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\17_Installer\ORS\ORS Template\Cargo Request\" + description + "_" + transactionnumber + ".pdf");

                ollink_2 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + transactionnumber + ".pdf";

                string fileName1 = "" + ollink_2 + "";
                string filename = Path.GetFileName(fileName1);


                string cargo_request = "Insert into Tbl_Cargo_Label_InvoicePacking (Transnum,Cargo_Filelink,Requestor,Date_Requested)values('" + transactionnumber + "','" + ollink + Path.GetExtension(fileName1) + "','" + lblBudgetController.Text + "', '" + DateTime.Now.ToString() + "')";
                CRUD.CUD(cargo_request);

                oSheet2.SaveAs(ollink);
                oWB.Close();
                oXL.Quit();



                ////--INSERT VALIDATION
                //string insert_rowcount = "INSERT INTO Tbl_Templateformat_Identification ([Transnum],[RowCount],[Section],[RemarksInput]) VALUES ('" + transactionnumber + "','80','" + lblSection.Text + "','" + txtRemarksinput.Text + "')";
                //CRUD.CUD(insert_rowcount);
            }
            else
            {
                // copyAlltoClipboardsss(); // - DTG PASTE
                oXL = new Microsoft.Office.Interop.Excel.Application();
                oXL.Visible = false;

                oWB = oXL.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\ORS_Template_30.xlsx");

                //string currentSheet = "Sheet1";
                //Microsoft.Office.Interop.Excel.Worksheet excelWorksheet =(Microsoft.Office.Interop.Excel.Worksheet)excelSheet.get_Item(currentSheet);
                oSheet2 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[2]; //PL
                oSheet1 = (Microsoft.Office.Interop.Excel._Worksheet)oWB.Sheets[1]; //INV
                //Microsoft.Office.Interop.Excel.Range items = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[35, 2]; // - DTG PASTE
                //oSheet.Cells[4, 24] = Home.ratesss;// sum 

                string select_itemdesc = "SELECT top 1  * FROM Tbl_Temporary_ItemDescription where BudgetController = '" + lblBudgetController.Text + "' AND Section = '" + lblSection.Text + "'  and UniqueCode = '" + CHILDFRM_REQUESTCARGO.uniquecode + "'";
                CRUD.RETRIEVESINGLE_Bgw1_1(select_itemdesc);
                country_origin = CRUD.dt.Rows[0]["Country of Origin"].ToString();
                description = CRUD.dt.Rows[0]["Description of Goods"].ToString();

                oSheet2.Cells[3, 6] = transactionnumber;// 2nd Floor 
                oSheet2.Cells[3, 7] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet2.Cells[9, 2] = CHILDFRM_REQUESTCARGO.Companyname;
                oSheet2.Cells[10, 2] = CHILDFRM_REQUESTCARGO.Address;
                oSheet2.Cells[11, 2] = CHILDFRM_REQUESTCARGO.City;
                oSheet2.Cells[12, 2] = CHILDFRM_REQUESTCARGO.Country;
                oSheet2.Cells[5, 6] = CHILDFRM_REQUESTCARGO.TypeOfInvoice;
                oSheet2.Cells[13, 2] = "Contact no:" + "  " + CHILDFRM_REQUESTCARGO.Contactnumber;
                oSheet2.Cells[14, 2] = "Attention to:" + "  " + CHILDFRM_REQUESTCARGO.Contactperson;
                oSheet2.Cells[24, 1] = CHILDFRM_REQUESTCARGO.Shipmentmode;
                if(CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via DHL")
                {
                    oSheet2.Cells[30, 1] = "DHL";
                    oSheet2.Cells[30, 6] = "DHL";
                }
                else if(CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via Fed Ex")
                {
                    oSheet2.Cells[30, 1] = "Fed Ex";
                    oSheet2.Cells[30, 6] = "Fed Ex";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Domestic via OCS")
                {
                    oSheet2.Cells[30, 1] = "OCS";
                    oSheet2.Cells[30, 6] = "OCS";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Sea Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 6] = "-";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Air Freight")
                {
                    oSheet2.Cells[30, 1] = "-";
                    oSheet2.Cells[30, 6] = "-";
                }
                oSheet2.Cells[27, 3] = CHILDFRM_REQUESTCARGO.Country;
                oSheet2.Cells[72, 1] = CHILDFRM_REQUESTCARGO.Incoterms;
                //oSheet1.Cells[57, 8] = "$" + CHILDFRM_REQUESTCARGO.TotalAmount;
                //oSheet2.Cells[65, 5] = CHILDFRM_REQUESTCARGO.TotalQtyPcs;
                oSheet2.Cells[71, 3] = country_origin;
                oSheet2.Cells[73, 1] = txtRemarksinput.Text;

                oSheet1.Cells[3, 7] = transactionnumber;//2nd Floor 
                oSheet1.Cells[3, 8] = DateTime.Now.ToString("dd-MMM-yy");
                oSheet1.Cells[9, 2] = CHILDFRM_REQUESTCARGO.Companyname;
                oSheet1.Cells[10, 2] = CHILDFRM_REQUESTCARGO.Address;
                oSheet1.Cells[11, 2] = CHILDFRM_REQUESTCARGO.City;
                oSheet1.Cells[12, 2] = CHILDFRM_REQUESTCARGO.Country;
                oSheet1.Cells[5, 7] = CHILDFRM_REQUESTCARGO.TypeOfInvoice;
                oSheet1.Cells[13, 2] = "Contact no:" + "  " + CHILDFRM_REQUESTCARGO.Contactnumber;
                oSheet1.Cells[14, 2] = "Attention to:" + "  " + CHILDFRM_REQUESTCARGO.Contactperson;
                oSheet1.Cells[24, 1] = CHILDFRM_REQUESTCARGO.Shipmentmode;

                if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via DHL")
                {
                    oSheet1.Cells[30, 1] = "DHL";
                    oSheet1.Cells[30, 7] = "DHL";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Courier via Fed Ex")
                {
                    oSheet1.Cells[30, 1] = "Fed Ex";
                    oSheet1.Cells[30, 7] = "Fed Ex";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Domestic via OCS")
                {
                    oSheet1.Cells[30, 1] = "OCS";
                    oSheet1.Cells[30, 7] = "OCS";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Sea Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 7] = "-";
                }
                else if (CHILDFRM_REQUESTCARGO.Shipmentmode == "Air Freight")
                {
                    oSheet1.Cells[30, 1] = "-";
                    oSheet1.Cells[30, 7] = "-";
                }

                oSheet1.Cells[27, 3] = CHILDFRM_REQUESTCARGO.Country;
                oSheet1.Cells[35, 8] = CHILDFRM_REQUESTCARGO.TotalWeight;
                oSheet1.Cells[69, 9] = CHILDFRM_REQUESTCARGO.TotalQtyPcs;
                oSheet1.Cells[70, 9] = CHILDFRM_REQUESTCARGO.TotalWeight;
                oSheet1.Cells[71, 9] = CHILDFRM_REQUESTCARGO.TotalBox;
                oSheet1.Cells[72, 9] = CHILDFRM_REQUESTCARGO.TotalVolume;
                oSheet1.Cells[82, 1] = CHILDFRM_REQUESTCARGO.Incoterms;
                oSheet1.Cells[81, 3] = country_origin;
                oSheet1.Cells[83, 1] = txtRemarksinput.Text;


                //items.Select(); // - DTG PASTE
                //oSheet.PasteSpecial(items, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, true); // - DTG PASTE
                //oSheet.Columns.AutoFit(); // - DTG PASTE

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

                for (int i = 0; dtg_fortransferCargodetails.RowCount > i; i++)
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



                //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
                //oSheet.PrintOutEx();

                ollink = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\";

                System.IO.Directory.CreateDirectory(ollink);
                //ollink = ollink + "Cargo_Request" + transactionnumber +"_"+ DateTime.Now.ToString("dd-MM-yy");
                ollink = ollink + description + "_" + transactionnumber + "";

                oWB.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + transactionnumber + ".pdf");

                ollink_2 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + transactionnumber + ".pdf";

                string fileName1 = "" + ollink_2 + "";
                string filename = Path.GetFileName(fileName1);

                string cargo_request = "Insert into Tbl_Cargo_Label_InvoicePacking (Transnum,Cargo_Filelink,Requestor,Date_Requested)values('" + transactionnumber + "','" + ollink + Path.GetExtension(fileName1) + "','" + lblBudgetController.Text + "', '" + DateTime.Now.ToString() + "')";
                CRUD.CUD(cargo_request);

                oSheet2.SaveAs(ollink);
                oWB.Close();
                oXL.Quit();

               
                ////--INSERT VALIDATION
                //string insert_rowcount = "INSERT INTO Tbl_Templateformat_Identification ([Transnum],[RowCount],[Section],[RemarksInput]) VALUES ('" + transactionnumber + "','30','" + lblSection.Text + "','" + txtRemarksinput.Text + "')";
                //CRUD.CUD(insert_rowcount);
            }
        }

        string ollink_1;
        string ollink_;
        Microsoft.Office.Interop.Excel.Application oXL_;
        Microsoft.Office.Interop.Excel._Workbook oWB_;
        Microsoft.Office.Interop.Excel._Worksheet oSheet1_;      
        private void attachment_document_label()
        {
            // copyAlltoClipboardsss(); // - DTG PASTE
            oXL_ = new Microsoft.Office.Interop.Excel.Application();
            oXL_.Visible = false;

            oWB_ = oXL_.Workbooks.Open(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo_Label.xlsx");

            oSheet1_ = (Microsoft.Office.Interop.Excel._Worksheet)oWB_.Sheets[1];

            oSheet1_.Cells[1, 10] = CHILDFRM_REQUESTCARGO.PackageType;



            oSheet1_.Cells[12, 2] = CHILDFRM_REQUESTCARGO.Companyname;
            oSheet1_.Cells[13, 2] = CHILDFRM_REQUESTCARGO.Address;
            oSheet1_.Cells[14, 2] = CHILDFRM_REQUESTCARGO.City;
            oSheet1_.Cells[15, 2] = CHILDFRM_REQUESTCARGO.Country;
           
            
            oSheet1_.Cells[17, 2] = CHILDFRM_REQUESTCARGO.Contactperson;

            oSheet1_.Cells[18, 2] = CHILDFRM_REQUESTCARGO.Contactnumber;

            //oSheet1_.Cells[19, 2] = CHILDFRM_REQUESTCARGO.Shipmentmode;
            oSheet1_.Cells[20, 2] = CHILDFRM_REQUESTCARGO.Section;

            oSheet1_.Cells[1, 7] = CHILDFRM_REQUESTCARGO.TotalBox;
            oSheet1_.Cells[1, 9] = CHILDFRM_REQUESTCARGO.TotalBox;



            for (int i = 0; dtg_DescriptionofGoods.RowCount > i; i++)
            {
                oSheet1_.Cells[2 + i, 2] = dtg_DescriptionofGoods.Rows[i].Cells["Description of Goods"].Value.ToString();             
            }

            // Set the page setup to A4
            oSheet1_.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;


            oXL_.Visible = true;
            oXL_.UserControl = true;

            //oSheet.PrintOutEx(1, 1, int.Parse(textBox1.Text));
            //oSheet.PrintOutEx();    

            ollink_ = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\";

            System.IO.Directory.CreateDirectory(ollink_);          
            ollink_ = ollink_ + "Cargo_Label_" + transactionnumber + "";

            oWB_.ExportAsFixedFormat(Microsoft.Office.Interop.Excel.XlFixedFormatType.xlTypePDF, @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + transactionnumber + ".pdf");

            ollink_1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + transactionnumber + ".pdf";

            string fileName1 = "" + ollink_1 + "";
            string filename = Path.GetFileName(fileName1);

            string cargo_label = "Insert into Tbl_Cargo_Label (Transnum,Cargo_Fileno,Requestor,Date_Requested)values('" + transactionnumber + "','" + ollink_ + Path.GetExtension(fileName1) + "','" + lblBudgetController.Text + "', '" + DateTime.Now.ToString() + "')";
            CRUD.CUD(cargo_label);

            oSheet1_.SaveAs(ollink_);
            oWB_.Close();
            oXL_.Quit();
        }

        string TRNumber;

        private void generate_folder()
        {
            string select_itemdesc = "select * FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FOR 1st APPROVER' and [SYSTEM TRANSACTION] = '" + transactionnumber + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_itemdesc);
            TRNumber = BPS_LOGIN.dt.Rows[0]["TRANSACTION NUMBER"].ToString();

            var dir = @"\\apbiphbpswb01\file_attachment\" + TRNumber + "";  // folder location

            if (!Directory.Exists(dir))  // if it doesn't exist, create
                Directory.CreateDirectory(dir);

            string input = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + transactionnumber + ".pdf";
            int index = input.LastIndexOf("\\");

            if (index > 0)
            {
                input = input.Substring(0, index);
            }

            string fileName1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Label\" + "Cargo_Label_" + transactionnumber + ".pdf";
            string filename = Path.GetFileName(fileName1);

            string source1Path = @"" + input + "";
            string targetPath = @"\\apbiphbpswb01\file_attachment\" + TRNumber + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File = System.IO.Path.Combine(source1Path, filename); 
            string destFile = System.IO.Path.Combine(targetPath, filename);

            //--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------->> Copy File Invoice\Packing List

            string input1 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + transactionnumber + ".pdf";
            int index1 = input1.LastIndexOf("\\");
            if (index1 > 0)
            {
                input1 = input1.Substring(0, index1);
            }

            string fileName11 = @"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\Cargo Request\" + description + "_" + transactionnumber + ".pdf";
            string filename1 = Path.GetFileName(fileName11);

            string source1Path1 = @"" + input1 + "";
            string targetPath1 = @"\\apbiphbpswb01\file_attachment\" + TRNumber + @"\";
            //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            // Use Path class to manipulate file and directory paths.
            string source1File1 = System.IO.Path.Combine(source1Path1, filename1);
            string destFile1 = System.IO.Path.Combine(targetPath1, filename1);

            // To copy a folder's contents to a new location:
            // Create a new target folder.
            // If the directory already exists, this method does not create a new directory.
            System.IO.Directory.CreateDirectory(targetPath);
            System.IO.Directory.CreateDirectory(targetPath1);

            // To copy a file to another location and
            // overwrite the destination file if it already exists.
            System.IO.File.Copy(source1File, destFile, true);
            System.IO.File.Copy(source1File1, destFile1, true);

            BPS_LOGIN.Approval_Attachment(TRNumber, transactionnumber, filename, targetPath);
            BPS_LOGIN.Approval_Attachment(TRNumber, transactionnumber, filename1, targetPath1);
        }

        //string transnumremarks;
        private void btnAdditionalRemarks_Click(object sender, EventArgs e)
        {
            if(btnAdditionalRemarks.Text == "ADDITIONAL REMARKS ?")
            {
                FRM_ADDITIONALREMARKS a = new FRM_ADDITIONALREMARKS();
                //transnumremarks = 
                a.ShowDialog();
            }
            else
            {
                btnAdditionalRemarks.BackColor = Color.FromArgb(0, 135, 122);
                btnAdditionalRemarks.Text = "ADDITIONAL REMARKS ?";
                txtRemarksinput.Text = "";
                txtRemarksinput.Visible = false;
            }         
        }

        public void remarks_input()
        {
            btnAdditionalRemarks.BackColor = Color.Red;
            btnAdditionalRemarks.ForeColor = Color.White;
            btnAdditionalRemarks.Text ="CANCEL REMARKS?";
            txtRemarksinput.Visible = true;
            txtRemarksinput.Text = FRM_ADDITIONALREMARKS.remarks;
        }

        private void lblPending_Click(object sender, EventArgs e)
        {

        }

        private void panel66_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
