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
    public partial class FRM_CANCELLEDNOTIF : Form
    {
        public FRM_CANCELLEDNOTIF()
        {
            InitializeComponent();
        }

        private void FRM_CANCELLEDNOTIF_Load(object sender, EventArgs e)
        {
            radbtnFindonEnter.Checked = true;
        }
    }
}
