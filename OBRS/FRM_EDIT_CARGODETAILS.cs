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
    public partial class FRM_EDIT_CARGODETAILS : Form
    {
        public FRM_EDIT_CARGODETAILS()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCountry_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void label27_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void panel4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_EDIT_CARGODETAILS_Load(object sender, EventArgs e)
        {
            txtNoofBox.Text = CHILDFRM_REQUESTCARGO.NoofBox;
            txtWeight.Text = CHILDFRM_REQUESTCARGO.xWeight;
            txtLength.Text = CHILDFRM_REQUESTCARGO.xLength;
            txtWidth.Text = CHILDFRM_REQUESTCARGO.xWidth;
            txtHeight.Text = CHILDFRM_REQUESTCARGO.xHeight;          
        }

        public static string totalvolumem3;
        public static string totalpackages;
        public static string totalgrossweight;
        private void btnSave_Click(object sender, EventArgs e)
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_CargoDetails
            string cargo_document_ForLoaApplication = "Update [dbo].[Tbl_Temporary_CargoDetails] set [No. of Packages] = '"+txtNoofBox.Text+ "' , Weight = '" + txtWeight.Text + "', Length = '" + txtLength.Text + "', Width = '" + txtWidth.Text + "', Height = '" + txtHeight.Text + "' where  [No. of Packages] = '" + CHILDFRM_REQUESTCARGO.NoofBox + "' AND Weight = '" + CHILDFRM_REQUESTCARGO.xWeight + "'AND Length = '" + CHILDFRM_REQUESTCARGO.xLength + "'AND Width = '" + CHILDFRM_REQUESTCARGO.xWidth + "'AND Height = '" + CHILDFRM_REQUESTCARGO.xHeight + "' AND Section = '" + CHILDFRM_REQUESTCARGO.xSection + "' AND BudgetController = '" + CHILDFRM_REQUESTCARGO.xBudgetController + "' AND TempID = '" + CHILDFRM_REQUESTCARGO.xxTempID + "'";          
            CRUD.CUD(cargo_document_ForLoaApplication);
            ////-----------------------------------------------------------------------------------> SELECT UNIQUECODE
            string selecttblcargodetailstemp = "SELECT * FROM [dbo].[Tbl_Temporary_CargoDetails] WHERE BudgetController = '" + CHILDFRM_REQUESTCARGO.xBudgetController + "' AND TempID = '" + CHILDFRM_REQUESTCARGO.xxTempID + "' AND Section = '" + CHILDFRM_REQUESTCARGO.xSection + "'";
            CRUD.RETRIEVESINGLE(selecttblcargodetailstemp);
            string uniquecode = CRUD.dt.Rows[0]["UniqueCode"].ToString();
            //-----------------------------------------------------------------------------------> computation of TotalVolumem3 ((width x length x height) x No.of Box / 1M)
            string totalvolume_computation = "Select sum(x.volume) as TotalResult from (Select round(([No. of Packages] * cast(Width as float) * Length * Height) / million, 4) as [Volume] from [dbo].[Tbl_Temporary_CargoDetails] where BudgetController = '" + CHILDFRM_REQUESTCARGO.xBudgetController + "' and Section = '" + CHILDFRM_REQUESTCARGO.xSection + "'  and UniqueCode = '"+uniquecode+"') as X";
            CRUD.RETRIEVESINGLE(totalvolume_computation);
            totalvolumem3 = CRUD.dt.Rows[0]["TotalResult"].ToString();
            //-----------------------------------------------------------------------------------> computation of Total Package (Total Package ++)
            string total_packages = "SELECT sum([No. of Packages]) as [TOTAL PACKAGE] from[dbo].[Tbl_Temporary_CargoDetails] where BudgetController = '" + CHILDFRM_REQUESTCARGO.xBudgetController + "' and Section = '" + CHILDFRM_REQUESTCARGO.xSection + "' and UniqueCode = '"+uniquecode+"'";
            CRUD.RETRIEVESINGLE(total_packages);
            totalpackages = CRUD.dt.Rows[0]["TOTAL PACKAGE"].ToString();
            //-----------------------------------------------------------------------------------> computation of Total Weight (Total Weight ++)
            string total_weight = "SELECT sum(cast(Weight as float)) as [TOTAL WEIGHT] from[dbo].[Tbl_Temporary_CargoDetails] where BudgetController = '" + CHILDFRM_REQUESTCARGO.xBudgetController + "' and Section = '" + CHILDFRM_REQUESTCARGO.xSection + "' and UniqueCode = '"+uniquecode+"'";
            CRUD.RETRIEVESINGLE(total_weight);
            totalgrossweight = CRUD.dt.Rows[0]["TOTAL WEIGHT"].ToString();
            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            CHILDFRM_REQUESTCARGO._instance.select_all_tbltemporary_from_EDITCARGODETAILS();
            this.Close();
        }
    }
}
