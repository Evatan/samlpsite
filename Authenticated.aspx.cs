using System;
using System.Configuration;
using Microsoft.IdentityModel.Claims;

public partial class Authenticated : System.Web.UI.Page
{
    /// <summary>
    /// Show detail of incoming SAML:Response. 
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Title = "Authenticated page";

        if ( User.Identity.IsAuthenticated )
        {
            AuthenticationType.Text = " <H3>Welcome " + User.Identity.Name + "</H3> AuthenticationType is " + User.Identity.AuthenticationType + ", " + DateTime.Now;
            Utilities.ListUserClaimSets( ClaimSetTable, User.Identity as ClaimsIdentity );
        }
        else
        {
            throw new InvalidOperationException("User is not authenticated.");
        }
    }

    protected void Logout_Click(object sender, EventArgs e)
    {
        Response.Redirect("Signout.aspx");
    }
}
