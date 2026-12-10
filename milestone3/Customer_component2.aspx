<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="customer_component2.aspx.cs" Inherits="WebApplication2.customer_component2" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>Customer Component 2</title>
</head>
<body>
    <form id="form1" runat="server">
        
        <h1>Customer Component 2</h1>

        <h3>1. View All Active Benefits</h3>
        <asp:Button Text="Show Active Benefits" runat="server" OnClick="ViewActiveBenefits" />

        <h3>2. View Unresolved Tickets</h3>
        <asp:Label Text="National ID:" AssociatedControlID="nationalID" runat="server" />
        <asp:TextBox ID="nationalID" runat="server" />
        <asp:Button Text="Check Unresolved Tickets" runat="server" OnClick="ViewUnresolvedTickets" />

        <h3>3. View Highest Voucher</h3>
        <asp:Label Text="Mobile No:" AssociatedControlID="accountID" runat="server" />
        <asp:TextBox ID="accountID" runat="server" />
        <asp:Button Text="Get Highest Voucher" runat="server" OnClick="ViewHighestVoucher" />

        <h3>4. View Remaining Account</h3>
        <asp:Label Text="Mobile No:" AssociatedControlID="Text1" runat="server" />
        <asp:TextBox ID="Text1" runat="server" />
        <br />
        <asp:Label Text="Plan Name:" AssociatedControlID="planname" runat="server" />
        <asp:TextBox ID="planname" runat="server" />
        <asp:Button Text="Get Remaining Account" runat="server" OnClick="ViewRemainingAccount" />

        <h3>5. View Extra Amount</h3>
        <asp:Label Text="Mobile No:" AssociatedControlID="accountIDExtra" runat="server" />
        <asp:TextBox ID="accountIDExtra" runat="server" />
        <br />
        <asp:Label Text="Plan Name:" AssociatedControlID="Text2" runat="server" />
        <asp:TextBox ID="Text2" runat="server" />
        <asp:Button Text="Get Extra Amount" runat="server" OnClick="ViewExtraAmount" />

        <h3>6. View Top 10 Successful Payments</h3>
        <asp:Label Text="Mobile No:" AssociatedControlID="accountIDTop10" runat="server" />
        <asp:TextBox ID="accountIDTop10" runat="server" />
        <asp:Button Text="Get Top 10 Payments" runat="server" OnClick="ViewTop10Payments" />

        <div id="result" runat="server" style="margin-top: 20px;">
            <asp:GridView ID="resultGridView" runat="server"></asp:GridView>
        </div>

        <br />
        <br />

        <asp:Button Text="customer component1" runat="server" OnClick="customer1" />
        <br />
        <asp:Button Text="customer component3" runat="server" OnClick="customer3" />
        <br />
        <asp:Button ID="Button1" runat="server" Text="logout" OnClick="Button1_Click" />
    </form>
</body>
</html>