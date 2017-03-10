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
    public partial class UCCompagne : UserControl
    {
        DataAccessLayer dal = new DataAccessLayer();
        Formulaire frm = new Formulaire();
        public BindingManagerBase BinMg;
        DataTable dt = new DataTable();
        public UCCompagne()
        {
            InitializeComponent();
            dt = dal.DataFromSP("PS_SelectCompagne", null);

            BinMg = this.BindingContext[dt];

            txtNum.DataBindings.Add("Text", dt, "ID");
            txtNom.DataBindings.Add("Text", dt, "Nom");
            txtDateCreation.DataBindings.Add("Text", dt, "Date création");

            dgvCampagne.DataSource = dt;
            dgvCampagne.Sort(dgvCampagne.Columns[0], ListSortDirection.Ascending);
        }

        private void mid_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlParameter[] para = new SqlParameter[1];
            para[0] = new SqlParameter("@NOMCOMPAGNE", SqlDbType.NVarChar, 250);
            para[0].Value = txtNom.Text;
            if (dal.ValueFromSP("PS_AddCompagne", para) == 0)
            {
                RefreshDGV(BinMg.Count);
                MessageBox.Show("Ajout effectue avec succees", "Ajout de compagne", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erreur : Verifier les informations saisies", "Ajout de compagne", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVideForm_Click(object sender, EventArgs e)
        {
            frm.ViderForm(mid);
            position.Text = " - / -";
        }
        private void RefreshDGV(int n)
        {
            dt = dal.DataFromSP("PS_SelectCompagne", null);
            BinMg = null;
            BinMg = this.BindingContext[dt];
            txtNum.DataBindings.Clear();
            txtNum.DataBindings.Add("Text", dt, "ID");
            txtNom.DataBindings.Clear();
            txtNom.DataBindings.Add("Text", dt, "Nom");
            txtDateCreation.DataBindings.Clear();
            txtDateCreation.DataBindings.Add("Text", dt, "Date création");
            dgvCampagne.DataSource = dt;
            dgvCampagne.Sort(dgvCampagne.Columns[0], ListSortDirection.Ascending);

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DialogResult rep = MessageBox.Show("Voulez vous vraiment modifier cette compagne ? ", "Modification de compagne", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rep == DialogResult.Yes)
            {
                SqlParameter[] para = new SqlParameter[2];
                para[0] = new SqlParameter("@IDCOMPAGNE", SqlDbType.Int);
                para[0].Value = txtNum.Text;
                para[1] = new SqlParameter("@NOMCOMPAGNE", SqlDbType.NVarChar, 250);
                para[1].Value = txtNom.Text;
                if (dal.ValueFromSP("PS_EditCompagne", para) == 0)
                {
                    RefreshDGV(BinMg.Position);
                    MessageBox.Show("Modification effectue avec succees", "Modification de compagne", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Erreur : Verifier les informations saisies", "Modification de compagne", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {   
                
            
        }
    }
}
