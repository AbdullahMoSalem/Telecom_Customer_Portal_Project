<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Customer_component1.aspx.cs" Inherits="milestone3.customer_component1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Customer Information</title>
    <style>
        table {
            width: 100%;
            border-collapse: collapse;
            margin: 20px 0;
        }

        th, td {
            border: 1px solid #ddd;
            padding: 8px;
            text-align: left;
        }

        th {
            background-color: #f2f2f2;
            font-weight: bold;
        }

        caption {
            font-size: 1.5em;
            margin: 10px 0;
        }

        .error {
            color: red;
            font-weight: bold;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>Enter Input Parameters</h2>
        <label for="planName">Plan Name:</label>
        <asp:TextBox ID="txtPlanName" runat="server"></asp:TextBox><br /><br />

        <label for="startDate">Start Date (YYYY-MM-DD):</label>
        <asp:TextBox ID="txtStartDate" runat="server"></asp:TextBox><br /><br />

        <label for="endDate">End Date (YYYY-MM-DD):</label>
        <asp:TextBox ID="txtEndDate" runat="server"></asp:TextBox><br /><br />

        <label for="mobileNum">Mobile Number:</label>
        <asp:TextBox ID="txtMobileNum" runat="server"></asp:TextBox><br /><br />

        <label for="customerId">Customer ID:</label>
        <asp:TextBox ID="txtCustomerId" runat="server"></asp:TextBox><br /><br />

        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />

        <asp:Label ID="lblError" runat="server" CssClass="error" Visible="false"></asp:Label>

        
        <table>
            <caption>Service Plans</caption>
            <thead>
                <tr>
                    <th>Plan ID</th>
                    <th>Name</th>
                    <th>Price</th>
                    <th>SMS Offered</th>
                    <th>Minutes Offered</th>
                    <th>Data Offered</th>
                    <th>Description</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="sp" runat="server"></asp:Literal>
            </tbody>
        </table>

        <table>
            <caption>Consumption Details</caption>
            <thead>
                <tr>
                    <th>Data Consumption</th>
                    <th>Minutes Used</th>
                    <th>SMS Sent</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="co" runat="server"></asp:Literal>
            </tbody>
        </table>

        <table>
            <caption>Unsubscribed Plans</caption>
            <thead>
                <tr>
                    <th>Plan ID</th>
                    <th>Name</th>
                    <th>Price</th>
                    <th>SMS Offered</th>
                    <th>Minutes Offered</th>
                    <th>Data Offered</th>
                    <th>Description</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="op" runat="server"></asp:Literal>
            </tbody>
        </table>

        <table>
            <caption>Active Plan Usage (Current Month)</caption>
            <thead>
                <tr>
                    <th>Data Consumption</th>
                    <th>Minutes Used</th>
                    <th>SMS Sent</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="ap" runat="server"></asp:Literal>
            </tbody>
        </table>

        <table>
            <caption>Cashback Transactions</caption>
            <thead>
                <tr>
                    <th>Cashback ID</th>
                    <th>Benefit ID</th>
                    <th>Wallet ID</th>
                    <th>Amount</th>
                    <th>Credit Date</th>
                </tr>
            </thead>
            <tbody>
                <asp:Literal ID="ct" runat="server"></asp:Literal>
            </tbody>
        </table>
        <br />
        <br />
        <br />
        <asp:Button ID="Button1" runat="server" Text="Customer Component 2" Width="250px" OnClick="Button1_Click" />
        <br />
        <asp:Button ID="Button3" runat="server" Text="Customer Component 3" Width="250px" OnClick="Button3_Click" />
        <br />
        <asp:Button ID="Button2" runat="server" Text="LogIn Page" Width="250px" OnClick="Button2_Click" />
    </form>
</body>
</html>