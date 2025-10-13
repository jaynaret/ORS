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
    public partial class FRM_FORLOACOST_APP : Form
    {

        public static FRM_FORLOACOST_APP _instance;
        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        public FRM_FORLOACOST_APP()
        {
            _instance = this;
            InitializeComponent();
        }

        private void Calculate(int i)
        {
            double pow = Math.Pow(i, i);
        }
        public void DoWork(IProgress<int> progress)
        {
            // This method is executed in the context of
            // another thread (different than the main UI thread),
            // so use only thread-safe code
            for (int j = 0; j < 100000; j++)
            {
                Calculate(j);

                // Use progress to notify UI thread that progress has
                // changed
                if (progress != null)
                    progress.Report((j + 1) * 100 / 100000);
            }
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


        private void btnCargo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_FINISHED_CARGOREQUEST());

            btnDocument.ForeColor = Color.WhiteSmoke;
            btnDocument.BackColor = Color.FromArgb(0, 135, 122);

            btnCargo.BackColor = Color.Yellow;
            btnCargo.ForeColor = Color.Black;


            //DataProgressBar.Step = 2;

            //var progress = new Progress<int>(v =>
            //{
            //    // so it can safely update form controls
            //    DataProgressBar.Value = v;
            //});

            //// Run operation in another thread
            //await Task.Run(() => DoWork(progress));

            //// TODO: Do something after all calculations
            ////materialProgressBar1.Maximum = 100;   
        }

        private void btnDocument_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_FINISHED_DOCUMENTREQUEST());

            btnDocument.ForeColor = Color.Black;
            btnDocument.BackColor = Color.Yellow;

            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.ForeColor = Color.WhiteSmoke;

            //DataProgressBar.Step = 2;

            //var progress = new Progress<int>(v =>
            //{
            //    // so it can safely update form controls
            //    DataProgressBar.Value = v;
            //});

            //// Run operation in another thread
            //await Task.Run(() => DoWork(progress));

            //// TODO: Do something after all calculations
            ////materialProgressBar1.Maximum = 100;   

        }

        //----------------------------------------------------------------------------------->Select Count For Section SPV Approval Application
        string countorspicapproval;
        string countorspicapprovalx;
        public void countall_tbl_masterlist_request_documentscargo()
        {

            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_pending_forspvapproval = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED'";
                bool Count_select_pending_forspvapproval = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapproval);
                if (Count_select_pending_forspvapproval == true)
                {
                    countorspicapproval = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countorspicapproval;

                string select_pending_forspvapprovalx = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [STATUS] = 'FINISHED'";
                bool Count_select_pending_forspvapprovalx = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapprovalx);
                if (Count_select_pending_forspvapprovalx == true)
                {
                    countorspicapprovalx = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countorspicapprovalx;
            }
            else
            {
                string select_pending_forspvapproval = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED'";
                bool Count_select_pending_forspvapproval = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapproval);
                if (Count_select_pending_forspvapproval == true)
                {
                    countorspicapproval = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countorspicapproval;

                string select_pending_forspvapprovalx = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [STATUS] = 'FINISHED'";
                bool Count_select_pending_forspvapprovalx = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapprovalx);
                if (Count_select_pending_forspvapprovalx == true)
                {
                    countorspicapprovalx = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countorspicapprovalx;
            }

            
        }

        private void FRM_FORLOACOST_APP_Load(object sender, EventArgs e)
        {
            countall_tbl_masterlist_request_documentscargo();
        }
    }
}
