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
    public partial class FilesDisplay: Form
    {
        private string transactionNumber;
        public FilesDisplay(string transactionNumber)
        {
            InitializeComponent();

            this.transactionNumber = transactionNumber;
        }

        private void FilesDisplay_Load(object sender, EventArgs e)
        {
            
        }

        private void webView21_CoreWebView2InitializationCompleted(object sender, Microsoft.Web.WebView2.Core.CoreWebView2InitializationCompletedEventArgs e)
        {
            webView21.Source = new Uri("https://localhost:7218/AllFileLinks/Details/" + transactionNumber);
        }
    }
}
