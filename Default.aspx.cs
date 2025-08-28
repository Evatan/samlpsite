using System;
using System.Configuration;
using System.Web;
using Microsoft.Test.Product.ADSTS.Passive.Web;

public partial class _Default : System.Web.UI.Page 
{
    /// <summary>
    /// Entry point for ASPNET.
    /// It behaves two ways:
    ///     1. If the incoming request is POST with SamlResponse or URI contains SamlResponse in quesy parameter it will redirect to authenticated.aspx
    ///        which is supposed to print all information about user
    ///     2. Else it will pick up settings from web.config and then generate SAML:AuthnRequest to identity provider.
    /// </summary>
    protected void Page_Load(object sender, EventArgs e)
    {
        this.Title = "Default";
        SamlpPassiveModule module = new SamlpPassiveModule();
        string signoutStatus = String.Empty;

        try
        {
            if (module.TryProcessLogoutRequest())
            {
                // If we are here means something failed with signout
                throw new ApplicationException("Signout request failed");
            }
            else if (module.TryProcessLogoutResponse(out signoutStatus))
            {
                // Signed out. Say hello.
                // To simplify test - make the message the same as product does so 
                // no need to special case automation
                Response.Write("You are not signed in. Status of response ");
                Response.Write(@"<span id=""LogoutStatus"">");
                Response.Write( signoutStatus );
                Response.Write(@"</span><br/>");
                
                Response.Write(@"<p>Following lines are used by UI automation</p><br/>");
                Response.Write(@"<span id=""ctl00_STSLabel"">" + ConfigurationManager.AppSettings ["rpIssuerUri"] + @"</span>" + "<br/>");
                Response.Write(@"<div id=""DivSignedOut"">" + @"<br/>");

            }
            else if (module.TrySignIn())
            {
                Response.Redirect("Authenticated.aspx");
            }
            else
            {
                module.RedirectToIdentityProviderWithAuthRequest();
            }
        }
        catch (ReceivedErrorResponseException exception)
        {
            // TODO consider redirecting to error.aspx for test to easiser validate errors
            Response.Write(exception.DebugHtml);
        }
    }
}
