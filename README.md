# Telecom Customer Portal

A web portal for a mobile telecom provider, built with ASP.NET Web Forms (C#) on top of a SQL Server database. Customers log in with their mobile number to manage their account; administrators get dashboards over customers, plans, payments and support tickets.

> Built as a university databases course project at the German University in Cairo.

## Features

**Customers**
- Log in with mobile number and password, validated by a SQL function (`AccountLoginValidation`)
- View active benefits, unresolved support tickets and the highest-value voucher
- Check remaining and extra plan usage, and the top 10 payments on the account
- Browse service plans and partner shops (physical stores and e-shops with vouchers)
- Renew a subscription, recharge the balance (cash or credit), claim wallet cashback and redeem voucher points

**Administrators**
- View all customer accounts, subscriptions per plan and plan usage
- View and remove benefits, and see SMS offers
- See resolved tickets, customer wallets, account payments and cashback counts
- Check average transaction values and update customer points

## How it works

- Each page is an ASP.NET Web Forms page (`.aspx`) with C# code-behind (`.aspx.cs`).
- Business logic lives in the database: transactions such as payments, cashback and voucher redemption are SQL Server **stored procedures** (`Initiate_plan_payment`, `Payment_wallet_cashback`, `Redeem_voucher_points`, …), and the admin dashboards read from **views** (`allCustomerAccounts`, `CustomerWallet`, `AccountPayments`, `allResolvedTickets`, …).
- All user input is passed to SQL through **parameterised queries** (`SqlParameter`), which protects against SQL injection.

```
milestone3/
├── login.aspx                 Login page
├── Customer_component1-3.aspx Customer pages
├── Admin_component1-2.aspx    Admin dashboards
├── Web.config                 Connection string
database/
└── schema.sql                 Tables, views, functions and procedures   ← add this
```

## Running it

Requirements: Windows, Visual Studio with the ASP.NET workload, .NET Framework 4.8, and SQL Server (LocalDB is enough).

1. Create the database by running `database/schema.sql` in SQL Server Management Studio or Visual Studio. It creates a database named `Milestone2DB_24`.
2. Open `milestone3.sln` in Visual Studio.
3. Check the connection string in `Web.config`. The default points to LocalDB:
   ```
   server=(localdb)\MSSQLLocalDB; Initial Catalog=Milestone2DB_24; Integrated Security=True
   ```
4. Press **F5**. The site opens on `login.aspx`.

**Demo admin login:** username `Admin`, password `123` (built into the course project; no real data).

## Tech

C# · ASP.NET Web Forms · SQL Server · T-SQL (stored procedures, views, functions) · ADO.NET
