using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Management;
using System.Data.SqlClient;
namespace SMS
{
    
    public partial class UCSetting : UserControl
    {
        DataAccessLayer dal = new DataAccessLayer();
        public BindingManagerBase BinMg;
        DataTable dt = new DataTable();
        SqlDataAdapter dd;
        public UCSetting()
        {
            InitializeComponent();
            ManagementObjectSearcher mos = new ManagementObjectSearcher("SELECT * FROM Win32_POTSModem");
            // DataTable dt = new DataTable();
            //dt.Columns.Add("Caption", typeof(string));
            //dt.Columns.Add("AttachedTo", typeof(string));
            panel2.AutoScroll = true;

           /* foreach (ManagementObject query in mos.Get())
            {
                string Caption = query["Caption"].ToString();
                string AttachedTo = query["AttachedTo"].ToString();
                
                
                DataRow row = dt.NewRow();
                row["Caption"] = Caption;
                row["AttachedTo"] = AttachedTo;
                
                dt.Rows.Add(row);
            }
            cmbModems.DataSource = dt;
            cmbModems.ValueMember = "AttachedTo";
            cmbModems.DisplayMember = "Caption";
            */

            foreach (ManagementObject mo in mos.Get())
            {            
                ComboboxItem item = new ComboboxItem();
                item.Text = mo["Caption"].ToString();
                item.Value = mo["AttachedTo"].ToString();
                cmbModems.Items.Add(item);                                            
            }

            
            if (ClsSMS.port != null)
            {                
                cmbModems.SelectedIndex = ClsSMS.index;

            }
            else
            {
                
            }
            if(!ClsLOGIN.admin)
            {
                groupBoxUsers.Enabled = false;
            }
            else
            {
                dd = new SqlDataAdapter("Select * From v_users", dal.SqlConnection);
                dd.Fill(dt);
                BinMg = this.BindingContext[dt];
                dgvUsers.DataSource = dt;
                dgvUsers.Sort(dgvUsers.Columns[0], ListSortDirection.Ascending);
            }

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbModems_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClsSMS.port = (cmbModems.SelectedItem as ComboboxItem).Value.ToString();
            lblPort.Text = ClsSMS.port;
            ClsSMS.index = cmbModems.SelectedIndex;

        }

        private void bunifuCustomLabel4_Click(object sender, EventArgs e)
        {
            
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ClsEmail.mail = txtEmail.Text;
            ClsEmail.password = txtPassword.Text;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            UCAbout cnt = new UCAbout();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(cnt);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            

        }

        private void btnnSave_Click(object sender, EventArgs e)
        {
            SqlCommandBuilder cmb = new SqlCommandBuilder(dd);
            dd.Update(dt);
        }

        private void bntSetPassword_Click(object sender, EventArgs e)
        {

        }
    }
    
    
}
