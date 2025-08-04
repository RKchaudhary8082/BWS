using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BWS
{
    public partial class intergtmPpxIHBhaFoHl : System.Web.UI.Page
    {
        BL bl = new BL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if ((Request.QueryString["emp_id"] + "" != null) && (Request.QueryString["emp_id"] + "" != ""))
                {

                    string descript_string = Request.QueryString["emp_id"] + "";
                    string emp_id = Request.QueryString["emp_id"] + "";
                    //Session["empId"] = emp_id;
                    //if (descript_string.Length >= 20)
                    //{
                    //    descript_string = descript_string.Substring(9);
                    //    descript_string = descript_string.Substring(0, descript_string.Length - 7);
                    //    emp_id = Base64Decode(descript_string);
                    //    Session["empId"] = emp_id;

                    //}
                    //else
                    //{
                    //    Response.Redirect("Session_Expired.aspx");
                    //}



                    string s = emp_id;
                    if (Convert.ToString(s).Length == 3)
                        s = "00000" + Convert.ToString(s);
                    else if (Convert.ToString(s).Length == 4)
                        s = "0000" + Convert.ToString(s);
                    else if (Convert.ToString(s).Length == 5)
                        s = "000" + Convert.ToString(s);

                    else if (Convert.ToString(s).Length == 6)
                        s = "00" + Convert.ToString(s);

                    else if (Convert.ToString(s).Length == 7)
                        s = "0" + Convert.ToString(s);
                    else if (Convert.ToString(s).Length == 8)
                        s = Convert.ToString(s);


                    Session["Emp_id"] = s.ToString();

                    //Session["Role"] = "Admin";

                   
                        Response.Redirect("Home.aspx", false);
                    

                    

                }
                else
                {
                    Response.Redirect("Session_Expired.aspx");
                }
            }
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
    }
}