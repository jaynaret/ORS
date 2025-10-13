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
    public partial class FRM_UPDATE_CARGODETAILS : Form
    {
        public static FRM_UPDATE_CARGODETAILS _instance;
        public FRM_UPDATE_CARGODETAILS()
        {
            _instance = this;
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

        private void FRM_UPDATE_CARGODETAILS_Load(object sender, EventArgs e)
        {
            txtNoofBox.Text = FRM_UPDATE_CARGOREQUEST.Update_NoofPackage;
            txtWeight.Text = FRM_UPDATE_CARGOREQUEST.Update_Weight;
            txtLength.Text = FRM_UPDATE_CARGOREQUEST.Update_Length;
            txtWidth.Text = FRM_UPDATE_CARGOREQUEST.Update_Width;
            txtHeight.Text = FRM_UPDATE_CARGOREQUEST.Update_Height;
        }

        public static string update_totalvolumem3;
        public static string update_totalpackages;
        public static string update_totalgrossweight;
        private void btnSave_Click(object sender, EventArgs e) 
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_CargoDetails
            string cargo_document_updatedetails = "Update [dbo].[Tbl_Masterlist_CargoDetails] set [No. of Packages] = '" + txtNoofBox.Text + "' , Weight = '" + txtWeight.Text + "', Length = '" + txtLength.Text + "', Width = '" + txtWidth.Text + "', Height = '" + txtHeight.Text + "' where TransacNum = '"+FRM_REQUESTNOTIF_CARGO.CTransnum+"' and [No. of Packages] = '"+ FRM_UPDATE_CARGOREQUEST.Update_NoofPackage+ "' and [Weight] = '" + FRM_UPDATE_CARGOREQUEST.Update_Weight + "' and [Length] = '" + FRM_UPDATE_CARGOREQUEST.Update_Length + "' and [Width] = '" + FRM_UPDATE_CARGOREQUEST.Update_Width + "' and [Height] = '" + FRM_UPDATE_CARGOREQUEST.Update_Height + "'";
            CRUD.CUD(cargo_document_updatedetails);                     

            //-----------------------------------------------------------------------------------> computation of TotalVolumem3 ((width x length x height) x No.of Box / 1M)
            string totalvolume_computation = "Select sum(x.volume) as TotalResult from (Select round(([No. of Packages] * cast(Width as float) * Length * Height) / million, 4) as [Volume] from [dbo].[Tbl_Masterlist_CargoDetails] where  TransacNum = '" + FRM_REQUESTNOTIF_CARGO.CTransnum + "' and BudgetController = '"+FRM_REQUESTNOTIF_CARGO.CBudgetController+"' and Section = '"+ FRM_REQUESTNOTIF_CARGO.CSection+ "') as X";
            CRUD.RETRIEVESINGLE(totalvolume_computation);

            update_totalvolumem3 = CRUD.dt.Rows[0]["TotalResult"].ToString();
            //-----------------------------------------------------------------------------------> computation of Total Package (Total Package ++)
            string total_packages = "SELECT sum([No. of Packages]) as [TOTAL PACKAGE] from[dbo].[Tbl_Masterlist_CargoDetails] where  TransacNum = '" + FRM_REQUESTNOTIF_CARGO.CTransnum + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "' and Section = '" + FRM_REQUESTNOTIF_CARGO.CSection + "'";
            CRUD.RETRIEVESINGLE(total_packages);

            update_totalpackages = CRUD.dt.Rows[0]["TOTAL PACKAGE"].ToString();
            //-----------------------------------------------------------------------------------> computation of Total Weight (Total Weight ++)
            string total_weight = "SELECT sum(cast(Weight as float)) as [TOTAL WEIGHT] from[dbo].[Tbl_Masterlist_CargoDetails] where TransacNum = '" + FRM_REQUESTNOTIF_CARGO.CTransnum + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "' and Section = '" + FRM_REQUESTNOTIF_CARGO.CSection + "'";
            CRUD.RETRIEVESINGLE(total_weight);

            update_totalgrossweight = CRUD.dt.Rows[0]["TOTAL WEIGHT"].ToString();

            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            FRM_UPDATE_CARGOREQUEST._instance.load_result_cargodetails_computations();

            this.Close();
        }
    }
}
