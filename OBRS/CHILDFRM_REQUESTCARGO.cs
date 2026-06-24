using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace OBRS
{
    public partial class CHILDFRM_REQUESTCARGO : Form
    {
        public static CHILDFRM_REQUESTCARGO _instance;

        SqlConnection con = new SqlConnection("Data Source = APBIPHBPSDB02; Initial Catalog = Centralized_LOGIN_DB; Integrated Security = False; User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;");
        SqlCommand cmd;
        SqlDataAdapter da;
        public CHILDFRM_REQUESTCARGO()
        {
            _instance = this;
            InitializeComponent();
        }
        string computerName;
        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button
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
                txtCompanyName3rd.Enabled = true;
                txtCountry3rd.Enabled = true;
                txtAddress3rd.Enabled = true;
                txtCity3rd.Enabled = true;
                txtPostalCode3rd.Enabled = true;
                txtContactNumber3rd.Enabled = true;
                cmbxContactPerson3rd.Enabled = true;

                txtCountry3rd.Text = "";
                txtAddress3rd.Text = "";
                txtCity3rd.Text = "";
                txtPostalCode3rd.Text = "";
                txtContactNumber3rd.Text = "";
                cmbxContactPerson3rd.SelectedIndex = -1;
                txtCompanyName3rd.Text = "";

                additems_cmbxcontactperson3rd();
            }
            else
            {
                lblNA.Visible = true;
                txtCompanyName3rd.Enabled = false;
                txtCountry3rd.Enabled = false;
                txtAddress3rd.Enabled = false;
                txtCity3rd.Enabled = false;
                txtPostalCode3rd.Enabled = false;
                txtContactNumber3rd.Enabled = false;
                cmbxContactPerson3rd.Enabled = false;

                panel3rdParty.BackColor = Color.Black;


                txtCompanyName3rd.Text = "N/A";
                txtCountry3rd.Text = "N/A";
                txtAddress3rd.Text = "N/A";
                txtCity3rd.Text = "N/A";
                txtPostalCode3rd.Text = "N/A";
                txtContactNumber3rd.Text = "N/A";
                cmbxContactPerson3rd.SelectedIndex = 0;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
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
                txtPayerAccountNo.Text = "642289568";
                txtPayerAccountNo.Enabled = true;
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[DDU] DELIVERY DUTY UNPAID - all charges paid by BIPH except duties and taxes at destination.";
            }
            else if (cmbxIncoterms.Text == "EXW")
            {
                txtPayerAccountNo.Text = "INPUT PAYER ACCOUNT NUMBER";
                txtPayerAccountNo.Enabled = true;
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[EXW] EX-WORKS - all charges are paid by receiver or 3rd Party.";
            }
            else if (cmbxIncoterms.Text == "FOB")
            {
                txtPayerAccountNo.Text = "INPUT PAYER ACCOUNT NUMBER";
                txtPayerAccountNo.Enabled = true;
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[FOB] FREIGHT ON BOARD - BIPH will pay trucking charges from BIPH to port only.";
            }
            else if (cmbxIncoterms.Text == "DDP")
            {
                txtPayerAccountNo.Text = "642289568";
                txtPayerAccountNo.Enabled = true;
                lblAcronymDes.Visible = true;
                lblAcronymDes.Text = "[DDP] DELIVERY DUTY PAID - all charges are paid by BIPH.";
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxCostCenter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxBudgetController_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            {
                panelPayerDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelPayerDetails.BackColor = Color.ForestGreen;
            }
            enabling_button();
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button        
        private void cmbxCompanyName3rd_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lblNA.Visible == true)
            {

            }
            else
            {
                if (cmbxContactPerson3rd.SelectedIndex == -1)
                {

                }
                else if (cmbxContactPerson3rd.SelectedIndex == 0)
                {

                }
                else
                {
                    string xcountry3rd;
                    string xaddress3rd;
                    string xcity3rd;
                    string xpostalcode3rd;
                    string xcontactnumber3rd;

                    CRUD.RETRIEVESINGLE("Select * from Tbl_ConsigneeName_Masterlist where [Contact Person] = '" + cmbxContactPerson3rd.Text + "' and [Consignee Name] = '" + txtCompanyName3rd.Text + "'");

                    xcountry3rd = CRUD.dt.Rows[0]["City"].ToString();
                    xaddress3rd = CRUD.dt.Rows[0]["Address"].ToString();
                    xcity3rd = CRUD.dt.Rows[0]["City"].ToString();
                    xpostalcode3rd = CRUD.dt.Rows[0]["Postal Code"].ToString();
                    xcontactnumber3rd = CRUD.dt.Rows[0]["Contact No"].ToString();

                    txtCountry3rd.Text = xcountry3rd;
                    txtAddress3rd.Text = xaddress3rd;
                    txtCity3rd.Text = xcity3rd;
                    txtPostalCode3rd.Text = xpostalcode3rd;
                    txtContactNumber3rd.Text = xcontactnumber3rd;
                }
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxContactPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            string xcountry;
            string xaddress;
            string xcity;
            string xpostalcode;
            string xcontactnumber;
            string xcompanyname;

            CRUD.RETRIEVESINGLE("Select * from Tbl_ConsigneeName_Masterlist where [Contact Person] = '" + cmbxContactPerson.Text + "' AND [Section] = '" + BPS_LOGIN.SECTION + "'");
            xcompanyname = CRUD.dt.Rows[0]["Consignee Name"].ToString();
            xcountry = CRUD.dt.Rows[0]["Country"].ToString();
            xaddress = CRUD.dt.Rows[0]["Address"].ToString();
            xcity = CRUD.dt.Rows[0]["City"].ToString();
            xpostalcode = CRUD.dt.Rows[0]["Postal Code"].ToString();
            xcontactnumber = CRUD.dt.Rows[0]["Contact No"].ToString();

            txtCompanyName.Text = xcompanyname;
            txtCountry.Text = xcountry;
            richtxtAddress.Text = xaddress;
            txtCity.Text = xcity;
            txtPostalCode.Text = xpostalcode;
            txtContactNumber.Text = xcontactnumber;

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxContactPerson3rd_SelectedIndexChanged(object sender, EventArgs e)
        {           
            if (lblNA.Visible == true)
            {

            }
            else
            {
                if (cmbxContactPerson3rd.SelectedIndex == -1)
                {

                }
                else if (cmbxContactPerson3rd.SelectedIndex == 0)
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

                    CRUD.RETRIEVESINGLE("Select * from Tbl_ConsigneeName_Masterlist where [Contact Person] = '" + cmbxContactPerson3rd.Text + "'");
                    xcompanyname3rd = CRUD.dt.Rows[0]["Consignee Name"].ToString();
                    xcountry3rd = CRUD.dt.Rows[0]["Country"].ToString();
                    xaddress3rd = CRUD.dt.Rows[0]["Address"].ToString();
                    xcity3rd = CRUD.dt.Rows[0]["City"].ToString();
                    xpostalcode3rd = CRUD.dt.Rows[0]["Postal Code"].ToString();
                    xcontactnumber3rd = CRUD.dt.Rows[0]["Contact No"].ToString();

                    txtCompanyName3rd.Text = xcompanyname3rd;
                    txtCountry3rd.Text = xcountry3rd;
                    txtAddress3rd.Text = xaddress3rd;
                    txtCity3rd.Text = xcity3rd;
                    txtPostalCode3rd.Text = xpostalcode3rd;
                    txtContactNumber3rd.Text = xcontactnumber3rd;
                }
            }

            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Form Load
        private void CHILDFRM_REQUESTCARGO_Load(object sender, EventArgs e)
        {
            costCenterList();
            computerName = Environment.MachineName;
            FRM_MOTHERFORM._instance.clear_tbltemporary_cargodetails();
            FRM_MOTHERFORM._instance.clear_tbltemporary_itemdesc();
            select_all_tbltemporary_cargodetails();
            select_all_tbltemporary_itemdesc();
            additems_cmbxcontactperson();
            combobox_show_noselecteindex();
            additems_budgetcontroller();

            txtRequestorsEmail.Text = BPS_LOGIN.Email;
            txtSection.Text = BPS_LOGIN.SECTION;
            cmbxCostCenter.Text = BPS_LOGIN.COSTCODE;
            loadPurposeOfShipment();
            cmbxContactPerson3rd.SelectedIndex = 0;
            panelPayerDetails.BackColor = Color.Black;
            panelAdditionalInfo.BackColor = Color.Black;
            panelItemDescription.BackColor = Color.Black;
            lblRandomCode.Text = PasswordGenerator.GeneratePassword(12);

        }


        //ADDED BY LEMY 07/11/25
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
            // --------------------------------------------------------------
        }


        //-----------------------------------------------------------------------------------> Add items in cmbxbudgetcontroller
        private void additems_budgetcontroller()
        {
            CRUD.RETRIEVESINGLE("Select [Requestor Name] from [dbo].[Tbl_Requestors_Masterlist] where Section = '" + BPS_LOGIN.SECTION + "'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                cmbxBudgetController.Items.Add(itemrow["Requestor Name"].ToString());
            }
            cmbxBudgetController.SelectedIndex = 0;
        }
        //-----------------------------------------------------------------------------------> Clear items in cmbxbudgetcontroller
        private void combobox_show_noselecteindex()
        {
            cmbxBudgetController.Items.Clear();
            cmbxBudgetController.Items.Add(BPS_LOGIN.FullName);
            cmbxBudgetController.SelectedIndex = 0;
            //cmbxBudgetController.Text = BPS_LOGIN.FullName;
        }
        //-----------------------------------------------------------------------------------> Add items in cmbxContactPerson3rd
        private void additems_cmbxcontactperson3rd()
        {
            CRUD.RETRIEVESINGLE("Select [Contact Person] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                cmbxContactPerson3rd.Items.Add(itemrow["Contact Person"].ToString());
            }
            cmbxContactPerson3rd.SelectedIndex = -1;
        }
        //-----------------------------------------------------------------------------------> Add items in cmbxContactPerson
        private void additems_cmbxcontactperson()
        {
            CRUD.RETRIEVESINGLE("Select [Contact Person] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                cmbxContactPerson.Items.Add(itemrow["Contact Person"].ToString());
            }
            cmbxContactPerson.SelectedIndex = -1;
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCompanyName_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }

        private void txtCountry_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void richtxtAddress_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCity_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtPostalCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactNumber_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "" || cmbxContactPerson.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxTypeofInvoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxTypeofInvoice.Text == "No Commercial Value")
            {
                txtCompanyNameInvoice.Enabled = false;
                richtxtAddressInvoice.Enabled = false;
                txtContactNumberInvoice.Enabled = false;
                txtContactPersonInvoice.Enabled = false;

                txtCompanyNameInvoice.Text = "N/A";
                richtxtAddressInvoice.Text = "N/A";
                txtContactNumberInvoice.Text = "N/A";
                txtContactPersonInvoice.Text = "N/A";

                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }
            else
            {
                txtCompanyNameInvoice.Enabled = true;
                richtxtAddressInvoice.Enabled = true;
                txtContactNumberInvoice.Enabled = true;
                txtContactPersonInvoice.Enabled = true;

                txtCompanyNameInvoice.Text = "";
                richtxtAddressInvoice.Text = "";
                txtContactNumberInvoice.Text = "";
                txtContactPersonInvoice.Text = "";

                if (txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
                {
                    panelInvoiceDetails.BackColor = Color.DarkRed;
                }
                else
                {
                    panelInvoiceDetails.BackColor = Color.ForestGreen;
                }                   
             }

           

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Enter event for placeholder
        private void txtRemarks_Enter(object sender, EventArgs e)
        {
            if (txtRemarks.Text == "Insert full description of contents..")
            {
                txtRemarks.Text = "";
                txtRemarks.ForeColor = Color.FromArgb(26, 44, 47);
            }
        }
        //-----------------------------------------------------------------------------------> Leaqve event for placeholder
        private void txtRemarks_Leave(object sender, EventArgs e)
        {
            if (txtRemarks.Text == "")
            {
                txtRemarks.Text = "Insert full description of contents..";
                txtRemarks.ForeColor = Color.DarkGray;
            }
        }
        //-----------------------------------------------------------------------------------> Enter event for placeholder
        private void txtSpecialInstructions_Enter(object sender, EventArgs e)
        {
            if (txtSpecialInstructions.Text == "Insert Special Instructions..")
            {
                txtSpecialInstructions.Text = "";
                txtSpecialInstructions.ForeColor = Color.FromArgb(26, 44, 47);
            }
        }
        //-----------------------------------------------------------------------------------> Leaqve event for placeholder
        private void txtSpecialInstructions_Leave(object sender, EventArgs e)
        {
            if (txtSpecialInstructions.Text == "")
            {
                txtSpecialInstructions.Text = "Insert Special Instructions..";
                txtSpecialInstructions.ForeColor = Color.DarkGray;
            }
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtRemarks_TextChanged(object sender, EventArgs e)
        {
            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 


        private void loadPurposeOfShipment()
        {
            try
            {
                cmbxPurposeofShipment.SelectedIndexChanged -= cmbxPurposeofShipment_SelectedIndexChanged;

                string query = @"
            SELECT purpose 
            FROM Tbl_purpose 
            ORDER BY CAST(purpose AS VARCHAR(MAX))
        ";

                DataTable dt = new DataTable();

                using (SqlConnection con = connection.mysqldb())
                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }

                cmbxPurposeofShipment.DataSource = dt;
                cmbxPurposeofShipment.DisplayMember = "purpose";
                cmbxPurposeofShipment.ValueMember = "purpose";

                cmbxPurposeofShipment.SelectedIndex = -1;

                cmbxPurposeofShipment.SelectedIndexChanged += cmbxPurposeofShipment_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Combo load error: " + ex.Message);
            }
        }



        private void cmbxPurposeofShipment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxPurposeofShipment.SelectedIndex == -1)
            {
                panelPuposeShipment.BackColor = Color.DarkRed;
                lblForEvaluation.Text = "";
                enabling_button();
                return;
            }

            // UI validation only (no business logic here)
            if (string.IsNullOrWhiteSpace(txtSpecialInstructions.Text) ||
                txtSpecialInstructions.Text == "Insert Special Instructions.." ||
                cmbxYesorNo.Text == "")
            {
                panelPuposeShipment.BackColor = Color.DarkRed;
            }
            else
            {
                panelPuposeShipment.BackColor = Color.ForestGreen;
            }

            // ❌ REMOVE ALL HARDCODED PURPOSE LOGIC

            // Optional: show selected purpose only
            lblForEvaluation.Text = cmbxPurposeofShipment.Text;

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCompanyNameInvoice_TextChanged(object sender, EventArgs e)
        {
            if(cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void richtxtAddressInvoice_TextChanged(object sender, EventArgs e)
        {
            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactNumberInvoice_TextChanged(object sender, EventArgs e)
        {
            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactPersonInvoice_TextChanged(object sender, EventArgs e)
        {
            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtSpecialInstructions_TextChanged(object sender, EventArgs e)
        {
            if (cmbxPurposeofShipment.Text == "" || txtSpecialInstructions.Text == "Insert Special Instructions.." || cmbxYesorNo.Text == "")
            {
                panelPuposeShipment.BackColor = Color.DarkRed;
            }
            else if(cmbxPurposeofShipment.Text == "" || txtSpecialInstructions.Text == "" || cmbxYesorNo.Text == "")
            {
                panelPuposeShipment.BackColor = Color.DarkRed;
            }
            else
            {
                panelPuposeShipment.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCompanyName3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCountry3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtAddress3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtCity3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtPostalCode3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void txtContactNumber3rd_TextChanged(object sender, EventArgs e)
        {
            if (txtCompanyName3rd.Text == "N/A" || txtCountry3rd.Text == "N/A" || txtAddress3rd.Text == "N/A" || txtCity3rd.Text == "N/A" || txtPostalCode3rd.Text == "N/A" || txtContactNumber3rd.Text == "N/A" || cmbxContactPerson3rd.Text == "N/A")
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else if (txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "" || cmbxContactPerson3rd.Text == "")
            {
                panel3rdParty.BackColor = Color.DarkRed;
            }
            else
            {
                panel3rdParty.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Textchanged validation for enabling submit button 
        private void cmbxYesorNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbxPurposeofShipment.Text == "" || txtSpecialInstructions.Text == "Insert Special Instructions.." || cmbxYesorNo.Text == "")
            {
                panelPuposeShipment.BackColor = Color.DarkRed;
            }
            else
            {
                panelPuposeShipment.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }


        public class PasswordGenerator
        {
            private static Random random = new Random();
            private static string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()";

            public static string GeneratePassword(int length)
            {
                char[] password = new char[length];
                for (int i = 0; i < length; i++)
                {
                    password[i] = chars[random.Next(chars.Length)];
                }
                return new string(password);
            }
        }
        static string ReplaceSpecialCharacters(string input)
        {
            return Regex.Replace(input, @"[^a-zA-Z0-9]", "_");
        }

        string itemdescvalid;
        //-----------------------------------------------------------------------------------> Insert data in Item Description Table 
        private void btnInsertItemdescription_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            string randomNumbers = rnd.Next(1000, 10000).ToString(); // Always 4 digits
            string day = DateTime.Now.Day.ToString("00"); // Always 2 digits
            lblRandomCode2.Text = "UN" + randomNumbers + "-" + day;

            itemdescvalid = ReplaceSpecialCharacters(txtDescriptionofGoods.Text);

            if (cmbxBudgetController.Text == "")
            {
                MessageBox.Show("Please fill in the Budget Controller for identification of Requestor.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else if (txtSalesOrder.Text == "" || txtPartcode.Text == "" || txtDescriptionofGoods.Text == "" || txtQuantity.Text == "" || txtUOM.Text == "" || txtUnitValue.Text == "" || txtCurrency.Text == "" || txtCountryofOrigin.Text == "" || txtWeightItem.Text == "")
            {
                MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else
            {

                

                string document_details = "Insert into [dbo].[Tbl_Temporary_ItemDescription] ([Sales Order],[Part Code],[Description of Goods],Quantity,[UOM],[Unit Value],Currency,[Country of Origin], Section, BudgetController,Modify,Weight,ComputerNumber,UniqueCode,TempID) values ('" + txtSalesOrder.Text + "','" + txtPartcode.Text + "','" + itemdescvalid + "','" + txtQuantity.Text + "','" + txtUOM.Text + "','" + txtUnitValue.Text + "','" + txtCurrency.Text + "','" + txtCountryofOrigin.Text + "','" + BPS_LOGIN.SECTION + "','" + cmbxBudgetController.Text + "','EDIT','" + txtWeightItem.Text + "','" + computerName + "','" + lblRandomCode.Text + "','" + lblRandomCode2.Text + "')";
                    CRUD.CUD(document_details);
                    itemdescription_computations();
                    select_all_tbltemporary_itemdesc();
                    txtSalesOrder.Text = "N/A";
                    txtPartcode.Text = "-";
                    txtDescriptionofGoods.Text = "";
                    txtQuantity.Text = "";
                    txtUOM.Text = "";
                    txtUnitValue.Text = "";
                    txtCountryofOrigin.Text = "Philippines";
                    txtWeightItem.Text = "";                          
            }

            bool dtg_itemdesc = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_ItemDescription where SECTION = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computerName + "' AND [UniqueCode] = '" + lblRandomCode.Text + "'";
            dtg_itemdesc = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_itemdesc == true)
            {
                panelItemDescription.BackColor = Color.ForestGreen;
            }
            else
            {
                panelItemDescription.BackColor = Color.DarkRed;
            }
            enabling_button();
           
        }
        //-----------------------------------------------------------------------------------> select * from [dbo].[Tbl_Temporary_ItemDescription]
        public void select_all_tbltemporary_itemdesc()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Temporary_ItemDescription] where Section = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computerName + "' AND [UniqueCode] = '" + lblRandomCode.Text + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, Select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["ComputerNumber"].Visible = false;
            this.dtg_itemdescription.Columns["UniqueCode"].Visible = false;
            //this.dtg_itemdescription.Columns["UniqueCode2"].Visible = false;

        }
        //-----------------------------------------------------------------------------------> select * from [dbo].[Tbl_Temporary_ItemDescription]
        public void select_all_tbltemporary_EDITITEMDESC()
        {
            string Select_itemdescription = "select * from [dbo].[Tbl_Temporary_ItemDescription] where Section = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computerName + "' AND [UniqueCode] = '" + lblRandomCode.Text + "'";
            CRUD.RETRIEVEDTG(dtg_itemdescription, Select_itemdescription);
            this.dtg_itemdescription.Columns["ID"].Visible = false;
            this.dtg_itemdescription.Columns["Section"].Visible = false;
            this.dtg_itemdescription.Columns["BudgetController"].Visible = false;
            this.dtg_itemdescription.Columns["Total Amount"].Visible = false;
            this.dtg_itemdescription.Columns["ComputerNumber"].Visible = false;
            this.dtg_itemdescription.Columns["UniqueCode"].Visible = false;
            //this.dtg_itemdescription.Columns["UniqueCode2"].Visible = false;
            txtQtypcs.Text = FRM_EDIT_CARGOITEMDESC.xQty;
            txtTotalAmount.Text = FRM_EDIT_CARGOITEMDESC.xTotalAmount;
        }
        //-----------------------------------------------------------------------------------> select * from [dbo].[Tbl_Temporary_CargoDetails]
        public void select_all_tbltemporary_cargodetails()
        {
            string Select_cargodetails = "select * from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computerName + "' AND [UniqueCode] = '" + lblRandomCode.Text + "'";
            CRUD.RETRIEVEDTG(dtg_cargodetails, Select_cargodetails);
            this.dtg_cargodetails.Columns["Million"].Visible = false;
            this.dtg_cargodetails.Columns["ID"].Visible = false;
            this.dtg_cargodetails.Columns["Section"].Visible = false;
            this.dtg_cargodetails.Columns["BudgetController"].Visible = false;
            this.dtg_cargodetails.Columns["ComputerNumber"].Visible = false;
            this.dtg_cargodetails.Columns["UniqueCode"].Visible = false;
            //this.dtg_cargodetails.Columns["UniqueCode2"].Visible = false;
        }

        //-----------------------------------------------------------------------------------> select * from [dbo].[Tbl_Temporary_CargoDetails]
        public void select_all_tbltemporary_from_EDITCARGODETAILS()
        {
            string Select_cargodetails = "select * from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computerName + "' AND [UniqueCode] = '" + lblRandomCode.Text + "'";
            CRUD.RETRIEVEDTG(dtg_cargodetails, Select_cargodetails);
            this.dtg_cargodetails.Columns["ID"].Visible = false;
            this.dtg_cargodetails.Columns["Million"].Visible = false;
            this.dtg_cargodetails.Columns["Section"].Visible = false;
            this.dtg_cargodetails.Columns["BudgetController"].Visible = false;
            this.dtg_cargodetails.Columns["ComputerNumber"].Visible = false;
            this.dtg_cargodetails.Columns["UniqueCode"].Visible = false;
            //this.dtg_cargodetails.Columns["UniqueCode2"].Visible = false;
            txtTotalVolume.Text = FRM_EDIT_CARGODETAILS.totalvolumem3;
            txtTotalofPackages.Text = FRM_EDIT_CARGODETAILS.totalpackages;
            txtTotalWeight.Text = FRM_EDIT_CARGODETAILS.totalgrossweight;
        }
       
        //-----------------------------------------------------------------------------------> Insert data in Cargo Details
        private void btnInsertCargoDetails_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            string randomNumbers = rnd.Next(1000, 10000).ToString(); // Always 4 digits
            string day = DateTime.Now.Day.ToString("00"); // Always 2 digits
            lblRandomCode3.Text = "UN" + randomNumbers + "-" + day;

            if (cmbxBudgetController.Text == "")
            {
                MessageBox.Show("Please fill in the Budget Controller for identification of Requestor.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else if (txtNoofPackage.Text == "" || txtWeight.Text == "" || txtLength.Text == "" || txtWidth.Text == "" || txtHeight.Text == "")
            {
                MessageBox.Show("Please fill in the blanks provided.", "Reminders.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
            else
            {
                
                string cargo_details = "Insert into [dbo].[Tbl_Temporary_CargoDetails] ([No. of Packages],[Weight],[Length],Width,[Height],[Section],BudgetController,Modify,Million,ComputerNumber,UniqueCode,TempID) values ('" + txtNoofPackage.Text + "','" + txtWeight.Text + "','" + txtLength.Text + "','" + txtWidth.Text + "','" + txtHeight.Text + "','" + BPS_LOGIN.SECTION + "','" + cmbxBudgetController.Text + "','EDIT','1000000','" + computerName + "','" + lblRandomCode.Text + "','" + lblRandomCode3.Text + "')";
                CRUD.CUD(cargo_details);
                cargo_details_computations();
                select_all_tbltemporary_cargodetails();
                txtNoofPackage.Text = "";
                txtWeight.Text = "";
                txtLength.Text = "";
                txtWidth.Text = "";
                txtHeight.Text = "";               
            }

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computerName + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            
            if(cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
           
            enabling_button();
           
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void cmbxShipmentMode_Click(object sender, EventArgs e)
        {
         
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Enabling submit button panelUploadFile
        private void enabling_button()
        {
            if (lblNA.Visible == true)
            {
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelCargo.BackColor == Color.ForestGreen && panelFullDescription.BackColor == Color.ForestGreen && panelInvoiceDetails.BackColor == Color.ForestGreen && panelPuposeShipment.BackColor == Color.ForestGreen && panelItemDescription.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panelUploadFile.BackColor == Color.ForestGreen)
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
                if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelCargo.BackColor == Color.ForestGreen && panelFullDescription.BackColor == Color.ForestGreen && panelInvoiceDetails.BackColor == Color.ForestGreen && panelPuposeShipment.BackColor == Color.ForestGreen && panelItemDescription.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen && panelUploadFile.BackColor == Color.ForestGreen)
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void cmbxContactPerson_Click(object sender, EventArgs e)
        {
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
           
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCompanyName_Click(object sender, EventArgs e)
        {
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

           
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCountry_Click(object sender, EventArgs e)
        {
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void richtxtAddress_Click(object sender, EventArgs e)
        {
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCity_Click(object sender, EventArgs e)
        {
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtPostalCode_Click(object sender, EventArgs e)
        {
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtContactNumber_Click(object sender, EventArgs e)
        {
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void cmbxContactPerson3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCompanyName3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCountry3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtAddress3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCity3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtPostalCode3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtContactNumber3rd_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtRemarks_Click(object sender, EventArgs e)
        {          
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void cmbxTypeofInvoice_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtCompanyNameInvoice_Click(object sender, EventArgs e)
        {
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void richtxtAddressInvoice_Click(object sender, EventArgs e)
        {
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtContactNumberInvoice_Click(object sender, EventArgs e)
        {
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtContactPersonInvoice_Click(object sender, EventArgs e)
        {
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void cmbxPurposeofShipment_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }

            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }

          

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtSpecialInstructions_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }

            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }

          

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void cmbxYesorNo_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }

            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }

           

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtLocalNumber_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }

            if (cmbxTypeofInvoice.Text == "" || txtCompanyNameInvoice.Text == "" || richtxtAddressInvoice.Text == "" || txtContactNumberInvoice.Text == "" || txtContactPersonInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxPurposeofShipment.Text == "" || txtSpecialInstructions.Text == "" || cmbxYesorNo.Text == "")
            {
                panelPuposeShipment.BackColor = Color.DarkRed;
            }
            else
            {
                panelPuposeShipment.BackColor = Color.ForestGreen;
            }

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            bool dtg_itemdesc = false;
            string Validation1 = string.Empty;
            Validation1 = "Select * from Tbl_Temporary_ItemDescription where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_itemdesc = CRUD.RETRIEVESINGLE(Validation1);
            if (dtg_itemdesc == true)
            {
                panelItemDescription.BackColor = Color.ForestGreen;
            }
            else
            {
                panelItemDescription.BackColor = Color.DarkRed;
            }

            enabling_button();
        }
        //-----------------------------------------------------------------------------------> TextChanged validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> TextChanged validation for enabling submit button 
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
            enabling_button();
        }
        //-----------------------------------------------------------------------------------> Click validation for enabling submit button 
        private void txtRequestorsEmail_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }

            if (txtRemarks.Text == "Insert full description of contents..")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else if (txtRemarks.Text == "")
            {
                panelFullDescription.BackColor = Color.DarkRed;
            }
            else
            {
                panelFullDescription.BackColor = Color.ForestGreen;
            }

            if (cmbxTypeofInvoice.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }

            if (cmbxPurposeofShipment.Text == "")
            {
                panelInvoiceDetails.BackColor = Color.DarkRed;
            }
            else
            {
                panelInvoiceDetails.BackColor = Color.ForestGreen;
            }

            bool dtg_cargodetails = false;
            string Validation = string.Empty;
            Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
            if (dtg_cargodetails == true)
            {
                panelCargo.BackColor = Color.ForestGreen;
            }
            else
            {
                panelCargo.BackColor = Color.DarkRed;
            }

            if (cmbxPackageType.Text == "")
            {
                panelCargo.BackColor = Color.DarkRed;
            }
            else
            {
                panelCargo.BackColor = Color.ForestGreen;
            }

            bool dtg_itemdesc = false;
            string Validation1 = string.Empty;
            Validation1 = "Select * from Tbl_Temporary_ItemDescription where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
            dtg_itemdesc = CRUD.RETRIEVESINGLE(Validation1);
            if (dtg_itemdesc == true)
            {
                panelItemDescription.BackColor = Color.ForestGreen;
            }
            else
            {
                panelItemDescription.BackColor = Color.DarkRed;
            }
            enabling_button();
        }
     
        private void cargo_details_computations()
        {
            if (txtTotalofPackages.Text == "")
            {
                txtTotalofPackages.Text = txtNoofPackage.Text;
            }
            else
            {
                int NumberOfBox = Convert.ToInt32(txtNoofPackage.Text);
                int TotalNumberOfBox = Convert.ToInt32(txtTotalofPackages.Text);
                txtTotalofPackages.Text = (NumberOfBox + TotalNumberOfBox).ToString();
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

            if(txtTotalVolume.Text == "")
            {
                int million = Convert.ToInt32(1000000);
                Decimal Width = Convert.ToDecimal(txtWidth.Text);
                Decimal Length = Convert.ToDecimal(txtLength.Text);
                Decimal Height = Convert.ToDecimal(txtHeight.Text);
                int NoOfBoxx = Convert.ToInt32(txtNoofPackage.Text);            
                txtTotalVolume.Text = Math.Round(Convert.ToDecimal((Width * Length * Height) * NoOfBoxx / million), 4).ToString();              
            }
            else
            {
                int million = Convert.ToInt32(1000000);
                Decimal Width = Convert.ToDecimal(txtWidth.Text);
                Decimal Length = Convert.ToDecimal(txtLength.Text);
                Decimal Height = Convert.ToDecimal(txtHeight.Text);
                int NoOfBoxx = Convert.ToInt32(txtNoofPackage.Text);
                Decimal Total = Convert.ToDecimal(txtTotalVolume.Text);
                txtTotalVolume.Text = Math.Round(Convert.ToDecimal((Width * Length * Height) * NoOfBoxx / million + Total), 4).ToString();               
            }
        }

       


        private void itemdescription_computations()
        {
            if (txtQtypcs.Text == "")
            {
                txtQtypcs.Text = txtQuantity.Text;
            }
            else
            {
                int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
                int TotalNumberOfQty = Convert.ToInt32(txtQtypcs.Text);
                txtQtypcs.Text = (NumberOfQty + TotalNumberOfQty).ToString();
            }

            if(txtTotalAmount.Text == "")
            {
                int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
                Decimal NumberofUnitValue = Convert.ToDecimal(txtUnitValue.Text);               
                txtTotalAmount.Text = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue)), 2).ToString();



                string document_details = "Update Tbl_Temporary_ItemDescription set [Total Amount] = '" + txtTotalAmount.Text + "' where Section = '" + BPS_LOGIN.SECTION + "' and UniqueCode = '" + lblRandomCode.Text + "'";
                CRUD.CUD(document_details);
            }
            else
            {
                int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
                Decimal NumberofUnitValue = Convert.ToDecimal(txtUnitValue.Text);
                Decimal TotalProduct = Convert.ToDecimal(txtTotalAmount.Text);
                string TotalAmount2;
                txtTotalAmount.Text = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue) + TotalProduct), 2).ToString();
                TotalAmount2 = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue)), 2).ToString();             

                string document_details = "Update Tbl_Temporary_ItemDescription set [Total Amount] = '"+ TotalAmount2+"' where Section = '"+BPS_LOGIN.SECTION+"' and TempID = '" + lblRandomCode2.Text + "' ";
                CRUD.CUD(document_details);
            }           
        }

        private void cmbxPackageType_SelectedIndexChanged(object sender, EventArgs e)
        {
           

            if(cmbxPackageType.Text == "")
            {
                bool dtg_cargodetails = false;
                string Validation = string.Empty;
                Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
                dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
                if (dtg_cargodetails == true)
                {
                    panelCargo.BackColor = Color.ForestGreen;
                }
                else
                {
                    panelCargo.BackColor = Color.DarkRed;
                }
            }
            else
            {
                bool dtg_cargodetails = false;
                string Validation = string.Empty;
                Validation = "Select * from Tbl_Temporary_CargoDetails where SECTION = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + cmbxBudgetController.Text + "'";
                dtg_cargodetails = CRUD.RETRIEVESINGLE(Validation);
                if (dtg_cargodetails == true)
                {
                    panelCargo.BackColor = Color.ForestGreen;
                }
                else
                {
                    panelCargo.BackColor = Color.DarkRed;
                }
            }

            enabling_button();
        }

        private void cmbxPackageType_Click(object sender, EventArgs e)
        {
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

            if (cmbxContactPerson.Text == "" || txtCompanyName.Text == "" || txtCountry.Text == "" || richtxtAddress.Text == "" || txtCity.Text == "" || txtPostalCode.Text == "" || txtContactNumber.Text == "")
            {
                panelReceiver.BackColor = Color.DarkRed;
            }
            else
            {
                panelReceiver.BackColor = Color.ForestGreen;
            }

            if (lblNA.Visible == true)
            {
                panel3rdParty.BackColor = Color.Black;
            }
            else
            {
                if (cmbxContactPerson3rd.Text == "" || txtCompanyName3rd.Text == "" || txtCountry3rd.Text == "" || txtAddress3rd.Text == "" || txtCity3rd.Text == "" || txtPostalCode3rd.Text == "" || txtContactNumber3rd.Text == "")
                {
                    panel3rdParty.BackColor = Color.DarkRed;
                }
                else
                {
                    panel3rdParty.BackColor = Color.ForestGreen;
                }
            }
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtNoofPackage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtLength_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtWidth_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtHeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }


        private void dtg_itemdescription_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_itemdescription.Rows[e.RowIndex].Cells[10].Style.BackColor = Color.FromArgb(0, 135, 122);
            dtg_itemdescription.Rows[e.RowIndex].Cells[10].Style.ForeColor = Color.WhiteSmoke;
        }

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

        public static string TypeOfInvoice;
        public static string CompanyNameInvoice;
        public static string AddressInvoice;
        public static string ContactNumberInvoice;
        public static string ContactPersonInvoice;

        public static string TotalBox;
        public static string TotalQtyPcs;
        public static string TotalWeight;
        public static string TotalVolume;      
        public static string PackageType;


        public static string ForEvaluation;
        public static string SpecialInstruction;
        public static string YesorNo;

       
        public static string Remarks;
        public static string Requestemail;
        public static string Section;
        public static string Localnumber;

        public static string TotalAmount;

        public static string UrgentRequest;
        public static string UploadFile;

        public static string computerno;
        public static string uniquecode;
        public static string targetdate;


        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Path.GetExtension(richtxtFilePath.Text).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                double weight;
                double totalamount;
                weight = Convert.ToDouble(txtTotalWeight.Text);
                totalamount = Convert.ToDouble(txtTotalAmount.Text);
                if (weight < 0.5)
                {
                    MessageBox.Show("Total weight must be at least 0.5", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                else if (totalamount < 1)
                {
                    MessageBox.Show("Total amount must be at least 1", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                else if (txtPayerAccountNo.Text == "INPUT PAYER ACCOUNT NUMBER")
                {
                    MessageBox.Show("Please input correct payer account number.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    return;
                }
                else
                {
                    MessageBox.Show("Please ensure that the correct target date is selected in the date picker below before submitting your request.", "Notice.", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (checkUrgent.Checked == true)
                    {
                        UrgentRequest = "YES";
                    }
                    else
                    {
                        UrgentRequest = "NO";
                    }

                    TotalBox = txtTotalofPackages.Text;
                    TotalQtyPcs = txtQtypcs.Text;
                    TotalWeight = txtTotalWeight.Text;
                    TotalVolume = txtTotalVolume.Text;

                    Shipmentmode = cmbxShipmentMode.Text;
                    Chargeto = cmbxChargeto.Text;
                    Incoterms = cmbxIncoterms.Text;
                    Costcenter = cmbxCostCenter.Text;
                    Budgetcontroller = cmbxBudgetController.Text;
                    Payeraccountno = txtPayerAccountNo.Text;
                    Companyname = txtCompanyName.Text;
                    Country = txtCountry.Text;
                    Address = richtxtAddress.Text;
                    City = txtCity.Text;
                    Postalcode = txtPostalCode.Text;
                    Contactnumber = txtContactNumber.Text;
                    Contactperson = cmbxContactPerson.Text;

                    Contactperson3rd = cmbxContactPerson3rd.Text;
                    Companyname3rd = txtCompanyName3rd.Text;
                    Country3rd = txtCountry3rd.Text;
                    Address3rd = txtAddress3rd.Text;
                    City3rd = txtCity3rd.Text;
                    Postalcode3rd = txtPostalCode3rd.Text;
                    Contactnumber3rd = txtContactNumber3rd.Text;

                    TypeOfInvoice = cmbxTypeofInvoice.Text;
                    CompanyNameInvoice = txtCompanyNameInvoice.Text;
                    AddressInvoice = richtxtAddressInvoice.Text;
                    ContactNumberInvoice = txtContactNumberInvoice.Text;
                    ContactPersonInvoice = txtContactPersonInvoice.Text;

                    ForEvaluation = cmbxPurposeofShipment.Text;
                    SpecialInstruction = txtSpecialInstructions.Text;
                    YesorNo = cmbxYesorNo.Text;

                    PackageType = cmbxPackageType.Text;
                    Remarks = txtRemarks.Text;
                    Requestemail = txtRequestorsEmail.Text;
                    Section = txtSection.Text;
                    Localnumber = txtLocalNumber.Text;

                    TotalAmount = txtTotalAmount.Text;
                    UploadFile = richtxtFilePath.Text;
                    targetdate = datetimeTarget.Text;

                    computerno = dtg_itemdescription.Rows[0].Cells[14].Value.ToString(); // Gets value from row 0, column 1
                    uniquecode = dtg_itemdescription.Rows[0].Cells[15].Value.ToString();

                    FRM_CARGO_VIEWPAGE a = new FRM_CARGO_VIEWPAGE(checklistPath.Text, additionalFilesArray);
                    a.ShowDialog();
                    FRM_MOTHERFORM.newrequest = true;
                }
            }
            else
            {
                MessageBox.Show("PDF file format only, Kindly SELECT new file in No.8 Upload File.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return;
            }
      
        }

        public void refresh_cargo_form()
        {
            btnreloadcargo.PerformClick();
        }

        private void btnreloadcargo_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_MOTHERFORM._instance.call_cargo();
            }));
        }

       

        public static string xxSalesOrder;
        public static string xxPartCode;
        public static string xxDescription;
        public static string xxQuantity;
        public static string xxUOM;
        public static string xxUnitValue;
        public static string xxCurrency;
        public static string xxCountryofOrigin;
        public static string xxModify;
        public static string xxSection;
        public static string xxBudgetController;
        public static string xxWeightItem;
        public static string xxUniquecode;
        public static string TempID;


        private void dtg_itemdescription_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 10)
            {
                try
                {

                    xxSalesOrder = dtg_itemdescription.Rows[e.RowIndex].Cells["Sales Order"].Value.ToString();
                    xxPartCode = dtg_itemdescription.Rows[e.RowIndex].Cells["Part Code"].Value.ToString();
                    xxDescription = dtg_itemdescription.Rows[e.RowIndex].Cells["Description of Goods"].Value.ToString();
                    xxQuantity = dtg_itemdescription.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                    xxUOM = dtg_itemdescription.Rows[e.RowIndex].Cells["UOM"].Value.ToString();
                    xxUnitValue = dtg_itemdescription.Rows[e.RowIndex].Cells["Unit Value"].Value.ToString();
                    xxCurrency = dtg_itemdescription.Rows[e.RowIndex].Cells["Currency"].Value.ToString();
                    xxCountryofOrigin = dtg_itemdescription.Rows[e.RowIndex].Cells["Country of Origin"].Value.ToString();                  
                    xxSection = dtg_itemdescription.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    xxBudgetController = dtg_itemdescription.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    xxWeightItem = dtg_itemdescription.Rows[e.RowIndex].Cells["Weight"].Value.ToString();
                    TempID = dtg_itemdescription.Rows[e.RowIndex].Cells["TempID"].Value.ToString();

                    FRM_EDIT_CARGOITEMDESC a = new FRM_EDIT_CARGOITEMDESC();
                    a.ShowDialog();
                }
                catch
                {

                }
            }
        }

        private void txtUnitValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        public static string NoofBox;
        public static string xWeight;
        public static string xLength;
        public static string xWidth;
        public static string xHeight;
        public static string xSection;
        public static string xBudgetController;
        public static string xxTempID;


        private void dtg_cargodetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6)
            {
                try
                {
                    NoofBox = dtg_cargodetails.Rows[e.RowIndex].Cells["No. of Packages"].Value.ToString();
                    xWeight = dtg_cargodetails.Rows[e.RowIndex].Cells["Weight"].Value.ToString();
                    xLength = dtg_cargodetails.Rows[e.RowIndex].Cells["Length"].Value.ToString();
                    xWidth = dtg_cargodetails.Rows[e.RowIndex].Cells["Width"].Value.ToString();
                    xHeight = dtg_cargodetails.Rows[e.RowIndex].Cells["Height"].Value.ToString();
                    xSection = dtg_cargodetails.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                    xBudgetController = dtg_cargodetails.Rows[e.RowIndex].Cells["BudgetController"].Value.ToString();
                    xxTempID = dtg_cargodetails.Rows[e.RowIndex].Cells["TempID"].Value.ToString();


                    FRM_EDIT_CARGODETAILS a = new FRM_EDIT_CARGODETAILS();
                    a.ShowDialog();
                }
                catch
                {

                }
            }
        }

        private void dtg_cargodetails_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_cargodetails.Rows[e.RowIndex].Cells[6].Style.BackColor = Color.FromArgb(0, 135, 122);
            dtg_cargodetails.Rows[e.RowIndex].Cells[6].Style.ForeColor = Color.WhiteSmoke;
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
            enabling_button();
        }

        private void txtDescriptionofGoods_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        
        private void txtAddress3rd_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '_') && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void richtxtAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '_') && !char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        string additionalFilePath;
        string additionalFileExt;
        string[] additionalFilesArray;
        private void additionalFileUploadSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.Multiselect = true;
            file.Filter = "All Files (*.*)|*.*"; // optional filter

            if (file.ShowDialog() == DialogResult.OK)
            {
                // store all selected file paths
                string[] selectedFiles = file.FileNames;

                // store all selected file names
                additionalFilesArray = file.FileNames;

                // Example: join them into one display string
                additionalFilePath = string.Join(", ", selectedFiles);

                // If you want to store extensions of all selected files
                additionalFileExt = string.Join(", ", selectedFiles.Select(Path.GetExtension));

                // Show them in your textbox (or however you display it)
                additionalFileUpload.Text = additionalFilePath.Replace(".pdf.pdf", ".pdf");
            }
        }


        private void additionalFileUpload_TextChanged(object sender, EventArgs e)
        {
            if (txtLocalNumber.Text == "" || txtRequestorsEmail.Text == "")
            {
                panelAdditionalInfo.BackColor = Color.DarkRed;
            }
            else
            {
                panelAdditionalInfo.BackColor = Color.ForestGreen;
            }

            if (additionalFileUpload.Text == "")
            {
                additionalFilePanel.BackColor = Color.DarkRed;
            }
            else
            {
                additionalFilePanel.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }

        private void label97_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        string checklistExt;
        string checklistFilePath;
        private void checklistSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog file = new OpenFileDialog();
            file.Multiselect = false;
            file.Filter = "All Files (*.*)|*.*"; // optional filter

            if (file.ShowDialog() == DialogResult.OK)
            {
                checklistFilePath = file.FileName;//get the path of the file
                checklistExt = Path.GetExtension(checklistFilePath);//get the file extension
                checklistPath.Text = checklistFilePath;
                checklistPath.Text = checklistPath.Text.Replace(".pdf.pdf", ".pdf");
            }
        }

        private void checklistPath_TextChanged(object sender, EventArgs e)
        {
            if (txtLocalNumber.Text == "" || txtRequestorsEmail.Text == "")
            {
                panelAdditionalInfo.BackColor = Color.DarkRed;
            }
            else
            {
                panelAdditionalInfo.BackColor = Color.ForestGreen;
            }

            if (checklistSelect.Text == "")
            {
                checklistPanel.BackColor = Color.DarkRed;
            }
            else
            {
                checklistPanel.BackColor = Color.ForestGreen;
            }
            enabling_button();
        }
    }
}
