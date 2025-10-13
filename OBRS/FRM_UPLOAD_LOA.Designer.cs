namespace OBRS
{
    partial class FRM_UPLOAD_LOA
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.richtxtFilePath = new System.Windows.Forms.RichTextBox();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFullname = new System.Windows.Forms.Label();
            this.btnUploadFile = new System.Windows.Forms.Button();
            this.dtg_fortransfer_toexcel = new System.Windows.Forms.DataGridView();
            this.dtg_fortransferPL = new System.Windows.Forms.DataGridView();
            this.dtg_fortransferCargodetails = new System.Windows.Forms.DataGridView();
            this.DataProgressBar = new System.Windows.Forms.ProgressBar();
            this.dtg_Descriptofgoods = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_fortransfer_toexcel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_fortransferPL)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_fortransferCargodetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_Descriptofgoods)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(5, 158);
            this.panel1.TabIndex = 12;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(572, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(5, 158);
            this.panel2.TabIndex = 11;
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
            this.btnClose.Location = new System.Drawing.Point(539, 7);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 27);
            this.btnClose.TabIndex = 60;
            this.btnClose.Text = "❌";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 158);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(577, 5);
            this.panel4.TabIndex = 9;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(5, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(567, 5);
            this.panel3.TabIndex = 61;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.label4.Location = new System.Drawing.Point(13, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(171, 21);
            this.label4.TabIndex = 62;
            this.label4.Text = "[UPLOAD LOA FORM]";
            this.label4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.label4_MouseDown);
            // 
            // richtxtFilePath
            // 
            this.richtxtFilePath.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richtxtFilePath.Location = new System.Drawing.Point(18, 42);
            this.richtxtFilePath.Name = "richtxtFilePath";
            this.richtxtFilePath.ReadOnly = true;
            this.richtxtFilePath.Size = new System.Drawing.Size(415, 33);
            this.richtxtFilePath.TabIndex = 63;
            this.richtxtFilePath.Text = "";
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(114)))), ((int)(((byte)(155)))));
            this.btnSelectFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.btnSelectFile.FlatAppearance.BorderSize = 2;
            this.btnSelectFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectFile.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnSelectFile.Location = new System.Drawing.Point(436, 41);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(109, 33);
            this.btnSelectFile.TabIndex = 64;
            this.btnSelectFile.Text = "SELECT FILE";
            this.btnSelectFile.UseVisualStyleBackColor = false;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 13);
            this.label1.TabIndex = 65;
            this.label1.Text = "Person in charge :";
            // 
            // lblFullname
            // 
            this.lblFullname.AutoSize = true;
            this.lblFullname.Location = new System.Drawing.Point(110, 98);
            this.lblFullname.Name = "lblFullname";
            this.lblFullname.Size = new System.Drawing.Size(33, 13);
            this.lblFullname.TabIndex = 66;
            this.lblFullname.Text = "name";
            // 
            // btnUploadFile
            // 
            this.btnUploadFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnUploadFile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(95)))));
            this.btnUploadFile.FlatAppearance.BorderSize = 2;
            this.btnUploadFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadFile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadFile.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnUploadFile.Location = new System.Drawing.Point(18, 114);
            this.btnUploadFile.Name = "btnUploadFile";
            this.btnUploadFile.Size = new System.Drawing.Size(125, 33);
            this.btnUploadFile.TabIndex = 67;
            this.btnUploadFile.Text = "UPLOAD FILE";
            this.btnUploadFile.UseVisualStyleBackColor = false;
            this.btnUploadFile.Click += new System.EventHandler(this.btnUploadFile_Click);
            // 
            // dtg_fortransfer_toexcel
            // 
            this.dtg_fortransfer_toexcel.AllowUserToAddRows = false;
            this.dtg_fortransfer_toexcel.AllowUserToDeleteRows = false;
            this.dtg_fortransfer_toexcel.AllowUserToResizeColumns = false;
            this.dtg_fortransfer_toexcel.AllowUserToResizeRows = false;
            this.dtg_fortransfer_toexcel.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtg_fortransfer_toexcel.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtg_fortransfer_toexcel.Location = new System.Drawing.Point(409, 87);
            this.dtg_fortransfer_toexcel.Name = "dtg_fortransfer_toexcel";
            this.dtg_fortransfer_toexcel.Size = new System.Drawing.Size(63, 17);
            this.dtg_fortransfer_toexcel.TabIndex = 68;
            this.dtg_fortransfer_toexcel.Visible = false;
            // 
            // dtg_fortransferPL
            // 
            this.dtg_fortransferPL.AllowUserToAddRows = false;
            this.dtg_fortransferPL.AllowUserToDeleteRows = false;
            this.dtg_fortransferPL.AllowUserToResizeColumns = false;
            this.dtg_fortransferPL.AllowUserToResizeRows = false;
            this.dtg_fortransferPL.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtg_fortransferPL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtg_fortransferPL.Location = new System.Drawing.Point(478, 87);
            this.dtg_fortransferPL.Name = "dtg_fortransferPL";
            this.dtg_fortransferPL.Size = new System.Drawing.Size(65, 17);
            this.dtg_fortransferPL.TabIndex = 69;
            this.dtg_fortransferPL.Visible = false;
            // 
            // dtg_fortransferCargodetails
            // 
            this.dtg_fortransferCargodetails.AllowUserToAddRows = false;
            this.dtg_fortransferCargodetails.AllowUserToDeleteRows = false;
            this.dtg_fortransferCargodetails.AllowUserToResizeColumns = false;
            this.dtg_fortransferCargodetails.AllowUserToResizeRows = false;
            this.dtg_fortransferCargodetails.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtg_fortransferCargodetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtg_fortransferCargodetails.Location = new System.Drawing.Point(347, 87);
            this.dtg_fortransferCargodetails.Name = "dtg_fortransferCargodetails";
            this.dtg_fortransferCargodetails.Size = new System.Drawing.Size(56, 16);
            this.dtg_fortransferCargodetails.TabIndex = 70;
            this.dtg_fortransferCargodetails.Visible = false;
            // 
            // DataProgressBar
            // 
            this.DataProgressBar.Location = new System.Drawing.Point(149, 124);
            this.DataProgressBar.Name = "DataProgressBar";
            this.DataProgressBar.Size = new System.Drawing.Size(396, 23);
            this.DataProgressBar.TabIndex = 71;
            // 
            // dtg_Descriptofgoods
            // 
            this.dtg_Descriptofgoods.AllowUserToAddRows = false;
            this.dtg_Descriptofgoods.AllowUserToDeleteRows = false;
            this.dtg_Descriptofgoods.AllowUserToResizeColumns = false;
            this.dtg_Descriptofgoods.AllowUserToResizeRows = false;
            this.dtg_Descriptofgoods.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dtg_Descriptofgoods.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtg_Descriptofgoods.Location = new System.Drawing.Point(285, 87);
            this.dtg_Descriptofgoods.Name = "dtg_Descriptofgoods";
            this.dtg_Descriptofgoods.Size = new System.Drawing.Size(56, 16);
            this.dtg_Descriptofgoods.TabIndex = 72;
            this.dtg_Descriptofgoods.Visible = false;
            // 
            // FRM_UPLOAD_LOA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(577, 163);
            this.Controls.Add(this.dtg_Descriptofgoods);
            this.Controls.Add(this.DataProgressBar);
            this.Controls.Add(this.dtg_fortransferCargodetails);
            this.Controls.Add(this.dtg_fortransferPL);
            this.Controls.Add(this.dtg_fortransfer_toexcel);
            this.Controls.Add(this.btnUploadFile);
            this.Controls.Add(this.lblFullname);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSelectFile);
            this.Controls.Add(this.richtxtFilePath);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_UPLOAD_LOA";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_UPLOAD_LOA";
            this.Load += new System.EventHandler(this.FRM_UPLOAD_LOA_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FRM_UPLOAD_LOA_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.dtg_fortransfer_toexcel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_fortransferPL)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_fortransferCargodetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_Descriptofgoods)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.RichTextBox richtxtFilePath;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFullname;
        private System.Windows.Forms.Button btnUploadFile;
        private System.Windows.Forms.DataGridView dtg_fortransfer_toexcel;
        private System.Windows.Forms.DataGridView dtg_fortransferPL;
        private System.Windows.Forms.DataGridView dtg_fortransferCargodetails;
        private System.Windows.Forms.ProgressBar DataProgressBar;
        private System.Windows.Forms.DataGridView dtg_Descriptofgoods;
    }
}