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
    public partial class FRM_VIEWING_OF_FILE_CARGO2 : Form
    {

        public static FRM_VIEWING_OF_FILE_CARGO2 _instance;
        public FRM_VIEWING_OF_FILE_CARGO2()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_OF_FILE_CARGO2_Load(object sender, EventArgs e)
        {

        }

        private void FRM_VIEWING_OF_FILE_CARGO2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        public void finished_FINISHED_REQUEST_Cargo2()
        {
            try
            {
                txtTransacNum.Text = FRM_CARGO_EDITPAGE.Transacnum;
                string select_cargopdf_label = "select * from Tbl_Cargo_Label where Transnum = '" + FRM_CARGO_EDITPAGE.Transacnum + "' and Requestor = '" + FRM_CARGO_EDITPAGE.BudController + "'";
                CRUD.RETRIEVESINGLE(select_cargopdf_label);
                lblFullname.Text = CRUD.dt.Rows[0]["Requestor"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date_Requested"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["Cargo_Fileno"].ToString();
                webBrowseLOA.Navigate(lblLink.Text);
            }
            catch
            {
                MessageBox.Show("PDF File Not Found. It may be deleted or move in other files.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);             
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            finished_FINISHED_REQUEST_Cargo2();
        }
    }
}
