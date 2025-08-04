using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Configuration;
//using System.Data.OracleClient;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Net.Mail;
using Oracle.ManagedDataAccess.Client;

namespace BWS
{
    public class BL
    {
        //public static string criteriaCd="";
        //public static string MouIdG = "";
        //public static string edit_all = "";
        //public static string editActv = "";
        //public static string ChckWt = "";
       // public static string gMid = "";
       // public static string Mnth = "";
      //  public static string mntrFreq = "";
        #region variable for database connection
       // public OracleConnection consap = new OracleConnection(ConfigurationManager.ConnectionStrings["oraclesap"].ToString());
        OracleConnection con;
        OracleConnection con2;
        OracleDataAdapter da;
        DataSet ds = new DataSet();
        OracleDataReader dr;
        OracleDataReader dr2;
        OracleCommand cmd;
        OracleCommand cmd2;
        OracleTransaction trans;


        #endregion
        public static string Decrypt(string cipherText)
        {
            if (cipherText == null)
            {
                cipherText = "";
            }
            string EncryptionKey = "G@il@098";
            cipherText = cipherText.Replace(" ", "+");
            //cipherText = HttpContext.Current.Server.UrlDecode(cipherText);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        #region Function for Open Connection
        public void OpenConn()
        {
            con = new OracleConnection(GetConnectionString());
            // con = new OleDbConnection("Provider=MSDAORA;Data Source=intradev;User Id=gailinter;Password=intranet;");//ConfigurationManager.ConnectionStrings["constrCathode"].ToString()
            con.Open();
        }
        #endregion
        #region Function for Open Connection
        public void OpenConn2()
        {
             con2 = new OracleConnection(Decrypt_main(ConfigurationManager.ConnectionStrings["BWS_CON"].ConnectionString));
            //  con2 = new OracleConnection("Provider=OracleClient;Data Source=intradev;User Id=gailinter;Password=intranet;");//ConfigurationManager.ConnectionStrings["constrCathode"].ToString()
            con2.Open();
        }
        #endregion
        public static string Decrypt_main(string cipherText)
        {
            if (cipherText == null)
            {
                cipherText = "";
            }
            string EncryptionKey = "G@il";
            cipherText = cipherText.Replace(" ", "+");
            //cipherText = HttpContext.Current.Server.UrlDecode(cipherText);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        public static bool EmailSend(string from, string empidto, string cc, string bcc, string msg, string subject, string Regards, out string errorMsg)
        {
            errorMsg = "";
            bool sent = false;
            string body;
            MailMessage mailObj = new MailMessage();
            SmtpClient SMTPServer = new SmtpClient();
            SMTPServer.EnableSsl = false;
            SMTPServer.Credentials = CredentialCache.DefaultNetworkCredentials;
            SMTPServer.UseDefaultCredentials = false;
            mailObj.From = new MailAddress(from);
            //   empidto = "gailinter@gail.co.in";


            

            if (!string.IsNullOrEmpty(empidto))
            {
                string[] multiTo = (empidto).Split(',');
                foreach (string emailID in multiTo)
                { mailObj.To.Add(emailID); }
            }
            if (!string.IsNullOrEmpty(cc))
            {
                string[] multiCC = (cc).Split(',');
                foreach (string emailIDCC in multiCC)
                { mailObj.CC.Add(emailIDCC); }
            }
            if (!string.IsNullOrEmpty(bcc))
            {
                string[] multiBCC = (bcc).Split(',');
                foreach (string emailIDBCC in multiBCC)
                { mailObj.Bcc.Add(emailIDBCC); }
            }
            //mailObj.Bcc.Add(bcc);
            mailObj.Subject = subject;
            // mailObj.Bcc.Add("gailinter@gail.co.in");


            body = " <html>" +
            " <head>" +
            " </head>" +
            " <body>" +
            " <table>" +
            " <tr>" +
            " <td><p>Dear Sir/Ma'am </p>" +
            " <p>&nbsp;</p></td>" +
            " </tr>" +
            " <tr>" +
            " <td colspan='2'> " + msg + "</td>" +
            " </tr>" +
            " <tr><td> <B></B> </td>" +
            " </tr>" +
            " <tr><td></td>" +
            " </tr>" +
            " <tr height='50px'><td></td>" +
            " </tr>" +
            " <tr><td>Regards,</td>" +
            " </tr>" +
            " <tr><td></td>" +
            " </tr>" +
            " <tr><td>" + Regards + "</td>" +
            " </tr>" +
            " <tr><td colspan='2'>*********************************************************************************************************************</td></tr>" +
            " <tr>" +
            " <td align=left>This is system generated mail, Please don't reply.</td></tr> " +
            " <tr><td align=left>**********************************************************************************************************************</td></tr>" +
            " </table>" +
            " </body>" +
            " </html>";

            mailObj.Body = body;
            mailObj.IsBodyHtml = true;

            try
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };
                SMTPServer.Send(mailObj);
                sent = true;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
                while ((ex = ex.InnerException) != null)
                {
                    errorMsg += " | " + ex.Message;
                }
                //System.Windows.Forms.MessageBox.Show(msgEx);
                sent = false;
            }
            mailObj.Dispose();
            return sent;
        }

        //public DataTable getIntosapDataTable(String str)
        //{
        //    DataTable dt1 = new DataTable();
        //    //try
        //    {
        //        OpenConnsap();
        //        using (da = new OracleDataAdapter(str, consap))
        //        {

        //            da.Fill(dt1);
        //            CloseConnsap();
        //        }

        //    }
        //    //catch (Exception ex)
        //    { }

        //    return dt1;
        //}
        //public void CloseConnsap()
        //{
        //    if (consap.State == ConnectionState.Open)
        //    {
        //        consap.Close();
        //    }
        //}
        //public void OpenConnsap()
        //{
        //    if (consap.State == ConnectionState.Closed)
        //    {
        //        consap.Open();
        //    }
        //}
        public string GetConnectionString()
        {
            string conStr = Decrypt_main(ConfigurationManager.ConnectionStrings["BWS_CON"].ConnectionString).ToString().Trim();
            // con = new OleDbConnection("Provider=MSDAORA;Data Source=intradev;User Id=gailinter;Password=intranet;");//ConfigurationManager.ConnectionStrings["constrCathode"].ToString()
           return conStr;
        }
        public static string Decrypt1(string cipherText)
        {
            if (cipherText == null)
            {
                cipherText = "";
            }
            string EncryptionKey = "G@il@098";
            cipherText = cipherText.Replace(" ", "+");
            //cipherText = HttpContext.Current.Server.UrlDecode(cipherText);
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    cipherText = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return cipherText;
        }
        #region Function for ExecuteNonQuery

        public int ExecuteNQuery(string str)
        {
            int Result = 0;
            try
            {
                OpenConn();
                //trans = con.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                cmd = new OracleCommand(str, con);
                //cmd.Transaction = trans;
               Result= cmd.ExecuteNonQuery();
                //trans.Commit();
                con.Close();
                // return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Result;
        }
        #endregion
        #region Function for ExecuteScalar

        public int ExecuteScalar(string str)
        {
            int Result = 0;
            try
            {
                OpenConn();
                //trans = con.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                cmd = new OracleCommand(str, con);
                //cmd.Transaction = trans;
                var Res = cmd.ExecuteScalar();
                if(Res == null)
                    Result = 0;
                 else
                    Result = Convert.ToInt32(Res);

                //trans.Commit();
                con.Close();
                // return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Result;
        }
        #endregion
        #region Function for Execute Reader
        public OracleDataReader getIntoDataReader(string str)
        {
            OpenConn();
            cmd = new OracleCommand(str, con);
            dr = cmd.ExecuteReader();
            return dr;
        }
        #endregion
        #region Function for Execute Reader
        public OracleDataReader getIntoDataReader2(string str)
        {
            OpenConn2();
            cmd2 = new OracleCommand(str, con2);
            dr2 = cmd2.ExecuteReader();
            return dr2;
        }
        #endregion

        #region Function for Dataset
        public DataSet getIntoDataSet(string str)
        {
            DataSet ds1 = new DataSet();
            try
            {
                OpenConn();

                da = new OracleDataAdapter(str, con);
                da.Fill(ds1);
                con.Close();
            }
            catch (Exception ee)
            {

                HttpContext.Current.Response.Write(ee.Message + "</br>" + ee.Source + "</br>" + ee.TargetSite + "</br>" + ee.StackTrace + "</br>" + ee.InnerException + "</br>" + ee.HelpLink + HttpContext.Current.Session["EmpId"].ToString() + "</br>" + str + "<br>" + ConfigurationManager.ConnectionStrings["constrCathode"].ToString());

            }
            return ds1;
        }
        #endregion

        #region Function for DataTable
        public DataTable getIntoDatatable(string str)
        {
            DataTable ds1 = new DataTable();
            try
            {
                OpenConn();
                //DataTable ds1 = new DataTable();
                using (OracleCommand cmd = new OracleCommand(str, con))
                {

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        reader.FetchSize = reader.RowSize * 3000;
                        ds1.Load(reader); // Loads data from reader into DataTable
                    }
                    con.Close();
                }
                
            }
            catch (Exception ex)

            {
                throw ex;
            }
            return ds1;
        }
        #endregion
        public static string Encrypt(string clearText)
        {
            string EncryptionKey = "G@il";
            byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(clearBytes, 0, clearBytes.Length);
                        cs.Close();
                    }
                    clearText = Convert.ToBase64String(ms.ToArray());
                }
            }
            return clearText;
        }
        #region Function for String
        public string getIntoString(string str)
        {
            OpenConn();

            DataTable dt = new DataTable();
            string result = string.Empty;
            OracleDataAdapter adapter = new OracleDataAdapter();
            try
            {
                adapter.SelectCommand = new OracleCommand(str, con);
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    result = dt.Rows[0][0].ToString();
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {

            }
            return result;
        }
        #endregion
        #region GetNextID
        public int GetNextId(string tableName, string columnName)
        {
            OpenConn();
            return Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(" + columnName + "),0)+1 FROM " + tableName, con).ExecuteScalar());
        }
        public int GetMaxId(string tableName, string columnName)
        {
            OpenConn();
            return Convert.ToInt32(new OracleCommand("SELECT NVL(MAX(" + columnName + "),0) FROM " + tableName, con).ExecuteScalar());
        }
        #endregion

        #region created by sarthak on 10-09-2019 get userdata
        public DataTable getUserData(string str)
        {
            OpenConn();

            DataTable dt = new DataTable();
            //string result = string.Empty;
            OracleDataAdapter adapter = new OracleDataAdapter();
            try
            {
                adapter.SelectCommand = new OracleCommand(str, con);
                adapter.Fill(dt);
                //if (dt.Rows.Count > 0)
                //{
                //    result = dt.Rows[0][0].ToString();
                //}
            }
            catch (Exception ex)
            {

            }
            finally
            {

            }
            return dt;
        }
        #endregion

    }
    
}