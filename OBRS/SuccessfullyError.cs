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
    public partial class SuccessfullyError : Form
    {
        public SuccessfullyError()
        {
            InitializeComponent();
        }

        private void SuccessfullyError_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Successfully.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
