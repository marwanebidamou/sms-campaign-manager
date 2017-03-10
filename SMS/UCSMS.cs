using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace SMS
{
    public partial class UCSMS : UserControl
    {
        static DataTable dtSource = new DataTable();
        static DataTable dtSend = new DataTable();
        DataAccessLayer dal = new DataAccessLayer();
        public UCSMS()
        {
            InitializeComponent();
            dtSource = dal.DataFromSP("PS_SelectContact", null);
            dgvContactSrc.DataSource = dtSource;
            foreach (DataGridViewColumn dgvCol in dgvContactSrc.Columns)
            {
                if (dgvContactSend.Visible) dgvContactSend.Columns.Add((DataGridViewColumn)dgvCol.Clone());
            }
            dtSend = dtSource.Clone();
            switchSegment.Value = false;
            dal.RemplirComboBox(cmbSegmentR, "Numéro", "Nom", "V_Segment");
            dal.RemplirComboBox(cmbCompagne, "ID", "Nom", "V_Compagne");
            cmbSegmentR.Enabled = false;
            cmbSegmentR.BackColor = Color.DimGray;
            switchCompagne.Value = false;
            cmbCompagne.Enabled = false;
            cmbCompagne.BackColor = Color.DimGray;


            //Hint
            //this.ActiveControl = label1;
            txtObject.GotFocus += new EventHandler(this.TextGotFocus);
            txtObject.LostFocus += new EventHandler(this.TextLostFocus);
            //
            txtMsg.GotFocus += new EventHandler(this.TextGotFocus2);
            txtMsg.LostFocus += new EventHandler(this.TextLostFocus2);
            /////////////////////////////////////////////////////////////////////
            if (ClsSMS.dt!=null)
            {
                dtSend = ClsSMS.dt;
                dgvContactSend.DataSource = dtSend;
                ClsSMS.dt = null;
            }

            dgvContactSend.Columns[0].Visible = false;
            dgvContactSend.Columns[4].Visible = false;
            dgvContactSrc.Columns[0].Visible = false;
            dgvContactSrc.Columns[4].Visible = false;

        }

        public DataRow rechInDataTable(DataTable dt ,string champ,string val)
        {
            foreach (DataRow dr in dt.Rows)
            {
                if (dr[champ].ToString()==val)
                {
                    return dr;
                }
            }
            return null;
        }
        private void AddSel_Click(object sender, EventArgs e)
        {          
            if (dgvContactSrc.RowCount>0)
            {
                foreach (DataRow drtableOld in dtSource.Rows)
                {
                    if (dgvContactSrc.CurrentRow.Cells[0].Value.ToString() == drtableOld[0].ToString() && !FindValueInDGV(dgvContactSend, "Numéro", dgvContactSrc.CurrentRow.Cells[0].Value.ToString()))
                    {
                        dtSend.ImportRow(drtableOld);
                    }
                }
                dgvContactSend.DataSource = dtSend;
            }
            
        }
        bool FindValueInDGV(DataGridView dgv , string column,string value)
        {
            for (int i=0;i<dgv.RowCount;i++)
            {
                if (dgv.Rows[i].Cells[column].Value.ToString()==value)
                {
                    return true;
                }
            }
            return false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AddAll_Click(object sender, EventArgs e)
        {
            if (dgvContactSrc.RowCount>0)
            {
                foreach (DataRow drtableOld in dtSource.Rows)
                {
                    if (!FindValueInDGV(dgvContactSend, "Numéro", drtableOld["Numéro"].ToString()))
                    {
                        dtSend.ImportRow(drtableOld);
                    }
                }
                dgvContactSend.DataSource = dtSend;
            }
            
        }

        private void DelectSel_Click(object sender, EventArgs e)
        {
            if (dgvContactSend.RowCount!=0)
            {
                dtSend.Rows.Remove(rechInDataTable(dtSend, "Numéro", dgvContactSend.CurrentRow.Cells[0].Value.ToString()));
                dgvContactSend.DataSource = dtSend;
            }
            
        }

        private void deleteAll_Click(object sender, EventArgs e)
        {
            dtSend.Clear();
            dgvContactSend.DataSource = dtSend;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
        public void TextGotFocus(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text == "Objet SMS")
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;
            }
        }
        public void TextLostFocus(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text == "")
            {
                tb.Text = "Objet SMS";
                tb.ForeColor = Color.Gray;
            }
        }
        public void TextGotFocus2(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text == "Texte SMS")
            {
                tb.Text = "";
                tb.ForeColor = Color.Black;
            }
        }
        public void TextLostFocus2(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text == "")
            {
                tb.Text = "Texte SMS";
                tb.ForeColor = Color.Gray;
            }
        }


        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            
        }

       

        private void txtNomR_OnValueChanged(object sender, EventArgs e)
        {
            Rech();
        }

        private void switchSegment_OnValueChange(object sender, EventArgs e)
        {
            if (switchSegment.Value==true)
            {
                cmbSegmentR.Enabled = true;
                cmbSegmentR.BackColor = tcolor.BackColor;
                Rech();
            }
            else
            {
                cmbSegmentR.Enabled = false;
                cmbSegmentR.BackColor = Color.DimGray;
                Rech();
            }
        }

        private void cmbSegmentR_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            
        }
        void Rech()
        {
            if (switchSegment.Value)
            {
                SqlParameter[] para = new SqlParameter[4];
                para[0] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
                para[0].Value = txtNomR.Text;
                para[1] = new SqlParameter("@NUMS", SqlDbType.Int);
                para[1].Value = cmbSegmentR.SelectedValue;
                para[2] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
                para[2].Value = "%";
                para[3] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
                para[3].Value = "%";
                dtSource = dal.DataFromSP("PS_RechContactPerSegment_Ville_Pays", para);
                dgvContactSrc.DataSource = dtSource;
            }
            else
            {
                SqlParameter[] para = new SqlParameter[3];
                para[0] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
                para[0].Value = txtNomR.Text;
                para[1] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
                para[1].Value = "%";
                para[2] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
                para[2].Value = "%";
                dtSource = dal.DataFromSP("[PS_RechContactPerVille_Pays]", para);
                dgvContactSrc.DataSource = dtSource;
            }
            
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            ClsSMS.dt = dtSend;
            ClsSMS s = new ClsSMS();
            int numCompagne = 0;
            if (switchCompagne.Value)
            {
                numCompagne = int.Parse(cmbCompagne.SelectedValue.ToString());
            }
            s.sendSMSByMass(txtMsg.Text,txtObject.Text,numCompagne);
            
        }

        private void bunifuTileButton1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dtSend.Clear();
            dgvContactSend.DataSource = dtSend;
        }

        private void switchCompagne_OnValueChange(object sender, EventArgs e)
        {
            if (switchCompagne.Value == true)
            {
                cmbCompagne.Enabled = true;
                cmbCompagne.BackColor = tcolor.BackColor;
            }
            else
            {
                cmbCompagne.Enabled = false;
                cmbCompagne.BackColor = Color.DimGray;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void cmbSegmentR_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (switchSegment.Value)
            {
                Rech();
            }
        }
    }
}
