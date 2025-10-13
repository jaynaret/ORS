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
    public partial class CHILDFRM_REQUEST_CATEGORY : Form
    {
        public static CHILDFRM_REQUEST_CATEGORY _instance;
        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        public CHILDFRM_REQUEST_CATEGORY()
        {
            _instance = this;
            InitializeComponent();
            timer2.Start();

            //this.Opacity = 0.99;
            //timer1.Interval = 200;
            //timer1.Enabled = true;
            //timer1.Tick += timer1_Tick;
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 37);
           // panelSidemenu.Controls.Add(leftBorderBtn);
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


        public void opendocuments()
        {
            btnDocument.PerformClick();
        }

        public void opencargo()
        {
            OpenChildForm(new FRM_REQUESTNOTIF_CARGO());
        }

        private void btnDocument_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_REQUESTNOTIF());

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

        private void btnCargo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_REQUESTNOTIF_CARGO());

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

        private void CHILDFRM_REQUEST_CATEGORY_Load(object sender, EventArgs e)
        {
            //OpenChildForm(new FRM_REQUESTNOTIF());
            //btnDocument.ForeColor = Color.Black;
            //btnDocument.BackColor = Color.Yellow;
            countall_tbl_masterlist_request_documentscargo();
           
        }

        //----------------------------------------------------------------------------------->Select Count For Section SPV Approval Application
        string countspvapproval;
        string countspvapprovalx;
        public void countall_tbl_masterlist_request_documentscargo()
        {
            if(FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_pending_forspvapproval = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = 1";
                bool Count_select_pending_forspvapproval = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapproval);
                if (Count_select_pending_forspvapproval == true)
                {
                    countspvapproval = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countspvapproval;

                string select_pending_forspvapprovalx = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = 1";
                bool Count_select_pending_forspvapprovalx = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapprovalx);
                if (Count_select_pending_forspvapprovalx == true)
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
                string select_pending_forspvapproval = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = 1";
                bool Count_select_pending_forspvapproval = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapproval);
                if (Count_select_pending_forspvapproval == true)
                {
                    countspvapproval = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countspvapproval;

                string select_pending_forspvapprovalx = "select count(*) FROM [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + BPS_LOGIN.SECTION + "' AND [APPROVER ID] = 1";
                bool Count_select_pending_forspvapprovalx = BPS_LOGIN.RETRIEVESINGLE(select_pending_forspvapprovalx);
                if (Count_select_pending_forspvapprovalx == true)
                {
                    countspvapprovalx = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countspvapprovalx;
            }            
        }

        private void panelDesktop_Paint(object sender, PaintEventArgs e)
        {

        }

        //-----------------------------------------------------------------------------------> Reload form
        public void call_reqnotif()
        {
            OpenChildForm(new FRM_REQUESTNOTIF());
        }
        //-----------------------------------------------------------------------------------> Reload form
        public void call_cargonotif()
        {
            OpenChildForm(new FRM_REQUESTNOTIF_CARGO());
        }
        int timeleft = 5;
        private void timer2_Tick(object sender, EventArgs e)
        {
           
        }

        public void click_SPV_button_docs()
        {
            btnDocument.PerformClick();
        }

        public void click_SPV_button_cargo()
        {
            btnCargo.PerformClick();
        }

        private void timer2_Tick_1(object sender, EventArgs e)
        {
            try
            {
                //Select query
                if (timeleft > 0)
                {
                    timeleft = timeleft - 1;
                    lblcountdown.Text = timeleft + "";
                }

                if (lblcountdown.Text == "0")
                {
                    timeleft = 5;
                    countall_tbl_masterlist_request_documentscargo();
                }
            }           
            catch (Exception ex)
            {
                
            }
        }




    }
}
