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
    public partial class FRM_VIEWING_OF_FILE : Form
    {

        public static FRM_VIEWING_OF_FILE _instance;
        public FRM_VIEWING_OF_FILE()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_OF_FILE_Load(object sender, EventArgs e)
        {
            
        }

        private void FRM_VIEWING_OF_FILE_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        public void finished_FINISHED_REQUEST()
        {
            try
            {
                txtTransacNum.Text = FRM_DOCUMENTS_VIEWINGPAGE.Transactionno;
                string select_loa_data = "select * from Tbl_Document_Label where Transnum = '" + FRM_DOCUMENTS_VIEWINGPAGE.Transactionno + "' and Requestor = '" + FRM_DOCUMENTS_VIEWINGPAGE.BudgetController + "'";
                CRUD.RETRIEVESINGLE(select_loa_data);
                lblFullname.Text = CRUD.dt.Rows[0]["Requestor"].ToString();
                lbldatetime.Text = CRUD.dt.Rows[0]["Date_Requested"].ToString();
                lblLink.Text = CRUD.dt.Rows[0]["Document_Fileno"].ToString();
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
            finished_FINISHED_REQUEST();
        }

        private void btnprintlabels_Click(object sender, EventArgs e)
        {

        }
    }
}
