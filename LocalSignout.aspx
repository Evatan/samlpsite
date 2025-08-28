<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LocalSignout.aspx.cs" Inherits="LocalSignout" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:button id="login" text="login" onclick="Login_Click" runat="server"/></asp:button>
    </div>
    </form>
    <asp:Label ID="result" runat="server"></asp:Label>
    <div id="DivSignedOut">
</body>
</html>
