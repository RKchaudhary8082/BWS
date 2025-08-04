using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

namespace BWS
{
    /// <summary>
    /// Summary description for Handler1
    /// </summary>
    public class Handler1 : IHttpHandler
    {
        BL bl = new BL();
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            string plantcodeid = context.Request["categoryId"];

            if (!string.IsNullOrEmpty(plantcodeid))
            {
                try
                {
                    var subCategories = new List<ListItem>();

                    string query = @"
            SELECT 
                PO_NUMBER,  
                PO_NUMBER || ' [' || PO_DESCRIPTION || ']' AS fullponame 
            FROM sap_po_master 
            WHERE plant_code = '" + plantcodeid + @"' 
            ORDER BY PO_NUMBER";

                    // ⚠️ You should use parameterized queries to prevent SQL injection
                    DataTable dt = bl.getIntoDatatable(query);

                    foreach (DataRow row in dt.Rows)
                    {
                        subCategories.Add(new ListItem(row["fullponame"].ToString(), row["PO_NUMBER"].ToString()));
                    }

                    var serializer = new JavaScriptSerializer();
                    serializer.MaxJsonLength = Int32.MaxValue;
                    context.Response.Write(serializer.Serialize(subCategories));
                    return; // Early return so only one JSON output is sent
                }
                catch(Exception ex)
                {

                }
               
            }

            List<Category> categories = new List<Category>();
            List<Currencttype> currencyTypes = new List<Currencttype>();
            List<employeedata> employees = new List<employeedata>();

            // Fetch plant codes
            DataTable dtPlant = bl.getIntoDatatable(@"
            SELECT PLANT_CODE, PLANT_NAME, PLANT_CODE || ' ' || '[' || PLANT_NAME || ']' AS fullplantname 
            FROM sap_plant_master 
            ORDER BY PLANT_CODE");

            foreach (DataRow row in dtPlant.Rows)
            {
                categories.Add(new Category
                {
                    PLANT_CODE = row["PLANT_CODE"].ToString(),
                    fullplantname = row["fullplantname"].ToString()
                });
            }

            // Fetch currency types
            DataTable dtCurrency = bl.getIntoDatatable("SELECT CURRENCYCODE FROM SAP_CURRENCIES_TYPE");

            foreach (DataRow row in dtCurrency.Rows)
            {
                currencyTypes.Add(new Currencttype
                {
                    CURRENCYCODE = row["CURRENCYCODE"].ToString()
                });
            }

            // Fetch employee details
            DataTable dtEmployee = bl.getIntoDatatable(@"
            SELECT 
                EMP_NO,
                EMP_NAME,
                EMP_NAME || ' - ' || EMP_NO || ' - ( ' || DESIGNATION || ' ) - ( ' || DEPARTMENT || ' ) - ( ' || LOCATION || ' )' AS fullempname  
            FROM gailinter.ERP_HR_DAT 
            ORDER BY EMP_NAME ASC");

            foreach (DataRow row in dtEmployee.Rows)
            {
                employees.Add(new employeedata
                {
                    EMP_NO = row["EMP_NO"].ToString(),
                    fullempname = row["fullempname"].ToString()
                });
            }

            // Build the response object
            var responseObj = new
            {
                Categories = categories,
                CurrencyTypes = currencyTypes,
                Employees = employees
            };

            string json = new JavaScriptSerializer().Serialize(responseObj);
            context.Response.Write(json);

        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
    public class ListItem
    {
        public string Text { get; set; }
        public string Value { get; set; }

        public ListItem(string text, string value)
        {
            Text = text;
            Value = value;
        }
    }
    public class Category
    {
        public string PLANT_CODE { get; set; }
        public string fullplantname { get; set; }
    }
    public class employeedata
    {
        public string EMP_NO { get; set; }
        public string fullempname { get; set; }
    }

    public class Currencttype
    {
        public string CURRENCYCODE { get; set; }
        
    }
}