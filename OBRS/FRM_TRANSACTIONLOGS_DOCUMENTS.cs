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
    public partial class FRM_TRANSACTIONLOGS_DOCUMENTS : Form
    {
        public FRM_TRANSACTIONLOGS_DOCUMENTS()
        {
            InitializeComponent();
        }

        private void FRM_TRANSACTIONLOGS_DOCUMENTS_Load(object sender, EventArgs e)
        {
            if(FRM_MOTHERFORM._instance.lblsection.Text == "SHIP")
            {
                string select_request_documents_translogs = "select * from Tbl_TransactionLogs_Documents ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_DocumentsLogs, select_request_documents_translogs);
                this.dtg_DocumentsLogs.Columns["ID"].Visible = false;
            }

            else
            {
                string select_request_documents_translogs = "select * from Tbl_TransactionLogs_Documents where SECTION = '" + BPS_LOGIN.SECTION + "' ORDER BY ID DESC";
                CRUD.RETRIEVEDTG(dtg_DocumentsLogs, select_request_documents_translogs);
                this.dtg_DocumentsLogs.Columns["ID"].Visible = false;
            }          
        }

        private void dtg_DocumentsLogs_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_DocumentsLogs.Columns[1].Width = 200;
            dtg_DocumentsLogs.Columns[3].Frozen = true;
            dtg_DocumentsLogs.Rows[e.RowIndex].Cells[3].Style.BackColor = Color.MediumAquamarine;
        }
    }
}
