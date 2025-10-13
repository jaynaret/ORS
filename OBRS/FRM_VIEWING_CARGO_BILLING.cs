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
    public partial class FRM_VIEWING_CARGO_BILLING : Form
    {
        public static FRM_VIEWING_CARGO_BILLING _instance;
        public FRM_VIEWING_CARGO_BILLING()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_CARGO_BILLING_MouseDown(object sender, MouseEventArgs e)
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

        public void viewing_of_billing_details()
        {
            try
            {
                txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.Transactionno_billing_cargo;
                string select_loa_data = "select * from [dbo].[Tbl_Billing_Details] where [Transnum] = '" + FRM_UPDATE_CARGOREQUEST.Transactionno_billing_cargo + "' and [Billing Incharge] = '" + FRM_UPDATE_CARGOREQUEST.BudgetController_billing_cargo + "'";
                CRUD.RETRIEVESINGLE(select_loa_data);
                lblFullname.Text = CRUD.dt.Rows[0]["Billing Incharge"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["FileLink"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClose.PerformClick();
            }
        }

        public void viewing_of_finished_details()
        {
            try
            {
                txtTransacNum.Text = FRM_CARGO_EDITPAGE.Transacnum_billing;
                 
                bool BILLING = false;
                string Validation = string.Empty;
                Validation = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + txtTransacNum.Text + "'";
                BILLING = CRUD.RETRIEVESINGLE(Validation);
                if (BILLING == true)
                {
                    string select_tblbillingdetails = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + txtTransacNum.Text + "'";
                    CRUD.RETRIEVEDTG(dtg_billing_view, select_tblbillingdetails);
                    lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
                    this.dtg_billing_view.Columns["ID"].Visible = false;
                    this.dtg_billing_view.Columns["Billing Incharge"].Visible = false;
                    this.dtg_billing_view.Columns["Date Uploaded"].Visible = false;
                    selecttbl_additionalbillingdetails();
                }
                else
                {

                }
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnClose.PerformClick();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            viewing_of_billing_details();
        }

        private void FRM_VIEWING_CARGO_BILLING_Load(object sender, EventArgs e)
        {
            //select_billings();
        }

        public void select_billings()
        {
            txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.Transactionno_billing_cargo;
            lblFullname.Text = FRM_UPDATE_CARGOREQUEST.BudgetController_billing_cargo; ;
            bool BILLING = false;
            string Validation = string.Empty;
            Validation = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + txtTransacNum.Text + "'";
            BILLING = CRUD.RETRIEVESINGLE(Validation);
            if (BILLING == true)
            {
                string select_tblbillingdetails = "SELECT * FROM Tbl_Billing_Details WHERE [Transnum] = '" + txtTransacNum.Text + "' AND [Billing Incharge] = '" + lblFullname.Text + "'";
                CRUD.RETRIEVEDTG(dtg_billing_view, select_tblbillingdetails);
                lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
                this.dtg_billing_view.Columns["ID"].Visible = false;
                this.dtg_billing_view.Columns["Billing Incharge"].Visible = false;
                this.dtg_billing_view.Columns["Date Uploaded"].Visible = false;
                selecttbl_additionalbillingdetails();
            }
            else
            {

            }


        }

        public void selecttbl_additionalbillingdetails()
        {
            bool sqlquery = false;
            string Validation = string.Empty;
            Validation = "Select * from [dbo].[Tbl_Additional_Billing_Details] where [TransacNum] = '" + txtTransacNum.Text + "'";
            sqlquery = CRUD.RETRIEVESINGLE(Validation);
            if (sqlquery == true)
            {
                string select_additionalbillingdetails = "Select * from [dbo].[Tbl_Additional_Billing_Details] where [TransacNum] = '" + txtTransacNum.Text + "'";
                CRUD.RETRIEVESINGLE(select_additionalbillingdetails);
                txtWaybill.Text = CRUD.dt.Rows[0]["WaybillNo"].ToString();
                txtATDPort.Text = CRUD.dt.Rows[0]["ATDPort"].ToString();
                txtBillingReceivedDate.Text = CRUD.dt.Rows[0]["BillingReceivedDate"].ToString();
                txtCurrency.Text = CRUD.dt.Rows[0]["Currency"].ToString();
                txtCost.Text = CRUD.dt.Rows[0]["Cost"].ToString();               
            }
            else
            {
                txtWaybill.Text = "-";
                txtATDPort.Text = "-";
                txtBillingReceivedDate.Text = "-";
                txtCurrency.Text = "-";
                txtCost.Text = "-";
            }
        }

        string FileLink;
        private void dtg_billing_view_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                try
                {

                }
                catch
                {

                }
            }
            else if (e.ColumnIndex == 5)
            {
                try
                {
                    FileLink = dtg_billing_view.Rows[e.RowIndex].Cells["FileLink"].Value.ToString();
                    webBrowseLOA.Navigate(FileLink);
                }
                catch
                {

                }
            }
        }

        private void dtg_billing_view_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_billing_view.Rows[e.RowIndex].Cells[5].Style.Font = new Font("Microsoft Sans Serif", 15);
            dtg_billing_view.Rows[e.RowIndex].Cells[5].Style.BackColor = Color.MediumAquamarine;
        }
    }
}
