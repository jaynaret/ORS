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
    public partial class FRM_UPDATE_LOAITEMDESC : Form
    {
        public FRM_UPDATE_LOAITEMDESC()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_UPDATE_LOAITEMDESC_MouseDown(object sender, MouseEventArgs e)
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

        private void panel4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_UPDATE_LOAITEMDESC_Load(object sender, EventArgs e)
        {
            txtSalesOrder.Text = FRM_UPDATE_CARGOREQUEST.Update_Sales_Order2;
            txtPartCode.Text = FRM_UPDATE_CARGOREQUEST.Update_Part_Code2;
            txtDescription.Text = FRM_UPDATE_CARGOREQUEST.Update_Description_of_Goods2;
            txtQuantity.Text = FRM_UPDATE_CARGOREQUEST.Update_Quantity2;
            txtUOM.Text = FRM_UPDATE_CARGOREQUEST.Update_UOM2;
            txtUnitValue.Text = FRM_UPDATE_CARGOREQUEST.Update_Unit_Value2;
            txtCurrency.Text = FRM_UPDATE_CARGOREQUEST.Update_Currency2;
            txtCountryofOrigin.Text = FRM_UPDATE_CARGOREQUEST.Update_Country_Origin2;
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUnitValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        public static string Itemdesc_Qty2;
        public static string Itemdesc_TotalAmount2;
        private void btnSave_Click(object sender, EventArgs e)
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_ItemDescription
            string cargo_edititemdesc = "Update [dbo].[Tbl_Masterlist_ItemDescription] set [Sales order] = '" + txtSalesOrder.Text + "' , [Part Code] = '" + txtPartCode.Text + "', [Description of Goods] = '" + txtDescription.Text + "', Quantity = '" + txtQuantity.Text + "', UOM = '" + txtUOM.Text + "', [Unit Value] = '" + txtUnitValue.Text + "', [Currency] = '" + txtCurrency.Text + "', [Country of Origin] = '" + txtCountryofOrigin.Text + "' where TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and [Sales Order] = '" + FRM_UPDATE_CARGOREQUEST.Update_Sales_Order2 + "' and [Part Code] = '" + FRM_UPDATE_CARGOREQUEST.Update_Part_Code2 + "' and [Description of Goods] = '" + FRM_UPDATE_CARGOREQUEST.Update_Description_of_Goods2 + "' and [Quantity] = '" + FRM_UPDATE_CARGOREQUEST.Update_Quantity2 + "' and [UOM] = '" + FRM_UPDATE_CARGOREQUEST.Update_UOM2 + "' and [Unit Value] = '" + FRM_UPDATE_CARGOREQUEST.Update_Unit_Value2 + "' and [Currency] = '" + FRM_UPDATE_CARGOREQUEST.Update_Currency2 + "' and [Country of Origin] = '" + FRM_UPDATE_CARGOREQUEST.Update_Country_Origin2 + "'";
            CRUD.CUD(cargo_edititemdesc);

            //-----------------------------------------------------------------------------------> computation of Total Quantity PCS
            string total_qty = "SELECT sum(cast([Quantity] as float)) as [TOTAL QTY] from[dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "'";
            CRUD.RETRIEVESINGLE(total_qty);
            Itemdesc_Qty2 = CRUD.dt.Rows[0]["TOTAL QTY"].ToString();

            //-----------------------------------------------------------------------------------> computation of TotalAmount (Quantity * UnitValue = TotalAmount)
            string total_amount = "Select sum(cast(x.volume as float)) as TotalAmount from (Select round((cast([Quantity] as float) * cast([Unit Value] as float)),2) as [Volume] from [dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_LOA_APPLICATION_NOTIF.FTransnum + "' and Section = '" + FRM_LOA_APPLICATION_NOTIF.FSection + "' and BudgetController = '" + FRM_LOA_APPLICATION_NOTIF.FBudgetController + "') as X";
            CRUD.RETRIEVESINGLE(total_amount);
            Itemdesc_TotalAmount2 = CRUD.dt.Rows[0]["TotalAmount"].ToString();

            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            FRM_UPDATE_CARGOREQUEST._instance.load_result_itemdescription_computations_loa();
            this.Close();
        }
    }
}
