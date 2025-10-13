using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OBRS
{
    public partial class CHILDFRM_REQUESTDOCUMENTS : Form
    {
        public static CHILDFRM_REQUESTDOCUMENTS _instance;

        SqlConnection con = new SqlConnection("Data Source = APBIPHBPSDB02; Initial Catalog = Centralized_LOGIN_DB; Integrated Security = False; User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;");
        SqlCommand cmd;
        SqlDataAdapter da;
        public CHILDFRM_REQUESTDOCUMENTS()
        {
            _instance = this;
            InitializeComponent();
        }
     
        //-----------------------------------------------------------------------------------> Color legend validation
        private void cmbxChargeto_Click(object sender, EventArgs e)
        {          
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void cmbxIncoterms_Click(object sender, EventArgs e)
        {
           
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void cmbxCostCenter_Click(object sender, EventArgs e)
        {
           
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void cmbxBudgetController_Click(object sender, EventArgs e)
        {
           
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtPayerAccountNo_Click(object sender, EventArgs e)
        {
           
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void comboBox6_Click(object sender, EventArgs e)
        {
          
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> CmbxCharge to Enable/Disable Category 4 // Textchanged for Enabling submit button
        private void cmbxChargeto_TextChanged(object sender, EventArgs e)
        {
           
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtCountry_Click(object sender, EventArgs e)
        {
           
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void richtxtAddress_Click(object sender, EventArgs e)
        {
            
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtCity_Click(object sender, EventArgs e)
        {
            
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtPostalCode_Click(object sender, EventArgs e)
        {         
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtContactNumber_Click(object sender, EventArgs e)
        {
           
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtContactPerson_Click(object sender, EventArgs e)
        {
          
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void cmbxCompanyname3rd_Click(object sender, EventArgs e)
        {
            
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtCountry3rd_Click(object sender, EventArgs e)
        {
          
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void richtxtAddress3rd_Click(object sender, EventArgs e)
        {
            
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void cmbxCity3rd_Click(object sender, EventArgs e)
        {
          
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtPostalCode3rd_Click(object sender, EventArgs e)
        {
          
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtContactNumber3rd_Click(object sender, EventArgs e)
        {
          
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtContactPerson3rd_Click(object sender, EventArgs e)
        {
           
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtInvoiceNumber_Click(object sender, EventArgs e)
        {
            if(lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }
      
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtDescription_Click(object sender, EventArgs e)
        {
            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtQuantity_Click(object sender, EventArgs e)
        {
            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtUOM_Click(object sender, EventArgs e)
        {
            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtUnitWeight_Click(object sender, EventArgs e)
        {
            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtCountryOrigin_Click(object sender, EventArgs e)
        {
            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
        }
        //-----------------------------------------------------------------------------------> Placeholder function
        private void txtRemarks_Enter(object sender, EventArgs e)
        {
            if (txtRemarks.Text == "Insert remarks here..")
            {
                txtRemarks.Text = "";
                txtRemarks.ForeColor = Color.FromArgb(26, 44, 47);
            }
        }
        //-----------------------------------------------------------------------------------> Placeholder function
        private void txtRemarks_Leave(object sender, EventArgs e)
        {
            if (txtRemarks.Text == "")
            {
                txtRemarks.Text = "Insert remarks here..";
                txtRemarks.ForeColor = Color.DarkGray;
            }
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtRemarks_Click(object sender, EventArgs e)
        {
            bool dtg_documentdetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_DocumentsDetails where SECTION = '" + BPS_LOGIN.SECTION+"' AND BudgetController = '"+ cmbxBudgetController .Text+ "'";
            dtg_documentdetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_documentdetails == true)
            {
                panelDocumentsDetails.BackColor = Color.ForestGreen;
            }
            else
            {
                panelDocumentsDetails.BackColor = Color.DarkRed;
            }

            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Incoterms textchanged item descriptions // Textchanged for Enabling submit button
        private void cmbxIncoterms_TextChanged(object sender, EventArgs e)
        {
           
        }
        //-----------------------------------------------------------------------------------> Insert in table Documents Details
        private void btnInsert_Click(object sender, EventArgs e)
        {         
            if(cmbxBudgetController.Text == "")
            {
                MessageBox.Show("Please fill in the Budget Controller for identification of Requestor.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else
            {
                if (txtInvoiceNumber.Text == "" || txtDescription.Text == "" || txtQuantity.Text == "" || txtUOM.Text == "" || txtUnitWeight.Text == "" || txtCountryOrigin.Text == "")
                {
                    MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    string document_details = "Insert into Tbl_Temporary_DocumentsDetails ([Invoice Number],[Description/Items],Quantity,UOM,[Unit Weight],[Country of Origin],SECTION,BudgetController,Modify) values ('" + txtInvoiceNumber.Text + "','" + txtDescription.Text + "','" + txtQuantity.Text + "','" + txtUOM.Text + "','" + txtUnitWeight.Text + "','" + txtCountryOrigin.Text + "','" + BPS_LOGIN.SECTION + "','" + cmbxBudgetController.Text + "','EDIT')";
                    CRUD.CUD(document_details);
                }
                select_all_from_temporarytable_documentsdetails();
                txtInvoiceNumber.Text = "N/A";
                txtDescription.Text = "";
                txtQuantity.Text = "";
                txtUOM.Text = "";
                txtUnitWeight.Text = "";
                txtCountryOrigin.Text = "";
            }

            bool dtg_documentdetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_DocumentsDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_documentdetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_documentdetails == true)
            {
                panelDocumentsDetails.BackColor = Color.ForestGreen;
            }
            else
            {
                panelDocumentsDetails.BackColor = Color.DarkRed;
            }



            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Form load
        private void CHILDFRM_REQUESTDOCUMENTS_Load(object sender, EventArgs e)
        {
            costCenterList();

            FRM_MOTHERFORM._instance.clear_tbltemporary_documentsdetails();
            select_all_from_temporarytable_documentsdetails();
            combobox_show_noselecteindex();
            select_budgetcontroller_table();
            additems_contactperson();

            txtRequestorsEmail.Text = BPS_LOGIN.Email;
            txtSection.Text = BPS_LOGIN.SECTION;
            cmbxCostCenter.Text = BPS_LOGIN.COSTCODE;
            txtContactPerson3rd.SelectedIndex = 0;
            panelPayerDetails.BackColor = Color.Black;
            panelAdditionalInfo.BackColor = Color.Black;

        }
        //-----------------------------------------------------------------------------------> Textchanged function in Remarks // Textchanged for Enabling submit button
        private void txtRemarks_TextChanged(object sender, EventArgs e)
        {
            if(txtRemarks.Text == "Insert remarks here..")
            {
                panelCommentRemarks.BackColor = Color.DarkRed;
            }
            else if(txtRemarks.Text == "")
            {
                panelCommentRemarks.BackColor = Color.DarkRed;
            }
            else
            {
                panelCommentRemarks.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panelUploadFile.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen && panelUploadFile.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged function in Local numbers // Textchanged for Enabling submit button
        private void txtLocalNumber_TextChanged(object sender, EventArgs e)
        {

            if (txtLocalNumber.Text == "" || txtRequestorsEmail.Text == "")
            {
                panelAdditionalInfo.BackColor = Color.DarkRed;
            }
            else
            {
                panelAdditionalInfo.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Color legend validation
        private void txtLocalNumber_Click(object sender, EventArgs e)
        {

            bool dtg_documentdetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_DocumentsDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_documentdetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_documentdetails == true)
            {
                panelDocumentsDetails.BackColor = Color.ForestGreen;
            }
            else
            {
                panelDocumentsDetails.BackColor = Color.DarkRed;
            }

            if (lblNA.Visible == false)
            {
                if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
            else
            {
                panel3rdParty.BackColor = Color.Black;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (txtRemarks.Text == "Insert remarks here..")
            {
                panelCommentRemarks.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelCommentRemarks.BackColor = Color.DarkRed;
            }
            else
            {
                panelCommentRemarks.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxShipmentMode_TextChanged(object sender, EventArgs e)
        {
          
        }
        //-----------------------------------------------------------------------------------> Submit function

        public static string Shipmentmode;

        public static string Chargeto;
        public static string Incoterms;
        public static string Costcenter;
        public static string Budgetcontroller;
        public static string Payeraccountno;

        public static string Companyname;
        public static string Country;
        public static string Address;
        public static string City;
        public static string Postalcode;
        public static string Contactnumber;
        public static string Contactperson;

        public static string Companyname3rd;
        public static string Country3rd;
        public static string Address3rd;
        public static string City3rd;
        public static string Postalcode3rd;
        public static string Contactnumber3rd;
        public static string Contactperson3rd;

        public static string Remarks;

        public static string Requestemail;
        public static string Section;
        public static string Localnumber;
        public static string UrgentrequestDoc;

        public static string UploadFile;

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if(richtxtFilePath.Text == "")
            {
                if (checkUrgent.Checked == true)
                {
                    UrgentrequestDoc = "YES";
                }
                else
                {
                    UrgentrequestDoc = "NO";
                }


                Shipmentmode = cmbxShipmentMode.Text;
                //Clipboard.SetText(cmbxShipmentMode.Text);
                //Shipmentmode = Clipboard.GetText();
                Chargeto = cmbxChargeto.Text;
                //Clipboard.SetText(cmbxChargeto.Text);
                //Chargeto = Clipboard.GetText();
                Incoterms = cmbxIncoterms.Text;
                //Clipboard.SetText(cmbxIncoterms.Text);
                //Incoterms = Clipboard.GetText();
                Costcenter = cmbxCostCenter.Text;
                //Clipboard.SetText(cmbxCostCenter.Text);
                //Costcenter = Clipboard.GetText();
                Budgetcontroller = cmbxBudgetController.Text;
                //Clipboard.SetText(cmbxBudgetController.Text);
                //Budgetcontroller = Clipboard.GetText();
                Payeraccountno = txtPayerAccountNo.Text;
                //Clipboard.SetText(txtPayerAccountNo.Text);
                //Payeraccountno = Clipboard.GetText();
                Companyname = txtCompanyName.Text;
                //Clipboard.SetText(cmbxCompanyname.Text);
                //Companyname = Clipboard.GetText();
                Country = txtCountry.Text;
                //Clipboard.SetText(txtCountry.Text);
                //Country = Clipboard.GetText();
                Address = richtxtAddress.Text;
                //Clipboard.SetText(richtxtAddress.Text);
                //Address = Clipboard.GetText();
                City = txtCity.Text;
                //Clipboard.SetText(txtCity.Text);
                //City = Clipboard.GetText();
                Postalcode = txtPostalCode.Text;
                //Clipboard.SetText(txtPostalCode.Text);
                //Postalcode = Clipboard.GetText();
                Contactnumber = txtContactNumber.Text;
                //Clipboard.SetText(txtContactNumber.Text);
                //Contactnumber = Clipboard.GetText();
                Contactperson = txtContactPerson.Text;
                //Clipboard.SetText(txtContactPerson.Text);
                //Contactperson = Clipboard.GetText();
                Companyname3rd = txtCompanyname3rd.Text;
                //Clipboard.SetText(cmbxCompanyname3rd.Text);
                //Companyname3rd = Clipboard.GetText();
                Country3rd = txtCountry3rd.Text;
                //Clipboard.SetText(txtCountry3rd.Text);
                //Country3rd = Clipboard.GetText();
                Address3rd = richtxtAddress3rd.Text;
                //Clipboard.SetText(richtxtAddress3rd.Text);
                //Address3rd = Clipboard.GetText();
                City3rd = txtCity3rd.Text;
                //Clipboard.SetText(txtCity3rd.Text);
                //City3rd = Clipboard.GetText();
                Postalcode3rd = txtPostalCode3rd.Text;
                //Clipboard.SetText(txtPostalCode3rd.Text);
                //Postalcode3rd = Clipboard.GetText();
                Contactnumber3rd = txtContactNumber3rd.Text;
                //Clipboard.SetText(txtContactNumber3rd.Text);
                //Contactnumber3rd = Clipboard.GetText();
                Contactperson3rd = txtContactPerson3rd.Text;
                //Clipboard.SetText(txtContactPerson3rd.Text);
                //Contactperson3rd = Clipboard.GetText();
                Remarks = txtRemarks.Text;
                //Clipboard.SetText(txtRemarks.Text);
                //Remarks = Clipboard.GetText();
                Requestemail = txtRequestorsEmail.Text;
                //Clipboard.SetText(txtRequestorsEmail.Text);
                //Requestemail = Clipboard.GetText();
                Section = txtSection.Text;
                //Clipboard.SetText(txtSection.Text);
                //Section = Clipboard.GetText();
                Localnumber = txtLocalNumber.Text;
                //Clipboard.SetText(txtLocalNumber.Text);
                //Localnumber = Clipboard.GetText();
                UploadFile = richtxtFilePath.Text;


                FRM_REQUESTDOCUMENTS_EDITPAGE a = new FRM_REQUESTDOCUMENTS_EDITPAGE();
                a.ShowDialog();
            }
            else
            {
                if (Path.GetExtension(richtxtFilePath.Text).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    if (checkUrgent.Checked == true)
                    {
                        UrgentrequestDoc = "YES";
                    }
                    else
                    {
                        UrgentrequestDoc = "NO";
                    }


                    Shipmentmode = cmbxShipmentMode.Text;
                    //Clipboard.SetText(cmbxShipmentMode.Text);
                    //Shipmentmode = Clipboard.GetText();
                    Chargeto = cmbxChargeto.Text;
                    //Clipboard.SetText(cmbxChargeto.Text);
                    //Chargeto = Clipboard.GetText();
                    Incoterms = cmbxIncoterms.Text;
                    //Clipboard.SetText(cmbxIncoterms.Text);
                    //Incoterms = Clipboard.GetText();
                    Costcenter = cmbxCostCenter.Text;
                    //Clipboard.SetText(cmbxCostCenter.Text);
                    //Costcenter = Clipboard.GetText();
                    Budgetcontroller = cmbxBudgetController.Text;
                    //Clipboard.SetText(cmbxBudgetController.Text);
                    //Budgetcontroller = Clipboard.GetText();
                    Payeraccountno = txtPayerAccountNo.Text;
                    //Clipboard.SetText(txtPayerAccountNo.Text);
                    //Payeraccountno = Clipboard.GetText();
                    Companyname = txtCompanyName.Text;
                    //Clipboard.SetText(cmbxCompanyname.Text);
                    //Companyname = Clipboard.GetText();
                    Country = txtCountry.Text;
                    //Clipboard.SetText(txtCountry.Text);
                    //Country = Clipboard.GetText();
                    Address = richtxtAddress.Text;
                    //Clipboard.SetText(richtxtAddress.Text);
                    //Address = Clipboard.GetText();
                    City = txtCity.Text;
                    //Clipboard.SetText(txtCity.Text);
                    //City = Clipboard.GetText();
                    Postalcode = txtPostalCode.Text;
                    //Clipboard.SetText(txtPostalCode.Text);
                    //Postalcode = Clipboard.GetText();
                    Contactnumber = txtContactNumber.Text;
                    //Clipboard.SetText(txtContactNumber.Text);
                    //Contactnumber = Clipboard.GetText();
                    Contactperson = txtContactPerson.Text;
                    //Clipboard.SetText(txtContactPerson.Text);
                    //Contactperson = Clipboard.GetText();
                    Companyname3rd = txtCompanyname3rd.Text;
                    //Clipboard.SetText(cmbxCompanyname3rd.Text);
                    //Companyname3rd = Clipboard.GetText();
                    Country3rd = txtCountry3rd.Text;
                    //Clipboard.SetText(txtCountry3rd.Text);
                    //Country3rd = Clipboard.GetText();
                    Address3rd = richtxtAddress3rd.Text;
                    //Clipboard.SetText(richtxtAddress3rd.Text);
                    //Address3rd = Clipboard.GetText();
                    City3rd = txtCity3rd.Text;
                    //Clipboard.SetText(txtCity3rd.Text);
                    //City3rd = Clipboard.GetText();
                    Postalcode3rd = txtPostalCode3rd.Text;
                    //Clipboard.SetText(txtPostalCode3rd.Text);
                    //Postalcode3rd = Clipboard.GetText();
                    Contactnumber3rd = txtContactNumber3rd.Text;
                    //Clipboard.SetText(txtContactNumber3rd.Text);
                    //Contactnumber3rd = Clipboard.GetText();
                    Contactperson3rd = txtContactPerson3rd.Text;
                    //Clipboard.SetText(txtContactPerson3rd.Text);
                    //Contactperson3rd = Clipboard.GetText();
                    Remarks = txtRemarks.Text;
                    //Clipboard.SetText(txtRemarks.Text);
                    //Remarks = Clipboard.GetText();
                    Requestemail = txtRequestorsEmail.Text;
                    //Clipboard.SetText(txtRequestorsEmail.Text);
                    //Requestemail = Clipboard.GetText();
                    Section = txtSection.Text;
                    //Clipboard.SetText(txtSection.Text);
                    //Section = Clipboard.GetText();
                    Localnumber = txtLocalNumber.Text;
                    //Clipboard.SetText(txtLocalNumber.Text);
                    //Localnumber = Clipboard.GetText();
                    UploadFile = richtxtFilePath.Text;


                    FRM_REQUESTDOCUMENTS_EDITPAGE a = new FRM_REQUESTDOCUMENTS_EDITPAGE();
                    a.ShowDialog();
                }
                else
                {
                    MessageBox.Show("PDF file format only, Kindly SELECT new file in No.8 Upload File.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
            }


           
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxCostCenter_TextChanged(object sender, EventArgs e)
        {

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxBudgetController_TextChanged(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }


            if(cmbxBudgetController.SelectedIndex == 0)
            {
               
            }
            else
            {

            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtPayerAccountNo_TextChanged(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
     
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCountry_TextChanged(object sender, EventArgs e)
        {

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void richtxtAddress_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCity_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtPostalCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }


            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactNumber_TextChanged(object sender, EventArgs e)
        {
           

            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactPerson_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
      
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCountry3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void richtxtAddress3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCity3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtPostalCode3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }


            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactNumber3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactPerson3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }


            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtInvoiceNumber_TextChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen &&  panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtUOM_TextChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtUnitWeight_TextChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCountryOrigin_TextChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                }
            }
        }
        //-----------------------------------------------------------------------------------> Method Textchanged validation for enabling submit button 
        private void EnablingSubmitButton()
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panelUploadFile.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen && panelUploadFile.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button
        private void cmbxShipmentMode_Click(object sender, EventArgs e)
        {
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Generate Transaction Number
        public void select_all_from_temporarytable_documentsdetails()
        {        
            string Select_documentsdetails = "select * from [dbo].[Tbl_Temporary_DocumentsDetails] where SECTION = '"+BPS_LOGIN.SECTION+ "' AND BudgetController = '" + BPS_LOGIN.FullName + "' ";
            CRUD.RETRIEVEDTG(dtg_DocumentsDetails, Select_documentsdetails);
            this.dtg_DocumentsDetails.Columns["ID"].Visible = false;
            this.dtg_DocumentsDetails.Columns["Section"].Visible = false;
            this.dtg_DocumentsDetails.Columns["BudgetController"].Visible = false;
        }
        //-----------------------------------------------------------------------------------> Reload Function
        public void refresh_RequestDoc_form()
        {
            btnreloadme.PerformClick();
        }
        //-----------------------------------------------------------------------------------> Reload Function Invoke Method
        private void btnreloadme_Click(object sender, EventArgs e)
        {           
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_MOTHERFORM._instance.call_reqdocuments();
            }));
        }
        //-----------------------------------------------------------------------------------> Combo box auto generate budget controller
        private void combobox_show_noselecteindex()
        {
            cmbxBudgetController.Items.Clear();
            cmbxBudgetController.Items.Add(BPS_LOGIN.FullName);
            cmbxBudgetController.SelectedIndex = 0;  
            //cmbxBudgetController.Text = BPS_LOGIN.FullName;
        }
        //-----------------------------------------------------------------------------------> Combo box auto generate budget controller
        private void select_budgetcontroller_table()
        {
            CRUD.RETRIEVESINGLE("Select [Requestor Name] from [dbo].[Tbl_Requestors_Masterlist] where Section = '"+BPS_LOGIN.SECTION+"'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                cmbxBudgetController.Items.Add(itemrow["Requestor Name"].ToString());
            }
            cmbxBudgetController.SelectedIndex = 0;
        }
        //-----------------------------------------------------------------------------------> Combo box auto delete remaining data in temporary table
        private void cmbxBudgetController_SelectedIndexChanged(object sender, EventArgs e)
        {
            CRUD.RETRIEVESINGLE("Delete from [dbo].[Tbl_Temporary_DocumentsDetails] where Section = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + BPS_LOGIN.FullName + "'");
            select_all_from_temporarytable_documentsdetails();
            panelDocumentsDetails.BackColor = Color.Black;

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }
        //-----------------------------------------------------------------------------------> Keypress for unable to input character
        private void txtPayerAccountNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        //-----------------------------------------------------------------------------------> Keypress for unable to input character
        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged for auto generate info
        private void txtContactPerson_TextChanged_1(object sender, EventArgs e)
        {
            

        }
        //-----------------------------------------------------------------------------------> auto add items in company name 
        private void additems_cmbxcompanyname()
        {
            //CRUD.RETRIEVESINGLE("Select [Consignee Name] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            //foreach (DataRow itemrow in CRUD.dt.Rows)
            //{
            //    cmbxCompanyname.Items.Add(itemrow["Consignee Name"].ToString());
            //}
            //cmbxCompanyname.SelectedIndex = -1;
        }
        //-----------------------------------------------------------------------------------> Textchanged for auto generate info
        private void additems_cmbxcompanyname3rd()
        {
            //CRUD.RETRIEVESINGLE("Select [Consignee Name] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            //foreach (DataRow itemrow in CRUD.dt.Rows)
            //{
            //    txtCompanyname3rd.Items.Add(itemrow["Consignee Name"].ToString());
            //}
            //txtCompanyname3rd.SelectedIndex = -1;
        }
        //-----------------------------------------------------------------------------------> Textchanged for auto generate info
        private void txtContactPerson3rd_TextChanged_1(object sender, EventArgs e)
        {
                       
        }
      
        //-----------------------------------------------------------------------------------> Validation for input integer only
        private void txtLocalNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }
       
        //-----------------------------------------------------------------------------------> SelectedIndexChanged for auto fill details
        private void txtContactPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }

            string xcountry;
            string xaddress;
            string xcity;
            string xpostalcode;
            string xcontactnumber;
            string xcomapnyname;
            //CRUD.RETRIEVESINGLE("Select * from Tbl_ConsigneeName_Masterlist where [Contact Person] = '" + txtContactPerson.Text + "' and [Consignee Name] = '" + cmbxCompanyname.Text + "'");

            bool select_companyname = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_ConsigneeName_Masterlist where [Contact Person] = '" + txtContactPerson.Text + "'";
            select_companyname = CRUD.RETRIEVESINGLE(Validation);
            if (select_companyname == true)
            {
                xcomapnyname = CRUD.dt.Rows[0]["Consignee Name"].ToString();
                xcountry = CRUD.dt.Rows[0]["Country"].ToString();
                xaddress = CRUD.dt.Rows[0]["Address"].ToString();
                xcity = CRUD.dt.Rows[0]["City"].ToString();
                xpostalcode = CRUD.dt.Rows[0]["Postal Code"].ToString();
                xcontactnumber = CRUD.dt.Rows[0]["Contact No"].ToString();

                txtCountry.Text = xcountry;
                richtxtAddress.Text = xaddress;
                txtCity.Text = xcity;
                txtPostalCode.Text = xpostalcode;
                txtContactNumber.Text = xcontactnumber;
                txtCompanyName.Text = xcomapnyname;
            }
            else
            {
                //MessageBox.Show("Please select another companyname.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);              
            }


        }
        //-----------------------------------------------------------------------------------> SelectedIndexChanged for auto fill details
        private void txtContactPerson3rd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }


            if (lblNA.Visible == true)
            {

            }
            else
            {
                if (txtContactPerson3rd.SelectedIndex == -1)
                {

                }
                else if (txtContactPerson3rd.SelectedIndex == 0)
                {

                }
                else
                {
                    string xcountry3rd;
                    string xaddress3rd;
                    string xcity3rd;
                    string xpostalcode3rd;
                    string xcontactnumber3rd;
                    string xcompanyname3rd;


                    CRUD.RETRIEVESINGLE("Select * from Tbl_ConsigneeName_Masterlist where [Contact Person] = '" + txtContactPerson3rd.Text + "'");
                    xcountry3rd = CRUD.dt.Rows[0]["Country"].ToString();
                    xaddress3rd = CRUD.dt.Rows[0]["Address"].ToString();
                    xcity3rd = CRUD.dt.Rows[0]["City"].ToString();
                    xpostalcode3rd = CRUD.dt.Rows[0]["Postal Code"].ToString();
                    xcontactnumber3rd = CRUD.dt.Rows[0]["Contact No"].ToString();
                    xcompanyname3rd = CRUD.dt.Rows[0]["Consignee Name"].ToString();

                    txtCountry3rd.Text = xcountry3rd;
                    richtxtAddress3rd.Text = xaddress3rd;
                    txtCity3rd.Text = xcity3rd;
                    txtPostalCode3rd.Text = xpostalcode3rd;
                    txtContactNumber3rd.Text = xcontactnumber3rd;
                    txtCompanyname3rd.Text = xcompanyname3rd;
                }
            }



        }
        //-----------------------------------------------------------------------------------> SelectedIndexChanged for enabling 3rd party page
        private void cmbxChargeto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "Shipper")
            {
                lblDescription.Visible = true;
                lblDescription.Text = "[SHIPPER] - should paid by BIPH.";
            }
            else if (cmbxChargeto.Text == "Receiver")
            {
                lblDescription.Visible = true;
                lblDescription.Text = "[RECEIVER] - should paid by receiver/ consignee.";
            }
            else if (cmbxChargeto.Text == "3rd Party")
            {
                lblDescription.Visible = true;
                lblDescription.Text = "[3RD PARTY] - should paid by 3rd party involve and input payer account no. in payer  Acc. No.";
            }


            if (cmbxChargeto.Text == "3rd Party")
            {
                lblNA.Visible = false;
                txtCompanyname3rd.Enabled = true;
                txtCountry3rd.Enabled = true;
                richtxtAddress3rd.Enabled = true;
                txtCity3rd.Enabled = true;
                txtPostalCode3rd.Enabled = true;
                txtContactNumber3rd.Enabled = true;
                txtContactPerson3rd.Enabled = true;

                txtCountry3rd.Text = "";
                richtxtAddress3rd.Text = "";
                txtCity3rd.Text = "";
                txtPostalCode3rd.Text = "";
                txtContactNumber3rd.Text = "";
                txtContactPerson3rd.SelectedIndex = -1;
                txtCompanyname3rd.Text = "";

                additems_contactperson3rd();
            }
            else
            {
                lblNA.Visible = true;
                txtCompanyname3rd.Enabled = false;
                txtCountry3rd.Enabled = false;
                richtxtAddress3rd.Enabled = false;
                txtCity3rd.Enabled = false;
                txtPostalCode3rd.Enabled = false;
                txtContactNumber3rd.Enabled = false;
                txtContactPerson3rd.Enabled = false;

                panel3rdParty.BackColor = Color.Black;


                txtCompanyname3rd.Text = "N/A";
                txtCountry3rd.Text = "N/A";
                richtxtAddress3rd.Text = "N/A";
                txtCity3rd.Text = "N/A";
                txtPostalCode3rd.Text = "N/A";
                txtContactNumber3rd.Text = "N/A";
                txtContactPerson3rd.SelectedIndex = 0;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }

        //-----------------------------------------------------------------------------------> SelectedIndexChanged Incoterms
        private void cmbxIncoterms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxIncoterms.Text == "DDU")
            {
                txtPayerAccountNo.Enabled = true;
                txtPayerAccountNo.Text = "N/A";
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[DDU] DELIVERY DUTY UNPAID - all charges paid by BIPH except duties and taxes at destination.";
            }
            else if (cmbxIncoterms.Text == "EXW")
            {
                txtPayerAccountNo.Enabled = true;
                txtPayerAccountNo.Text = "N/A";
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[EXW] EX-WORKS - all charges are paid by receiver or 3rd Party.";
            }
            else if (cmbxIncoterms.Text == "FOB")
            {
                txtPayerAccountNo.Enabled = true;
                txtPayerAccountNo.Text = "N/A";
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[FOB] FREIGHT ON BOARD - BIPH will pay trucking charges from BIPH to port only.";
            }
            else if (cmbxIncoterms.Text == "DDP")
            {
                txtPayerAccountNo.Enabled = true;
                txtPayerAccountNo.Text = "N/A";
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[DDP] DELIVERY DUTY PAID - all charges are paid by BIPH.";
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }

          

        }

        private void txtCompanyName_Click(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCompanyName_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || txtContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }

        private void additems_contactperson()
        {
            CRUD.RETRIEVESINGLE("Select [Contact Person] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                txtContactPerson.Items.Add(itemrow["Contact Person"].ToString());
            }
            txtContactPerson.SelectedIndex = -1;
        }

        private void txtCompanyname3rd_Click(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }

        private void txtCompanyname3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyname3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || richtxtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || txtContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyname3rd.Text == "" || txtCountry3rd.Text == "" || richtxtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || txtContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }

        private void additems_contactperson3rd()
        {
            CRUD.RETRIEVESINGLE("Select [Contact Person] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                txtContactPerson3rd.Items.Add(itemrow["Contact Person"].ToString());
            }
            txtContactPerson3rd.SelectedIndex = -1;
        }

        private void txtContactPerson_Click_1(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }

        private void txtContactPerson3rd_Click_1(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxBudgetController.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            EnablingSubmitButton();
        }

        private void cmbxShipmentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxShipmentMode.Text == "")
            {
                panelShipMode.BackColor = Color.DarkRed;
            }
            else
            {
                panelShipMode.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }

        private void txtRequestorsEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtLocalNumber.Text == "" || txtRequestorsEmail.Text == "")
            {
                panelAdditionalInfo.BackColor = Color.DarkRed;
            }
            else
            {
                panelAdditionalInfo.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen )
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }

        private void dtg_DocumentsDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_DocumentsDetails.Rows[e.RowIndex].Cells[9].Style.BackColor = Color.FromArgb(0, 135, 122);
            dtg_DocumentsDetails.Rows[e.RowIndex].Cells[9].Style.ForeColor = Color.WhiteSmoke;
        }

        public static string dInvoiceNumber;
        public static string dDescription;
        public static string dQuantity;
        public static string dUOM;
        public static string dUnitWeight;
        public static string dCountryOfOrigin;
        public static string dSection;
        public static string dBudgetController;

        private void dtg_DocumentsDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 9)
            {
                try
                {
                    dInvoiceNumber = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Invoice Number"].Value.ToString();
                    dDescription = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Description/Items"].Value.ToString();
                    dQuantity = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                    dUOM = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["UOM"].Value.ToString();
                    dUnitWeight = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Unit Weight"].Value.ToString();
                    dCountryOfOrigin = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Country of Origin"].Value.ToString();
                    dSection = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    dBudgetController = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    FRM_EDIT_DOCUMENTDETAILS a = new FRM_EDIT_DOCUMENTDETAILS();
                    a.ShowDialog();
                }
                catch
                {

                }
            }
        }

        private void txtUnitWeight_KeyPress(object sender, KeyPressEventArgs e)
        {

        }


        string fileExt;
        string filePath;
        private void btnSelectFile_Click(object sender, EventArgs e)
        {
              OpenFileDialog file = new OpenFileDialog();//open dialog to choose file
                if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK)//if there is a file choosen by the user
                {               
                        filePath = file.FileName;//get the path of the file
                        fileExt = Path.GetExtension(filePath);//get the file extension
                        richtxtFilePath.Text = filePath;
                        richtxtFilePath.Text = richtxtFilePath.Text.Replace(".pdf.pdf", ".pdf");                                
                }              
        }

        private void btnUploadFile_Click(object sender, EventArgs e)
        {
            //if (richtxtFilePath.Text == "")
            //{
            //    MessageBox.Show("Please select File");
            //}
            //else
            //{
            //    string input = richtxtFilePath.Text;
            //    int index = input.LastIndexOf("\\");
            //    if (index > 0)
            //    {
            //        input = input.Substring(0, index);
            //    }

            //    string fileName1 = "" + richtxtFilePath.Text + "";
            //    string filename = Path.GetFileName(fileName1);

            //    string source1Path = @"" + input + "";
            //    string targetPath = @"\\apbiphsh04\B1_BIPHCommon\19_BPS\02_Application\FY2023\OUTBOUND REQUEST\UPLOADED FILES REQUEST\" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + @"\";
            //    //Console.WriteLine("The directory was created successfully at {0}.", Directory.GetCreationTime(path));
            //    //Use Path class to manipulate file and directory paths.
            //    string source1File = System.IO.Path.Combine(source1Path, filename);
            //    string destFile = System.IO.Path.Combine(targetPath, filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1));

            //    // To copy a folder's contents to a new location:
            //    // Create a new target folder.
            //    // If the directory already exists, this method does not create a new directory.
            //    System.IO.Directory.CreateDirectory(targetPath);

            //    string loa_application_form = "Insert into Tbl_LOA_Application (Transnum,[PEZA Incharge],FileLink,[Date Uploaded])values('" + FRM_UPDATE_CARGOREQUEST.transanum_to_uploadloa + "','" + FRM_UPDATE_CARGOREQUEST.name_to_uploadloa + "','" + targetPath + filename.Replace(".pdf", "") + "ORS" + Path.GetExtension(fileName1) + "','" + DateTime.Now.ToString() + "')";
            //    CRUD.CUD(loa_application_form);


            //    // To copy a file to another location and
            //    // overwrite the destination file if it already exists.
            //    System.IO.File.Copy(source1File, destFile, true);
            //    // comboBox1.Text = "";

            //    DataProgressBar.Step = 2;

            //    var progress = new Progress<int>(v =>
            //    {
            //        // so it can safely update form controls
            //        DataProgressBar.Value = v;
            //    });

            //    // Run operation in another thread
            //    await Task.Run(() => DoWork(progress));

            //    // TODO: Do something after all calculations
            //    //materialProgressBar1.Maximum = 100;    
            //    richtxtFilePath.Text = "";
            //    MessageBox.Show("File Uploaded Successfully!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    this.Close();
            //}
        }

        private void richtxtFilePath_TextChanged(object sender, EventArgs e)
        {
            if (txtLocalNumber.Text == "" || txtRequestorsEmail.Text == "")
            {
                panelAdditionalInfo.BackColor = Color.DarkRed;
            }
            else
            {
                panelAdditionalInfo.BackColor = Color.ForestGreen;
            }

            if (richtxtFilePath.Text == "")
            {
                panelUploadFile.BackColor = Color.DarkRed;
            }
            else
            {
                panelUploadFile.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
            else
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
                {
                    btnSubmit.Enabled = true;
                    btnSubmit.BackColor = Color.ForestGreen;
                    btnSubmit.ForeColor = Color.White;
                }
                else
                {
                    btnSubmit.Enabled = false;
                    btnSubmit.BackColor = Color.Silver;
                    btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }

           
        }

        private void costCenterList()
        {
            con.Open();
            cmd = new SqlCommand("SELECT DISTINCT CostCode FROM [dbo].[View_UserInfo] WHERE CostCode is not null ORDER BY CostCode ASC", con);
            cmd.ExecuteNonQuery();
            da = new SqlDataAdapter(cmd);
            DataSet dt = new DataSet();
            da.Fill(dt, "CostCode");

            cmbxCostCenter.DisplayMember = "CostCode";
            cmbxCostCenter.ValueMember = "CostCode";
            cmbxCostCenter.DataSource = dt.Tables["CostCode"];
            con.Close();
        }

    }
}
