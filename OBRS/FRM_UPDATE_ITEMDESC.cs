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
    public partial class FRM_UPDATE_ITEMDESC : Form
    {
        public FRM_UPDATE_ITEMDESC()
        {
            InitializeComponent();
        }

        private void FRM_UPDATE_ITEMDESC_Load(object sender, EventArgs e)
        {
            txtSalesOrder.Text = FRM_UPDATE_CARGOREQUEST.Update_Sales_Order;
            txtPartCode.Text = FRM_UPDATE_CARGOREQUEST.Update_Part_Code;
            txtDescription.Text = FRM_UPDATE_CARGOREQUEST.Update_Description_of_Goods;
            txtQuantity.Text = FRM_UPDATE_CARGOREQUEST.Update_Quantity;
            txtUOM.Text = FRM_UPDATE_CARGOREQUEST.Update_UOM;
            txtUnitValue.Text = FRM_UPDATE_CARGOREQUEST.Update_Unit_Value;
            txtCurrency.Text = FRM_UPDATE_CARGOREQUEST.Update_Currency;
            txtCountryofOrigin.Text = FRM_UPDATE_CARGOREQUEST.Update_Country_Origin;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private void FRM_UPDATE_ITEMDESC_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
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

        public static string Itemdesc_Qty;
        public static string Itemdesc_TotalAmount;
        private void btnSave_Click(object sender, EventArgs e)
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_ItemDescription
            string cargo_edititemdesc = "Update [dbo].[Tbl_Masterlist_ItemDescription] set [Sales order] = '" + txtSalesOrder.Text + "' , [Part Code] = '" + txtPartCode.Text + "', [Description of Goods] = '" + txtDescription.Text + "', Quantity = '" + txtQuantity.Text + "', UOM = '" + txtUOM.Text + "', [Unit Value] = '" + txtUnitValue.Text + "', [Currency] = '" + txtCurrency.Text + "', [Country of Origin] = '" + txtCountryofOrigin.Text + "' where TransacNum = '" + FRM_REQUESTNOTIF_CARGO.CTransnum + "' and [Sales Order] = '" + FRM_UPDATE_CARGOREQUEST.Update_Sales_Order + "' and [Part Code] = '" + FRM_UPDATE_CARGOREQUEST.Update_Part_Code + "' and [Description of Goods] = '" + FRM_UPDATE_CARGOREQUEST.Update_Description_of_Goods + "' and [Quantity] = '" + FRM_UPDATE_CARGOREQUEST.Update_Quantity + "' and [UOM] = '" + FRM_UPDATE_CARGOREQUEST.Update_UOM + "' and [Unit Value] = '" + FRM_UPDATE_CARGOREQUEST.Update_Unit_Value + "' and [Currency] = '" + FRM_UPDATE_CARGOREQUEST.Update_Currency + "' and [Country of Origin] = '" + FRM_UPDATE_CARGOREQUEST.Update_Country_Origin + "'";
            CRUD.CUD(cargo_edititemdesc);

            //-----------------------------------------------------------------------------------> computation of Total Quantity PCS
            string total_qty = "SELECT sum(cast([Quantity] as float)) as [TOTAL QTY] from[dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_REQUESTNOTIF_CARGO.CTransnum + "' and Section = '" + FRM_REQUESTNOTIF_CARGO.CSection + "' and BudgetController = '"+FRM_REQUESTNOTIF_CARGO.CBudgetController+"'";
            CRUD.RETRIEVESINGLE(total_qty);
            Itemdesc_Qty = CRUD.dt.Rows[0]["TOTAL QTY"].ToString();

            //-----------------------------------------------------------------------------------> computation of TotalAmount (Quantity * UnitValue = TotalAmount)
            string total_amount = "Select sum(cast(x.volume as float)) as TotalAmount from (Select round((cast([Quantity] as float) * cast([Unit Value] as float)),2) as [Volume] from [dbo].[Tbl_Masterlist_ItemDescription] where TransacNum = '" + FRM_REQUESTNOTIF_CARGO.CTransnum + "' and Section = '" + FRM_REQUESTNOTIF_CARGO.CSection + "' and BudgetController = '" + FRM_REQUESTNOTIF_CARGO.CBudgetController + "') as X";
            CRUD.RETRIEVESINGLE(total_amount);
            Itemdesc_TotalAmount = CRUD.dt.Rows[0]["TotalAmount"].ToString();

            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            FRM_UPDATE_CARGOREQUEST._instance.load_result_itemdescription_computations();
            this.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtCurrency_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txtUnitValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUOM_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtPartCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void lbl5_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void txtSalesOrder_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCountryofOrigin_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
