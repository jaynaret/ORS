using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;

namespace OBRS
{
    public partial class RevisionHistory_EditDocs : Form
    {
        public RevisionHistory_EditDocs()
        {
            InitializeComponent();
            
        }

        private void RevisionHistory_EditDocs_Load(object sender, EventArgs e)
        {
            string controller = FRM_DOCUMENTS_VIEWINGPAGE.bugdetcontrollpic;
            string invoice = FRM_DOCUMENTS_VIEWINGPAGE.invoicedocs;
            string shipx = FRM_DOCUMENTS_VIEWINGPAGE.shipmentmdx;
            string chargex = FRM_DOCUMENTS_VIEWINGPAGE.chargetox;
            string incox = FRM_DOCUMENTS_VIEWINGPAGE.incotermsx;
            string costx = FRM_DOCUMENTS_VIEWINGPAGE.costcenterx;
            string payerx = FRM_DOCUMENTS_VIEWINGPAGE.payeraccnox;
            string compax = FRM_DOCUMENTS_VIEWINGPAGE.compnynamex;
            string countx = FRM_DOCUMENTS_VIEWINGPAGE.countryx;
            string citx = FRM_DOCUMENTS_VIEWINGPAGE.cityx;
            string cntctperx = FRM_DOCUMENTS_VIEWINGPAGE.cntctprsonx;
            string postalx = FRM_DOCUMENTS_VIEWINGPAGE.postalcdex;
            string contctnox = FRM_DOCUMENTS_VIEWINGPAGE.cntctnox;
            string addrex = FRM_DOCUMENTS_VIEWINGPAGE.addressx;
            string compax3 = FRM_DOCUMENTS_VIEWINGPAGE.compnynamex3rd;
            string countx3 = FRM_DOCUMENTS_VIEWINGPAGE.countryx3rd;
            string citx3 = FRM_DOCUMENTS_VIEWINGPAGE.cityx3rd;
            string cntctperx3 = FRM_DOCUMENTS_VIEWINGPAGE.cntctprsonx3rd;
            string postalx3 = FRM_DOCUMENTS_VIEWINGPAGE.postalcdex3rd;
            string contctnox3 = FRM_DOCUMENTS_VIEWINGPAGE.cntctnox3rd;
            string addrex3 = FRM_DOCUMENTS_VIEWINGPAGE.addressx3rd;
            string cmmntx = FRM_DOCUMENTS_VIEWINGPAGE.cmmentsx;
            string reqemx = FRM_DOCUMENTS_VIEWINGPAGE.reqemailaddx;
            string datex = FRM_DOCUMENTS_VIEWINGPAGE.dateRecx;
            string sectx = FRM_DOCUMENTS_VIEWINGPAGE.sectionx;
            string localx = FRM_DOCUMENTS_VIEWINGPAGE.localnumx;
            
            //--budgetcontroller
            if (!cmbxBudgetController.Items.Contains(controller))
            {
                cmbxBudgetController.Items.Add(controller);
            }
            //--shipmentmode
            if (!cmbxShipmentMode.Items.Contains(shipx))
            {
                cmbxShipmentMode.Items.Add(shipx);
            }
            //--chargeto
            if (!cmbxChargeto.Items.Contains(chargex))
            {
                cmbxChargeto.Items.Add(chargex);
            }
            //--incotemrs
            if (!cmbxIncoterms.Items.Contains(incox))
            {
                cmbxIncoterms.Items.Add(incox);
            }
            //--costcenter
            if (!cmbxCostCenter.Items.Contains(costx))
            {
                cmbxCostCenter.Items.Add(costx);
            }
            //--contactperson
            //if (!txtContactPerson.Items.Contains(cntctperx))
            //{
            //    txtContactPerson.Items.Add(cntctperx);
            //}
            //--contactperson3rd
            if (!txtContactPerson3rd.Items.Contains(cntctperx3))
            {
                txtContactPerson3rd.Items.Add(cntctperx3);
            }          

            cmbxBudgetController.Text = controller;
            lblTransacNum.Text = invoice;
            cmbxShipmentMode.Text = shipx;
            cmbxChargeto.Text = chargex;
            cmbxIncoterms.Text = incox;
            cmbxCostCenter.Text = costx;
            txtPayerAccountNo.Text = payerx;
            txtContactPerson.Text = cntctperx;
            txtContactPerson3rd.Text = cntctperx3;
            txtRemarks.Text = cmmntx;
            txtRequestorsEmail.Text = reqemx;
            txtSection.Text = sectx;
            txtLocalNumber.Text = localx;
            textBox18.Text = datex;

            txtPostalCode.Text = postalx;
            txtContactNumber.Text = contctnox;
            txtCity.Text = citx;
            txtCompanyName.Text = compax;
            txtCountry.Text = countx;
            richtxtAddress.Text = addrex;

            string select_documentdetails = "SELECT * FROM [dbo].[Tbl_Masterlist_Document_Details] WHERE [TransacNum] = '" + lblTransacNum.Text+"' AND [Section] = '"+ txtSection .Text+ "' AND [BudgetController] = '"+ cmbxBudgetController.Text + "'";
            CRUD.RETRIEVEDTG(dtg_DocumentsDetails,select_documentdetails);
            //this.dtg_DocumentsDetails.Columns["ID"].Visible = false;
            this.dtg_DocumentsDetails.Columns["Section"].Visible = false;
            this.dtg_DocumentsDetails.Columns["BudgetController"].Visible = false;
            this.dtg_DocumentsDetails.Columns["RequestType"].Visible = false;
            this.dtg_DocumentsDetails.Columns["TransacNum"].Visible = false;
            this.dtg_DocumentsDetails.Columns["Modify"].Visible = false;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void cmbxShipmentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void cmbxChargeto_SelectedIndexChanged(object sender, EventArgs e)
        {           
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
        }

        public void additems_contactperson3rd()
        {
            CRUD.RETRIEVESINGLE("Select [Contact Person] from Tbl_ConsigneeName_Masterlist where Section = '" + BPS_LOGIN.SECTION + "'");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                txtContactPerson3rd.Items.Add(itemrow["Contact Person"].ToString());
            }
            txtContactPerson3rd.SelectedIndex = -1;
        }

        private void cmbxCostCenter_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void cmbxIncoterms_TextChanged(object sender, EventArgs e)
        {
            //if (cmbxChargeto.Text == "" || cmbxIncoterms.Text == "" || cmbxCostCenter.Text == "" || cmbxBudgetController.Text == "" || txtPayerAccountNo.Text == "")
            //{
            //    panelPayerDetails.BackColor = Color.DarkRed;
            //}
            //else
            //{
            //    panelPayerDetails.BackColor = Color.ForestGreen;
            //}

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

            //if (lblNA.Visible == true)
            //{
            //    if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
            //    {
            //        btnSubmit.Enabled = true;
            //        btnSubmit.BackColor = Color.ForestGreen;
            //        btnSubmit.ForeColor = Color.White;
            //    }
            //    else
            //    {
            //        btnSubmit.Enabled = false;
            //        btnSubmit.BackColor = Color.Silver;
            //        btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
            //    }
            //}
            //else
            //{
            //    if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
            //    {
            //        btnSubmit.Enabled = true;
            //        btnSubmit.BackColor = Color.ForestGreen;
            //        btnSubmit.ForeColor = Color.White;
            //    }
            //    else
            //    {
            //        btnSubmit.Enabled = false;
            //        btnSubmit.BackColor = Color.Silver;
            //        btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
            //    }
            //}
        }

        private void cmbxBudgetController_SelectedIndexChanged(object sender, EventArgs e)
        {
            CRUD.RETRIEVESINGLE("Delete from [dbo].[Tbl_Temporary_DocumentsDetails] where Section = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '" + BPS_LOGIN.FullName + "'");


            //selecting temporary cargo details---------------------------------------------------------
            //selecting temporary cargo details---------------------------------------------------------
            //selecting temporary cargo details---------------------------------------------------------
            //selecting temporary cargo details---------------------------------------------------------
            //select_all_from_temporarytable_documentsdetails();
            
 
            //panelDocumentsDetails.BackColor = Color.Black;

            //if (lblNA.Visible == true)
            //{
            //    if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen)
            //    {
            //        btnSubmit.Enabled = true;
            //        btnSubmit.BackColor = Color.ForestGreen;
            //        btnSubmit.ForeColor = Color.White;
            //    }
            //    else
            //    {
            //        btnSubmit.Enabled = false;
            //        btnSubmit.BackColor = Color.Silver;
            //        btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
            //    }
            //}
            //else
            //{
            //    if (panelShipMode.BackColor == Color.ForestGreen && panelPayerDetails.BackColor == Color.ForestGreen && panelReceiver.BackColor == Color.ForestGreen && panelDocumentsDetails.BackColor == Color.ForestGreen && panelCommentRemarks.BackColor == Color.ForestGreen && panelAdditionalInfo.BackColor == Color.ForestGreen && panel3rdParty.BackColor == Color.ForestGreen)
            //    {
            //        btnSubmit.Enabled = true;
            //        btnSubmit.BackColor = Color.ForestGreen;
            //        btnSubmit.ForeColor = Color.White;
            //    }
            //    else
            //    {
            //        btnSubmit.Enabled = false;
            //        btnSubmit.BackColor = Color.Silver;
            //        btnSubmit.ForeColor = Color.FromArgb(64, 64, 64);
            //    }
            //}
        }

        private void txtPayerAccountNo_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtContactPerson_SelectedIndexChanged(object sender, EventArgs e)
        {           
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

        private void dtg_DocumentsDetails_KeyDown(object sender, KeyEventArgs e)
        {
           
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Prevent default behavior (move to next row)

                // Commit the current cell edit
                dtg_DocumentsDetails.EndEdit();

                // Optionally, update your database or data source here
                int rowIndex = dtg_DocumentsDetails.CurrentCell.RowIndex;
                int columnIndex = dtg_DocumentsDetails.CurrentCell.ColumnIndex;

                var newValue = dtg_DocumentsDetails.Rows[rowIndex].Cells[columnIndex].Value?.ToString();

                // Example: update a list or call your SQL update here
                UpdateCellData(rowIndex, columnIndex, newValue);
            }
        }

        private void UpdateCellData(int rowIndex, int columnIndex, string newValue)
        {
            //// Get the column name you're updating
            //string columnName = dtg_DocumentsDetails.Columns[columnIndex].Name;

            //// Get the primary key (e.g., "ID") of the row for WHERE clause
            //string idValue = dtg_DocumentsDetails.Rows[rowIndex].Cells["ID"].Value.ToString();

            //// Prepare the UPDATE query
            //string query = $"UPDATE [dbo].[Tbl_Masterlist_Document_Details] SET [{columnName}] = @newValue WHERE ID = @id";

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

            // Get the column name you're updating
            string columnName = dtg_DocumentsDetails.Columns[columnIndex].Name;

            // Skip updating if the column is "Description" or "Items"
            if (columnName == "Description/Items")
            {
                MessageBox.Show($"Updating the '{columnName}' column is not allowed.", "Invalid Action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Get the primary key (e.g., "ID") of the row for WHERE clause
            string idValue = dtg_DocumentsDetails.Rows[rowIndex].Cells["ID"].Value.ToString();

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

        public static string invoicedocs;
        public static string descitemsdocs;
        public static string quantitydocs;
        public static string uomdocs;
        public static string unitweightdocs;
        public static string countryorigindocs;

        private void dtg_DocumentsDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Make sure the clicked row and column are valid
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                try
                {
                    invoicedocs = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Invoice Number"].Value.ToString();
                    descitemsdocs = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Description/Items"].Value.ToString();
                    quantitydocs = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Quantity"].Value.ToString();
                    uomdocs = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["UOM"].Value.ToString();
                    unitweightdocs = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Unit Weight"].Value.ToString();
                    countryorigindocs = dtg_DocumentsDetails.Rows[e.RowIndex].Cells["Country of Origin"].Value.ToString();
                }
                catch
                {

                }
            }                  
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtRemarks.Text == "")
            {
                MessageBox.Show("Kindly input remarks.", "Confirmation.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if(txtPayerAccountNo.Text == "N/A")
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
                    string update_documentdetails = "UPDATE [dbo].[Tbl_Masterlist_Request_Documents] SET [ShipmentMode] = '" + cmbxShipmentMode.Text + "',[ChargeTo] = '" + cmbxChargeto.Text + "',[Incoterms] = '" + cmbxIncoterms.Text + "',[CostCenter] = '" + cmbxCostCenter.Text + "',[BudgetController] = '" + cmbxBudgetController.Text + "',[PayerAccountNo] = '" + txtPayerAccountNo.Text + "',[CompanyName] = '" + txtCompanyName.Text + "',[Country] = '" + txtCountry.Text + "',[Address] = '" + richtxtAddress.Text + "',[City] = '" + txtCity.Text + "',[PostalCode] = '" + txtPostalCode.Text + "',[ContactNumber] = '" + txtContactNumber.Text + "',[ContactPerson] = '" + txtContactPerson.Text + "',[CompanyName3rdParty] = '" + txtCompanyname3rd.Text + "',[Country3rdParty] = '" + txtCountry3rd.Text + "',[Address3rdParty] = '" + richtxtAddress3rd.Text + "',[City3rdParty] = '" + txtCity3rd.Text + "',[PostalCode3rdParty] = '" + txtPostalCode3rd.Text + "',[ContactNumber3rdParty] = '" + txtContactNumber3rd.Text + "',[ContactPerson3rdParty] = '" + txtContactPerson3rd.Text + "',[Remarks] = '" + txtRemarks.Text + "' WHERE [TransacNum] = '"+ lblTransacNum.Text+ "' and [BudgetController] = '"+cmbxBudgetController.Text+"'";
                    CRUD.CUD(update_documentdetails);
                   
                    this.Close();
                    
                    attachment_document_label();
                }
                else
                {

                }
            }
        }

        public void checkreload()
        {
            //CHECK THE STATUS
            string selectcheck_reload = "SELECT * FROM [dbo].[Tbl_ApprovalTRANSACTION] WHERE [SYSTEM TRANSACTION] = '"+ lblTransacNum.Text+ "'";
            BPS_LOGIN.RETRIEVESINGLE(selectcheck_reload);

            //RELOAD THE FORM BASED ON STATUS
            string result = BPS_LOGIN.dt.Rows[0]["STATUS"].ToString();
            if(result == "FOR 1st APPROVER")
            {
                btnFirstApproval.PerformClick();
            }
            //else if (result == "FOR 2nd APPROVER")
            //{
            //    btnSecondApproval.PerformClick();
            //}
            //else if (result == "FOR 3rd APPROVER")
            //{
            //    btnThirdApproval.PerformClick();
            //}
            //else if (result == "FOR 4th APPROVER")
            //{
            //    btnFourthApproval.PerformClick();
            //}
            //else if (result == "ENDORSE TO WH")
            //{
            //    btnEndorseToWH.PerformClick();
            //}
            //else if (result == "FOR PICK UP")
            //{
            //    btnForPickUp.PerformClick();
            //}
            //else if (result == "DELIVERED")
            //{
            //    btnDeliver.PerformClick();
            //}
            //else if (result == "FOR COST APP")
            //{
            //    btnCostApp.PerformClick();
            //}
        }

        private void dtg_DocumentsDetails_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.IsInputKey = true; // Make sure Enter isn't ignored
            }
        }

        private void dtg_DocumentsDetails_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_DocumentsDetails.Columns["ID"].ReadOnly = true;
        }

        private void dtg_DocumentsDetails_CellValidated(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtg_DocumentsDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            // Get the row and column index of the cell that was edited
            int rowIndex = e.RowIndex;
            int columnIndex = e.ColumnIndex;

            // Get the new value of the cell
            var newValue = dtg_DocumentsDetails.Rows[rowIndex].Cells[columnIndex].Value?.ToString();

            // Commit the current cell edit (in case it wasn't already committed)
            dtg_DocumentsDetails.EndEdit();

            // Optionally, update your database or data source here
            // Example: update a list or call your SQL update here
            UpdateCellData(rowIndex, columnIndex, newValue);
        }

        private void btnFirstApproval_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                CHILDFRM_REQUEST_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnSecondApproval_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_MGRAPPROVAL_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnThirdApproval_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_ORSPIC_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnFourthApproval_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_ORSSPV_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnCostApp_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                CHILDFRM_FORCOSTAPP_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnEndorseToWH_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                CHILDFRM_ENDORSETOWH_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnForPickUp_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                CHILDFRM_FORPICKUP_CATEGORY._instance.opendocuments();
            }));
        }

        private void btnDeliver_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                CHILDFRM_DELIVERED_CATEGORY._instance.opendocuments();
            }));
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
            oSheet1_.Cells[12, 2] = txtCompanyName.Text;
            oSheet1_.Cells[13, 2] = richtxtAddress.Text;
            oSheet1_.Cells[14, 2] = txtCity.Text;
            oSheet1_.Cells[15, 2] = txtCountry.Text;
            oSheet1_.Cells[17, 2] = txtContactPerson.Text;
            oSheet1_.Cells[18, 2] = txtContactNumber.Text;
            oSheet1_.Cells[20, 2] = txtSection.Text;

            // Fill in description items
            for (int i = 0; i < dtg_DocumentsDetails.RowCount; i++)
            {
                oSheet1_.Cells[2 + i, 2] = dtg_DocumentsDetails.Rows[i].Cells["Description/Items"].Value.ToString();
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
                                    "VALUES ('" + lblTransacNum.Text + "', '" + Path.Combine(ollink_, baseFileName) + Path.GetExtension(pdfPath) + "', '" + cmbxBudgetController.Text + "', '" + DateTime.Now.ToString() + "')";
            CRUD.CUD(document_label);

            // Cleanup
            oWB_.Close(false);
            oXL_.Quit();

            //oXL_.Visible = true;
            oXL_.UserControl = true;
            MessageBox.Show("Outbound Request has successfully updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            FRM_DOCUMENTS_VIEWINGPAGE._instance.refresh_modules();
        }
    }
}
