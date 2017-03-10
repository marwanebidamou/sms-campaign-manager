using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO.Ports;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace SMS
{
    //machakil
    class ClsSMS
    {
        public static DataTable dt = null;
        
        DataAccessLayer dal = new DataAccessLayer();
        SerialPort serialport = new SerialPort();
        public static string port = null;
        public static int index = -1;
        private  bool sendSMS(string phone, string msg)
        {
            try
            {
                serialport.PortName = "COM6";
                //serialport.ReadTimeout = 2000; //Not important
                serialport.Open();
                //serialport.Write("AT\r");//Not important
                serialport.Write("AT+CMGF=1\r");
                System.Threading.Thread.Sleep(2000);
                serialport.Write("AT+CMGS=\"" + phone + "\"\r\n");
                System.Threading.Thread.Sleep(2000);
                serialport.Write(StringToUCS2(msg) + "\x1A");
                serialport.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public string StringToUCS2(string str)
        {
            UnicodeEncoding ue = new UnicodeEncoding();
            byte[] ucs2 = ue.GetBytes(str);

            int i = 0;
            while (i < ucs2.Length)
            {
                byte b = ucs2[i + 1];
                ucs2[i + 1] = ucs2[i];
                ucs2[i] = b;
                i += 2;
            }
            return BitConverter.ToString(ucs2).Replace("-", "");
        }
        public void sendSMSByMass(string msg,string obj,int compagne)
        {

            for (int i=0;i<dt.Rows.Count;i++)
            {
                sendSMS(dt.Rows[i]["Télephone"].ToString(), msg);
                SqlParameter[] para = new SqlParameter[6];
                para[0] = new SqlParameter("@IDUTILISATEUR", SqlDbType.Int);
                para[0].Value = Main.numUser;
                para[1] = new SqlParameter("@OBJET", SqlDbType.NVarChar, 500);
                para[1].Value = obj;
                para[2] = new SqlParameter("@TEXT", SqlDbType.NVarChar, 2000);
                para[2].Value = msg;
                para[3] = new SqlParameter("@TELEXPEDITEUR", SqlDbType.NVarChar, 20);
                para[3].Value = dt.Rows[i]["Télephone"].ToString();
                para[4] = new SqlParameter("@NUMCONTACT", SqlDbType.Int);
                para[4].Value = dt.Rows[i]["Numéro"].ToString();
                para[5] = new SqlParameter("@IDCompagne", SqlDbType.Int);
                para[5].Value = compagne;
                dal.ExecuteCommande("PS_AddSSMS", para);                
            }
            MessageBox.Show("Envoie termine avec success");
        }

    }

    public class ComboboxItem
    {
        public string Text { get; set; }
        public object Value { get; set; }

        public override string ToString()
        {
            return Text;
        }
    }
}
