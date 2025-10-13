namespace OBRS
{
    partial class FRM_VIEWING_CARGO_FORCOSTAPP
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnConfirmCostApplication = new System.Windows.Forms.Button();
            this.btnUploadNew = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblLink = new System.Windows.Forms.Label();
            this.txtTransacNum = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.lbldatetime = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblFullname = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.webBrowseLOA = new System.Windows.Forms.WebBrowser();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(5, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(658, 5);
            this.panel3.TabIndex = 81;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(5, 683);
            this.panel1.TabIndex = 80;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(663, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(5, 683);
            this.panel2.TabIndex = 79;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 683);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(668, 5);
            this.panel4.TabIndex = 78;
            // 
            // btnConfirmCostApplication
            // 
            this.btnConfirmCostApplication.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnConfirmCostApplication.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(95)))));
            this.btnConfirmCostApplication.FlatAppearance.BorderSize = 2;
            this.btnConfirmCostApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmCostApplication.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmCostApplication.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnConfirmCostApplication.Location = new System.Drawing.Point(434, 621);
            this.btnConfirmCostApplication.Name = "btnConfirmCostApplication";
            this.btnConfirmCostApplication.Size = new System.Drawing.Size(193, 33);
            this.btnConfirmCostApplication.TabIndex = 131;
            this.btnConfirmCostApplication.Text = "CONFIRM COST APPLICATION";
            this.btnConfirmCostApplication.UseVisualStyleBackColor = false;
            this.btnConfirmCostApplication.Click += new System.EventHandler(this.btnConfirmCostApplication_Click);
            // 
            // btnUploadNew
            // 
            this.btnUploadNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(155)))));
            this.btnUploadNew.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.btnUploadNew.FlatAppearance.BorderSize = 2;
            this.btnUploadNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadNew.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadNew.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnUploadNew.Location = new System.Drawing.Point(19, 77);
            this.btnUploadNew.Name = "btnUploadNew";
            this.btnUploadNew.Size = new System.Drawing.Size(155, 33);
            this.btnUploadNew.TabIndex = 130;
            this.btnUploadNew.Text = "UPLOAD NEW COST APP";
            this.btnUploadNew.UseVisualStyleBackColor = false;
            this.btnUploadNew.Click += new System.EventHandler(this.btnUploadNew_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.White;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.Gainsboro;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.MediumSeaGreen;
            this.btnRefresh.Image = global::OBRS.Properties.Resources.sinchronize_241;
            this.btnRefresh.Location = new System.Drawing.Point(585, 76);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.btnRefresh.Size = new System.Drawing.Size(43, 34);
            this.btnRefresh.TabIndex = 129;
            this.btnRefresh.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblLink
            // 
            this.lblLink.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLink.AutoSize = true;
            this.lblLink.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLink.ForeColor = System.Drawing.Color.Black;
            this.lblLink.Location = new System.Drawing.Point(15, 32);
            this.lblLink.Name = "lblLink";
            this.lblLink.Size = new System.Drawing.Size(34, 9);
            this.lblLink.TabIndex = 128;
            this.lblLink.Text = "File Link";
            // 
            // txtTransacNum
            // 
            this.txtTransacNum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTransacNum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTransacNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTransacNum.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransacNum.ForeColor = System.Drawing.Color.DarkGray;
            this.txtTransacNum.Location = new System.Drawing.Point(106, 37);
            this.txtTransacNum.Name = "txtTransacNum";
            this.txtTransacNum.ReadOnly = true;
            this.txtTransacNum.Size = new System.Drawing.Size(237, 28);
            this.txtTransacNum.TabIndex = 126;
            // 
            // label30
            // 
            this.label30.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label30.AutoSize = true;
            this.label30.ForeColor = System.Drawing.Color.Black;
            this.label30.Location = new System.Drawing.Point(15, 47);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(88, 13);
            this.label30.TabIndex = 127;
            this.label30.Text = "Invoice Number :";
            // 
            // lbldatetime
            // 
            this.lbldatetime.Location = new System.Drawing.Point(557, 667);
            this.lbldatetime.Name = "lbldatetime";
            this.lbldatetime.Size = new System.Drawing.Size(93, 13);
            this.lbldatetime.TabIndex = 125;
            this.lbldatetime.Text = "Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(467, 667);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 13);
            this.label3.TabIndex = 124;
            this.label3.Text = "Date Requested :";
            // 
            // lblFullname
            // 
            this.lblFullname.AutoSize = true;
            this.lblFullname.Location = new System.Drawing.Point(103, 666);
            this.lblFullname.Name = "lblFullname";
            this.lblFullname.Size = new System.Drawing.Size(33, 13);
            this.lblFullname.TabIndex = 123;
            this.lblFullname.Text = "name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 666);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 122;
            this.label1.Text = "Requestor Name:";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(370, 21);
            this.label4.TabIndex = 121;
            this.label4.Text = "[VIEWING OF PDF FILE] FOR COST APPLICAITON";
            // 
            // webBrowseLOA
            // 
            this.webBrowseLOA.Location = new System.Drawing.Point(14, 71);
            this.webBrowseLOA.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowseLOA.Name = "webBrowseLOA";
            this.webBrowseLOA.Size = new System.Drawing.Size(636, 590);
            this.webBrowseLOA.TabIndex = 120;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(100)))), ((int)(((byte)(98)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Location = new System.Drawing.Point(629, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 27);
            this.btnClose.TabIndex = 119;
            this.btnClose.Text = "❌";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FRM_VIEWING_CARGO_FORCOSTAPP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(668, 688);
            this.Controls.Add(this.btnConfirmCostApplication);
            this.Controls.Add(this.btnUploadNew);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblLink);
            this.Controls.Add(this.txtTransacNum);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.lbldatetime);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblFullname);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.webBrowseLOA);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_VIEWING_CARGO_FORCOSTAPP";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_VIEWING_CARGO_FORCOSTAPP";
            this.Load += new System.EventHandler(this.FRM_VIEWING_CARGO_FORCOSTAPP_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FRM_VIEWING_CARGO_FORCOSTAPP_MouseDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnConfirmCostApplication;
        private System.Windows.Forms.Button btnUploadNew;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblLink;
        private System.Windows.Forms.TextBox txtTransacNum;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label lbldatetime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblFullname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.WebBrowser webBrowseLOA;
        private System.Windows.Forms.Button btnClose;
    }
}