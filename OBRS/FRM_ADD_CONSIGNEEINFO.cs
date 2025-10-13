using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_ADD_CONSIGNEEINFO : Form
    {
        public static FRM_ADD_CONSIGNEEINFO _instance;
        public FRM_ADD_CONSIGNEEINFO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_ADD_CONSIGNEEINFO_Load(object sender, EventArgs e)
        {
            select_tblConsignee();
            select_section();
        }

        private void select_section()
        {
            CRUD.RETRIEVESINGLE("Select Distinct[Section] from Tbl_ConsigneeName_Masterlist");
            foreach (DataRow itemrow in CRUD.dt.Rows)
            {
                cmbxSection.Items.Add(itemrow["Section"].ToString());
            }
            cmbxSection.SelectedIndex = 0;
        }

        private void select_tblConsignee()
        {
            string select_request_documents = "select * from Tbl_ConsigneeName_Masterlist where [Section] = '"+BPS_LOGIN.SECTION+"' ORDER BY ID DESC";
            CRUD.RETRIEVEDTG(dtg_add_consignee, select_request_documents);
            this.dtg_add_consignee.Columns["ID"].Visible = false;
        }

        private void dtg_add_consignee_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //dtg_add_consignee.Columns[2].Frozen = true;
            //dtg_add_consignee.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.FromArgb(191, 191, 191);
        }

        private void label8_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        static bool IsValidInput(string text)
        {
            string pattern = @"^[a-zA-Z0-9!@#$%^&*()_+\-=\[\]{};:"",.<>?/ ]+$"; // Notice the space before `]`
            return Regex.IsMatch(text, pattern);
        }

        static bool AreAllValidInputs(params string[] inputs)
        {
            foreach (string input in inputs)
            {
                if (!IsValidInput(input))
                    return false; // If any input is invalid, return false immediately
            }
            return true; // All inputs are valid
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            // Validate all fields
            if (!AreAllValidInputs(txtConsigneeName.Text, txtAddress.Text, txtContactNo.Text,
                  txtContactPerson.Text, txtCity.Text, txtCountry.Text, txtPostalCode.Text))
            {
                MessageBox.Show("Please review your all details and remove any Chinese, Vietnamese, or other non-standard characters including special characters.",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }           
            else if(txtCity.Text == "" || txtCountry.Text == "" || txtConsigneeName.Text == "" || txtAddress.Text == "" || txtContactNo.Text == "" || txtContactPerson.Text == "")
            {
                MessageBox.Show("Please fill in the blanks provided.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if(cmbxSection.Text == "SELECT")
            {
                MessageBox.Show("Kindly select section first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                insert_into_tblConsigneeList();
            }
        }

        private void insert_into_tblConsigneeList()
        {
            if (cmbxSection.SelectedIndex == 0)
            {
                MessageBox.Show("Select Section first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                if (btnInsert.Text == "ADD")
                {
                    string insert_consignee = "INSERT INTO [dbo].[Tbl_ConsigneeName_Masterlist] ([Section],[Consignee Name],[Address],[Country],[City],[Postal Code],[Contact No],[Contact Person]) VALUES ('" + cmbxSection.Text + "','" + txtConsigneeName.Text + "','" + txtAddress.Text + "','" + txtCountry.Text + "','" + txtCity.Text + "','" + txtPostalCode.Text + "','" + txtContactNo.Text + "','" + txtContactPerson.Text + "')";
                    CRUD.CUD(insert_consignee);
                    select_tblConsignee();
                    //CHILDFRM_COMPANYNAME_LIST._instance.selectall_Tbl_ConsigneeName_Masterlist();
                    MessageBox.Show("Successfully Added.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string update_consignee = "UPDATE [dbo].[Tbl_ConsigneeName_Masterlist] SET [Section] = '" + cmbxSection.Text + "',[Consignee Name] = '" + txtConsigneeName.Text + "',[Address] = '" + txtAddress.Text + "',[Country] = '" + txtCountry.Text + "',[City] = '" + txtCity.Text + "',[Postal Code] = '" + txtPostalCode.Text + "',[Contact No] = '" + txtContactNo.Text + "',[Contact Person] = '" + txtContactPerson.Text + "' WHERE [Section] = '" + section + "' AND [Consignee Name] = '" + consignee + "' AND [Address] = '" + address + "' AND [Country] = '" + country + "' AND [City] = '" + city + "' AND [Postal Code] = '" + postalcode + "' AND [Contact No] = '" + contactno + "' AND [Contact Person] = '" + contactperson + "'";
                    CRUD.CUD(update_consignee);
                    select_tblConsignee();
                    MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }


                  
        }

        public void validation_for_addnewaddress()
        {
            lblvalidation.Text = "clickaddnewaddressbutton";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Warning: Deleting may cause loss of data. Are you sure you want to Delete the Data? ", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == DialogResult.Yes)
            {
                string delete_file = "DELETE FROM [dbo].[Tbl_ConsigneeName_Masterlist] WHERE [Section] = '" + section + "' AND [Consignee Name] = '" + consignee + "' AND [Address] = '" + address + "' AND [Country] = '" + country + "' AND [City] = '" + city + "' AND [Postal Code] = '" + postalcode + "' AND [Contact No] = '" + contactno + "' AND [Contact Person] = '" + contactperson + "'";
                CRUD.CUD(delete_file);
                select_tblConsignee();
                txtConsigneeName.Text = "";
                txtAddress.Text = "";
                txtContactNo.Text = "";
                txtContactPerson.Text = "";
                cmbxSection.SelectedIndex = 0;
                txtCity.Text = "";
                txtPostalCode.Text = "";
                txtCountry.Text = "";
            }
            else
            {

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtConsigneeName.Text = "";
            txtAddress.Text = "";
            txtContactNo.Text = "";
            txtContactPerson.Text = "";
            cmbxSection.SelectedIndex = 0;
            txtCity.Text = "";
            txtPostalCode.Text = "";
            txtCountry.Text = "";
            btnInsert.Text = "ADD";
            btnRemove.Visible = false;
        }


        public static string consignee;
        public static string address;
        public static string contactno;
        public static string contactperson;
        public static string section;
        public static string city;
        public static string postalcode;
        public static string country;
        private void dtg_add_consignee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                consignee = dtg_add_consignee.Rows[e.RowIndex].Cells["Consignee Name"].Value.ToString();
                address = dtg_add_consignee.Rows[e.RowIndex].Cells["Address"].Value.ToString();
                contactno = dtg_add_consignee.Rows[e.RowIndex].Cells["Contact No"].Value.ToString();
                contactperson = dtg_add_consignee.Rows[e.RowIndex].Cells["Contact Person"].Value.ToString();
                section = dtg_add_consignee.Rows[e.RowIndex].Cells["Section"].Value.ToString();
                city = dtg_add_consignee.Rows[e.RowIndex].Cells["City"].Value.ToString();
                postalcode = dtg_add_consignee.Rows[e.RowIndex].Cells["Postal Code"].Value.ToString();
                country = dtg_add_consignee.Rows[e.RowIndex].Cells["Country"].Value.ToString();

                txtConsigneeName.Text = consignee;
                txtAddress.Text = address;
                txtContactNo.Text = contactno;
                txtContactPerson.Text = contactperson;
                cmbxSection.Text = section;
                txtCity.Text = city;
                txtPostalCode.Text = postalcode;
                txtCountry.Text = country;

                try
                {
                    

                    bool consignee1 = false;
                    string data = string.Empty;
                    data = "SELECT * FROM [dbo].[Tbl_ConsigneeName_Masterlist] WHERE [Section] = '" + section + "' AND [Consignee Name] = '" + consignee + "' AND [Address] = '" + address + "' AND [Country] = '" + country + "' AND [City] = '" + city + "' AND [Postal Code] = '" + postalcode + "' AND [Contact No] = '" + contactno + "' AND [Contact Person] = '" + contactperson + "'";
                    consignee1 = CRUD.RETRIEVESINGLE(data);
                    if (consignee1 == true)
                    {
                        //btnInsert.Visible = true;
                        btnInsert.Text = "SAVE EDIT";
                        btnRemove.Visible = true;
                    }
                    else
                    {
                        
                    }                  
                }
                catch
                {

                }
            }
            else
            {

            }
        }
    }
}
