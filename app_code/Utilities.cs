using System.Web.UI.WebControls;
using Microsoft.IdentityModel.Claims;

/// <summary>
/// Summary description for Utilities
/// </summary>
public static class Utilities
{
    public static void ListUserClaimSets(Table claimSetTable, ClaimsIdentity identity)
    {
        if ( null != identity )
        {
            foreach ( Claim claim in identity.Claims )
            {
                AddClaimRow( claim, claimSetTable );
            }
        }
    }

    /// <summary>
    /// Adds the relevant details of a claim as a row in the table passed in.
    /// </summary>
    /// <param name="claim">The claim to be described</param>
    /// <param name="table">The table to add a row to</param>
    static void AddClaimRow(Claim claim, Table table)
    {
        TableCell tc1 = new TableCell();
        tc1.Text = claim.ClaimType;
        TableCell tc2 = new TableCell();
        tc2.Text = claim.Value;
        TableCell tc3 = new TableCell();
        tc3.Text = claim.ValueType;
        TableRow tr = new TableRow();
        tr.Controls.Add( tc1 );
        tr.Controls.Add( tc2 );
        tr.Controls.Add( tc3 );
        table.Controls.Add( tr );
    }
}
