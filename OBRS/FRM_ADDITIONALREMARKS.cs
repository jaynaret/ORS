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
    public partial class FRM_ADDITIONALREMARKS : Form
    {
        public FRM_ADDITIONALREMARKS()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel3_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void label61_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

    
        private void txtRemarks_TextChanged(object sender, EventArgs e)
        {
            if (txtRemarks.Text == "")
            {
                btnSave.Enabled = false;
            }
            else
            {
                btnSave.Enabled = true;
            }
        }

        public static string remarks;
        private void btnSave_Click(object sender, EventArgs e)
        {
            //string insert_into_tbladditionalremarks = "INSERT INTO [dbo].[Tbl_Additional_Remarks] ([Remarks],[DateTime]) VALUES ('" + txtRemarks.Text + "','" +DateTime.Now.ToString("dd-MMM-yy hh:mm tt") + "')";
            //CRUD.CUD(insert_into_tbladditionalremarks);
            remarks = txtRemarks.Text;
            this.Close();
            FRM_CARGO_VIEWPAGE._instance.remarks_input();
        }
    }
}
