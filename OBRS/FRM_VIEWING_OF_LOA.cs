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
    public partial class FRM_VIEWING_OF_LOA : Form
    {
        public static FRM_VIEWING_OF_LOA _instance;
        public FRM_VIEWING_OF_LOA()
        {
            _instance = this;
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FRM_VIEWING_OF_LOA_Load(object sender, EventArgs e)
        {

            //txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.transanum_to_viewloa;
            
            //string select_loa_data = "select * from Tbl_LOA_Application where Transnum = '" + txtTransacNum.Text + "' and [PEZA Incharge] = '"+ FRM_UPDATE_CARGOREQUEST.pezaincharge_to_viewloa+ "'";
            //CRUD.RETRIEVESINGLE(select_loa_data);
            //lblFullname.Text = CRUD.dt.Rows[0]["PEZA Incharge"].ToString();
            //lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
            //lblLink.Text = CRUD.dt.Rows[0]["FileLink"].ToString();
            //webBrowseLOA.Navigate(lblLink.Text);
        }

        private void FRM_VIEWING_OF_LOA_MouseDown(object sender, MouseEventArgs e)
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            webBrowseLOA.Navigate(lblLink.Text);
        }

        public void finished_loa_request()
        {
            txtTransacNum.Text = FRM_FINISHED_CARGOREQUEST.FTransnum;

            string select_loa_data = "select * from Tbl_LOA_Application where Transnum = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVESINGLE(select_loa_data);
            lblFullname.Text = CRUD.dt.Rows[0]["PEZA Incharge"].ToString();
            lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
            lblLink.Text = CRUD.dt.Rows[0]["FileLink"].ToString();
            webBrowseLOA.Navigate(lblLink.Text);
        }

        public void sectionspv_loa_viewing()
        {
            txtTransacNum.Text = FRM_UPDATE_CARGOREQUEST.transanum_to_viewloa;

            string select_loa_data = "select * from Tbl_LOA_Application where Transnum = '" + txtTransacNum.Text + "'";
            CRUD.RETRIEVESINGLE(select_loa_data);
            lblFullname.Text = CRUD.dt.Rows[0]["PEZA Incharge"].ToString();
            lbldatetime.Text = CRUD.dt.Rows[0]["Date Uploaded"].ToString();
            lblLink.Text = CRUD.dt.Rows[0]["FileLink"].ToString();
            webBrowseLOA.Navigate(lblLink.Text);
        }


    }
}
