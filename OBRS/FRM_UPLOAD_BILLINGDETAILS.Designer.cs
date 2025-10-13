namespace OBRS
{
    partial class FRM_UPLOAD_BILLINGDETAILS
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.DataProgressBar = new System.Windows.Forms.ProgressBar();
            this.btnUploadFile = new System.Windows.Forms.Button();
            this.lblFullname = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.richtxtFilePath = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.lbltransnum = new System.Windows.Forms.Label();
            this.lblRequestype = new System.Windows.Forms.Label();
            this.btnFowardtoFinish = new System.Windows.Forms.Button();
            this.lblsection = new System.Windows.Forms.Label();
            this.dtg_billing_view = new System.Windows.Forms.DataGridView();
            this.webViewpdf = new System.Windows.Forms.WebBrowser();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtWaybill = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtCurrency = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.datetimeATD = new System.Windows.Forms.DateTimePicker();
            this.datetimeBillingReceived = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_billing_view)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Gold;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(5, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(970, 5);
            this.panel3.TabIndex = 65;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gold;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(5, 649);
            this.panel1.TabIndex = 64;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gold;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(975, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(5, 649);
            this.panel2.TabIndex = 63;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Gold;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 649);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(980, 5);
            this.panel4.TabIndex = 62;
            // 
            // DataProgressBar
            // 
            this.DataProgressBar.Location = new System.Drawing.Point(145, 121);
            this.DataProgressBar.Name = "DataProgressBar";
            this.DataProgressBar.Size = new System.Drawing.Size(314, 23);
            this.DataProgressBar.TabIndex = 83;
            // 
            // btnUploadFile
            // 
            this.btnUploadFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnUploadFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(95)))));
            this.btnUploadFile.FlatAppearance.BorderSize = 2;
            this.btnUploadFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadFile.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnUploadFile.Location = new System.Drawing.Point(14, 116);
            this.btnUploadFile.Name = "btnUploadFile";
            this.btnUploadFile.Size = new System.Drawing.Size(125, 33);
            this.btnUploadFile.TabIndex = 79;
            this.btnUploadFile.Text = "UPLOAD FILE";
            this.btnUploadFile.UseVisualStyleBackColor = false;
            this.btnUploadFile.Click += new System.EventHandler(this.btnUploadFile_Click);
            // 
            // lblFullname
            // 
            this.lblFullname.AutoSize = true;
            this.lblFullname.Location = new System.Drawing.Point(130, 89);
            this.lblFullname.Name = "lblFullname";
            this.lblFullname.Size = new System.Drawing.Size(33, 13);
            this.lblFullname.TabIndex = 78;
            this.lblFullname.Text = "name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 13);
            this.label1.TabIndex = 77;
            this.label1.Text = "Billing details in charge :";
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(155)))));
            this.btnSelectFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.btnSelectFile.FlatAppearance.BorderSize = 2;
            this.btnSelectFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectFile.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSelectFile.Location = new System.Drawing.Point(350, 43);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(109, 33);
            this.btnSelectFile.TabIndex = 76;
            this.btnSelectFile.Text = "SELECT FILE";
            this.btnSelectFile.UseVisualStyleBackColor = false;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // richtxtFilePath
            // 
            this.richtxtFilePath.Location = new System.Drawing.Point(14, 44);
            this.richtxtFilePath.Name = "richtxtFilePath";
            this.richtxtFilePath.ReadOnly = true;
            this.richtxtFilePath.Size = new System.Drawing.Size(330, 33);
            this.richtxtFilePath.TabIndex = 75;
            this.richtxtFilePath.Text = "";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.label4.Location = new System.Drawing.Point(12, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(218, 21);
            this.label4.TabIndex = 74;
            this.label4.Text = "[UPLOAD BILLING DETAILS]";
            this.label4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.label4_MouseDown);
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
            this.btnClose.Location = new System.Drawing.Point(941, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 27);
            this.btnClose.TabIndex = 73;
            this.btnClose.Text = "❌";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lbltransnum
            // 
            this.lbltransnum.AutoSize = true;
            this.lbltransnum.Location = new System.Drawing.Point(145, 105);
            this.lbltransnum.Name = "lbltransnum";
            this.lbltransnum.Size = new System.Drawing.Size(50, 13);
            this.lbltransnum.TabIndex = 84;
            this.lbltransnum.Text = "transnum";
            this.lbltransnum.Visible = false;
            // 
            // lblRequestype
            // 
            this.lblRequestype.AutoSize = true;
            this.lblRequestype.Location = new System.Drawing.Point(235, 26);
            this.lblRequestype.Name = "lblRequestype";
            this.lblRequestype.Size = new System.Drawing.Size(62, 13);
            this.lblRequestype.TabIndex = 85;
            this.lblRequestype.Text = "requesttype";
            this.lblRequestype.Visible = false;
            // 
            // btnFowardtoFinish
            // 
            this.btnFowardtoFinish.BackColor = System.Drawing.Color.Firebrick;
            this.btnFowardtoFinish.FlatAppearance.BorderColor = System.Drawing.Color.LightCoral;
            this.btnFowardtoFinish.FlatAppearance.BorderSize = 2;
            this.btnFowardtoFinish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFowardtoFinish.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFowardtoFinish.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnFowardtoFinish.Location = new System.Drawing.Point(241, 82);
            this.btnFowardtoFinish.Name = "btnFowardtoFinish";
            this.btnFowardtoFinish.Size = new System.Drawing.Size(218, 33);
            this.btnFowardtoFinish.TabIndex = 86;
            this.btnFowardtoFinish.Text = "FOWARD TO - FINISHED REQUEST";
            this.btnFowardtoFinish.UseVisualStyleBackColor = false;
            this.btnFowardtoFinish.Visible = false;
            this.btnFowardtoFinish.Click += new System.EventHandler(this.btnFowardtoFinish_Click);
            // 
            // lblsection
            // 
            this.lblsection.AutoSize = true;
            this.lblsection.Location = new System.Drawing.Point(303, 26);
            this.lblsection.Name = "lblsection";
            this.lblsection.Size = new System.Drawing.Size(41, 13);
            this.lblsection.TabIndex = 87;
            this.lblsection.Text = "section";
            this.lblsection.Visible = false;
            // 
            // dtg_billing_view
            // 
            this.dtg_billing_view.AllowUserToAddRows = false;
            this.dtg_billing_view.AllowUserToDeleteRows = false;
            this.dtg_billing_view.AllowUserToResizeColumns = false;
            this.dtg_billing_view.AllowUserToResizeRows = false;
            this.dtg_billing_view.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtg_billing_view.BackgroundColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtg_billing_view.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dtg_billing_view.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(41)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtg_billing_view.DefaultCellStyle = dataGridViewCellStyle8;
            this.dtg_billing_view.Location = new System.Drawing.Point(15, 176);
            this.dtg_billing_view.Name = "dtg_billing_view";
            this.dtg_billing_view.ReadOnly = true;
            this.dtg_billing_view.Size = new System.Drawing.Size(953, 82);
            this.dtg_billing_view.TabIndex = 90;
            this.dtg_billing_view.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_billing_view_CellClick);
            this.dtg_billing_view.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dtg_billing_view_CellFormatting);
            // 
            // webViewpdf
            // 
            this.webViewpdf.Location = new System.Drawing.Point(15, 264);
            this.webViewpdf.MinimumSize = new System.Drawing.Size(20, 20);
            this.webViewpdf.Name = "webViewpdf";
            this.webViewpdf.Size = new System.Drawing.Size(953, 373);
            this.webViewpdf.TabIndex = 91;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.datetimeBillingReceived);
            this.groupBox1.Controls.Add(this.datetimeATD);
            this.groupBox1.Controls.Add(this.txtCost);
            this.groupBox1.Controls.Add(this.txtCurrency);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtWaybill);
            this.groupBox1.Location = new System.Drawing.Point(467, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(468, 158);
            this.groupBox1.TabIndex = 92;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Billing Details :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Waybill No :";
            // 
            // txtWaybill
            // 
            this.txtWaybill.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWaybill.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtWaybill.Location = new System.Drawing.Point(73, 16);
            this.txtWaybill.Name = "txtWaybill";
            this.txtWaybill.Size = new System.Drawing.Size(389, 23);
            this.txtWaybill.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(4, 48);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "ATD Port(mmddyy) :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(3, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 13);
            this.label5.TabIndex = 10;
            this.label5.Text = "Billing Invoice received date(mmddyy) :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 104);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Currency :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(5, 132);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "Cost :";
            // 
            // txtCurrency
            // 
            this.txtCurrency.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCurrency.Location = new System.Drawing.Point(66, 99);
            this.txtCurrency.Name = "txtCurrency";
            this.txtCurrency.Size = new System.Drawing.Size(396, 23);
            this.txtCurrency.TabIndex = 15;
            // 
            // txtCost
            // 
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtCost.Location = new System.Drawing.Point(45, 128);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(417, 23);
            this.txtCost.TabIndex = 16;
            // 
            // datetimeATD
            // 
            this.datetimeATD.CustomFormat = "dd-MMM-yy";
            this.datetimeATD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimeATD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.datetimeATD.Location = new System.Drawing.Point(107, 44);
            this.datetimeATD.Name = "datetimeATD";
            this.datetimeATD.Size = new System.Drawing.Size(355, 22);
            this.datetimeATD.TabIndex = 17;
            // 
            // datetimeBillingReceived
            // 
            this.datetimeBillingReceived.CustomFormat = "dd-MMM-yy";
            this.datetimeBillingReceived.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.datetimeBillingReceived.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.datetimeBillingReceived.Location = new System.Drawing.Point(194, 72);
            this.datetimeBillingReceived.Name = "datetimeBillingReceived";
            this.datetimeBillingReceived.Size = new System.Drawing.Size(268, 22);
            this.datetimeBillingReceived.TabIndex = 18;
            // 
            // FRM_UPLOAD_BILLINGDETAILS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 654);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.webViewpdf);
            this.Controls.Add(this.dtg_billing_view);
            this.Controls.Add(this.lblsection);
            this.Controls.Add(this.btnFowardtoFinish);
            this.Controls.Add(this.lblRequestype);
            this.Controls.Add(this.lbltransnum);
            this.Controls.Add(this.DataProgressBar);
            this.Controls.Add(this.btnUploadFile);
            this.Controls.Add(this.lblFullname);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.richtxtFilePath);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_UPLOAD_BILLINGDETAILS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_UPLOAD_BILLINGDETAILS";
            this.Load += new System.EventHandler(this.FRM_UPLOAD_BILLINGDETAILS_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FRM_UPLOAD_BILLINGDETAILS_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.dtg_billing_view)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.ProgressBar DataProgressBar;
        private System.Windows.Forms.Button btnUploadFile;
        private System.Windows.Forms.Label lblFullname;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.RichTextBox richtxtFilePath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lbltransnum;
        private System.Windows.Forms.Label lblRequestype;
        private System.Windows.Forms.Button btnFowardtoFinish;
        private System.Windows.Forms.Label lblsection;
        private System.Windows.Forms.DataGridView dtg_billing_view;
        private System.Windows.Forms.WebBrowser webViewpdf;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtWaybill;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.TextBox txtCurrency;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker datetimeBillingReceived;
        private System.Windows.Forms.DateTimePicker datetimeATD;
    }
}