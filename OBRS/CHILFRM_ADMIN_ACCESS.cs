using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace OBRS
{
    public partial class CHILFRM_ADMIN_ACCESS : Form
    {
        public CHILFRM_ADMIN_ACCESS()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection("Data Source = APBIPHBPSDB02; Initial Catalog = Centralized_LOGIN_DB; Integrated Security = False; User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;");
        SqlCommand cmd;
        SqlDataAdapter da;

        string fullname;
        string biph_id;
        string section;

        private void CHILFRM_ADMIN_ACCESS_Load(object sender, EventArgs e)
        {
            loadEmployee();
            loadAdmin();
        }

        private void loadEmployee()
        {
            con.Open();
            cmd = new SqlCommand("SELECT DISTINCT [FULL NAME] AS fullname FROM Tbl_System_Approver_list WHERE [SYSTEM ID] = 15 AND [FULL NAME] !='' ORDER BY [FULL NAME] ASC", con);
            cmd.ExecuteNonQuery();
            da = new SqlDataAdapter(cmd);
            DataSet dt = new DataSet();
            da.Fill(dt, "fullname");

            txtEmployeeList.DisplayMember = "fullname";
            txtEmployeeList.ValueMember = "fullname";
            txtEmployeeList.DataSource = dt.Tables["fullname"];
            con.Close();
        }

        private void loadAdmin()
        {
            dtg_adminlist.DataSource = null;

            // Optional: Clear columns too
            dtg_adminlist.Columns.Clear();
            string select_tblapproverlist = "select * from Tbl_Admin_List ORDER BY FULL_NAME ASC";
            BPS_LOGIN.RETRIEVEDTG_ORS(dtg_adminlist, select_tblapproverlist);
            this.dtg_adminlist.Columns["ID"].Visible = false;

            if (!dtg_adminlist.Columns.Contains("btnAction"))
            {
                DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
                btnColumn.HeaderText = "ACTION";
                btnColumn.Name = "btnAction";
                btnColumn.Text = "Remove";
                btnColumn.UseColumnTextForButtonValue = true;

                dtg_adminlist.Columns.Add(btnColumn);
            }
        }
       

        private void btnAddSystem_Click(object sender, EventArgs e)
        {
            bool dtg_checkAdmin = false;
            string admin_data = string.Empty;
            admin_data = "Select FULL_NAME from Tbl_Admin_List where FULL_NAME = '" + txtEmployeeList.Text + "'";
            dtg_checkAdmin = BPS_LOGIN.RETRIEVESINGLE_ORS(admin_data);
            if (dtg_checkAdmin == true)
            {
                MessageBox.Show("Admin already registered. Please select new Employee", "Already Registered.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult result = MessageBox.Show(
                   "Are you sure you want to add " + txtEmployeeList.Text + " as ADMIN ?",
                   "Admin Access",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question
               );

                if (result == DialogResult.Yes)
                {

                    bool dtg_addrequestor = false;
                    string EMS_data = string.Empty;
                    EMS_data = "Select [EMPLOYEE NUMBER],[EMPLOYEE NAME],SECTION from [dbo].[Tbl_Accounts] where [EMPLOYEE NAME] = '" + txtEmployeeList.Text + "'";
                    dtg_addrequestor = BPS_LOGIN.RETRIEVESINGLE(EMS_data);
                    if (dtg_addrequestor == true)
                    {
                        fullname = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NAME"].ToString();
                        biph_id = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NUMBER"].ToString();
                        section = BPS_LOGIN.dt.Rows[0]["SECTION"].ToString();
                    }

                    string insert_admin = "INSERT INTO Tbl_Admin_List (BIPH_ID,FULL_NAME,SECTION) VALUES ('" + biph_id + "','" + fullname + "','" + section + "')";
                    CRUD.CUD(insert_admin);

                    MessageBox.Show("Admin added", "Add New Admin.", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    loadAdmin();
                }
                else
                {
                    // nothing happen
                }

            }

        }

        private void dtg_adminlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtg_adminlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dtg_adminlist.Columns["btnAction"].Index)
            {
                string value = dtg_adminlist.Rows[e.RowIndex].Cells[0].Value.ToString();

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove ?",
                    "Remove Access",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    string insert_admin = "DELETE FROM Tbl_Admin_List WHERE ID = '" + value + "'";
                    CRUD.CUD(insert_admin);

                    MessageBox.Show("Admin removed", "Remove Admin.", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    loadAdmin();
                }
                else
                {
                    // nothing happen
                }
            }
        }
    }
}
