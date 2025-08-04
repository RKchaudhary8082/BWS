using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BWS
{
    public partial class Session_Expired : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "ScriptKey", "alert('Please re-login again!');window.location='https://gailcorintra.gail.co.in/index.asp'; ", true);
        }
    }
}