using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;

    public class clsExceptionLog
    {
        #region "Handling Exceptions"


        public static  string  IP { get; set; }
        public static string Login_ID { get; set; }

        public static void WriteToErrorLog(string msg, string stkTrace, string title)
        {
            
                string sLogFormat = DateTime.Now.ToShortDateString().ToString() + " " + DateTime.Now.ToLongTimeString().ToString();
                //
                string sYear = DateTime.Now.Year.ToString();
                string sMonth = DateTime.Now.Month.ToString();
                string sDay = DateTime.Now.Day.ToString();
                string sErrorDate = sDay + "-" + sMonth + "-" + sYear;


                string strPath = HttpContext.Current.Server.MapPath("~/ErrorLogs/");

                if (!System.IO.Directory.Exists(strPath))
                {
                    System.IO.Directory.CreateDirectory(strPath);
                }

                strPath = strPath + sErrorDate + ".html";
                if (!System.IO.File.Exists(strPath))
                {
                    System.IO.File.Create(strPath).Dispose();
                }

                //log it
                FileStream fs1 = new FileStream(strPath, FileMode.Append, FileAccess.Write);
                StreamWriter s1 = new StreamWriter(fs1);
                s1.WriteLine("Title: <b>" + title + "</b><br/>");
                s1.WriteLine("Message: " + msg + "<br/>");
                s1.WriteLine("StackTrace: <i>" + stkTrace + "</i><br/>");
                s1.WriteLine("Date/Time: " + sLogFormat);
                s1.WriteLine("<hr/>");
                s1.Close();
                fs1.Close();


                //SqlParameter[] par = {
                //                     new SqlParameter("@Action","Insert_ErrorLog"), 
                //                     new SqlParameter("@IP",IP), 
                //                     new SqlParameter("@Login_ID",Login_ID),       
                //                     new SqlParameter("@Title",title), 
                //                     new SqlParameter("@Msg",msg), 
                //                     new SqlParameter("@Trace",stkTrace), 
                //                 };
                //clsGlobal.ExecuteDataset(StoredProcedures.Procedure.USPErrorLog, par);
            }
       
   
        #endregion

       
       
    }

