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
    public partial class FRM_TRANSACTIONLOGS_CARGO : Form
    {
        public FRM_TRANSACTIONLOGS_CARGO()
        {
            InitializeComponent();
        }

        private void FRM_TRANSACTIONLOGS_CARGO_Load(object sender, EventArgs e)
        {
            if(FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_request_cargo_translogs = "select * from Tbl_TransactionLogs_Cargo ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaAppTransLogs, select_request_cargo_translogs);
                this.dtg_LoaAppTransLogs.Columns["ID"].Visible = false;
            }
            else
            {
                string select_request_cargo_translogs = "select * from Tbl_TransactionLogs_Cargo where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_LoaAppTransLogs, select_request_cargo_translogs);
                this.dtg_LoaAppTransLogs.Columns["ID"].Visible = false;
            }         
        }

        private void dtg_LoaAppTransLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_LoaAppTransLogs.Columns[1].Width = 200;
            dtg_LoaAppTransLogs.Columns[3].Frozen = true;
            dtg_LoaAppTransLogs.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.Coral;
        }
    }
}
