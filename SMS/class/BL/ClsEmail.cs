using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;
namespace SMS
{
    class ClsEmail
    {
        public static string mail=null;
        public static string password = null;
        public static string nameFrom = null;
        public static DataTable dt = null;
        DataAccessLayer dal = new DataAccessLayer();
        public void SendEmail(string nameTo,string mailTo,string sujet,string msg)
        {
             var fromAddress = new MailAddress(mail, nameFrom);
             var toAddress = new MailAddress(mailTo, nameTo);
             string fromPassword = password;
             string subject =sujet;
             string body = msg;

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }
        public void SendEmailByMass(string subj,string msg,int idCompagne)
        {
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                /*
                 *  @IDUTILISATEUR INT,
                    @SUBJECT NVARCHAR(2000),
                    @BODY NVARCHAR(MAX),
                    @MAILEXPEDITEUR NVARCHAR(254),
                    @NUMCONTACT INT,
                    @IDCompagne INT
                 */
                string name = dt.Rows[i]["Nom"].ToString() + " " + dt.Rows[i]["Prénom"].ToString();
                string mail = dt.Rows[i]["E-mail"].ToString();
                SendEmail(name, mail, subj, msg);
                SqlParameter[] para = new SqlParameter[6];
                para[0] = new SqlParameter("@IDUTILISATEUR", SqlDbType.Int);
                para[0].Value = Main.numUser;
                para[1] = new SqlParameter("@SUBJECT", SqlDbType.NVarChar, 2000);
                para[1].Value = subj;
                para[2] = new SqlParameter("@BODY", SqlDbType.Text);
                para[2].Value = msg;
                para[3] = new SqlParameter("@MAILEXPEDITEUR", SqlDbType.NVarChar, 254);
                para[3].Value = dt.Rows[i]["Télephone"].ToString();
                para[4] = new SqlParameter("@NUMCONTACT", SqlDbType.Int);
                para[4].Value = dt.Rows[i]["Numéro"].ToString();
                para[5] = new SqlParameter("@IDCompagne", SqlDbType.Int);
                para[5].Value = idCompagne;
                dal.ExecuteCommande("PS_AddEmail", para);
            }
        }
    }
}
