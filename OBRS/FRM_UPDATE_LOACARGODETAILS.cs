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
    public partial class FRM_UPDATE_LOACARGODETAILS : Form
    {
        public FRM_UPDATE_LOACARGODETAILS()
        {
            InitializeComponent();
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

        private void label27_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_UPDATE_LOACARGODETAILS_Load(object sender, EventArgs e)
        {
            txtNoofBox.Text = FRM_UPDATE_CARGOREQUEST.Update_NoofPackage2;
            txtWeight.Text = FRM_UPDATE_CARGOREQUEST.Update_Weight2;
            txtLength.Text = FRM_UPDATE_CARGOREQUEST.Update_Length2;
            txtWidth.Text = FRM_UPDATE_CARGOREQUEST.Update_Width2;
            txtHeight.Text = FRM_UPDATE_CARGOREQUEST.Update_Height2;
        }

        private void FRM_UPDATE_LOACARGODETAILS_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void txtNoofBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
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
        public static string update_totalvolumem32;
        public static string update_totalpackages2;
        public static string update_totalgrossweight2;
        private void btnSave_Click(object sender, EventArgs e)
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_CargoDetails
            string cargo_document_updatedetails = "Update [dbo].[Tbl_Masterlist_CargoDetails] set [No. of Packages] = '" + txtNoofBox.Text + "' , Weight = '" + txtWeight.Text + "', Length = '" + txtLength.Text + "', Width = '" + txtWidth.Text + "', Height = '" + txtHeight.Text + "' where TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and [No. of Packages] = '" + FRM_UPDATE_CARGOREQUEST.Update_NoofPackage2 + "' and [Weight] = '" + FRM_UPDATE_CARGOREQUEST.Update_Weight2 + "' and [Length] = '" + FRM_UPDATE_CARGOREQUEST.Update_Length2 + "' and [Width] = '" + FRM_UPDATE_CARGOREQUEST.Update_Width2 + "' and [Height] = '" + FRM_UPDATE_CARGOREQUEST.Update_Height2 + "'";
            CRUD.CUD(cargo_document_updatedetails);

            //-----------------------------------------------------------------------------------> computation of TotalVolumem3 ((width x length x height) x No.of Box / 1M)
            string totalvolume_computation = "Select sum(x.volume) as TotalResult from (Select round(([No. of Packages] * cast(Width as float) * Length * Height) / million, 4) as [Volume] from [dbo].[Tbl_Masterlist_CargoDetails] where  TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' and Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "') as X";
            CRUD.RETRIEVESINGLE(totalvolume_computation);

            update_totalvolumem32 = CRUD.dt.Rows[0]["TotalResult"].ToString();
            //-----------------------------------------------------------------------------------> computation of Total Package (Total Package ++)
            string total_packages = "SELECT sum([No. of Packages]) as [TOTAL PACKAGE] from[dbo].[Tbl_Masterlist_CargoDetails] where  TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' and Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "'";
            CRUD.RETRIEVESINGLE(total_packages);

            update_totalpackages2 = CRUD.dt.Rows[0]["TOTAL PACKAGE"].ToString();
            //-----------------------------------------------------------------------------------> computation of Total Weight (Total Weight ++)
            string total_weight = "SELECT sum(cast(Weight as float)) as [TOTAL WEIGHT] from[dbo].[Tbl_Masterlist_CargoDetails] where TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "' and Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "'";
            CRUD.RETRIEVESINGLE(total_weight);

            update_totalgrossweight2 = CRUD.dt.Rows[0]["TOTAL WEIGHT"].ToString();

            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            FRM_UPDATE_CARGOREQUEST._instance.load_result_cargodetails_computations_loa();

            this.Close();
        }
    }
}
