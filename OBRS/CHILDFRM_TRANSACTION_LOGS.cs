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
    public partial class CHILDFRM_TRANSACTION_LOGS : Form
    {
        public static CHILDFRM_TRANSACTION_LOGS _instance;
        private Button currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        public CHILDFRM_TRANSACTION_LOGS()
        {
            _instance = this;
            InitializeComponent();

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

        private void btnDocument_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_TRANSACTIONLOGS_DOCUMENTS());

            btnDocument.ForeColor = Color.Black;
            btnDocument.BackColor = Color.Yellow;

            btnCargo.BackColor = Color.FromArgb(0, 135, 122);
            btnCargo.ForeColor = Color.WhiteSmoke;
        }

        private void btnCargo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FRM_TRANSACTIONLOGS_CARGO());

            btnDocument.ForeColor = Color.WhiteSmoke;
            btnDocument.BackColor = Color.FromArgb(0, 135, 122);

            btnCargo.BackColor = Color.Yellow;
            btnCargo.ForeColor = Color.Black;
        }
    }
}
