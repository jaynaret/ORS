namespace OBRS
{
    partial class CHILFRM_ADMIN_ACCESS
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtg_adminlist = new System.Windows.Forms.DataGridView();
            this.panel8 = new System.Windows.Forms.Panel();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtEmployeeList = new System.Windows.Forms.ComboBox();
            this.btnAddSystem = new System.Windows.Forms.Button();
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.txtFullname = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel16 = new System.Windows.Forms.Panel();
            this.panel15 = new System.Windows.Forms.Panel();
            this.panel14 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_adminlist)).BeginInit();
            this.panel8.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtg_adminlist);
            this.panel1.Controls.Add(this.panel8);
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1030, 561);
            this.panel1.TabIndex = 0;
            // 
            // dtg_adminlist
            // 
            this.dtg_adminlist.AllowUserToAddRows = false;
            this.dtg_adminlist.AllowUserToDeleteRows = false;
            this.dtg_adminlist.BackgroundColor = System.Drawing.Color.White;
            this.dtg_adminlist.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtg_adminlist.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtg_adminlist.ColumnHeadersHeight = 20;
            this.dtg_adminlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(48)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtg_adminlist.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtg_adminlist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtg_adminlist.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dtg_adminlist.EnableHeadersVisualStyles = false;
            this.dtg_adminlist.Location = new System.Drawing.Point(0, 179);
            this.dtg_adminlist.Name = "dtg_adminlist";
            this.dtg_adminlist.RowHeadersVisible = false;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtg_adminlist.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtg_adminlist.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtg_adminlist.Size = new System.Drawing.Size(1030, 382);
            this.dtg_adminlist.TabIndex = 132;
            this.dtg_adminlist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_adminlist_CellClick);
            this.dtg_adminlist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_adminlist_CellContentClick);
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.White;
            this.panel8.Controls.Add(this.groupBox7);
            this.panel8.Controls.Add(this.btnAddSystem);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel8.Location = new System.Drawing.Point(0, 110);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1030, 69);
            this.panel8.TabIndex = 127;
            // 
            // groupBox7
            // 
            this.groupBox7.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox7.Controls.Add(this.txtEmployeeList);
            this.groupBox7.ForeColor = System.Drawing.Color.Black;
            this.groupBox7.Location = new System.Drawing.Point(5, 5);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(529, 55);
            this.groupBox7.TabIndex = 132;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Select Employee Name:";
            // 
            // txtEmployeeList
            // 
            this.txtEmployeeList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(226)))), ((int)(((byte)(224)))));
            this.txtEmployeeList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtEmployeeList.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.txtEmployeeList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtEmployeeList.FormattingEnabled = true;
            this.txtEmployeeList.Items.AddRange(new object[] {
            "-SELECT-",
            "0",
            "1",
            "2",
            "3",
            "4"});
            this.txtEmployeeList.Location = new System.Drawing.Point(6, 18);
            this.txtEmployeeList.Name = "txtEmployeeList";
            this.txtEmployeeList.Size = new System.Drawing.Size(517, 29);
            this.txtEmployeeList.TabIndex = 130;
            // 
            // btnAddSystem
            // 
            this.btnAddSystem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAddSystem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSystem.ForeColor = System.Drawing.Color.White;
            this.btnAddSystem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddSystem.Location = new System.Drawing.Point(540, 5);
            this.btnAddSystem.Name = "btnAddSystem";
            this.btnAddSystem.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnAddSystem.Size = new System.Drawing.Size(183, 51);
            this.btnAddSystem.TabIndex = 130;
            this.btnAddSystem.Text = "ADD AS ADMIN";
            this.btnAddSystem.UseVisualStyleBackColor = false;
            this.btnAddSystem.Click += new System.EventHandler(this.btnAddSystem_Click);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(226)))), ((int)(((byte)(224)))));
            this.panel7.Controls.Add(this.panel13);
            this.panel7.Controls.Add(this.txtFullname);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel7.Location = new System.Drawing.Point(0, 34);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1030, 76);
            this.panel7.TabIndex = 126;
            // 
            // panel13
            // 
            this.panel13.BackColor = System.Drawing.Color.White;
            this.panel13.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel13.Location = new System.Drawing.Point(0, 0);
            this.panel13.Name = "panel13";
            this.panel13.Size = new System.Drawing.Size(1030, 5);
            this.panel13.TabIndex = 131;
            // 
            // txtFullname
            // 
            this.txtFullname.AutoSize = true;
            this.txtFullname.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFullname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.txtFullname.Location = new System.Drawing.Point(11, 19);
            this.txtFullname.Name = "txtFullname";
            this.txtFullname.Size = new System.Drawing.Size(264, 40);
            this.txtFullname.TabIndex = 28;
            this.txtFullname.Text = "ADMIN ACCOUNT";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(226)))), ((int)(((byte)(224)))));
            this.panel4.Controls.Add(this.panel16);
            this.panel4.Controls.Add(this.panel15);
            this.panel4.Controls.Add(this.panel14);
            this.panel4.Controls.Add(this.label8);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1030, 34);
            this.panel4.TabIndex = 63;
            // 
            // panel16
            // 
            this.panel16.BackColor = System.Drawing.Color.White;
            this.panel16.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel16.Location = new System.Drawing.Point(5, 0);
            this.panel16.Name = "panel16";
            this.panel16.Size = new System.Drawing.Size(1020, 5);
            this.panel16.TabIndex = 132;
            // 
            // panel15
            // 
            this.panel15.BackColor = System.Drawing.Color.White;
            this.panel15.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel15.Location = new System.Drawing.Point(1025, 0);
            this.panel15.Name = "panel15";
            this.panel15.Size = new System.Drawing.Size(5, 34);
            this.panel15.TabIndex = 68;
            // 
            // panel14
            // 
            this.panel14.BackColor = System.Drawing.Color.White;
            this.panel14.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel14.Location = new System.Drawing.Point(0, 0);
            this.panel14.Name = "panel14";
            this.panel14.Size = new System.Drawing.Size(5, 34);
            this.panel14.TabIndex = 67;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Leelawadee UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(91)))), ((int)(((byte)(124)))));
            this.label8.Location = new System.Drawing.Point(11, 8);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(196, 21);
            this.label8.TabIndex = 2;
            this.label8.Text = "ACCESS MANAGEMENT :";
            // 
            // CHILFRM_ADMIN_ACCESS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 561);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CHILFRM_ADMIN_ACCESS";
            this.Text = "CHILFRM_ADMIN_ACCESS";
            this.Load += new System.EventHandler(this.CHILFRM_ADMIN_ACCESS_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtg_adminlist)).EndInit();
            this.panel8.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel16;
        private System.Windows.Forms.Panel panel15;
        private System.Windows.Forms.Panel panel14;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label txtFullname;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.ComboBox txtEmployeeList;
        private System.Windows.Forms.Button btnAddSystem;
        private System.Windows.Forms.DataGridView dtg_adminlist;
    }
}