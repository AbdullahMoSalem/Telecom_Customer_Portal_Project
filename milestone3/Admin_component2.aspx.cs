using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace milestone3
{
    public partial class Admin_component2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand("select [walletID],[current_balance],[currency],[last_modified_date],[nationalID],[mobileNo],[first_name],[last_name] from dbo.CustomerWallet");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Connection = conn;

            string temp = "";

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                temp += "walletID: " + reader["walletID"].ToString() + "<br/>";
                temp += "current_balance: " + reader["current_balance"].ToString() + "<br/>";
                temp += "currency: " + reader["currency"].ToString() + "<br/>";
                temp += "last_modified_date: " + reader["last_modified_date"].ToString() + "<br/>";
                temp += "nationalID: " + reader["nationalID"].ToString() + "<br/>";
                temp += "mobileNo: " + reader["mobileNo"].ToString() + "<br/>";
                temp += "first_name: " + reader["first_name"].ToString() + "<br/>";
                temp += "last_name: " + reader["last_name"].ToString() + "<br/>";
                temp += "<br/>";
            }

            reader.Close();


            SqlCommand cmd2 = new SqlCommand("select [shopID],[URL],[rating],[voucherID],[value] from dbo.E_shopVouchers");
            cmd2.CommandType = System.Data.CommandType.Text;
            cmd2.Connection = conn;

            string temp2 = "";
            SqlDataReader reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                temp2 += "<br/>";
                temp2 += "shopID :" + reader2["shopID"].ToString() + "<br/>";
                temp2 += "URL: " + reader2["URL"].ToString() + "<br/>";
                temp2 += "rating: " + reader2["rating"].ToString() + "<br/>";
                temp2 += "voucherID: " + reader2["voucherID"].ToString() + "<br/>";
                temp2 += "value: " + reader2["value"].ToString() + "<br/>";
                temp2 += "<br/>";
            }

            reader2.Close();


            SqlCommand cmd3 = new SqlCommand("select [paymentID],[amount],[date_of_payment],[payment_method],[status],[mobileNo] from dbo.AccountPayments");
            cmd3.CommandType = System.Data.CommandType.Text;
            cmd3.Connection = conn;

            string temp3 = "";
            temp3 += "<br/>";
            SqlDataReader reader3 = cmd3.ExecuteReader();
            while (reader3.Read())
            {
                temp3 += "<br/>";
                temp3 += "paymentID: " + reader3["paymentID"].ToString() + "<br/>";
                temp3 += "amount: " + reader3["amount"].ToString() + "<br/>";
                temp3 += "date_of_payment: " + reader3["date_of_payment"].ToString() + "<br/>";
                temp3 += "payment_method: " + reader3["payment_method"].ToString() + "<br/>";
                temp3 += "status: " + reader3["status"].ToString() + "<br/>";
                temp3 += "mobileNo: " + reader3["mobileNo"].ToString() + "<br/>";
                temp3 += "<br/>";

            }
            reader3.Close();


            SqlCommand cmd4 = new SqlCommand("select [walletID],[count of transactions] from dbo.Num_of_cashback");
            cmd4.CommandType = System.Data.CommandType.Text;
            cmd4.Connection = conn;

            string temp4 = "";
            temp4 += "<br/>";
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                temp4 += "<br/>";
                temp4 += "walletID: " + reader4["walletID"].ToString()+ "<br/>";
                temp4 += "count of transactions: " + reader4["count of transactions"].ToString() + "<br/>";
                temp4 += "<br/>";

            }
            reader4.Close();





            conn.Close();

            Customer_wallet.Text = temp;
            shop_vouchers.Text = temp2;
            payment_transaction.Text = temp3;
            count_cashback.Text = temp4;
        }


        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            
            string mobileNo = TextBox1.Text;

            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
               
                conn.Open();

                string query = "EXEC Account_Payment_Points @mobile_num";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@mobile_num", mobileNo));

                SqlDataReader reader = cmd.ExecuteReader();

                int paymentCount = 0;
                int totalPoints = 0;

                if (reader.Read())
                {
                    paymentCount = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                    totalPoints = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                }

                reader.Close();

                if (paymentCount == 0)
                {
                    lblPaymentCount.Text = "No successful payments were made during the last year.";
                    lblTotalPoints.Text = "Total Points Earned: 0";
                }
                else
                {
                    lblPaymentCount.Text = $"Number of Successful Payments: {paymentCount}";
                    lblTotalPoints.Text = $"Total Points Earned: {totalPoints}";
                }
            }
            catch (Exception ex)
            {
                lblError.Text = $"An error occurred: {ex.Message}";
            }
            finally
            {
                conn.Close();
            }

        }
        protected void btnCheckCashback_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtWalletIDForCashback.Text.Trim(), out int walletID))
            {
                lblError.Text = "Invalid Wallet ID for Cashback. Please enter a valid numeric value.";
                return;
            }

            if (!int.TryParse(txtPlanID.Text.Trim(), out int planID))
            {
                lblError.Text = "Invalid Plan ID. Please enter a valid numeric value.";
                return;
            }

            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                conn.Open();
                string query = "SELECT dbo.Wallet_Cashback_Amount(@walletID, @planID)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@walletID", walletID));
                cmd.Parameters.Add(new SqlParameter("@planID", planID));

                object result = cmd.ExecuteScalar();
                lblCashbackAmount.Text = result != null && result != DBNull.Value
                    ? $"Cashback Amount: {result} units"
                    : "No cashback amount found for the given Wallet ID and Plan ID.";
            }
            catch (Exception ex)
            {
                lblError.Text = $"An error occurred: {ex.Message}";
            }
            finally
            {
                conn.Close();
            }
        }

        protected void btnCheckAverage_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtWalletIDForAverage.Text.Trim(), out int walletID))
            {
                lblError.Text = "Invalid Wallet ID for Average. Please enter a valid numeric value.";
                return;
            }

            if (!DateTime.TryParse(txtStartDate.Text.Trim(), out DateTime startDate) ||
                !DateTime.TryParse(txtEndDate.Text.Trim(), out DateTime endDate))
            {
                lblError.Text = "Invalid Start or End Date. Please enter dates in yyyy-MM-dd format.";
                return;
            }

            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                conn.Open();
                string query = "SELECT dbo.Wallet_Transfer_Amount(@walletID, @start_date, @end_date)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@walletID", walletID));
                cmd.Parameters.Add(new SqlParameter("@start_date", startDate));
                cmd.Parameters.Add(new SqlParameter("@end_date", endDate));

                object result = cmd.ExecuteScalar();
                lblAverageTransfer.Text = result != null && result != DBNull.Value
                    ? $"Average Transfer Amount: {result} units"
                    : "No transactions found for the given Wallet ID and date range.";
            }
            catch (Exception ex)
            {
                lblError.Text = $"An error occurred: {ex.Message}";
            }
            finally
            {
                conn.Close();
            }
        }
        protected void btnCheckWallet_Click(object sender, EventArgs e)
        {
            string mobileNumber = txtMobileNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(mobileNumber) || mobileNumber.Length != 11)
            {
                lblCheckWalletResult.Text = "Invalid mobile number. Please enter an 11-digit number."; // Use a separate label for this
                return;
            }

            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                conn.Open();
                string query = "SELECT dbo.Wallet_MobileNo(@mobile_num)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@mobile_num", mobileNumber));

                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value && Convert.ToBoolean(result))
                {
                    lblCheckWalletResult.Text = "The mobile number is linked to a wallet.";
                }
                else
                {
                    lblCheckWalletResult.Text = "The mobile number is not linked to any wallet.";
                }
            }
            catch (Exception ex)
            {
                lblCheckWalletResult.Text = $"An error occurred: {ex.Message}";
            }
            finally
            {
                conn.Close();
            }
        }

        protected void btnUpdatePoints_Click(object sender, EventArgs e)
        {
            // Validate and parse the input mobile number
            string mobileNumber = txtMobileNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(mobileNumber) || mobileNumber.Length != 11)
            {
                lblUpdatePointsResult.Text = "Invalid mobile number. Please enter a valid 11-digit mobile number."; // Use a different label for this
                return;
            }

            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "EXEC dbo.Total_Points_Account @mobile_num";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@mobile_num", mobileNumber));

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    lblUpdatePointsResult.Text = "The total points for the mobile number have been updated successfully.";
                }
                else
                {
                    lblUpdatePointsResult.Text = "No points were found or updated for the given mobile number.";
                }
            }
            catch (Exception ex)
            {
                lblUpdatePointsResult.Text = $"An error occurred: {ex.Message}";
            }
            finally
            {
                conn.Close();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("admin_component1.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}
