using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMS
{
    public partial class Main : Form
    {
        public static Main frmMain;
        public static int numUser;
        static void frmMain_FormClosed(object sender,FormClosedEventArgs e)
        {
            frmMain = null;
        }
        public static Main getMain
        {
            get
            {
                if (frmMain==null)
                {
                    frmMain = new Main();
                    frmMain.FormClosed +=  new FormClosedEventHandler(frmMain_FormClosed);
                }
                return frmMain;
            }
        }
        public Main()
        {
            InitializeComponent();
            if (frmMain==null)
            { frmMain = this; }
            panelMENU.Enabled = false;
            UCLogin uc = new UCLogin();
            footer.Controls.Add(uc);
            

        }
        ns1.Drag dr = new ns1.Drag();
        private void header_MouseMove(object sender, MouseEventArgs e)
        {
            dr.MoveObject();
        }

        private void header_MouseUp(object sender, MouseEventArgs e)
        {
            dr.Release();
        }

        private void header_MouseDown(object sender, MouseEventArgs e)
        {
            dr.Grab(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnContact_Click(object sender, EventArgs e)
        {
            
            UCContact cnt = new UCContact();
            footer.Controls.Clear();
            footer.Controls.Add(cnt);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }
        

        private void footer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void header_Paint(object sender, PaintEventArgs e)
        {

        }

        private void bunifuImageButton2_Click(object sender, EventArgs e)
        {            
            UCSegment cnt = new UCSegment();
            footer.Controls.Clear();
            footer.Controls.Add(cnt);
        }

        private void bunifuImageButton3_Click(object sender, EventArgs e)
        {
            UCCompagne cnt = new UCCompagne();
            footer.Controls.Clear();
            footer.Controls.Add(cnt);
        }

        private void bunifuCustomLabel1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Main.getMain.footer.Controls.Clear();
            UCContact u = new UCContact();
            Main.getMain.footer.Controls.Add(u);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.footer.Controls.Clear();
            UCContact u = new UCContact();
            this.footer.Controls.Add(u);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
        }

        private void bunifuImageButton4_Click(object sender, EventArgs e)
        {
            UCSMS cnt = new UCSMS();
            footer.Controls.Clear();
            footer.Controls.Add(cnt);
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
            UCSetting cnt = new UCSetting();
            footer.Controls.Clear();
            footer.Controls.Add(cnt);
        }

        private void bunifuImageButton5_Click(object sender, EventArgs e)
        {
            UCEmail cnt = new UCEmail();
            footer.Controls.Clear();
            footer.Controls.Add(cnt);
        }

        private void bunifuImageButton6_Click(object sender, EventArgs e)
        {
            Application.Restart();            
        }
    }
}
