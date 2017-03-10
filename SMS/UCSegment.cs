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
    public partial class UCSegment : UserControl
    {
        DataAccessLayer dal = new DataAccessLayer();
        Formulaire frm = new Formulaire();
        public BindingManagerBase BinMg;
        DataTable dt = new DataTable();
        public UCSegment()
        {

            InitializeComponent();
            dt = dal.DataFromSP("PS_SelectSegmentNbrContact", null);

            BinMg = this.BindingContext[dt];

            txtNum.DataBindings.Add("Text", dt, "Numéro");
            txtNom.DataBindings.Add("Text", dt, "Nom");
            txtDateCreation.DataBindings.Add("Text", dt, "Date création");

            dgvSegment.DataSource = dt;
            dgvSegment.Sort(dgvSegment.Columns[0], ListSortDirection.Ascending);
            dgvSegment.Columns[0].Visible = false;
           



        }

        private void bunifuCustomLabel3_Click(object sender, EventArgs e)
        {

        }

        private void UCSegment_Load(object sender, EventArgs e)
        {
            selected();
        }
        private void selected()
        {
            position.Text = (BinMg.Position + 1).ToString() + " / " + (BinMg.Count).ToString();
        }
        private void RefreshDGV(int n)
        {
            dt = dal.DataFromSP("PS_SelectSegmentNbrContact", null);
            BinMg = null;
            BinMg = this.BindingContext[dt];
            txtNum.DataBindings.Clear();
            txtNum.DataBindings.Add("Text", dt, "Numéro");
            txtNom.DataBindings.Clear();
            txtNom.DataBindings.Add("Text", dt, "Nom");
            txtDateCreation.DataBindings.Clear();
            txtDateCreation.DataBindings.Add("Text", dt, "Date création");

            dgvSegment.DataSource = dt;
            BinMg.Position = n;
            dgvSegment.Sort(dgvSegment.Columns[0], ListSortDirection.Ascending);


        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            UCSearchSegment sc = new UCSearchSegment();
            this.Controls.Clear();
            this.Controls.Add(sc);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {//@NOMS,@DATECREATIONS
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@NOMS", SqlDbType.NVarChar, 250);
            para[0].Value = txtNom.Text;
            if (dal.ValueFromSP("PS_AddSegment", para) == 0)
            {
                RefreshDGV(BinMg.Count);
                MessageBox.Show("Ajout effectue avec succees", "Ajout d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erreur : Verifier les informations saisies", "Ajout d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVideForm_Click(object sender, EventArgs e)
        {
            frm.ViderForm(mid);
            position.Text = " - / -";
        }


        private void position_Click(object sender, EventArgs e)
        {

        }

        private void txtNum_OnValueChanged(object sender, EventArgs e)
        {
            selected();

            updateDGVContact();
        }
        void updateDGVContact()
        {
            if (txtNum.Text != "")
            {
                SqlParameter[] para = new SqlParameter[4];
                para[0] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
                para[0].Value = "%";
                para[1] = new SqlParameter("@NUMS", SqlDbType.Int);
                para[1].Value = txtNum.Text;
                para[2] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
                para[2].Value = "%";
                para[3] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
                para[3].Value = "%";
                dgvContact.DataSource = dal.DataFromSP("PS_RechContactPerSegment_Ville_Pays", para);
                dgvContact.Columns[0].Visible = false;
                dgvContact.Columns[8].Visible = false;
                //dgvSegment.DataSource = dal.DataFromSP("PS_SelectSegmentNbrContact", null);
            }
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            BinMg.Position--;
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            BinMg.Position = BinMg.Count;
        }

        private void btnLast_Click_1(object sender, EventArgs e)
        {
            BinMg.Position = BinMg.Count;
        }

        private void mid_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            BinMg.Position = 0;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            BinMg.Position++;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DialogResult rep = MessageBox.Show("Voulez vous vraiment modifier cette ségment ? ", "Modification du ségment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rep == DialogResult.Yes)
            {
                SqlParameter[] para = new SqlParameter[2];
                para[0] = new SqlParameter("@NUMS", SqlDbType.Int);
                para[0].Value = txtNum.Text;
                para[1] = new SqlParameter("@NOMS", SqlDbType.NVarChar, 250);
                para[1].Value = txtNom.Text;
                if (dal.ValueFromSP("PS_EditSegment", para) == 0)
                {
                    RefreshDGV(BinMg.Position);
                    MessageBox.Show("Modification effectue avec succees", "Modification d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Erreur : Verifier les informations saisies", "Modification d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int nbr = int.Parse(dgvSegment.CurrentRow.Cells[3].Value.ToString());
            if (nbr == 0)
            {
                DialogResult rep = MessageBox.Show("Voulez vous vraiment supprimer cette ségment ? ", "Suppression du ségment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rep == DialogResult.Yes)
                {
                    SqlParameter[] para = new SqlParameter[1];
                    para[0] = new SqlParameter("NUMS", SqlDbType.Int);
                    para[0].Value = txtNum.Text;
                    if (dal.ValueFromSP("PS_DeleteSegment", para) == 0)
                    {
                        RefreshDGV(BinMg.Position);
                        MessageBox.Show("Suppression effectue avec succees", "Suppression d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Erreur : La suppression de ségment est interrompre", "Suppression d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                
            }
            else
            {
                DialogResult rep = MessageBox.Show("Voulez vous vraiment supprimer cette ségment ? \nAttention Cette segment contient " +nbr+" contact !", "Suppression du ségment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (rep == DialogResult.Yes)
                {
                    SqlParameter[] para = new SqlParameter[1];
                    para[0] = new SqlParameter("NUMS", SqlDbType.Int);
                    para[0].Value = txtNum.Text;
                    if (dal.ValueFromSP("PS_DeleteSegmentRef", para) == 0)
                    {
                        RefreshDGV(BinMg.Position);
                        MessageBox.Show("Suppression effectue avec succees", "Suppression d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Erreur : La suppression de ségment est interrompre", "Suppression d'un ségment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnShowContacts_Click(object sender, EventArgs e)
        {
            int nums = int.Parse(txtNum.Text);
            UCSearchContact cn = new UCSearchContact();
            Main.getMain.footer.Controls.Clear();
            Main.getMain.footer.Controls.Add(cn);
        }

        private void btnDeleteContactFromSegment_Click(object sender, EventArgs e)
        {
            if (dgvContact.RowCount == 0)
            {
                MessageBox.Show("Aucun contact n'est trouvée", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DialogResult res = MessageBox.Show("Voulez vous vraiment supprimer cette contact de ce ségment " , "Suppression contact de ségment", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                int numc = int.Parse(dgvContact.CurrentRow.Cells["Numéro"].Value.ToString());
                int nums = int.Parse(txtNum.Text);
                SqlParameter[] para = new SqlParameter[2];
                para[0] = new SqlParameter("@NUMS", SqlDbType.Int);
                para[0].Value = nums;
                para[1] = new SqlParameter("@NUMCONTACT", SqlDbType.Int);
                para[1].Value = numc;
                dal.ExecuteCommande("PS_DeleteContactFromSegment", para);
                updateDGVContact();
                dgvSegment.CurrentRow.Cells[3].Value = int.Parse(dgvSegment.CurrentRow.Cells[3].Value.ToString()) - 1;
            }
            
                
            
        }

        private void txtNom_OnValueChanged(object sender, EventArgs e)
        {

        }

        private void dgvSegment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}