using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_MOTHERFORM : Form
    {
        public static FRM_MOTHERFORM _instance;

        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;

        public FRM_MOTHERFORM()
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
            panelSidemenu.Controls.Add(leftBorderBtn);

            //Form - Settings
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void panel6_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblTitleChildForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnArrowLeft_Click(object sender, EventArgs e)
        {
            if (btnArrowRight.Visible == false)
            {
                panelSidemenu.Size = new Size(55, 720);
                panelbtnController.Location = new Point(10, 485);
                btnArrowLeft.Visible = false;
                btnArrowRight.Visible = true;

                btnTransactionLogs.Text = "";
                btnForLoaCostApp.Text = "";
                btnShipmentStatus.Text = "";
                btnRejectedReq.Text = "";
                btnAdmin.Text = "";
                //btnFedExx.Text = "";
                //btnDHLL.Text = "";
            }
            else
            {
                panelSidemenu.Size = new Size(225, 720);
                panelbtnController.Location = new Point(180, 457);
                btnArrowLeft.Visible = true;
                btnArrowRight.Visible = false;
            }
        }

        private void btnArrowRight_Click(object sender, EventArgs e)
        {
            if (btnArrowRight.Visible == false)
            {
                panelSidemenu.Size = new Size(55, 720);
                panelbtnController.Location = new Point(10, 485);
                btnArrowLeft.Visible = false;
                btnArrowRight.Visible = true;

            }
            else
            {
                panelSidemenu.Size = new Size(225, 720);
                panelbtnController.Location = new Point(182, 485);
                btnArrowLeft.Visible = true;
                btnArrowRight.Visible = false;
                btnTransactionLogs.Text = "TRANSACTION LOGS";
                btnForLoaCostApp.Text = "FINISHED REQUEST";
                btnShipmentStatus.Text = "SHIPMENT STATUS";
                btnRejectedReq.Text = "REJECTED REQUEST";
                btnAdmin.Text = "ADMINISTRATION";
                

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Opacity == 1)
            {
                timer1.Stop();
            }
            Opacity += .2;
        }
        string computername;
        private void FRM_MOTHERFORM_Load(object sender, EventArgs e)
        {

            //string transactionnumber = BPS_LOGIN.TransNUM_();
            //MessageBox.Show(transactionnumber);


            computername = Environment.MachineName;
            Process.Start(@"\\apbiphsh04\B1_BIPHCommon\13_Ship\00. OUTBOUND REQUEST SYSTEM\ORSTemp.bat");

            
            RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\International", true);
            key.SetValue("sShortDate", "MM/dd/yyyy");

            //System version update
            if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
            {
                Version ver = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion; lblSystemVersion.Text = string.Format("Version: {0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision, Assembly.GetEntryAssembly().GetName().Name);
            }
            else
            {
                var ver = Assembly.GetExecutingAssembly().GetName().Version; lblSystemVersion.Text = string.Format("Version: {0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision, Assembly.GetEntryAssembly().GetName().Name);
            }

            BPS_LOGIN.CheckLogin();
            lblname.Text = BPS_LOGIN.FullName;
            label15.Text = BPS_LOGIN.EmpNo;
            label16.Text = BPS_LOGIN.ADID;
            lblsection.Text = BPS_LOGIN.SECTION;
            lblposition.Text = BPS_LOGIN.Position;
            lblemail.Text = BPS_LOGIN.Email;
            lblcostcode.Text = BPS_LOGIN.COSTCODE;


            user_matrix();
            //user_matrix_motherform();
            Selectallnotiffromrequest();
            //update_all_status();
            select_note();
        }


        string note;
        string date;
        private void select_note()
        {
            if(lblsection.Text == "SHIP")
            {
                string select_tblnote = "SELECT * FROM [dbo].[Tbl_ORS_Note]";
                CRUD.RETRIEVESINGLE(select_tblnote);
                note = CRUD.dt.Rows[0]["Note"].ToString();
                date = CRUD.dt.Rows[0]["DateTime"].ToString();
                richtxtNote.Text = note;
                lblDateTime.Text = date;
            }
            else
            {
                string select_tblnote = "SELECT * FROM [dbo].[Tbl_ORS_Note]";
                CRUD.RETRIEVESINGLE(select_tblnote);
                note = CRUD.dt.Rows[0]["Note"].ToString();
                date = CRUD.dt.Rows[0]["DateTime"].ToString();
                richtxtNote.Text = note;
                lblDateTime.Text = date;
                richtxtNote.ReadOnly = true;
                btnSaveNote.Visible = false;
            }


            
        }

        public void user_matrix()
        {

            bool dtg_checkAdmin = false;
            string admin_data = string.Empty;
            admin_data = "Select FULL_NAME from Tbl_Admin_List where FULL_NAME = '" + lblname.Text + "'";
            dtg_checkAdmin = BPS_LOGIN.RETRIEVESINGLE_ORS(admin_data);
            if (dtg_checkAdmin == true)
            {
                btnAdmin.Visible = true;
                btnSaveNote.Visible = true;
            }
            else
            {
                btnAdmin.Visible = false;
                btnSaveNote.Visible = false;
            }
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

        string TransNum = string.Empty;
        string TransNum1 = string.Empty;
        string TransNum2 = string.Empty;
        string TransNum3 = string.Empty;
        string TransNum4 = string.Empty;
        string TransNum5 = string.Empty;
        string TransNum6 = string.Empty;
        string TransNum7 = string.Empty;
        string TransNum8 = string.Empty;
        string TransNum9 = string.Empty;

       
        public void update_all_status()
        {
            string update_section_spv_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '1'";
            bool update_status_spv = BPS_LOGIN.RETRIEVESINGLE(update_section_spv_approval);
            if (update_status_spv == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum = drows["TransacNum"].ToString();

                    string section_mgr_approval = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'SECTION SPV APPROVAL' where TransacNum = '" + TransNum + "'";
                    CRUD.CUD(section_mgr_approval);
                                     
                }
            }
            else
            {

            }

            string update_section_mgr_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '2'";
            bool update_status = BPS_LOGIN.RETRIEVESINGLE(update_section_mgr_approval);
            if (update_status == true)
            {
                foreach(DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum1 = drows["TransacNum"].ToString();

                    string section_mgr_approval = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'SECTION MGR APPROVAL' where TransacNum = '"+ TransNum1 + "'";
                    CRUD.CUD(section_mgr_approval);
                }              
            }
            else
            {

            }

            string update_ors_pic_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '3'";
            bool update_status_orspic = BPS_LOGIN.RETRIEVESINGLE(update_ors_pic_approval);
            if (update_status_orspic == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum2 = drows["TransacNum"].ToString();

                    string section_orspic_approval = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'ORS PIC APPROVAL' where TransacNum = '" + TransNum2 + "'";
                    CRUD.CUD(section_orspic_approval);
                }
            }
            else
            {

            }

            string update_ors_spv_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '4'";
            bool update_status_orsspv = BPS_LOGIN.RETRIEVESINGLE(update_ors_spv_approval);
            if (update_status_orsspv == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum3 = drows["TransacNum"].ToString();

                    string section_orsspv_approval = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'ORS SPV APPROVAL' where TransacNum = '" + TransNum3 + "'";
                    CRUD.CUD(section_orsspv_approval);
                }
            }
            else
            {

            }

            string update_ors_finishedcargo = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'ENDORSE TO WH'";
            bool update_status_finished = BPS_LOGIN.RETRIEVESINGLE(update_ors_finishedcargo);
            if (update_status_finished == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();

                    string section_orsspv_approval = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'ENDORSE TO WH' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_orsspv_approval);
                }
            }
            else
            {

            }

            string update_ors_forpickup = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'FOR PICK UP'";
            bool update_status_forpickup = BPS_LOGIN.RETRIEVESINGLE(update_ors_forpickup);
            if (update_status_forpickup == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();

                    string section_forpickup = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'FOR PICK UP' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_forpickup);
                }
            }
            else
            {

            }

            string update_ors_delivered = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'DELIVERED'";
            bool update_status_delivered = BPS_LOGIN.RETRIEVESINGLE(update_ors_delivered);
            if (update_status_delivered == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'DELIVERED' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string update_ors_forcostapp = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'FOR COST APP'";
            bool update_status_forcostapp = BPS_LOGIN.RETRIEVESINGLE(update_ors_forcostapp);
            if (update_status_forcostapp == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'FOR COST APP' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string update_ors_finished1 = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'FINISHED'";
            bool update_status_finished1 = BPS_LOGIN.RETRIEVESINGLE(update_ors_finished1);
            if (update_status_finished1 == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();
                     
                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'FINISHED' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string update_ors_REJECT = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'REJECT'";
            bool update_status_REJECT = BPS_LOGIN.RETRIEVESINGLE(update_ors_REJECT);
            if (update_status_REJECT == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();

                    string section_REJECT = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'REJECT' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_REJECT);
                }
            }
            else
            {

            }

            string update_ors_CANCELLED = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'CANCELLED'";
            bool update_status_CANCELLED = BPS_LOGIN.RETRIEVESINGLE(update_ors_CANCELLED);
            if (update_status_CANCELLED == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum4 = drows["TransacNum"].ToString();

                    string section_REJECT = "Update [dbo].[Tbl_Masterlist_Request_Cargo] set [Request Status] = 'CANCELLED' where TransacNum = '" + TransNum4 + "'";
                    CRUD.CUD(section_REJECT);
                }
            }
            else
            {

            }


            //------------------------------------------------------------------------------------------------------- DOCUMENTS

            string DOC_update_section_spv_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '1'";
            bool DOC_update_status_spv = BPS_LOGIN.RETRIEVESINGLE(DOC_update_section_spv_approval);
            if (DOC_update_status_spv == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum5 = drows["TransacNum"].ToString();

                    string section_mgr_approval = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'SECTION SPV APPROVAL' where TransacNum = '" + TransNum5 + "'";
                    CRUD.CUD(section_mgr_approval);
                }
            }
            else
            {

            }

            string DOC_update_section_mgr_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '2'";
            bool DOC_update_status = BPS_LOGIN.RETRIEVESINGLE(DOC_update_section_mgr_approval);
            if (DOC_update_status == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum6 = drows["TransacNum"].ToString();

                    string section_mgr_approval = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'SECTION MGR APPROVAL' where TransacNum = '" + TransNum6 + "'";
                    CRUD.CUD(section_mgr_approval);
                }
            }
            else
            {

            }

            string DOC_update_ors_pic_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '3'";
            bool DOC_update_status_orspic = BPS_LOGIN.RETRIEVESINGLE(DOC_update_ors_pic_approval);
            if (DOC_update_status_orspic == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum7 = drows["TransacNum"].ToString();

                    string section_orspic_approval = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'ORS PIC APPROVAL' where TransacNum = '" + TransNum7 + "'";
                    CRUD.CUD(section_orspic_approval);
                }
            }
            else
            {

            }

            string DOC_update_ors_spv_approval = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '4'";
            bool DOC_update_status_orsspv = BPS_LOGIN.RETRIEVESINGLE(DOC_update_ors_spv_approval);
            if (DOC_update_status_orsspv == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum8 = drows["TransacNum"].ToString();

                    string section_orsspv_approval = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'ORS SPV APPROVAL' where TransacNum = '" + TransNum8 + "'";
                    CRUD.CUD(section_orsspv_approval);
                }
            }
            else
            {

            }

            string DOC_update_ors_finished = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'ENDORSE TO WH'";
            bool DOC_update_status_finished = BPS_LOGIN.RETRIEVESINGLE(DOC_update_ors_finished);
            if (DOC_update_status_finished == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_orsspv_approval = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'ENDORSE TO WH' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_orsspv_approval);
                }
            }
            else
            {

            }

            string DOC_update_forpickup = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'FOR PICK UP'";
            bool DOC_update_status_forpickup = BPS_LOGIN.RETRIEVESINGLE(DOC_update_forpickup);
            if (DOC_update_status_forpickup == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_forpickup = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'FOR PICK UP' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_forpickup);
                }
            }
            else
            {

            }

            string DOC_update_delivered = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'DELIVERED'";
            bool DOC_update_status_delivered = BPS_LOGIN.RETRIEVESINGLE(DOC_update_delivered);
            if (DOC_update_status_delivered == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'DELIVERED' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string DOC_update_forcostapp = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'FOR COST APP'";
            bool DOC_update_status_forcostapp = BPS_LOGIN.RETRIEVESINGLE(DOC_update_forcostapp);
            if (DOC_update_status_forcostapp == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'FOR COST APP' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string DOC_update_finished1 = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'FINISHED'";
            bool DOC_update_status_finished1 = BPS_LOGIN.RETRIEVESINGLE(DOC_update_finished1);
            if (DOC_update_status_finished1 == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'FINISHED' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string DOC_update_REJECT = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'REJECT'";
            bool DOC_update_status_REJECT = BPS_LOGIN.RETRIEVESINGLE(DOC_update_REJECT);
            if (DOC_update_status_REJECT == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'REJECT' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

            string DOC_update_CANCELLED = "Select * from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [STATUS] = 'CANCELLED'";
            bool DOC_update_status_CANCELLED = BPS_LOGIN.RETRIEVESINGLE(DOC_update_CANCELLED);
            if (DOC_update_status_CANCELLED == true)
            {
                foreach (DataRow drows in BPS_LOGIN.dt.Rows)
                {
                    TransNum9 = drows["TransacNum"].ToString();

                    string section_delivered = "Update [dbo].[Tbl_Masterlist_Request_Documents] set [Request Status] = 'CANCELLED' where TransacNum = '" + TransNum9 + "'";
                    CRUD.CUD(section_delivered);
                }
            }
            else
            {

            }

        }

        public void Selectallnotiffromrequest()
        {
            countall_tbl_masterlist_request_docu();
            countall_tbl_masterlist_forloa();
            countall_tbl_nextworking_days();
            countall_tbl_sectionmgr_approval();
            countall_tbl_ors_pic();
            countall_tbl_ors_spv();
        }

        private struct RGBColors
        {
            //public static Color color1 = Color.FromArgb(101, 252, 252);
            //public static Color color2 = Color.FromArgb(101, 252, 252);
            //public static Color color3 = Color.FromArgb(101, 252, 252);
            //public static Color color4 = Color.FromArgb(101, 252, 252);
            //public static Color color5 = Color.FromArgb(101, 252, 252);
            //public static Color color6 = Color.FromArgb(101, 252, 252);
            public static Color color7 = Color.FromArgb(134, 245, 255);
            //public static Color color8 = Color.FromArgb(101, 252, 252);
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
            lblTitleChildForm.Text = childForm.Text;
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
            lblTitleChildForm.Text = "HOME";

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_DASHBOARD());
            btnHome.Enabled = true;           
            panelRequestForm.Visible = false;
          
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnDashboard.BackColor = Color.FromArgb(40, 114, 155);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            Selectallnotiffromrequest();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            currentChildForm.Close();
            Reset();
            DataProgressBar.Visible = false;
            btnHome.Enabled = false;
            panelRequestForm.Visible = false;


            panelAdmin.Visible = false;
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);

            Selectallnotiffromrequest();
        }

        private void btnRequestNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_REQUEST_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);

            //Selectallnotiffromrequest();
        }

        private void btnForApprovalNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_FORAPPROVALNOTIF());
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);
          
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            Selectallnotiffromrequest();
        }

        private void btnNextWdNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_NEXTWDNOTIF());
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(27, 188, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

           

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            Selectallnotiffromrequest();
        }

        private void btnOngoingNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_ONGOINGNOTIF());
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

           

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;


            Selectallnotiffromrequest();
        }

        private void btnForPickUpNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_FORPICKUPNOTIF());
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

          

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            Selectallnotiffromrequest();
        }

        private void btnDliveredNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_DELIVEREDNOTIF());
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

          

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            Selectallnotiffromrequest();
        }

        private void btnCancelledNotif_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_CANCELLEDNOTIF());
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
          //  btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(27, 188, 155);
           
           

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            Selectallnotiffromrequest();
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_REQUEST());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = true;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(40, 114, 155);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);


            //Selectallnotiffromrequest();

        }

        private void btnShipmentStatus_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_SHIPMENTSTATUS());
            DataProgressBar.Visible = true;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;         
            panelAdmin.Visible = false;



            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(40, 114, 155);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);

            //Selectallnotiffromrequest();


        }


     

      

        private void panelRequestForm_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDocuments_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_REQUESTDOCUMENTS());
            btnHome.Enabled = true;

            btnDocuments.BackColor = Color.Yellow;
            btnDocuments.ForeColor = Color.Black;


            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.ForeColor = Color.WhiteSmoke;

            clear_tbltemporary_documentsdetails();
            //Selectallnotiffromrequest();
        }

        public void clear_tbltemporary_documentsdetails()
        {
            CRUD.RETRIEVESINGLE("Delete from [dbo].[Tbl_Temporary_DocumentsDetails] where Section = '" + BPS_LOGIN.SECTION + "' AND BudgetController = '"+BPS_LOGIN.FullName+"'");
        }

        private void btnCargo_Click(object sender, EventArgs e)
        {
            clear_tbltemporary_cargodetails();
            clear_tbltemporary_itemdesc();
            OpenChildForm(new CHILDFRM_REQUESTCARGO());
            btnHome.Enabled = true;

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.WhiteSmoke;

            btnCargo.BackColor = Color.Yellow;
            btnCargo.ForeColor = Color.Black;

            
            //Selectallnotiffromrequest();
        }
        //-----------------------------------------------------------------------------------> Delete all from temporary table cargodetails
        public void clear_tbltemporary_cargodetails()
        {
            CRUD.RETRIEVESINGLE("Delete from [dbo].[Tbl_Temporary_CargoDetails] where Section = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computername + "'");
        }
        //-----------------------------------------------------------------------------------> Delete all from temporary table itemdescription
        public void clear_tbltemporary_itemdesc()
        {
            CRUD.RETRIEVESINGLE("Delete from [dbo].[Tbl_Temporary_ItemDescription] where Section = '" + BPS_LOGIN.SECTION + "' AND ComputerNumber = '" + computername + "'");
        }
        //-----------------------------------------------------------------------------------> Reload form
        public void call_reqdocuments()
        {                 
           OpenChildForm(new CHILDFRM_REQUESTDOCUMENTS());          
        }
        //-----------------------------------------------------------------------------------> Reload form
        public void call_cargo()
        {
            OpenChildForm(new CHILDFRM_REQUESTCARGO());
        }
        ////-----------------------------------------------------------------------------------> Reload form
        //public void call_reqnotif()
        //{
        //    OpenChildForm(new FRM_REQUESTNOTIF());
        //}
        ////-----------------------------------------------------------------------------------> Reload form
        //public void call_cargonotif()
        //{
        //    OpenChildForm(new FRM_REQUESTNOTIF_CARGO());
        //}
        //-----------------------------------------------------------------------------------> Reload form
        public void call_cargoLOA()
        {
            OpenChildForm(new FRM_LOA_APPLICATION_NOTIF());
        }

        public void call_uploadesignature()
        {
            OpenChildForm(new FRM_UPLOAD_ESIGNATURE());
        }
        //----------------------------------------------------------------------------------->Select Count Request Notification
        string count1;
        string count2;
        public void countall_tbl_masterlist_request_docu()
        {         
            if(lblsection.Text == "SHIP")
            {
                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    count1 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    count2 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }
                int countrequest = Convert.ToInt32(count1);
                int countcargo = Convert.ToInt32(count2);
                lblRequestNotif.Text = (countrequest + countcargo).ToString();
            }
            else
            {
                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' AND [SECTION] = '" + lblsection.Text + "'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    count1 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '1' AND [SECTION] = '" + lblsection.Text + "'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    count2 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }
                int countrequest = Convert.ToInt32(count1);
                int countcargo = Convert.ToInt32(count2);
                lblRequestNotif.Text = (countrequest + countcargo).ToString();
            }


            
            
        }

        //----------------------------------------------------------------------------------->Select Count For Loa Application
        string countloa;      
        public void countall_tbl_masterlist_forloa()
        {
            if(lblsection.Text == "SHIP")
            {
                string select_pending_forloa = "select count(*) from Tbl_Cargo_ForLoaApplication";
                bool Count_select_pending_forloa = CRUD.RETRIEVESINGLE(select_pending_forloa);
                if (Count_select_pending_forloa == true)
                {
                    countloa = CRUD.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                lblForLoa.Text = countloa;
            }
            else
            {
                string select_pending_forloa = "select count(*) from Tbl_Cargo_ForLoaApplication where SECTION = '" + lblsection.Text + "'";
                bool Count_select_pending_forloa = CRUD.RETRIEVESINGLE(select_pending_forloa);
                if (Count_select_pending_forloa == true)
                {
                    countloa = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }


                lblForLoa.Text = countloa;
            }

           
        }

        string nxtwd1;
        string nxtwd2;
         string nxtwd3;
        public void countall_tbl_nextworking_days()
        {
            if(lblsection.Text == "SHIP")
            {
                string select_request_documents = "select count(*) from Tbl_Documents_NextWorkingDay";
                bool Count_select_requestdocu = CRUD.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    nxtwd1 = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                string select_cargo = "select count(*) from [dbo].[Tbl_Cargo_NextWorkingDay]";
                bool Count_select_cargo = CRUD.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    nxtwd2 = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                string select_cargo2 = "select count(*) from [dbo].[Tbl_Cargo_NextWorkingDay_LOA]";
                bool Count_select_cargo2 = CRUD.RETRIEVESINGLE(select_cargo2);
                if (Count_select_cargo2 == true)
                {
                    nxtwd3 = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                int countcargo2 = Convert.ToInt32(nxtwd3);
                int countrequest = Convert.ToInt32(nxtwd1);
                int countcargo = Convert.ToInt32(nxtwd2);
                lblNxtWD.Text = (countrequest + countcargo + countcargo2).ToString();
            }
            else
            {
                string select_request_documents = "select count(*) from Tbl_Documents_NextWorkingDay where SECTION = '" + lblsection.Text + "'";
                bool Count_select_requestdocu = CRUD.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    nxtwd1 = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                string select_cargo = "select count(*) from [dbo].[Tbl_Cargo_NextWorkingDay] where SECTION = '" + lblsection.Text + "'";
                bool Count_select_cargo = CRUD.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    nxtwd2 = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                string select_cargo2 = "select count(*) from [dbo].[Tbl_Cargo_NextWorkingDay_LOA] where SECTION = '" + lblsection.Text + "'";
                bool Count_select_cargo2 = CRUD.RETRIEVESINGLE(select_cargo2);
                if (Count_select_cargo2 == true)
                {
                    nxtwd3 = CRUD.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                int countcargo2 = Convert.ToInt32(nxtwd3);
                int countrequest = Convert.ToInt32(nxtwd1);
                int countcargo = Convert.ToInt32(nxtwd2);
                lblNxtWD.Text = (countrequest + countcargo + countcargo2).ToString();
            }

            
        }

        string mgr1;
        string mgr2;
        public void countall_tbl_sectionmgr_approval()
        {
            if(lblsection.Text == "SHIP")
            {
                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    mgr1 = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '2'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    mgr2 = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                int countrequest = Convert.ToInt32(mgr1);
                int countcargo = Convert.ToInt32(mgr2);
                lblSectionMgrApproval.Text = (countrequest + countcargo).ToString();
            }
            else
            {
                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '2'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    mgr1 = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '2'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    mgr2 = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                int countrequest = Convert.ToInt32(mgr1);
                int countcargo = Convert.ToInt32(mgr2);
                lblSectionMgrApproval.Text = (countrequest + countcargo).ToString();
            }           
        }

        string orspic1;
        string orspic2;
        public void countall_tbl_ors_pic()
        {
            if(lblsection.Text == "SHIP")
            {
                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    orspic1 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where [APPROVER ID] = '3'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    orspic2 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }
                int countrequest = Convert.ToInt32(orspic1);
                int countcargo = Convert.ToInt32(orspic2);
                lblORSPICApproval.Text = (countrequest + countcargo).ToString();
            }
            else
            {
                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '3'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    orspic1 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '3'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    orspic2 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }
                int countrequest = Convert.ToInt32(orspic1);
                int countcargo = Convert.ToInt32(orspic2);
                lblORSPICApproval.Text = (countrequest + countcargo).ToString();
            }          
        }

        string orsspv1;
        string orsspv2;
        public void countall_tbl_ors_spv()
        {
            if(lblsection.Text == "SHIP")
            {

                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where  [APPROVER ID] = '4'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    orsspv1 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where  [APPROVER ID] = '4'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    orsspv2 = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                int countrequest = Convert.ToInt32(orsspv1);
                int countcargo = Convert.ToInt32(orsspv2);
                lblORSSpvApproval.Text = (countrequest + countcargo).ToString();
            }
            else
            {

                string select_request_documents = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Documents] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '4'";
                bool Count_select_requestdocu = BPS_LOGIN.RETRIEVESINGLE(select_request_documents);
                if (Count_select_requestdocu == true)
                {
                    orsspv1 = BPS_LOGIN.dt.Rows[0][0].ToString();
                }
                else
                {

                }

                string select_cargo = "select count(*) from [APBIPHBPSDB02].ORS.[dbo].[Tbl_Masterlist_Request_Cargo] a join [APBIPHBPSDB02].Centralized_LOGIN_DB.[dbo].[Tbl_ApprovalTRANSACTION] b on a.transacNum = b.[SYSTEM TRANSACTION] where section = '" + lblsection.Text + "' AND [APPROVER ID] = '4'";
                bool Count_select_cargo = BPS_LOGIN.RETRIEVESINGLE(select_cargo);
                if (Count_select_cargo == true)
                {
                    orsspv2 = BPS_LOGIN.dt.Rows[0][0].ToString();

                }
                else
                {

                }
                int countrequest = Convert.ToInt32(orsspv1);
                int countcargo = Convert.ToInt32(orsspv2);
                lblORSSpvApproval.Text = (countrequest + countcargo).ToString();
            }


        }

        private void btnRequestorList_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_REQUESTORS_LIST());
            btnHome.Enabled = true;

            btnRequestorList.BackColor = Color.Yellow;
            btnRequestorList.ForeColor = Color.Black;

            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;

            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;

            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;

            btnAdminAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnAdminAccess.ForeColor = Color.White;

            //Selectallnotiffromrequest();

        }

        private void btnCompanyList_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_COMPANYNAME_LIST());
            btnHome.Enabled = true;


            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;

            btnCompanyList.BackColor = Color.Yellow;
            btnCompanyList.ForeColor = Color.Black;

            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;

            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;

            btnAdminAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnAdminAccess.ForeColor = Color.White;

            //Selectallnotiffromrequest();
        }

        private void btnUsersMatrix_Click(object sender, EventArgs e)
        {
            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;

            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;

            btnUsersMatrix.BackColor = Color.Yellow;
            btnUsersMatrix.ForeColor = Color.Black;

            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;

            btnAdminAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnAdminAccess.ForeColor = Color.White;

            //Selectallnotiffromrequest();
        }

        private void btnUsersAccess_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_USERACCESS());

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;

            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;

            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;

            btnUsersAccess.BackColor = Color.Yellow;
            btnUsersAccess.ForeColor = Color.Black;

            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;

            btnAdminAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnAdminAccess.ForeColor = Color.White;

            //Selectallnotiffromrequest();

        }

        private void btnForApprovalNotif_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_LOA_APPLICATION_NOTIF());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;
            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);

            //Selectallnotiffromrequest();        
        }

        private void btnNextWdNotif_Click_1(object sender, EventArgs e)
        {

            OpenChildForm(new FRM_MGRAPPROVAL_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(27, 188, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;
            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
            //Selectallnotiffromrequest();
        }

        private void btnForPickUpNotif_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_ORSPIC_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;      
            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;


            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
            //Selectallnotiffromrequest();
        }

        public void click_orspicapproval_button()
        {

            btnForPickUpNotif.PerformClick();
        }

        private void btnDliveredNotif_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_ORSSPV_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(27, 188, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;
            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;
            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
            //Selectallnotiffromrequest();
        }

        private void btnCancelledNotif_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_NEXTWD_CATEGORY());           
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;
            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
           // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(27, 188, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;
            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);

            //Selectallnotiffromrequest();

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_RELOAD());
           
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;
            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;
      
            timer3.Start();                       
        }

        public static bool newrequest = false;

        // Simulate network speed (replace with actual logic)
        private int CheckNetworkSpeed()
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = ping.Send("8.8.8.8", 1000);
                    if (reply.Status == IPStatus.Success)
                    {
                        // Simulate speed: fast <50ms, slow >150ms
                        return (int)reply.RoundtripTime < 50 ? 50 : 5;
                    }
                }
            }
            catch
            {
                return 0; // No network
            }
            return 0;
        }


        int timeleft = 15;
        private void timer2_Tick(object sender, EventArgs e)
        {         
            // Check network speed (simulate or use actual logic)
            int networkSpeed = CheckNetworkSpeed();

            // Change WiFi signal based on speed
            if (networkSpeed == 0)
            {
                picDisconnected.Visible = true;
                picConnected.Visible = false;
                picSlowconnection.Visible = false; // Set your no signal image       
            }
            else if (networkSpeed < 10)
            {
                picSlowconnection.Visible = true;
                picConnected.Visible = false;
                picDisconnected.Visible = false;// Set your slow signal image

                try
                {
                    if (newrequest == true)
                    {
                        Selectallnotiffromrequest();
                        update_all_status();
                        newrequest = false;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            else
            {
                picConnected.Visible = true;
                picSlowconnection.Visible = false;
                picDisconnected.Visible = false;// Set your fast signal image

                try
                {
                    if (newrequest == true)
                    {
                        Selectallnotiffromrequest();
                        update_all_status();
                        newrequest = false;
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }

        int timeleft1 = 7;
        private void timer3_Tick(object sender, EventArgs e)
        {
            if (timeleft1 > 0)
            {
                timeleft1 = timeleft1 - 1;
                lblcountdown1.Text = timeleft1 + "";
            }

            if (lblcountdown1.Text == "0")
            {
                timeleft1 = 7;
                Selectallnotiffromrequest();
                update_all_status();
                currentChildForm.Close();
                Reset();
                timer3.Stop();
            }
        }

       

        private void btnEsignature_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_UPLOAD_ESIGNATURE());
            btnHome.Enabled = true;

            btnEsignature.BackColor = Color.Yellow;
            btnEsignature.ForeColor = Color.Black;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;

            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;

            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;

            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnAdminAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnAdminAccess.ForeColor = Color.White;
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_RELOAD());

            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;
            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);

            timer3.Start();
        }

        private void user_matrix_motherform()
        {
            if(BPS_LOGIN.SECTION == "Shipping Control")
            {              
                btnRequest.Visible = false;              
            }
            else
            {

            }
        }
      
    
        private void btnAdmin_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_ADMINPAGE());
            DataProgressBar.Visible = false;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = true;


            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(40, 114, 155);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

        private void btnTransactionLogs_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_TRANSACTION_LOGS());
            DataProgressBar.Visible = false;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(40, 114, 155);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

      

        private void btnForLoaCostApp_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_FORLOACOST_APP());
            DataProgressBar.Visible = false;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(40, 114, 155);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

        private void btnEndorsetoWH_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_ENDORSETOWH_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(40, 114, 155);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

        private void btnForPickup_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_FORPICKUP_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(40, 114, 155);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);

            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
        }

        private void btnDelivered_Click(object sender, EventArgs e)
        {


            OpenChildForm(new CHILDFRM_DELIVERED_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(40, 114, 155);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

        private void btnForCostApp_Click(object sender, EventArgs e)
        {

            OpenChildForm(new CHILDFRM_FORCOSTAPP_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
            btnForCostApp.BackColor = Color.FromArgb(40, 114, 155);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;


            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

        private void btnRejectedReq_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILDFRM_REJECT_CATEGORY());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            // btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnRejectedReq.BackColor = Color.FromArgb(40, 114, 155);
            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
            btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
            btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
            btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
            btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);

            panel4.BackColor = Color.FromArgb(119, 207, 201);
            panel6.BackColor = Color.FromArgb(119, 207, 201);
            panel5.BackColor = Color.FromArgb(119, 207, 201);
            panel9.BackColor = Color.FromArgb(119, 207, 201);
        }

     

        private void btnDHL_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.dhl.com/us-en/home.html");
        }

        private void btnFEDEX_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.fedex.com/en-ph/home.html");
        }

        private void btnSaveNote_Click(object sender, EventArgs e)
        {
            string delete_system = "DELETE FROM Tbl_ORS_Note";
            CRUD.CUD(delete_system);
            string insert_into_tblorsnote = "INSERT INTO Tbl_ORS_Note ([Note],[DateTime]) VALUES ('"+ richtxtNote.Text + "','" + DateTime.Now.ToString() + "')";
            CRUD.CUD(insert_into_tblorsnote);
            select_note();
            MessageBox.Show("Note Updated Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCAS_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("http://apbiphbpswb01:8080/approval-system/index.php?systemID=0&systemNo=0&linktype=login");
        }

        public void click_button_LOA()
        {
            btnForApprovalNotif.PerformClick();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Close();
            System.Diagnostics.Process.Start(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\17_Installer\ORS\setup.exe");
        }

        private void btnHome222_Click(object sender, EventArgs e)
        {
            try
            {
                currentChildForm.Close();
                Reset();
                DataProgressBar.Visible = false;
                btnHome.Enabled = false;
                panelRequestForm.Visible = false;


                panelAdmin.Visible = false;
                btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
                btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
                btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
                //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
                btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
                btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
                btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

                btnRequest.BackColor = Color.FromArgb(24, 68, 93);
                btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
                btnEndorsetoWH.BackColor = Color.FromArgb(24, 68, 93);
                btnForPickup.BackColor = Color.FromArgb(24, 68, 93);
                btnDelivered.BackColor = Color.FromArgb(24, 68, 93);
                btnForCostApp.BackColor = Color.FromArgb(24, 68, 93);
                btnForLoaCostApp.BackColor = Color.FromArgb(24, 68, 93);
                btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);
                btnRejectedReq.BackColor = Color.FromArgb(24, 68, 93);
                btnAdmin.BackColor = Color.FromArgb(24, 68, 93);

                Selectallnotiffromrequest();
            }
            catch
            {

            }
           
        }

        private void btnAddnewaddress_Click(object sender, EventArgs e)
        {
            //FRM_ADD_CONSIGNEEINFO A = new FRM_ADD_CONSIGNEEINFO();
            //FRM_ADD_CONSIGNEEINFO._instance.validation_for_addnewaddress();
            //A.ShowDialog();
            OpenChildForm(new FRM_ADD_CONSIGNEEINFO());
        }

        private void btnCopyText_Click(object sender, EventArgs e)
        {
            string textToCopy = txtLink.Text;

            // Copy the text to the clipboard
            Clipboard.SetText(textToCopy);

            // Show a message box to confirm the text is copied
            MessageBox.Show("Text copied to clipboard: " + textToCopy, "Success!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 A = new Form1();
            A.ShowDialog();
        }

        private void btnFedExx_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_FEDEX());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;


            panel4.BackColor = Color.FromArgb(255, 128, 0);
            panel6.BackColor = Color.FromArgb(255, 128, 0);
            panel5.BackColor = Color.FromArgb(255, 128, 0);
            panel9.BackColor = Color.FromArgb(255, 128, 0);

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;
            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;
        }

        private void btnDHLL_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_DHL());
            DataProgressBar.Visible = false;
            btnHome.Enabled = true;
            panelRequestForm.Visible = false;
            panelAdmin.Visible = false;

            panel4.BackColor = Color.Gold;
            panel6.BackColor = Color.Gold;
            panel5.BackColor = Color.Gold;
            panel9.BackColor = Color.Gold;

            btnRequestNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForApprovalNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnNextWdNotif.BackColor = Color.FromArgb(40, 114, 155);
            //btnOngoingNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnForPickUpNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnDliveredNotif.BackColor = Color.FromArgb(40, 114, 155);
            btnCancelledNotif.BackColor = Color.FromArgb(40, 114, 155);

            btnDashboard.BackColor = Color.FromArgb(24, 68, 93);
            btnRequest.BackColor = Color.FromArgb(24, 68, 93);
            btnShipmentStatus.BackColor = Color.FromArgb(24, 68, 93);
            btnAdmin.BackColor = Color.FromArgb(24, 68, 93);
            btnTransactionLogs.BackColor = Color.FromArgb(24, 68, 93);

            btnDocuments.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnDocuments.ForeColor = Color.White;
            btnCargo.ForeColor = Color.White;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;
            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;
            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;
            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;
            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
            System.Diagnostics.Process.Start(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\17_Installer\ORS\setup.exe");
        }

        private void btnAdminAccess_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHILFRM_ADMIN_ACCESS());

            btnAdminAccess.BackColor = Color.Yellow;
            btnAdminAccess.ForeColor = Color.Black;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;

            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;

            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;

            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;
            
        }

        private void btnpullout_Click(object sender, EventArgs e)
        {
            OpenChildForm(new pullout());

            btnpullout.BackColor = Color.Yellow;
            btnpullout.ForeColor = Color.Black;

            btnRequestorList.BackColor = Color.FromArgb(0, 135, 122);
            btnRequestorList.ForeColor = Color.White;

            btnCompanyList.BackColor = Color.FromArgb(0, 135, 122);
            btnCompanyList.ForeColor = Color.White;

            btnUsersMatrix.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersMatrix.ForeColor = Color.White;

            btnUsersAccess.BackColor = Color.FromArgb(0, 135, 122);
            btnUsersAccess.ForeColor = Color.White;

            btnEsignature.BackColor = Color.FromArgb(0, 135, 122);
            btnEsignature.ForeColor = Color.White;
        }
    }
}
