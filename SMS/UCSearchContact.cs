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
    public partial class UCSearchContact : UserControl
    {
        DataTable dt = new DataTable();
        DataAccessLayer dal = new DataAccessLayer();
        public UCSearchContact()
        {
            InitializeComponent();
            refresh();
            dgvContact.Columns[0].Visible = false;
        }
         
        private void refresh()
        {
            txtNomR.Focus();
            cmbPaysR.Enabled = false;
            cmbSegmentR.Enabled = false;
            cmbVilleR.Enabled = false;
            switchSegment.Value = false;
            switchPays.Value = false;
            switchVille.Value = false;
            dt= dal.DataFromSP("PS_SelectContact", null);
            dgvContact.DataSource = dt;
            dal.RemplirComboBox(cmbPaysR, "Pays", "Pays", "[V_Contact]");
            dal.RemplirComboBox(cmbSegmentR, "Numéro", "Nom", "[V_Segment]");
            dal.RemplirComboBox(cmbAffSegment, "Numéro", "Nom", "[V_Segment]");
            dal.RemplirComboBox(cmbVilleR, "Ville", "Ville", "[V_Contact]");
            cmbPaysR.BackColor = Color.DimGray;
            cmbSegmentR.BackColor = Color.DimGray;
            cmbVilleR.BackColor = Color.DimGray;
            //DimGray  //InactiveCaption
        }
        private void footer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            UCContact cn = new UCContact();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(cn);

        }

        private void switchPays_Paint(object sender, PaintEventArgs e)
        {

        }

        private void switchSegment_OnValueChange(object sender, EventArgs e)
        {
            if (switchSegment.Value == true)
            {
                cmbSegmentR.Enabled = true;
                cmbSegmentR.BackColor = tcolor.BackColor;
                //DimGray  //tcolor.BackColor
            }
            else
            {
                cmbSegmentR.Enabled = false;
                cmbSegmentR.BackColor = Color.DimGray;
            }
        }

        private void switchVille_OnValueChange(object sender, EventArgs e)
        {

            if (switchVille.Value == true)
            {
                cmbVilleR.Enabled = true;
                cmbVilleR.BackColor = tcolor.BackColor;
                //DimGray  //tcolor.BackColor
            }
            else
            {
                cmbVilleR.Enabled = false;
                cmbVilleR.BackColor = Color.DimGray;
            }
        }

        private void switchPays_OnValueChange(object sender, EventArgs e)
        {

            if (switchPays.Value == true)
            {
                cmbPaysR.Enabled = true;
                cmbPaysR.BackColor = tcolor.BackColor;
                //DimGray  //tcolor.BackColor
            }
            else
            {
                cmbPaysR.Enabled = false;
                cmbPaysR.BackColor = Color.DimGray;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (switchSegment.Value)
            {                
                SqlParameter[] para = new SqlParameter[4];               
                para[0] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
                para[0].Value = txtNomR.Text;
                para[1] = new SqlParameter("@NUMS", SqlDbType.Int);
                para[1].Value = cmbSegmentR.SelectedValue;
                para[2] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
                if (switchVille.Value)
                { para[2].Value = cmbVilleR.SelectedValue;    }
                else { para[2].Value = "%"; }
                para[3] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
                if (switchPays.Value)
                {  para[3].Value = cmbPaysR.SelectedValue;   }
                else {para[3].Value = "%";}                                            
                dt = dal.DataFromSP("PS_RechContactPerSegment_Ville_Pays", para);
                dgvContact.DataSource = dt;
            }
            else
            {                
                SqlParameter[] para = new SqlParameter[3];
                para[0] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
                para[0].Value = txtNomR.Text;                
                para[1] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
                if (switchVille.Value)
                { para[1].Value = cmbVilleR.SelectedValue; }
                else { para[1].Value = "%"; }
                para[2] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
                if (switchPays.Value)
                { para[2].Value = cmbPaysR.SelectedValue; }
                else { para[2].Value = "%"; }
                dt = dal.DataFromSP("PS_RechContactPerVille_Pays", para);
                dgvContact.DataSource = dt;
            }
        }

        private void btnViderR_Click(object sender, EventArgs e)
        {
            refresh();
            txtNomR.Text = "";
            txtNomR.Focus();
        }

        private void btnAddListContactsToSegment_Click(object sender, EventArgs e)
        {
            if (dgvContact.RowCount==0)
            {
                MessageBox.Show("Aucun contact n'est trouvée","Erreur d'ajout", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            DialogResult res = MessageBox.Show("Voulez vous vraiment ajouter ces " + dgvContact.RowCount + " contacts a le ségment " + cmbAffSegment.Text+ "\nInformation : Si l'un de ces contacts déja ajouté a cette segment il ne sera pas ajouté .", "Ajout liste contacts a ségment",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (res==DialogResult.Yes)
            {            
                for (int i = 0; i < dgvContact.RowCount; i++)
                {
                    int numc = int.Parse(dgvContact.Rows[i].Cells["Numéro"].Value.ToString());
                    int nums = int.Parse(cmbAffSegment.SelectedValue.ToString());
                    AddContactToSegment(numc, nums);
                }
            }

        }
        public void AddContactToSegment(int numC,int numS)
        {            
            SqlParameter[] para = new SqlParameter[2];
            para[0] = new SqlParameter("@NUMS", SqlDbType.Int);
            para[0].Value = numS;
            para[1] = new SqlParameter("@NUMCONTACT", SqlDbType.Int);
            para[1].Value = numC;
            dal.ExecuteCommande("PS_AddContactToSegment", para);
        }

        private void btnReturnToFrmSegment_Click(object sender, EventArgs e)
        {
            UCSegment cn = new UCSegment();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(cn);
        }

        private void bunifuTileButton1_Click(object sender, EventArgs e)
        {
            ClsSMS.dt = dt;
            UCSMS ss = new UCSMS();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(ss);
        }

        private void bunifuTileButton2_Click(object sender, EventArgs e)
        {
            ClsEmail.dt = dt;
            UCEmail ss = new UCEmail();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(ss);
        }
    }
}
