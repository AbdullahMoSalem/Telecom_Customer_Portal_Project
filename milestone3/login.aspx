<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="milestone3.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        Please Login<br />
        <br />
        MobileNumber:<br />
        <asp:TextBox ID="username" runat="server"></asp:TextBox>
        <br />
        Password:<br />
        <asp:TextBox ID="password" runat="server"></asp:TextBox>
        <br />
        <br />
        <asp:Button ID="signin" runat="server" OnClick="Login" Text="log in" Width="63px" />
        <br />
        </div>
    </form>
</body>
</html>
