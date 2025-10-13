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
    public partial class FRM_CENTRALIZEDAPPROVAL : Form
    {
        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        public FRM_CENTRALIZEDAPPROVAL()
        {
            InitializeComponent();
            initialize_webview();

            //this.Opacity = 0.99;
            //timer1.Interval = 200;
            //timer1.Enabled = true;
            //timer1.Tick += timer1_Tick;
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 37);
            //panelSidemenu.Controls.Add(leftBorderBtn);

            //Form - Settings
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel7_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void lblDpcumentviewingpage_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Common.ReleaseCapture();
                Common.SendMessage(Handle, Common.WM_NCLBUTTONDOWN, Common.HT_CAPTION, 0);
            }
        }

        private void FRM_CENTRALIZEDAPPROVAL_Load(object sender, EventArgs e)
        {

        }

        public void initialize_webview()
        {
            this.Controls.Add(webviewApproval);
            webviewApproval.Dock = DockStyle.Fill;
            webviewApproval.BringToFront();

            webviewApproval.Source = new Uri("http://apbiphbpswb01:8080/approval-system/");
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
    }
}
