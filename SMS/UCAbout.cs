using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS
{
    public partial class UCAbout : UserControl
    {
        public UCAbout()
        {
            InitializeComponent();
        }

        private void btnLinkedin_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.linkedin.com/in/marwanebidamou/");           
        }

        private void btnFacebook_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.facebook.com");
        }

        private void btnSiteWeb_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://marwanebidamou.com");
        }

        private void btnEmail_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("mailto:contact@example.com");
        }
    }
}
