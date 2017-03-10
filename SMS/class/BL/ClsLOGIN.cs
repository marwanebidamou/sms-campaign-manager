using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace SMS
{
    class ClsLOGIN
    {
        DataAccessLayer dal = new DataAccessLayer();
        public static bool admin = false;
        public static string login = null;
        public static string password = null;
        public void Connect(string login , string password)
        {           
            
            dal.Connect();
            SqlParameter[] para = new SqlParameter[2];
            DataTable dt = new DataTable();
            para[0] = new SqlParameter("@COMPTEU", SqlDbType.NVarChar, 200);
            para[0].Value = login;
            para[1] = new SqlParameter("@PASSEU", SqlDbType.NVarChar, 200);
            para[1].Value = password;
            dt=dal.DataFromSP("PS_Connect", para);          
            if (dt.Rows.Count!=0)
            {
                if (dt.Rows[0]["Actif"].ToString()=="False")
                {
                    MessageBox.Show("Ce compte n'est pas actif .\nVeuillez contacter une administrateur", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (dt.Rows[0]["Administrateur"].ToString() == "False")
                    {
                        admin = false;
                    }
                    else
                    {
                        admin = true;
                    }
                    UCSetting cnt = new UCSetting();
                    Main.getMain.footer.Controls.Clear();
                    Main.getMain.footer.Controls.Add(cnt);
                    Main.getMain.panelMENU.Enabled = true;
                    Main.numUser = int.Parse(dt.Rows[0]["IDUTILISATEUR"].ToString());
                    ClsLOGIN.login = login;
                    ClsLOGIN.password = password;
                    //MessageBox.Show("Erreur ! Veuillez vérifier vos informations de connexion", "Erreur de connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Main.getMain.txtUser.Text = "Utilisateur : " + login;
                    Main.getMain.DeconnectPanel.Visible = true;

                }
                
                
            }
            else
            {
                MessageBox.Show("Les informations saisies est incorrect. Veuillez réessayer.");
            }
        }
    }
}
