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
    public partial class FRM_EDIT_DOCUMENTDETAILS : Form
    {
        public FRM_EDIT_DOCUMENTDETAILS()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        public static string dInvoiceNumber;
        public static string dDescription;
        public static string dQuantity;
        public static string dUOM;
        public static string dUnitWeight;
        public static string dCountryOfOrigin;
        public static string dSection;
        public static string dBudgetController;

        private void FRM_EDIT_DOCUMENTDETAILS_Load(object sender, EventArgs e)
        {
            txtInvoiceNumber.Text = CHILDFRM_REQUESTDOCUMENTS.dInvoiceNumber;
            txtDescription.Text = CHILDFRM_REQUESTDOCUMENTS.dDescription;
            txtQuantity.Text = CHILDFRM_REQUESTDOCUMENTS.dQuantity;
            txtUOM.Text = CHILDFRM_REQUESTDOCUMENTS.dUOM;
            txtUnitWeight.Text = CHILDFRM_REQUESTDOCUMENTS.dUnitWeight;
            txtCountryOrigin.Text = CHILDFRM_REQUESTDOCUMENTS.dCountryOfOrigin;         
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

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void txtUnitWeight_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //-----------------------------------------------------------------------------------> update table Tbl_Temporary_CargoDetails
            string cargo_documentdetails = "Update [dbo].[Tbl_Temporary_DocumentsDetails] set [Invoice Number] = '" + txtInvoiceNumber.Text + "' , [Description/Items] = '" + txtDescription.Text + "', [Quantity] = '" + txtQuantity.Text + "', [UOM] = '" + txtUOM.Text + "', [Unit Weight] = '" + txtUnitWeight.Text + "', [Country of Origin] = '" + txtCountryOrigin.Text + "' where  [Invoice Number] = '" + CHILDFRM_REQUESTDOCUMENTS.dInvoiceNumber + "' AND [Description/Items] = '" + CHILDFRM_REQUESTDOCUMENTS.dDescription + "'AND [Quantity] = '" + CHILDFRM_REQUESTDOCUMENTS.dQuantity + "'AND [UOM] = '" + CHILDFRM_REQUESTDOCUMENTS.dUOM + "'AND [Unit Weight] = '" + CHILDFRM_REQUESTDOCUMENTS.dUnitWeight + "' AND Section = '" + CHILDFRM_REQUESTDOCUMENTS.dSection + "' AND BudgetController = '" + CHILDFRM_REQUESTDOCUMENTS.dBudgetController + "'";
            CRUD.CUD(cargo_documentdetails);
            MessageBox.Show("Successfully Updated.", "Success.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            CHILDFRM_REQUESTDOCUMENTS._instance.select_all_from_temporarytable_documentsdetails();
            this.Close();

        }
    }
}
