<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin_component1.aspx.cs" Inherits="milestone3.Admin_component1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <h2>All customer profiles with active accounts:</h2>
        <br />
    <asp:Label ID="Customer_profiles" runat="server">
        </asp:Label>
        <br />
        <br />
        <h2>List of all physical stores along with their redeemed voucher’s ids and values:</h2>
        <br />
&nbsp;<asp:Label ID="physical_stores_vouchers" runat="server">
    </asp:Label>
        <br />
        <br />
        <h2>All resolved tickets:</h2>
        <br />
    <asp:Label ID="resolved_tickets" runat="server">
</asp:Label>
        <br />
        <br />
        <h2>Customers’ accounts along with their subscribed service plans:</h2>
        <br />
        <asp:Label ID="customer_subscribtion" runat="server">
</asp:Label>
        <br />
        <br />
        <br />
        <h3>Enter PlanID and Date to get Customers subsribed to the plan:</h3>
        <br />
        PlanID:<asp:TextBox ID="planid" runat="server"></asp:TextBox>
        <asp:Label ID="invalidmsg" runat="server" Text=""></asp:Label>
        <br />
        Date:<asp:TextBox ID="date" runat="server"></asp:TextBox>
        <br />
        <asp:Button ID="Button1" runat="server" Text="check customers" OnClick="Button1_Click" Width="170px" />
        <br />
        <br />
        <asp:Label ID="Button1_output" runat="server">
        </asp:Label>
        <br />
        <br />
        <h3>Enter customer&#39;s MobileNo and StartDate to check Plan Usage:</h3><br />
        MobileNo:<asp:TextBox ID="mobNo" runat="server"></asp:TextBox>
        <asp:Label ID="invalidmsg2" runat="server" Text=""></asp:Label>
        <br />
        StartDate:<asp:TextBox ID="startdate" runat="server"></asp:TextBox>
        <br />
        <asp:Button ID="Button2" runat="server" Text="check plan usage" Width="170px" OnClick="Button2_Click" />
        <br />
        <br />
        <asp:Label ID="Button2_output" runat="server">
        </asp:Label>
        <br />
        <br />
        <h3>Enter customer&#39;s MobileNo and a PlanID to remove this plan&#39;s benefits from the customer:</h3><br />
        MobileNo:<asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
        <asp:Label ID="invalidmsg3" runat="server" Text=""></asp:Label>
        <br />
        PlanID:<asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
        <br />
        <asp:Button ID="Button3" runat="server" Text="remove benefits" Width="170px" OnClick="Button3_Click1" />
        <br />
        <br />
        <asp:Button ID="Button4" runat="server" Text="View All Active Benefits" Width="170px" OnClick="Button4_Click" />
        <br />
        <asp:Label ID="invalidmsg4" runat="server" Text=""></asp:Label>
        <br />
        <asp:Label ID="Button4_output" runat="server">
        </asp:Label>
        <br />
        <br />
        <h3>Enter customer&#39;s MobileNo to view all SMS offers:</h3><br />
        MobileNo:<asp:TextBox ID="mobileNosms" runat="server"></asp:TextBox>
        <asp:Label ID="invalidmsg5" runat="server" Text=""></asp:Label>
        <br />
        <asp:Button ID="Button5" runat="server" OnClick="Button5_Click" Text="View SMS offers" Width="170px" />
        <br />
        <asp:Label ID="Button5_output" runat="server">
        </asp:Label>
        <br />
        <br />
        <br />
        <br />
        <br />
        <asp:Button ID="Button6" runat="server" Text="Admin Component 2" Width="250px" OnClick="Button6_Click" />
        <br />
        <asp:Button ID="Button7" runat="server" Text="LogIn Page" Width="250px" OnClick="Button7_Click" />
    </form>
</body>
</html>
