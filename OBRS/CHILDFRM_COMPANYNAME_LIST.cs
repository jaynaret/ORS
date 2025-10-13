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
    public partial class CHILDFRM_COMPANYNAME_LIST : Form
    {
        public static CHILDFRM_COMPANYNAME_LIST _instance;
        public CHILDFRM_COMPANYNAME_LIST()
        {
            _instance = this;
            InitializeComponent();
        }

        private void CHILDFRM_COMPANYNAME_LIST_Load(object sender, EventArgs e)
        {
            selectall_Tbl_ConsigneeName_Masterlist();
        }

        public void selectall_Tbl_ConsigneeName_Masterlist()
        {
            string select_request_documents = "select * from Tbl_ConsigneeName_Masterlist ORDER BY ID DESC";
            CRUD.RETRIEVEDTG(dtg_Companynamelist, select_request_documents);
            this.dtg_Companynamelist.Columns["ID"].Visible = false;
        }

        private void dtg_Companynamelist_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            dtg_Companynamelist.Columns[2].Frozen = true;
            //dtg_Companynamelist.Rows[e.RowIndex].Cells[2].Style.BackColor = Color.FromArgb(191,191,191);
        }

        private void btnAddConsignee_Click(object sender, EventArgs e)
        {
            FRM_ADD_CONSIGNEEINFO a = new FRM_ADD_CONSIGNEEINFO();
            a.ShowDialog();
        }
    }
}
