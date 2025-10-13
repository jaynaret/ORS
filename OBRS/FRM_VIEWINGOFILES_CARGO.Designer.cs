namespace OBRS
{
    partial class FRM_VIEWINGOFILES_CARGO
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.webBrowseLOA = new System.Windows.Forms.WebBrowser();
            this.btnClose = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dtg_cargo_view = new System.Windows.Forms.DataGridView();
            this.txtTransacNum = new System.Windows.Forms.TextBox();
            this.label30 = new System.Windows.Forms.Label();
            this.btnUploadFiles = new System.Windows.Forms.Button();
            this.btnRefreshFiles = new System.Windows.Forms.Button();
            this.richtxtFilePath = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_cargo_view)).BeginInit();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(5, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(671, 5);
            this.panel3.TabIndex = 73;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(5, 649);
            this.panel1.TabIndex = 72;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(676, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(5, 649);
            this.panel2.TabIndex = 71;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel4.Location = new System.Drawing.Point(0, 649);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(681, 5);
            this.panel4.TabIndex = 70;
            // 
            // webBrowseLOA
            // 
            this.webBrowseLOA.Location = new System.Drawing.Point(22, 203);
            this.webBrowseLOA.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowseLOA.Name = "webBrowseLOA";
            this.webBrowseLOA.Size = new System.Drawing.Size(636, 439);
            this.webBrowseLOA.TabIndex = 86;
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
            this.btnClose.Location = new System.Drawing.Point(644, 7);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 27);
            this.btnClose.TabIndex = 87;
            this.btnClose.Text = "❌";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.label4.Location = new System.Drawing.Point(18, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(317, 21);
            this.label4.TabIndex = 88;
            this.label4.Text = "CARGO - [VIEWING OF UPLOADED FILES]";
            // 
            // dtg_cargo_view
            // 
            this.dtg_cargo_view.AllowUserToAddRows = false;
            this.dtg_cargo_view.AllowUserToDeleteRows = false;
            this.dtg_cargo_view.AllowUserToResizeColumns = false;
            this.dtg_cargo_view.AllowUserToResizeRows = false;
            this.dtg_cargo_view.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtg_cargo_view.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dtg_cargo_view.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtg_cargo_view.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtg_cargo_view.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(41)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtg_cargo_view.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtg_cargo_view.Location = new System.Drawing.Point(22, 73);
            this.dtg_cargo_view.Name = "dtg_cargo_view";
            this.dtg_cargo_view.ReadOnly = true;
            this.dtg_cargo_view.Size = new System.Drawing.Size(636, 124);
            this.dtg_cargo_view.TabIndex = 89;
            this.dtg_cargo_view.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_cargo_view_CellClick);
            this.dtg_cargo_view.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dtg_cargo_view_CellFormatting);
            // 
            // txtTransacNum
            // 
            this.txtTransacNum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTransacNum.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtTransacNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTransacNum.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransacNum.ForeColor = System.Drawing.Color.DarkGray;
            this.txtTransacNum.Location = new System.Drawing.Point(112, 37);
            this.txtTransacNum.Name = "txtTransacNum";
            this.txtTransacNum.ReadOnly = true;
            this.txtTransacNum.Size = new System.Drawing.Size(237, 28);
            this.txtTransacNum.TabIndex = 93;
            // 
            // label30
            // 
            this.label30.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label30.AutoSize = true;
            this.label30.ForeColor = System.Drawing.Color.Black;
            this.label30.Location = new System.Drawing.Point(21, 44);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(88, 13);
            this.label30.TabIndex = 94;
            this.label30.Text = "Invoice Number :";
            // 
            // btnUploadFiles
            // 
            this.btnUploadFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUploadFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(125)))), ((int)(((byte)(125)))));
            this.btnUploadFiles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(95)))));
            this.btnUploadFiles.FlatAppearance.BorderSize = 2;
            this.btnUploadFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUploadFiles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUploadFiles.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnUploadFiles.Image = global::OBRS.Properties.Resources.upload_2_24__1_;
            this.btnUploadFiles.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUploadFiles.Location = new System.Drawing.Point(515, 34);
            this.btnUploadFiles.Name = "btnUploadFiles";
            this.btnUploadFiles.Padding = new System.Windows.Forms.Padding(8, 0, 15, 0);
            this.btnUploadFiles.Size = new System.Drawing.Size(147, 33);
            this.btnUploadFiles.TabIndex = 125;
            this.btnUploadFiles.Text = "UPLOAD FILES";
            this.btnUploadFiles.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUploadFiles.UseVisualStyleBackColor = false;
            this.btnUploadFiles.Click += new System.EventHandler(this.btnUploadFiles_Click);
            // 
            // btnRefreshFiles
            // 
            this.btnRefreshFiles.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.btnRefreshFiles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(105)))), ((int)(((byte)(95)))));
            this.btnRefreshFiles.FlatAppearance.BorderSize = 2;
            this.btnRefreshFiles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshFiles.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshFiles.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnRefreshFiles.Image = global::OBRS.Properties.Resources.sinchronize_243;
            this.btnRefreshFiles.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefreshFiles.Location = new System.Drawing.Point(364, 34);
            this.btnRefreshFiles.Name = "btnRefreshFiles";
            this.btnRefreshFiles.Padding = new System.Windows.Forms.Padding(8, 0, 15, 0);
            this.btnRefreshFiles.Size = new System.Drawing.Size(147, 33);
            this.btnRefreshFiles.TabIndex = 124;
            this.btnRefreshFiles.Text = "REFRESH FILES";
            this.btnRefreshFiles.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefreshFiles.UseVisualStyleBackColor = false;
            this.btnRefreshFiles.Click += new System.EventHandler(this.btnRefreshFiles_Click);
            // 
            // richtxtFilePath
            // 
            this.richtxtFilePath.Location = new System.Drawing.Point(364, 11);
            this.richtxtFilePath.Name = "richtxtFilePath";
            this.richtxtFilePath.Size = new System.Drawing.Size(100, 20);
            this.richtxtFilePath.TabIndex = 126;
            this.richtxtFilePath.Visible = false;
            this.richtxtFilePath.TextChanged += new System.EventHandler(this.richtxtFilePath_TextChanged);
            // 
            // FRM_VIEWINGOFILES_CARGO
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 654);
            this.Controls.Add(this.richtxtFilePath);
            this.Controls.Add(this.btnUploadFiles);
            this.Controls.Add(this.btnRefreshFiles);
            this.Controls.Add(this.txtTransacNum);
            this.Controls.Add(this.label30);
            this.Controls.Add(this.dtg_cargo_view);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.webBrowseLOA);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FRM_VIEWINGOFILES_CARGO";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FRM_VIEWINGOFILES_CARGO";
            this.Load += new System.EventHandler(this.FRM_VIEWINGOFILES_CARGO_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FRM_VIEWINGOFILES_CARGO_MouseDown);
            ((System.ComponentModel.ISupportInitialize)(this.dtg_cargo_view)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.WebBrowser webBrowseLOA;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dtg_cargo_view;
        private System.Windows.Forms.TextBox txtTransacNum;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Button btnRefreshFiles;
        private System.Windows.Forms.Button btnUploadFiles;
        private System.Windows.Forms.TextBox richtxtFilePath;
    }
}