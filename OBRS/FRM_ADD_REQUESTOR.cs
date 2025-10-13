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
    public partial class FRM_ADD_REQUESTOR : Form
    {
        public FRM_ADD_REQUESTOR()
        {
            InitializeComponent();
        }
        //-----------------------------------------------------------------------------------> Form load
        private void FRM_ADD_REQUESTOR_Load(object sender, EventArgs e)
        {
            string select_tblrequestorlist = "select * from Tbl_Requestors_Masterlist ORDER BY ID DESC";
            CRUD.RETRIEVEDTG(dtg_add_consignee, select_tblrequestorlist);
            this.dtg_add_consignee.Columns["ID"].Visible = false;
        }
        //-----------------------------------------------------------------------------------> Move form
        private void panel4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }
        //-----------------------------------------------------------------------------------> Move form
        private void label8_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }
        //-----------------------------------------------------------------------------------> Close form
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //-----------------------------------------------------------------------------------> Button auto generate employee data
        string Firstname;
        string Lastname;
        string Email;
        string Section;
        private void btnFind_Click(object sender, EventArgs e)
        {           
            bool dtg_addrequestor = false;
            string EMS_data = string.Empty;
            EMS_data = "Select * from [dbo].[EMS_Data] where EmpNo = '"+txtEmpID.Text+"'";
            dtg_addrequestor = CRUD.RETRIEVESINGLE(EMS_data);
            if (dtg_addrequestor == true)
            {
                Firstname = CRUD.dt.Rows[0]["First_Name"].ToString();
                Lastname = CRUD.dt.Rows[0]["Last_Name"].ToString();
                Email = CRUD.dt.Rows[0]["Email"].ToString();
                Section = CRUD.dt.Rows[0]["Section"].ToString();

                txtRequestorName.Text = Firstname +" "+ Lastname;
                txtEmailAddress.Text = Email;
                cmbxSection.Text = Section;
            }
            else
            {
                MessageBox.Show("There are no results for '" + txtEmpID.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                txtEmpID.Text = "";
            }
        }
        //-----------------------------------------------------------------------------------> Insert/Update function
        private void btnInsertUpdate_Click(object sender, EventArgs e)
        {

            if(txtRequestorName.Text == "" || txtEmailAddress.Text == "" || cmbxSection.Text == "")
            {
                MessageBox.Show("Fill in the blanks provided.", "Incomplete.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                bool dtg_addrequestor = false;
                string EMS_data = string.Empty;
                EMS_data = "Select * from [dbo].[Tbl_Requestors_Masterlist] where [Requestor Name] = '" + txtRequestorName.Text + "'";
                dtg_addrequestor = CRUD.RETRIEVESINGLE(EMS_data);
                if (dtg_addrequestor == true)
                {
                    MessageBox.Show("This account '" + txtRequestorName.Text + "' is already exist.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtRequestorName.Text = "";
                    txtEmailAddress.Text = "";
                    txtLocalNumber.Text = "";
                    cmbxSection.SelectedIndex = -1;
                }
                else
                {
                    string add_requestor = "Insert into [dbo].[Tbl_Requestors_Masterlist] ([Requestor Name],[Requestor Email],Section) values ('" + txtRequestorName.Text + "','" + txtEmailAddress.Text + "','" + cmbxSection.Text + "')";
                    CRUD.CUD(add_requestor);
                    MessageBox.Show("Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    string select_tblrequestorlist = "select * from Tbl_Requestors_Masterlist ORDER BY ID DESC";
                    CRUD.RETRIEVEDTG(dtg_add_consignee, select_tblrequestorlist);
                    this.dtg_add_consignee.Columns["ID"].Visible = false;
                    CHILDFRM_REQUESTORS_LIST._instance.select_requestors_list();
                }
            }                                           
        }

        private void txtEmpID_Enter(object sender, EventArgs e)
        {

        }

        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if(txtEmpID.Text == "")
                {
                    MessageBox.Show("Please fill in the blanks.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    bool dtg_addrequestor = false;
                    string EMS_data = string.Empty;
                    EMS_data = "Select * from [dbo].[EMS_Data] where EmpNo = '" + txtEmpID.Text + "'";
                    dtg_addrequestor = CRUD.RETRIEVESINGLE(EMS_data);
                    if (dtg_addrequestor == true)
                    {
                        Firstname = CRUD.dt.Rows[0]["First_Name"].ToString();
                        Lastname = CRUD.dt.Rows[0]["Last_Name"].ToString();
                        Email = CRUD.dt.Rows[0]["Email"].ToString();
                        Section = CRUD.dt.Rows[0]["Section"].ToString();

                        txtRequestorName.Text = Firstname + " " + Lastname;
                        txtEmailAddress.Text = Email;
                        cmbxSection.Text = Section;
                    }
                    else
                    {
                        MessageBox.Show("There are no results for '" + txtEmpID.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        txtEmpID.Text = "";
                    }
                }
            }
        }
    }
}
