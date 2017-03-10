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
using System.IO;
using System.Data.OleDb;
using Excel = Microsoft.Office.Interop.Excel;
namespace SMS
{
    public partial class UCContact : UserControl
    {
        DataAccessLayer dal = new DataAccessLayer();
        Formulaire frm = new Formulaire();
        DataTable dt = new DataTable();
        public UCContact()
        {
            InitializeComponent();
            //NUMCONTACT, NOMCONTACT, PRENOMCONTAC, EMAILCONTACT, TELCONTACT, ADRESSECONTACT, VILLECONTACT, PAYSCONTACT, DATENAISSCONTACT
            InitializeForm();
            dgvContact.Columns[0].Visible = false;

        }
        private void InitializeForm()
        {
            dt = dal.DataFromSP("PS_SelectContact", null);

            BinMg = this.BindingContext[dt];

            txtNum.DataBindings.Add("Text", dt, "Numéro");
            txtNom.DataBindings.Add("Text", dt, "Nom");
            txtPrenom.DataBindings.Add("Text", dt, "Prénom");
            txtEmail.DataBindings.Add("Text", dt, "E-mail");
            txtTel.DataBindings.Add("Text", dt, "Télephone");
            txtAdresse.DataBindings.Add("Text", dt, "Adresse");
            txtVille.DataBindings.Add("Text", dt, "Ville");
            txtPays.DataBindings.Add("Text", dt, "Pays");
            dtpDateNaiss.DataBindings.Add("Value", dt, "Date de naissance");
            dgvContact.DataSource = dt;
            dgvContact.Sort(dgvContact.Columns[0], ListSortDirection.Ascending);

        }

        private void RefreshDGV(int n)
        {
            dt = dal.DataFromSP("PS_SelectContact", null);
            BinMg = null;      
            BinMg = this.BindingContext[dt];
            txtNum.DataBindings.Clear();
            txtNum.DataBindings.Add("Text", dt, "Numéro");
            txtPrenom.DataBindings.Clear();
            txtPrenom.DataBindings.Add("Text", dt, "Prénom");
            txtNom.DataBindings.Clear();
            txtNom.DataBindings.Add("Text", dt, "Nom");
            txtEmail.DataBindings.Clear();
            txtEmail.DataBindings.Add("Text", dt, "E-mail");
            txtTel.DataBindings.Clear();
            txtTel.DataBindings.Add("Text", dt, "Télephone");
            txtAdresse.DataBindings.Clear();
            txtAdresse.DataBindings.Add("Text", dt, "Adresse");
            txtVille.DataBindings.Clear();
            txtVille.DataBindings.Add("Text", dt, "Ville");
            txtPays.DataBindings.Clear();
            txtPays.DataBindings.Add("Text", dt, "Pays");
            dtpDateNaiss.DataBindings.Clear();
            dtpDateNaiss.DataBindings.Add("Value", dt, "Date de naissance");

            dgvContact.DataSource = dt;
            dgvContact.Sort(dgvContact.Columns[0], ListSortDirection.Ascending);

            BinMg.Position = n;

        }
        public BindingManagerBase BinMg;
        private void bunifuCustomDataGrid1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            UCSearchContact sc = new UCSearchContact();
            this.Controls.Clear();
            this.Controls.Add(sc);
        }

        
        private void UCContact_Load(object sender, EventArgs e)
        {

           

        }

        private void mid_Paint(object sender, PaintEventArgs e)
        {

        }
        private void seleted()
        {
            position.Text = (BinMg.Position+1).ToString() + " / " + (BinMg.Count).ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DialogResult rep = MessageBox.Show("Voulez vous vraiment modifier cette contact ? ", "Modification du contact", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rep == DialogResult.Yes)
            {
                SqlParameter[] para = new SqlParameter[9];
                para[0] = new SqlParameter("@NUMCONTACT", SqlDbType.Int);
                para[0].Value = txtNum.Text;
                para[1] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
                para[1].Value = txtNom.Text;
                para[2] = new SqlParameter("@PRENOMCONTACT", SqlDbType.NVarChar, 300);
                para[2].Value = txtPrenom.Text;
                para[3] = new SqlParameter("@EMAILCONTACT", SqlDbType.NVarChar, 100);
                para[3].Value = txtEmail.Text;
                para[4] = new SqlParameter("@TELCONTACT", SqlDbType.NVarChar, 20);
                para[4].Value = txtTel.Text;
                para[5] = new SqlParameter("@ADRESSECONTACT", SqlDbType.NVarChar, 500);
                para[5].Value = txtAdresse.Text;
                para[6] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
                para[6].Value = txtVille.Text;
                para[7] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
                para[7].Value = txtPays.Text;
                para[8] = new SqlParameter("@DATENAISSCONTACT", SqlDbType.Date);
                para[8].Value = dtpDateNaiss.Value;
                if (dal.ValueFromSP("PS_EditContact", para) == 0)
                {
                    RefreshDGV(BinMg.Position);
                    MessageBox.Show("Modification effectue avec succees", "Modification de contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Erreur : Verifier les informations saisies", "Modification de contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                seleted();
            }
        }
            

        private void btnVideForm_Click(object sender, EventArgs e)
        {
            frm.ViderForm(header);
            position.Text = " - / -";
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {//@NOMCONTACT, @PRENOMCONTAC, @EMAILCONTACT, @TELCONTACT, @ADRESSECONTACT, @VILLECONTACT,@PAYSCONTACT, @DATENAISSCONTACT
            
            SqlParameter[] para = new SqlParameter[8];
            para[0] = new SqlParameter("@NOMCONTACT", SqlDbType.NVarChar, 300);
            para[0].Value = txtNom.Text;
            para[1] = new SqlParameter("@PRENOMCONTACT", SqlDbType.NVarChar, 300);
            para[1].Value = txtPrenom.Text;
            para[2] = new SqlParameter("@EMAILCONTACT", SqlDbType.NVarChar, 100);
            para[2].Value = txtEmail.Text;
            para[3] = new SqlParameter("@TELCONTACT", SqlDbType.NVarChar, 20);
            para[3].Value = txtTel.Text;
            para[4] = new SqlParameter("@ADRESSECONTACT", SqlDbType.NVarChar, 500);
            para[4].Value = txtAdresse.Text;
            para[5] = new SqlParameter("@VILLECONTACT", SqlDbType.NVarChar, 100);
            para[5].Value = txtVille.Text;
            para[6] = new SqlParameter("@PAYSCONTACT", SqlDbType.NVarChar, 100);
            para[6].Value = txtPays.Text;
            para[7] = new SqlParameter("@DATENAISSCONTACT", SqlDbType.Date);
            para[7].Value = dtpDateNaiss.Value;            
            if (dal.ValueFromSP("PS_AddContact", para)==0)
            {
                RefreshDGV(BinMg.Count);
                MessageBox.Show("Ajout effectue avec succees", "Ajout de contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Erreur : Verifier les informations saisies", "Ajout de contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } 
                    
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult rep= MessageBox.Show("Voulez vous vraiment supprimer cette contact ? ", "Suppression du contact", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rep==DialogResult.Yes)
            {
                SqlParameter[] para = new SqlParameter[1];
                para[0] = new SqlParameter("@NUMCONTACT", SqlDbType.Int);
                para[0].Value = txtNum.Text;
                seleted();
                if (dal.ValueFromSP("PS_DeleteContact", para) == 0)
                {
                    RefreshDGV(BinMg.Position);
                    MessageBox.Show("Suppression effectue avec succees", "Suppression du contact", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Erreur : Verifier que cette contact n' est pas enregistré dans aucun ségment", "Suppression du contact", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }            
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            BinMg.Position = 0;
            seleted();
        }
        
        private void btnLast_Click(object sender, EventArgs e)
        {
            BinMg.Position = BinMg.Count;
            seleted();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            BinMg.Position++;
            seleted();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            BinMg.Position--;
            seleted();
        }

        private void dgvContact_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            seleted();
        }

        private void txtNum_OnValueChanged(object sender, EventArgs e)
        {
            seleted();
        }

        private void bunifuImageButton1_Click(object sender, EventArgs e)
        {
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            /*
            Excel._Application xlsp = new Excel.Application();
            Excel._Workbook xWorkbook;
            Excel._Worksheet xWorkSheet;
            object missValue = System.Reflection.Missing.Value;
            xWorkbook = xlsp.Workbooks.Add(missValue);
            xWorkSheet = (Excel.Worksheet)xWorkbook.Worksheets.Item[1];

            xWorkbook.Worksheets.Add(dt,xWorkSheet);

            xWorkbook.SaveAs(@"test.xls", Excel.XlFileFormat.xlWorkbookNormal, missValue, missValue, missValue, missValue, Excel.XlSaveAsAccessMode.xlExclusive, missValue, missValue, missValue, missValue, missValue);
            xWorkbook.Close(true, missValue, missValue);
            xlsp.Quit();
            */
            //Get file name.
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "fichier excel | *.xls";
            save.InitialDirectory = System.Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            save.FileName = "List Contact";
            
            save.ShowDialog();
            
            
            
            
            

            
        }

    }
}
