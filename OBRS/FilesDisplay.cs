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
            webView21.Source = new Uri("http://apbiphbpswb01:6543/AllFileLinks/Details/" + transactionNumber);
            //webView21.Source = new Uri("https://localhost:7218/AllFileLinks/Details/" + transactionNumber);
        }

        private void webView21_WebMessageReceived(object sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            string fileNetworkPath = e.TryGetWebMessageAsString();

            if (!string.IsNullOrEmpty(fileNetworkPath))
            {
                try
                {
                    string uriPath = new Uri(fileNetworkPath).AbsoluteUri;

                    file_viewer.Source = new Uri(uriPath);
                }
                catch (UriFormatException)
                {
                    // Fallback if the string is already a URL or is malformed
                    file_viewer.Source = new Uri(fileNetworkPath);
                }
            }
        }
    }
}
