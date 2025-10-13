using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static OBRS.CHILDFRM_REQUESTCARGO;

namespace OBRS
{
    public partial class FRM_EDIT_CARGOITEMDESC : Form
    {
        public FRM_EDIT_CARGOITEMDESC()
        {
            InitializeComponent();
        }

        private void FRM_EDIT_CARGOITEMDESC_Load(object sender, EventArgs e)
        {
            txtSalesOrder.Text = CHILDFRM_REQUESTCARGO.xxSalesOrder;
            txtPartCode.Text = CHILDFRM_REQUESTCARGO.xxPartCode;
            txtDescription.Text = CHILDFRM_REQUESTCARGO.xxDescription;
            txtQuantity.Text = CHILDFRM_REQUESTCARGO.xxQuantity;
            txtUOM.Text = CHILDFRM_REQUESTCARGO.xxUOM;
            txtUnitValue.Text = CHILDFRM_REQUESTCARGO.xxUnitValue;
            txtCurrency.Text = CHILDFRM_REQUESTCARGO.xxCurrency;
            txtCountryofOrigin.Text = CHILDFRM_REQUESTCARGO.xxCountryofOrigin;
            txtWeightItem.Text = CHILDFRM_REQUESTCARGO.xxWeightItem;
        }

        public static string xQty;
        public static string xTotalAmount;
        private void btnSave_Click(object sender, EventArgs e)
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_ItemDescription
            string cargo_edititemdesc = "Update [dbo].[Tbl_Temporary_ItemDescription] set [Sales order] = '" + txtSalesOrder.Text + "' , [Part Code] = '" + txtPartCode.Text + "', [Description of Goods] = '" + txtDescription.Text + "', Quantity = '" + txtQuantity.Text + "', UOM = '" + txtUOM.Text + "', [Unit Value] = '" + txtUnitValue.Text + "', [Currency] = '" + txtCurrency.Text + "', [Country of Origin] = '" + txtCountryofOrigin.Text + "', Weight = '"+txtWeightItem.Text+"' where  [Sales order] = '" + CHILDFRM_REQUESTCARGO.xxSalesOrder + "' AND [Part Code] = '" + CHILDFRM_REQUESTCARGO.xxPartCode + "'AND [Description of Goods] = '" + CHILDFRM_REQUESTCARGO.xxDescription + "'AND Quantity = '" + CHILDFRM_REQUESTCARGO.xxQuantity + "'AND UOM = '" + CHILDFRM_REQUESTCARGO.xxUOM + "' AND Section = '" + CHILDFRM_REQUESTCARGO.xxSection + "' AND BudgetController = '" + CHILDFRM_REQUESTCARGO.xxBudgetController + "' AND [Unit Value] = '" + CHILDFRM_REQUESTCARGO.xxUnitValue + "' AND Currency = '" + CHILDFRM_REQUESTCARGO.xxCurrency + "' AND [Country of Origin] = '" + CHILDFRM_REQUESTCARGO.xxCountryofOrigin + "' AND Weight = '"+ CHILDFRM_REQUESTCARGO.xxWeightItem+ "' AND TempID = '"+ CHILDFRM_REQUESTCARGO.TempID+ "'";
            CRUD.CUD(cargo_edititemdesc);

           
            //select temporary table item description
            string select_tbltemporary = "SELECT * FROM [dbo].[Tbl_Temporary_ItemDescription] WHERE BudgetController = '" + CHILDFRM_REQUESTCARGO.xxBudgetController + "' and TempID = '" + CHILDFRM_REQUESTCARGO.TempID + "' and Section = '" + CHILDFRM_REQUESTCARGO.xxSection + "'";
            CRUD.RETRIEVESINGLE(select_tbltemporary);
            string uniquecode = CRUD.dt.Rows[0]["UniqueCode"].ToString();

            //-----------------------------------------------------------------------------------> computation of Total Quantity PCS
            string total_qty = "SELECT sum(cast([Quantity] as float)) as [TOTAL QTY] from[dbo].[Tbl_Temporary_ItemDescription] where BudgetController = '" + CHILDFRM_REQUESTCARGO.xxBudgetController + "' and Section = '" + CHILDFRM_REQUESTCARGO.xxSection + "' and UniqueCode = '"+uniquecode+"'";
            CRUD.RETRIEVESINGLE(total_qty);
            xQty = CRUD.dt.Rows[0]["TOTAL QTY"].ToString();

            //-----------------------------------------------------------------------------------> Update of Total Amount Row
            int NumberOfQty = Convert.ToInt32(txtQuantity.Text);
            Decimal NumberofUnitValue = Convert.ToDecimal(txtUnitValue.Text);
            string totalamountres = Math.Round(Convert.ToDecimal((NumberOfQty * NumberofUnitValue)), 2).ToString();


            //------------------------------------>update tbltempo totalamount row
            string sqlquery = "Update Tbl_Temporary_ItemDescription set [Total Amount] = '" + totalamountres + "' where BudgetController = '" + CHILDFRM_REQUESTCARGO.xxBudgetController + "' and Section = '" + BPS_LOGIN.SECTION + "' and TempID = '" + CHILDFRM_REQUESTCARGO.TempID + "'";
            CRUD.CUD(sqlquery);
          
            //-----------------------------------------------------------------------------------> computation of TotalAmount (Quantity * UnitValue = TotalAmount)
             string total_amount = "Select sum(cast(x.volume as float)) as TotalAmount from (Select round((cast([Quantity] as float) * cast([Unit Value] as float)),2) as [Volume] from [dbo].[Tbl_Temporary_ItemDescription] where BudgetController = '" + CHILDFRM_REQUESTCARGO.xxBudgetController + "' and Section = '" + CHILDFRM_REQUESTCARGO.xxSection + "' and UniqueCode = '"+uniquecode+"') as X";
            CRUD.RETRIEVESINGLE(total_amount);
            xTotalAmount = CRUD.dt.Rows[0]["TotalAmount"].ToString();

            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            CHILDFRM_REQUESTCARGO._instance.select_all_tbltemporary_EDITITEMDESC();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
