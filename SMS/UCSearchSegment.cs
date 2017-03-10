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
    public partial class UCSearchSegment : UserControl
    {
        public UCSearchSegment()
        {
            InitializeComponent();
            switchShearchBtw2dates.Value = false;

        }

        private void mid_Paint(object sender, PaintEventArgs e)
        {

        }

        private void switchShearchBtw2dates_OnValueChange(object sender, EventArgs e)
        {
            //MessageBox.Show(switchShearchBtw2dates.Value.ToString());
            if (switchShearchBtw2dates.Value==true)
            {
                panelDate.Visible = true;
            }
            else
            {
                panelDate.Visible = false;
            }
            
        }

        private void btnReturnToFrmContact_Click(object sender, EventArgs e)
        {
            UCSegment ucs = new UCSegment();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(ucs);
        }
    }
}
