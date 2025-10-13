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
using static System.Collections.Specialized.BitVector32;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OBRS
{
    public partial class CHILDFRM_USERACCESS : Form
    {
        public CHILDFRM_USERACCESS()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source = APBIPHBPSDB02; Initial Catalog = Centralized_LOGIN_DB; Integrated Security = False; User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;");
        SqlCommand cmd;
        SqlDataAdapter da;

        private void select_employee_approverno()
        {
            dtg_inhousesystem.DataSource = null;

            // Optional: Clear columns too
            dtg_inhousesystem.Columns.Clear();
            string select_tblapproverlist = "select * from [dbo].[Tbl_System_Approver_list] where [EMPLOYEE NUMBER] = '" + IDnumber + "' AND [SYSTEM ID] = 15 ORDER BY [APPROVER NUMBER] ASC";
            BPS_LOGIN.RETRIEVEDTG(dtg_inhousesystem, select_tblapproverlist);
            this.dtg_inhousesystem.Columns["ID"].Visible = false;
            this.dtg_inhousesystem.Columns["SYSTEM NAME"].Visible = false;
            this.dtg_inhousesystem.Columns["SYSTEM ID"].Visible = false;

            if (!dtg_inhousesystem.Columns.Contains("btnAction"))
            {
                DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
                btnColumn.HeaderText = "ACTION";
                btnColumn.Name = "btnAction";
                btnColumn.Text = "Remove";
                btnColumn.UseColumnTextForButtonValue = true;

                dtg_inhousesystem.Columns.Add(btnColumn);
            }
        }

        string Fullname;
        string Position;
        string Section;
        string ADID;
        string Email;
        string IDnumber;
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbxEmpno.Text == "")
            {
                MessageBox.Show("Please fill in the blanks.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                bool dtg_addrequestor = false;
                string EMS_data = string.Empty;
                EMS_data = "Select * from [dbo].[Tbl_Accounts] where [EMPLOYEE NAME] = '" + cmbxEmpno.Text + "'";
                dtg_addrequestor = BPS_LOGIN.RETRIEVESINGLE(EMS_data);
                if (dtg_addrequestor == true)
                {
                    Fullname = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NAME"].ToString();
                    Section = BPS_LOGIN .dt.Rows[0]["SECTION"].ToString();
                    Position = BPS_LOGIN.dt.Rows[0]["POSITION"].ToString();
                    ADID = BPS_LOGIN.dt.Rows[0]["ADID"].ToString();
                    Email = BPS_LOGIN.dt.Rows[0]["EMAIL ADDRESS"].ToString();
                    IDnumber = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NUMBER"].ToString();


                    txtFullname.Text = Fullname;
                    txtSection.Text = Section;

                    cmbxEmpno.Text = "";
                    //MessageBox.Show("Generating info of '" + Fullname + "' succeed, you may now proceed selecting system access.", "Information..", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtApproverNo.Select();
                    select_employee_approverno();
                }
                else
                {
                    MessageBox.Show("There are no results for '" + Fullname + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    cmbxEmpno.Text = "";
                    Fullname = "";
                    Section = "";
                    Position = "";
                    ADID = "";
                }
            }
        }

        private void btnSearchID_Click(object sender, EventArgs e)
        {
            if (txtIDnumber.Text == "")
            {
                MessageBox.Show("Please fill in the blanks.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                bool dtg_addrequestor = false;
                string EMS_data = string.Empty;
                EMS_data = "Select * from [dbo].[Tbl_Accounts] where [EMPLOYEE NUMBER] = '" + txtIDnumber.Text + "'";
                dtg_addrequestor = BPS_LOGIN.RETRIEVESINGLE(EMS_data);
                if (dtg_addrequestor == true)
                {
                    Fullname = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NAME"].ToString();
                    Section = BPS_LOGIN.dt.Rows[0]["SECTION"].ToString();
                    Position = BPS_LOGIN.dt.Rows[0]["POSITION"].ToString();
                    ADID = BPS_LOGIN.dt.Rows[0]["ADID"].ToString();
                    Email = BPS_LOGIN.dt.Rows[0]["EMAIL ADDRESS"].ToString();
                    IDnumber = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NUMBER"].ToString();


                    txtFullname.Text = Fullname;
                    txtSection.Text = Section;

                    cmbxEmpno.Text = "";
                    MessageBox.Show("Generating info of '" + Fullname + "' succeed, you may now proceed selecting system access.", "Information..", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtApproverNo.Select();
                    select_employee_approverno();
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtIDnumber.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    cmbxEmpno.Text = "";
                    txtADID.Text = "";
                    Fullname = "";
                    Section = "";
                    Position = "";
                    ADID = "";
                }
            }
        }

        private void btnSearchADID_Click(object sender, EventArgs e)
        {
            if (txtADID.Text == "")
            {
                MessageBox.Show("Please fill in the blanks.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                bool dtg_addrequestor = false;
                string EMS_data = string.Empty;
                EMS_data = "Select * from [dbo].[Tbl_Accounts] where [ADID] = '" + txtADID.Text + "'";
                dtg_addrequestor = BPS_LOGIN.RETRIEVESINGLE(EMS_data);
                if (dtg_addrequestor == true)
                {
                    Fullname = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NAME"].ToString();
                    Section = BPS_LOGIN.dt.Rows[0]["SECTION"].ToString();
                    Position = BPS_LOGIN.dt.Rows[0]["POSITION"].ToString();
                    ADID = BPS_LOGIN.dt.Rows[0]["ADID"].ToString();
                    Email = BPS_LOGIN.dt.Rows[0]["EMAIL ADDRESS"].ToString();
                    IDnumber = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NUMBER"].ToString();

                    txtFullname.Text = Fullname;
                    txtSection.Text = Section;

                    cmbxEmpno.Text = "";
                    MessageBox.Show("Generating info of '" + Fullname + "' succeed, you may now proceed selecting system access.", "Information..", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtApproverNo.Select();
                    select_employee_approverno();
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtADID.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    cmbxEmpno.Text = "";
                    txtIDnumber.Text = "";
                    Fullname = "";
                    Section = "";
                    Position = "";
                    ADID = "";
                }
            }
        }

        public Image ConvertByteArrayToImage(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }

        byte[] ConvertImageToBytes(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void btnAddSystem_Click(object sender, EventArgs e)
        {
            if (txtFullname.Text == "")
            {
                MessageBox.Show("Kindly select a user to process the access.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbxEmpno.Select();
            }
            else if (txtFullname.Text == "SEARCH USER ACCOUNT")
            {
                MessageBox.Show("Kindly select a user to process the access.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning); cmbxEmpno.Select();
            }
            else if (txtApproverNo.Text == "-SELECT-")
            {
                MessageBox.Show("Select user access level first.", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtApproverNo.Select();
            }
            else
            {
                bool approver_validation = false;
                string tbl_approverlist = string.Empty;
                tbl_approverlist = "Select * from [dbo].[Tbl_System_Approver_list] where [FULL NAME] = '" + Fullname + "' AND [APPROVER NUMBER] = '" + txtApproverNo.Text + "' AND [SYSTEM ID] = '" + txtSystemNo.Text + "' AND SECTION = '"+ txtSection .Text+ "' ";
                approver_validation = BPS_LOGIN.RETRIEVESINGLE(tbl_approverlist);
                if (approver_validation == true)
                {
                    MessageBox.Show("Approver access already exist.\n Details \n Access Level: " + txtApproverNo.Text + "\n Section: "+ txtSection.Text, "Invalid.", MessageBoxButtons.OK, MessageBoxIcon.Error); txtApproverNo.Select();
                    txtApproverNo.Text = "";
                    txtApproverNo.Select();
                }
                else
                {
                    //string insert_applicationregistration = "Insert into Tbl_System_Approver_list ([SYSTEM ID],[SYSTEM NAME],[APPROVER NUMBER],[FULL NAME],[EMAIL ADDRESS],[SECTION],[POSITION],[ADID],[EMPLOYEE NUMBER]) values ('" + txtSystemNo.Text + "','" + cmbxSelectSystem.Text + "','" + txtApproverNo.Text + "','" + Fullname + "','" + Email + "','" + Section + "','" + Position + "','" + ADID + "','" + IDnumber + "')";
                    //CRUD.CUD(insert_applicationregistration);

                    using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=Centralized_LOGIN_DB;Integrated Security=False;User ID=CAS_access;Password=@BIPH2024;MultipleActiveResultSets=true;"))
                    {
                        conn.Open();
                        string sql = "INSERT INTO [dbo].[Tbl_System_Approver_list] ([SYSTEM ID],[SYSTEM NAME],[APPROVER NUMBER],[FULL NAME],[EMAIL ADDRESS],[SECTION],[POSITION],[ADID],[EMPLOYEE NUMBER]) VALUES ('" + txtSystemNo.Text + "','" + cmbxSelectSystem.Text + "','" + txtApproverNo.Text + "','" + Fullname + "','" + Email + "','" + txtSection.Text + "','" + Position + "','" + ADID + "','" + IDnumber + "')";

                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;

                        //// Replace this with the actual source of the name, e.g., a textbox or variable
                        //cmd.Parameters.AddWithValue("@EmployeeName", txtEmployeeName.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        //MessageBox.Show(rowsAffected > 0 ? "Employee inserted successfully." : "Insert failed.");

                        MessageBox.Show("Access successfully added.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        conn.Close();
                    }

                    //INSERT TO ACCOUNT ACCESS ADDED BY LEMY 08/07/25
                    string accountAccess = "Insert into Tbl_Account_Access ([EMPLOYEE NUMBER],SECTION,[EMPLOYEE NAME],[APPROVER NUMBER]) VALUES ('" + IDnumber + "','" + txtSection.Text + "','" + Fullname + "','"+ txtApproverNo .Text + "')";
                    CRUD.CUD(accountAccess);


                    select_employee_approverno();

                    //MessageBox.Show("Generating System and Approver Number '" + txtApproverNo.Text + "'  of  '" + Fullname + "' succeed.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Information); txtApproverNo.Select();
                }
            }
        }

        private void cmbxSelectSystem_SelectedIndexChanged(object sender, EventArgs e)
        {
            picShowIcon.Visible = true;
            //txtSystemName.Visible = true;
            btnAddSystem.Visible = true;
            //txtSystemLink.Visible = true;


            string select_user = "select [SYSTEM ICON],[SYSTEM ID],[SYSTEM NAME],[SYSTEM SETUP] from Tbl_SystemName where [SYSTEM NAME] = '" + cmbxSelectSystem.Text + "'";
            BPS_LOGIN.RETRIEVESINGLE(select_user);
            txtSystemNo.Text = BPS_LOGIN.dt.Rows[0]["SYSTEM ID"].ToString();
            txtSystemName.Text = BPS_LOGIN.dt.Rows[0]["SYSTEM NAME"].ToString();
            txtSystemLink.Text = BPS_LOGIN.dt.Rows[0]["SYSTEM SETUP"].ToString();

            picShowIcon.Image = ConvertByteArrayToImage((byte[])BPS_LOGIN.dt.Rows[0]["SYSTEM ICON"]);
        }

        private void select_system_cmbxEmpno()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=Centralized_LOGIN_DB;Integrated Security=False ;User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;"))
            {
                conn.Open();
                string sql = "Select [EMPLOYEE NAME] from [dbo].[Tbl_Accounts] ORDER BY [EMPLOYEE NAME] ASC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataSet dt = new DataSet();
                sda.Fill(dt, "EMPLOYEE NAME");
                cmbxEmpno.ValueMember = "EMPLOYEE NAME";
                cmbxEmpno.DataSource = dt.Tables["EMPLOYEE NAME"];
                cmbxEmpno.SelectedIndex = -1;
                conn.Close();
            }
        }

        private void select_system_cmbxsystem()
        {
            using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=Centralized_LOGIN_DB;Integrated Security=False ;User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;"))
            {
                conn.Open();
                string sql = "Select [SYSTEM NAME] from [dbo].[Tbl_SystemName] where [SYSTEM ID] = '15'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataSet dt = new DataSet();
                sda.Fill(dt, "SYSTEM NAME");
                cmbxSelectSystem.ValueMember = "SYSTEM NAME";
                cmbxSelectSystem.DataSource = dt.Tables["SYSTEM NAME"];
                cmbxSelectSystem.SelectedIndex = 0;
                conn.Close();
            }
        }

        private void CHILDFRM_USERACCESS_Load(object sender, EventArgs e)
        {
            select_system_cmbxEmpno();
            select_system_cmbxsystem();
            txtApproverNo.SelectedIndex = 0;
            sectionList();

        }

        private void sectionList()
        {
            con.Open();
            cmd = new SqlCommand("SELECT DISTINCT Section FROM [dbo].[View_UserInfo] WHERE Status = 'ACTIVE' AND Section is not null ORDER BY Section ASC", con);
            cmd.ExecuteNonQuery();
            da = new SqlDataAdapter(cmd);
            DataSet dt = new DataSet();
            da.Fill(dt, "Section");

            txtSection.DisplayMember = "Section";
            txtSection.ValueMember = "Section";
            txtSection.DataSource = dt.Tables["Section"];
            con.Close();
            // --------------------------------------------------------------
        }

        private void dtg_inhousesystem_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtg_inhousesystem.Columns["btnAction"].Index)
            {
                string value = dtg_inhousesystem.Rows[e.RowIndex].Cells[0].Value.ToString(); // example
                string appNo = dtg_inhousesystem.Rows[e.RowIndex].Cells[3].Value.ToString(); // example
                string empNo = dtg_inhousesystem.Rows[e.RowIndex].Cells[9].Value.ToString(); // example
                string empSec = dtg_inhousesystem.Rows[e.RowIndex].Cells[6].Value.ToString(); // example


                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove?",
                    "Remove Access",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    con.Open();
                    string sql = "DELETE FROM [dbo].[Tbl_System_Approver_list] WHERE ID = '"+ value +"' ";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                    con.Close();

                    string deleteAccess = "DELETE FROM Tbl_Account_Access WHERE [EMPLOYEE NUMBER] ='" + empNo + "' AND SECTION ='" + empSec + "' AND [APPROVER NUMBER] = '" + appNo + "'";
                    CRUD.CUD(deleteAccess);

                    MessageBox.Show("Access remove.");

                    select_employee_approverno();
                }
                else
                {
                   // nothing happen
                }
            }
        }
    }
}
