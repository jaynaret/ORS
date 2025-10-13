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
    public partial class CHILDFRM_REQUESTORS_LIST : Form
    {
        public static CHILDFRM_REQUESTORS_LIST _instance;
        public CHILDFRM_REQUESTORS_LIST()
        {
            _instance = this;
            InitializeComponent();
        }
        //-----------------------------------------------------------------------------------> Form load
        private void CHILDFRM_REQUESTORS_LIST_Load(object sender, EventArgs e)
        {
            select_requestors_list();
        }
        //-----------------------------------------------------------------------------------> Open another form
        private void btnAddRequestor_Click(object sender, EventArgs e)
        {
            FRM_ADD_REQUESTOR a = new FRM_ADD_REQUESTOR();
            a.ShowDialog();
        }

        public void select_requestors_list()
        {
            string select_request_documents = "select * from [dbo].[Tbl_Requestors_Masterlist] ORDER BY ID DESC";
            CRUD.RETRIEVEDTG(dtg_requestorslist, select_request_documents);
            this.dtg_requestorslist.Columns["ID"].Visible = false;
        }

        
    }
}
