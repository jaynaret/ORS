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
    public partial class FRM_NEXTWD_CATEGORY : Form
    {
        public static FRM_NEXTWD_CATEGORY _instance;
        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        public FRM_NEXTWD_CATEGORY()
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
            //lblTitleChildForm.Text = "HOME";

        }

        private void btnCargo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_NEXTWDNOTIF_CARGO());

            btnDocument.ForeColor = Color.WhiteSmoke;
            btnDocument.BackColor = Color.FromArgb(0, 135, 122);

            btnCargo.BackColor = Color.Yellow;
            btnCargo.ForeColor = Color.Black;

            btnCargowithLOA.ForeColor = Color.WhiteSmoke;
            btnCargowithLOA.BackColor = Color.FromArgb(0, 135, 122);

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
            OpenChildForm(new FRM_NEXTWDNOTIF());

            btnDocument.ForeColor = Color.Black;
            btnDocument.BackColor = Color.Yellow;

            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.ForeColor = Color.WhiteSmoke;

            btnCargowithLOA.ForeColor = Color.WhiteSmoke;
            btnCargowithLOA.BackColor = Color.FromArgb(0, 135, 122);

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
        string countmgrapproval;
        string countmgrapprovalx;
        string countmgrapprovalxx;
        public void countall_tbl_masterlist_mgrrequest_documentscargo()
        {
            if (FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_pending_forspvapproval = "select count(*) from Tbl_Documents_NextWorkingDay";
                bool Count_select_pending_forspvapproval = CRUD.RETRIEVESINGLE(select_pending_forspvapproval);
                if (Count_select_pending_forspvapproval == true)
                {
                    countmgrapproval = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countmgrapproval;

                string select_pending_forspvapprovalx = "select count(*) from Tbl_Cargo_NextWorkingDay";
                bool Count_select_pending_forspvapprovalx = CRUD.RETRIEVESINGLE(select_pending_forspvapprovalx);
                if (Count_select_pending_forspvapprovalx == true)
                {
                    countmgrapprovalx = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countmgrapprovalx;

                string select_pending_forspvapprovalxx = "select count(*) from Tbl_Cargo_NextWorkingDay_LOA";
                bool Count_select_pending_forspvapprovalxx = CRUD.RETRIEVESINGLE(select_pending_forspvapprovalxx);
                if (Count_select_pending_forspvapprovalxx == true)
                {
                    countmgrapprovalxx = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargoLOA.Text = countmgrapprovalxx;
            }
            else
            {
                string select_pending_forspvapproval = "select count(*) from Tbl_Documents_NextWorkingDay where SECTION = '" + BPS_LOGIN.SECTION + "'";
                bool Count_select_pending_forspvapproval = CRUD.RETRIEVESINGLE(select_pending_forspvapproval);
                if (Count_select_pending_forspvapproval == true)
                {
                    countmgrapproval = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lbldocuments.Text = countmgrapproval;

                string select_pending_forspvapprovalx = "select count(*) from Tbl_Cargo_NextWorkingDay where SECTION = '" + BPS_LOGIN.SECTION + "'";
                bool Count_select_pending_forspvapprovalx = CRUD.RETRIEVESINGLE(select_pending_forspvapprovalx);
                if (Count_select_pending_forspvapprovalx == true)
                {
                    countmgrapprovalx = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargo.Text = countmgrapprovalx;

                string select_pending_forspvapprovalxx = "select count(*) from Tbl_Cargo_NextWorkingDay_LOA where SECTION = '" + BPS_LOGIN.SECTION + "'";
                bool Count_select_pending_forspvapprovalxx = CRUD.RETRIEVESINGLE(select_pending_forspvapprovalxx);
                if (Count_select_pending_forspvapprovalxx == true)
                {
                    countmgrapprovalxx = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                lblCargoLOA.Text = countmgrapprovalxx;
            }

        }

        private void FRM_NEXTWD_CATEGORY_Load(object sender, EventArgs e)
        {
            countall_tbl_masterlist_mgrrequest_documentscargo();
        }

        private void btnCargowithLOA_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_NEXTWDNOTIF_CARGOWLOA());

            btnDocument.ForeColor = Color.WhiteSmoke;
            btnDocument.BackColor = Color.FromArgb(0, 135, 122);

            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.ForeColor = Color.WhiteSmoke;

            btnCargowithLOA.ForeColor = Color.Black;
            btnCargowithLOA.BackColor = Color.Yellow;
        }
    }
}
