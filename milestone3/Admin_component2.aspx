<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin_component2.aspx.cs" Inherits="milestone3.Admin_component2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
     <form id="form1" runat="server">
         <h2> All wallets along with their customer names:</h2><br />
         <br />
     <asp:Label ID="Customer_wallet" runat="server">
     </asp:Label>
         <br />
         <h2>List of all E-shops along with their redeemed voucher’s ids and values:</h2><br />
    <asp:Label ID="shop_vouchers" runat="server">
</asp:Label>
         <br />
         <h2>All payments’ transaction details along with their initiated Accounts:</h2><br />
    <asp:Label ID="payment_transaction" runat="server">
</asp:Label>
         <br />
         <h2>Total number of cashback transactions per each wallet ID:</h2><br />
     <asp:Label ID="count_cashback" runat="server">
 </asp:Label>
         <br />

         <br />
         <h3>Number of accepted payment transactions initiated by the input account:</h3><br />
         Mobile number:<asp:TextBox ID="TextBox1" runat="server" AutoPostBack="True" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
         <br />
         Payment Count:
<asp:Label ID="lblPaymentCount" runat="server" Text=""></asp:Label><br />
         Total Points: <asp:Label ID="lblTotalPoints" runat="server" Text=""></asp:Label>
         <br />
         <br />
         <h3>amount of cashback returned:</h3><br />
         WalletID:<asp:TextBox ID="txtWalletIDForCashback" runat="server" />
         <br />
         PlanID:<asp:TextBox ID="txtPlanID" runat="server" />
<asp:Label ID="lblError" runat="server" Text="" ForeColor="Red"></asp:Label>

         <br />
<asp:Button ID="btnCheckCashback" runat="server" Text="Check Cashback" OnClick="btnCheckCashback_Click" />
         <br />
         <br />
<asp:Label ID="lblCashbackAmount" runat="server" />

         <br />
         <br />
         <h3>average of the sent transaction amounts:</h3><br />

         WalletID:<asp:TextBox ID="txtWalletIDForAverage" runat="server" />
         <br />
         StartDate:<asp:TextBox ID="txtStartDate" runat="server" />
         <br />
         EndDate:<asp:TextBox ID="txtEndDate" runat="server" />
         <br />
<asp:Button ID="btnCheckAverage" runat="server" Text="Check Average" OnClick="btnCheckAverage_Click" />
         <br />
<asp:Label ID="lblAverageTransfer" runat="server" />
<asp:Label ID="Label1" runat="server" ForeColor="Red" />

         <br />
         <br />
         <h3>check if MobileNo is connected to wallet OR Update Points for the mobile number:</h3><br />
         MobileNo:<asp:TextBox ID="txtMobileNumber" runat="server" Placeholder="Enter Mobile Number"></asp:TextBox>
         <br />
<asp:Button ID="btnCheckWallet" runat="server" Text="Check Wallet" OnClick="btnCheckWallet_Click" />
<asp:Label ID="lblCheckWalletResult" runat="server" ForeColor="Green"></asp:Label>

<asp:Button ID="btnUpdatePoints" runat="server" Text="Update Points" OnClick="btnUpdatePoints_Click" />
<asp:Label ID="lblUpdatePointsResult" runat="server" ForeColor="Green"></asp:Label>



         <br />
         <br />
         <br />
         <br />
         <asp:Button ID="Button1" runat="server" Text="Admin Component1" Width="250px" OnClick="Button1_Click" />
         <br />
         <asp:Button ID="Button2" runat="server" Text="LogIn Page" Width="250px" OnClick="Button2_Click" />



     </form>
</body>
</html>
