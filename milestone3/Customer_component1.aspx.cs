using System;
using System.Data.SqlClient;
using System.Text;
using System.Web.Configuration;

namespace milestone3
{
    public partial class customer_component1 : System.Web.UI.Page
    {
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            lblError.Visible = false;
            lblError.Text = "";


            string planName = txtPlanName.Text.Trim();
            string startDate = txtStartDate.Text.Trim();
            string endDate = txtEndDate.Text.Trim();
            string mobileNum = txtMobileNum.Text.Trim();
            string customerId = txtCustomerId.Text.Trim();

            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();


                    sp.Text = ValidateAndGenerateRows("SELECT planId, name, price, SMS_offered, minutes_offered, data_offered, description FROM dbo.allServicePlans", conn);


                    co.Text = ValidateAndGenerateRows($"SELECT data_consumption, minutes_used, SMS_sent FROM dbo.Consumption('{planName}', '{startDate}', '{endDate}')", conn);


                    op.Text = ValidateAndGenerateRows($"EXEC Unsubscribed_Plans @mobile_num = '{mobileNum}'", conn);


                    ap.Text = ValidateAndGenerateRows($"SELECT data_consumption, minutes_used, SMS_sent FROM dbo.Usage_Plan_CurrentMonth('{mobileNum}')", conn);


                    ct.Text = ValidateAndGenerateRows($"SELECT cashbackID, benefitID, walletID, amount, credit_date FROM dbo.Cashback_Wallet_Customer('{customerId}')", conn);
                }
            }
            catch (Exception ex)
            {
                lblError.Visible = true;
                lblError.Text = "An error occurred: " + ex.Message;
            }
        }

        private string ValidateAndGenerateRows(string query, SqlConnection conn)
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        lblError.Visible = true;
                        lblError.Text = "No data found for the provided input.";
                        return string.Empty;
                    }

                    StringBuilder rows = new StringBuilder();

                    while (reader.Read())
                    {
                        rows.Append("<tr>");
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            rows.AppendFormat("<td>{0}</td>", reader[i].ToString());
                        }
                        rows.Append("</tr>");
                    }

                    return rows.ToString();
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("customer_component2.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("customer_component3.aspx");
        }
    }
}