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
    public partial class FRM_VIEWINGOFPHOTO_CARGO : Form
    {
        public static FRM_VIEWINGOFPHOTO_CARGO _instance;
        public FRM_VIEWINGOFPHOTO_CARGO()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWINGOFPHOTO_CARGO_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label4_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        public void viewing_of_uploadedphoto()
        {
            try
            {
                txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.Transactionno_photo_cargo;
                string select_loa_data = "select * from [dbo].[Tbl_UploadFile_Cargo] where [Transnum] = '" + FRM_UPDATE_CARGOREQUEST.Transactionno_photo_cargo + "' and [UploadBy] = '" + FRM_UPDATE_CARGOREQUEST.BudgetController_photo_cargo + "'";
                CRUD.RETRIEVESINGLE(select_loa_data);
                lblFullname.Text = CRUD.dt.Rows[0]["UploadBy"].ToString();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            viewing_of_uploadedphoto();
        }
    }
}
