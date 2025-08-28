using System;
using System.Configuration;
using Microsoft.Test.Product.ADSTS.Passive.Web;

public partial class LocalSignout : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        (new SamlpPassiveModule()).LocalLogout();
        result.Text = "Logout succeed, suggest to close all browser tabs";
    }
    protected void Login_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default.aspx");
    }
}
