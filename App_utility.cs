using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.OleDb;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Configuration;
using System.Security.Cryptography;
using System.IO;
using System.Text;
//using WebClass;

/// <summary>
/// Summary description for App_utility
/// </summary>
public class App_utility
{
  // static ConfigClass objCnfg = new ConfigClass();
   // static string cnctnStr = objCnfg.appUtilityDb();
    public App_utility()
	{
		
	}


    public static OracleConnection Connection;

    public static OracleConnection getConnection
    {
        get
        {
           // string cnctnStr = objCnfg.appUtilityDev();
            Connection = new OracleConnection(Decrypt(ConfigurationManager.ConnectionStrings["App_UtilityCon"].ConnectionString));
           // Connection = new OleDbConnection(cnctnStr);
            return Connection;
        }
    }


    public static OracleConnection getConnectionDisconnected
    {
        get
        {
            if (Connection == null || Connection.State != System.Data.ConnectionState.Open)
            {
                Connection = new OracleConnection(Decrypt(ConfigurationManager.ConnectionStrings["App_UtilityCon"].ConnectionString));
              //  Connection = new OleDbConnection(cnctnStr);
                Connection.Open();
            }
            return Connection;
        }
    }

    public static void closeConnection()
    {
        if (Connection != null || Connection.State == System.Data.ConnectionState.Open)
        {
            Connection = new OracleConnection(Decrypt(ConfigurationManager.ConnectionStrings["App_UtilityCon"].ConnectionString));
            // Connection = new OleDbConnection(cnctnStr);
            Connection.Close();
        }
    }

   
      

    public static int GetIntRecord(string query)
    {
        DataTable dt = new DataTable();
        int result = 0;

        OracleDataAdapter adapter = new OracleDataAdapter();
        try
        {
            adapter.SelectCommand = new OracleCommand(query, getConnection);
            adapter.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                result = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
        }
        catch (Exception ex)
        {
            
        }
        finally
        {
            closeConnection();
        }
        return result;
    }

    public static string GetStringRecord(string query)
    {
        DataTable dt = new DataTable();
        string result = string.Empty;
        OracleDataAdapter adapter = new OracleDataAdapter();
        try
        {
            adapter.SelectCommand = new OracleCommand(query, getConnection);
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
            closeConnection();
        }
        return result;
    }

   
  


    #region Function for ExecuteNonQuery
    public static int ExecuteNQuery(string str)
    {
        try
        {
            int i = 0;
            Connection.Open();

            OracleCommand cmd = new OracleCommand(str, getConnectionDisconnected);

            i = cmd.ExecuteNonQuery();

            Connection.Close();

            return i;

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    #endregion


    public static void apputility(string empid,string appId,string type)
    {
       
        int count = 0;
        string location = App_utility.GetStringRecord("select location from gailinter.erp_hr_dat where emp_no=round(" + empid + ")");
        if (type == "REP")
        {
            count = App_utility.GetIntRecord("select u_count from gailinter.wbs_app_utilization where app_id = '" + appId + "' and type = 'R' and location='" + location + "'");
            //operation for
            if (count > 0)
            {
                count++;
                string query = "update gailinter.wbs_app_utilization set u_count='" + count + "' , LAST_UPDATE_BY ='" + empid + "' ,LAST_UPDATE_ON=sysdate where app_id = '" + appId + "' and type = 'R' and location='" + location + "'";
                App_utility.ExecuteNQuery(query);
            }
            else
            {
                string query = "insert into gailinter.wbs_app_utilization values('" + appId + "','" + empid + "',sysdate,'1','R','" + location + "',sysdate)";
                App_utility.ExecuteNQuery(query);
            }

        }
        else
        {
            count = App_utility.GetIntRecord("select u_count from gailinter.wbs_app_utilization where app_id = '" + appId + "' and type = 'I' and location='" + location + "'");
            //operation for
            if (count > 0)
            {
                count++;
                string query = "update gailinter.wbs_app_utilization set u_count='" + count + "' , LAST_UPDATE_BY ='" + empid + "' , LAST_UPDATE_ON = sysdate where app_id = '" + appId + "' and type = 'I' and location='" + location + "'";
                int i= App_utility.ExecuteNQuery(query);
            }
            else
            {
                string query = "insert into gailinter.wbs_app_utilization values('" + appId + "','" + empid + "',sysdate,'1','I','" + location + "',sysdate)";
                int i =  App_utility.ExecuteNQuery(query);
            }
        }


    }


    public static string Decrypt(string cipherText)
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

}