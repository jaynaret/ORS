namespace OBRS
{
    partial class pullout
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
            this.panel7 = new System.Windows.Forms.Panel();
            this.panel13 = new System.Windows.Forms.Panel();
            this.txtFullname = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txtpurpose = new System.Windows.Forms.TextBox();
            this.btnAddpurpose = new System.Windows.Forms.Button();
            this.panel8 = new System.Windows.Forms.Panel();
            this.dtg_pullout = new System.Windows.Forms.DataGridView();
            this.panel7.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.panel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtg_pullout)).BeginInit();
            this.SuspendLayout();
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(199)))), ((int)(((byte)(226)))), ((int)(((byte)(224)))));
            this.panel7.Controls.Add(this.panel13);
            this.panel7.Controls.Add(this.txtFullname);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel7.Location = new System.Drawing.Point(0, 0);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1030, 76);
            this.panel7.TabIndex = 129;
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
            this.txtFullname.Size = new System.Drawing.Size(336, 40);
            this.txtFullname.TabIndex = 28;
            this.txtFullname.Text = "PURPOSE OF PULL OUT";
            // 
            // groupBox7
            // 
            this.groupBox7.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox7.Controls.Add(this.txtpurpose);
            this.groupBox7.ForeColor = System.Drawing.Color.Black;
            this.groupBox7.Location = new System.Drawing.Point(5, 5);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(529, 55);
            this.groupBox7.TabIndex = 132;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "Input Purpose:";
            // 
            // txtpurpose
            // 
            this.txtpurpose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpurpose.Location = new System.Drawing.Point(13, 20);
            this.txtpurpose.Name = "txtpurpose";
            this.txtpurpose.Size = new System.Drawing.Size(416, 26);
            this.txtpurpose.TabIndex = 0;
            // 
            // btnAddpurpose
            // 
            this.btnAddpurpose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnAddpurpose.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddpurpose.ForeColor = System.Drawing.Color.White;
            this.btnAddpurpose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddpurpose.Location = new System.Drawing.Point(540, 5);
            this.btnAddpurpose.Name = "btnAddpurpose";
            this.btnAddpurpose.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnAddpurpose.Size = new System.Drawing.Size(183, 51);
            this.btnAddpurpose.TabIndex = 130;
            this.btnAddpurpose.Text = "ADD PURPOSE";
            this.btnAddpurpose.UseVisualStyleBackColor = false;
            this.btnAddpurpose.Click += new System.EventHandler(this.btnAddpurpose_Click);
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.White;
            this.panel8.Controls.Add(this.groupBox7);
            this.panel8.Controls.Add(this.btnAddpurpose);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel8.Location = new System.Drawing.Point(0, 76);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1030, 69);
            this.panel8.TabIndex = 130;
            // 
            // dtg_pullout
            // 
            this.dtg_pullout.AllowUserToAddRows = false;
            this.dtg_pullout.AllowUserToDeleteRows = false;
            this.dtg_pullout.BackgroundColor = System.Drawing.Color.White;
            this.dtg_pullout.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(135)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtg_pullout.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtg_pullout.ColumnHeadersHeight = 20;
            this.dtg_pullout.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(48)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtg_pullout.DefaultCellStyle = dataGridViewCellStyle2;
            this.dtg_pullout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtg_pullout.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dtg_pullout.EnableHeadersVisualStyles = false;
            this.dtg_pullout.Location = new System.Drawing.Point(0, 145);
            this.dtg_pullout.Name = "dtg_pullout";
            this.dtg_pullout.RowHeadersVisible = false;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtg_pullout.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dtg_pullout.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtg_pullout.Size = new System.Drawing.Size(1030, 416);
            this.dtg_pullout.TabIndex = 133;
            this.dtg_pullout.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_pullout_CellClick);
            this.dtg_pullout.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtg_pullout_CellContentClick);
            // 
            // pullout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1030, 561);
            this.Controls.Add(this.dtg_pullout);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel7);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "pullout";
            this.Text = "pullout";
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.panel8.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtg_pullout)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel13;
        private System.Windows.Forms.Label txtFullname;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.Button btnAddpurpose;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.DataGridView dtg_pullout;
        private System.Windows.Forms.TextBox txtpurpose;
    }
}