using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BWS
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        BL bl = new BL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Session["Emp_id"])))
                {
                    DataTable dtemp = bl.getIntoDatatable("Select EMP_NAME,EMP_NO,EMP_NAME ||  ' - ( ' || DESIGNATION || ' )' as fullempname  From gailinter.ERP_HR_DAT Where round(EMP_NO)=round('" + Session["Emp_id"] + "" + "')");
                    if(dtemp.Rows.Count>0)
                    {
                        lblLoggedInUserName.Text = dtemp.Rows[0]["fullempname"] + "";
                    }
                }
                else
                {
                    Response.Redirect("Session_Expired.aspx");
                }
            }
        }
    }
}