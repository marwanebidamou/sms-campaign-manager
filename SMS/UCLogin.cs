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
    public partial class UCLogin : UserControl
    {
        public UCLogin()
        {
            InitializeComponent();
            
        }

        private void btnConnection_Click(object sender, EventArgs e)
        {
            ClsLOGIN l = new ClsLOGIN();
            l.Connect(txtLogin.Text, txtpass.Text);




        }

        private void bunifuCustomLabel5_Click(object sender, EventArgs e)
        {
            Main.getMain.panelMENU.Enabled = true;
        }
    }
}
