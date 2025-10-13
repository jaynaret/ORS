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
    public partial class CHILDFRM_ENDORSETOWH_CATEGORY : Form
    {
        public static CHILDFRM_ENDORSETOWH_CATEGORY _instance;
        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;

        public CHILDFRM_ENDORSETOWH_CATEGORY()
        {
            _instance = this;
            InitializeComponent();
        }

        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //Button
                currentBtn = (Button)senderBtn;
                currentBtn.BackColor = Color.FromArgb(16, 85, 192);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                //currentBtn.BackColor = color;
                //currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                //currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                //Left Border Button
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
                //picturebox
                //imageBox.BackColor = Color.FromArgb(36, 9, 53);
                //imageBox.ForeColor = color;
                //imageBox.Image = ContentAlignment.MiddleCenter;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                //open only form
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            // lblTitleChildForm.Text = childForm.Text;
        }

        private void DisableButton()
        {
            if (currentBtn != null)
            {

                currentBtn.BackColor = Color.FromArgb(16, 85, 192);
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                //currentBtn.BackColor = Color.Gainsboro;
                //currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                //currentBtn.ImageAlign = ContentAlignment.MiddleRight;

            }
        }

        private void Reset()
        {
            DisableButton();
            leftBorderBtn.Visible = false;
            //   lblTitleChildForm.Text = "HOME";

        }

        public void opendocuments()
        {
            OpenChildForm(new FRM_ENDORSETOWH_DOCUMENT());
        }

        public void opencargo()
        {

            OpenChildForm(new FRM_ENDORSETOWH_CARGO());
        }

        private void btnDocument_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_ENDORSETOWH_DOCUMENT());

            btnDocument.ForeColor = Color.Black;
            btnDocument.BackColor = Color.Yellow;

            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.ForeColor = Color.WhiteSmoke;
        }

        private void btnCargo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_ENDORSETOWH_CARGO());

            btnDocument.ForeColor = Color.WhiteSmoke;
            btnDocument.BackColor = Color.FromArgb(0, 135, 122);

            btnCargo.BackColor = Color.Yellow;
            btnCargo.ForeColor = Color.Black;
        }

        //----------------------------------------------------------------------------------->Select Count For Section SPV Approval Application
        string countspvapproval;
        string countspvapprovalx;
        public void countall_tbl_masterlist_endorsetowh()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_endorsetowh = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'ENDORSE TO WH'";
                bool Count_select_pending_endorsetowh = BPS_LOGIN.RETRIEVESINGLE(select_endorsetowh);
                if (Count_select_pending_endorsetowh == true)
                {
                    countspvapproval = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countspvapproval;

                string select_endorsetowhx = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'ENDORSE TO WH'";
                bool Count_select_pending_endorsetowhx = BPS_LOGIN.RETRIEVESINGLE(select_endorsetowhx);
                if (Count_select_pending_endorsetowhx == true)
                {
                    countspvapprovalx = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countspvapprovalx;

            }
            else
            {
                string select_endorsetowh = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'ENDORSE TO WH'";
                bool Count_select_pending_endorsetowh = BPS_LOGIN.RETRIEVESINGLE(select_endorsetowh);
                if (Count_select_pending_endorsetowh == true)
                {
                    countspvapproval = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countspvapproval;

                string select_endorsetowhx = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'ENDORSE TO WH'";
                bool Count_select_pending_endorsetowhx = BPS_LOGIN.RETRIEVESINGLE(select_endorsetowhx);
                if (Count_select_pending_endorsetowhx == true)
                {
                    countspvapprovalx = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countspvapprovalx;
            }

            
        }

        private void CHILDFRM_ENDORSETOWH_CATEGORY_Load(object sender, EventArgs e)
        {
            countall_tbl_masterlist_endorsetowh();
            //timer2.Start();
        }

        int timeleft = 5;
        private void timer2_Tick(object sender, EventArgs e)
        {
            if (timeleft > 0)
            {
                timeleft = timeleft - 1;
                lblcountdown.Text = timeleft + "";
            }

            if (lblcountdown.Text == "0")
            {
                timeleft = 5;
                countall_tbl_masterlist_endorsetowh();
            }
        }
    }
}
