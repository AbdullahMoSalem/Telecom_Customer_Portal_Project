<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Customer_component3.aspx.cs" Inherits="milestone3.Customer_component3" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <title>Service Plans</title>
</head>
<body>
    <form id="form1" runat="server">
        <h2>View Service Plans</h2>

        <div>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
			<label for="TextBoxAccountNumber">&nbsp;</label><asp:Button ID="ButtonViewShops" runat="server" Text="View Shops" OnClick="ButtonViewShops_Click" />
        </div>

        <br />

        <div>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="ButtonShowPlans" runat="server" Text="Show Plans" OnClick="ButtonShowPlans_Click" />
        </div>

        <br />

        <br />

        <h2>Renew Subscription</h2>
 <div>
    <label for="TextBoxPlanID">Plan ID: </label>
    <asp:TextBox ID="TextBoxPlanID" runat="server" placeholder="Enter Plan ID (e.g., 1, 2)" />
	 <label for="TextBoxMobileNumber">
&nbsp;</label></div>

<div>
    <label for="TextBoxAmount">Amount: </label>
    <asp:TextBox ID="TextBoxAmount" runat="server" placeholder="Enter Amount (e.g., 100.0)" />
</div>

<div>
    <label for="DropDownListPaymentMethod">Payment Method: </label>
    <asp:DropDownList ID="DropDownListPaymentMethod" runat="server">
        <asp:ListItem Text="credit" Value="credit" Selected="True" />
        <asp:ListItem Text="cash" Value="cash" />
    </asp:DropDownList>
</div>

<div>
    <asp:Button ID="ButtonRenewSubscription" runat="server" Text="Renew Subscription" OnClick="ButtonRenewSubscription_Click" />
</div>

<br />

        <h2>Cashback</h2>
        <div>
            Payment ID<label for="TextBoxCashbackMobileNumber">: </label>
            <asp:TextBox ID="TextBoxPaymentID" runat="server" />
        </div>

        <div>
            <label for="TextBoxBenefitID">Benefit ID: </label>
            <asp:TextBox ID="TextBoxBenefitID" runat="server" />
        </div>

        <div>
            <asp:Button ID="ButtonCashback" runat="server" Text="Claim Cashback" OnClick="ButtonCashback_Click" />
        </div>

        <br />

        <h2>Recharge</h2>
        <div>
            <label for="TextBoxRechargeMobile">Mobile Number: </label>
            <asp:TextBox ID="TextBoxRechargeMobile" runat="server" />
        </div>

        <div>
            <label for="TextBoxRechargeAmount">Amount: </label>
            <asp:TextBox ID="TextBoxRechargeAmount" runat="server" />
        </div>

        <div>
            <asp:Button ID="ButtonRecharge" runat="server" Text="Recharge" OnClick="ButtonRecharge_Click" />
        </div>

        <br />

        <h2>Voucher Redemption</h2>
        <div>
            <label for="TextBoxVoucherID">Voucher ID: </label>
            <asp:TextBox ID="TextBoxVoucherID" runat="server" />
        </div>

        <div>
            &nbsp;
            <asp:Button ID="ButtonRedeemVoucher" runat="server" Text="Redeem Voucher" OnClick="ButtonRedeemVoucher_Click" />
        </div>

        <br />
         <div>
         <asp:GridView ID="GridView1" runat="server" BackColor="White" BorderColor="#CC9966" BorderStyle="None" BorderWidth="1px" CellPadding="4">
                <FooterStyle BackColor="#FFFFCC" ForeColor="#330099" />
                <HeaderStyle BackColor="#990000" Font-Bold="True" ForeColor="#FFFFCC" />
                <PagerStyle BackColor="#FFFFCC" ForeColor="#330099" HorizontalAlign="Center" />
                <RowStyle BackColor="White" ForeColor="#330099" />
                <SelectedRowStyle BackColor="#FFCC66" Font-Bold="True" ForeColor="#663399" />
                <SortedAscendingCellStyle BackColor="#FEFCEB" />
                <SortedAscendingHeaderStyle BackColor="#AF0101" />
                <SortedDescendingCellStyle BackColor="#F6F0C0" />
                <SortedDescendingHeaderStyle BackColor="#7E0000" />
            </asp:GridView>
        </div>
        <asp:Label ID="lblResult" runat="server" ForeColor="Red"></asp:Label>



        <br />
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" Text="Customer component1" Width="200px" OnClick="Button1_Click" />
        <br />
        <asp:Button ID="Button2" runat="server" Text="Customer component2" Width="200px" OnClick="Button2_Click"/>
        <br />
        <asp:Button ID="Button3" runat="server" Text="logout" Width="200px" OnClick="Button3_Click"/>
        <br />
        <br />



    </form>
</body>
</html>