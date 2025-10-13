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
    public partial class FRM_VIEWING_URGENTREASON : Form
    {
        public static FRM_VIEWING_URGENTREASON _instance;
        public FRM_VIEWING_URGENTREASON()
        {
            _instance = this;
            InitializeComponent();
        }

        private void FRM_VIEWING_URGENTREASON_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void select_reason_document()
        {
            string select_tblurgent_reason = "SELECT * FROM [dbo].[Tbl_Urgent_Reason] WHERE [TransacNum] = '"+FRM_DOCUMENTS_VIEWINGPAGE.transanum_to_verifyreason + "' ";
            CRUD.RETRIEVESINGLE(select_tblurgent_reason);
            richtxtFilePath.Text = CRUD.dt.Rows[0]["Reason"].ToString();

        }

        public void select_reason_cargo()
        {
            string select_tblurgent_reason = "SELECT * FROM [dbo].[Tbl_Urgent_Reason] WHERE [TransacNum] = '" + FRM_UPDATE_CARGOREQUEST.transanum_to_verifyreason + "' ";
            CRUD.RETRIEVESINGLE(select_tblurgent_reason);
            richtxtFilePath.Text = CRUD.dt.Rows[0]["Reason"].ToString();

        }

        private void FRM_VIEWING_URGENTREASON_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }
    }
}
