using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;

namespace OBRS
{
    public partial class FRM_FEDEX : Form
    {
        public FRM_FEDEX()
        {
            InitializeComponent();
        }

        private async void FRM_FEDEX_Load(object sender, EventArgs e)
        {
            // Initialize WebView2
            await webView21.EnsureCoreWebView2Async();

            // Attach NavigationCompleted event handler
            webView21.NavigationCompleted += WebView21_NavigationCompleted;

            // Navigate to a URL
            webView21.Source = new Uri("https://www.fedex.com/en-ph/home.html");
        }

        private async void WebView21_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                // Execute JavaScript to simulate a button click by class
                string script = @"
                    var button = document.querySelector('.fxg-gdpr__accept-all-btn'); 
                    var x = document.querySelector('.at-element-click-tracking');
                    if (button) {
                        button.click();
                    } 
                    else if(x) {
                        x.click();
                    }
                    else {
                        console.log('Button not found.');
                    }";
                await webView21.CoreWebView2.ExecuteScriptAsync(script);
            }
            else
            {
                MessageBox.Show("Navigation failed.");
            }
        }
    }
}
