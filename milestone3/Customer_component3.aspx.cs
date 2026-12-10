using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace milestone3
{
    public partial class Customer_component3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ButtonViewShops_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["milestone3"].ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand comm = conn.CreateCommand())
                    {
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "SELECT * from allShops";
                        SqlDataReader dr = comm.ExecuteReader();
                        if (dr.HasRows == true)
                        {
                            GridView1.DataSource = dr;
                            GridView1.DataBind();
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void ButtonShowPlans_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["milestone3"].ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand comm = conn.CreateCommand())
                    {
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "SELECT * from Subscribed_plans_5_Months(@MobileNo)";
                        comm.Parameters.Add(new SqlParameter("@MobileNo", Request.Cookies["Mobil"].Value));

                        SqlDataReader dr = comm.ExecuteReader();
                        if (dr.HasRows == true)
                        {
                            GridView1.DataSource = dr;
                            GridView1.DataBind();
                        }
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void ButtonRenewSubscription_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["milestone3"].ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("dbo.Initiate_plan_payment", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 30;
                        SqlCommandBuilder.DeriveParameters(cmd);

                        cmd.Parameters["@mobile_num"].Value = Request.Cookies["Mobil"].Value;
                        cmd.Parameters["@amount"].Value = TextBoxAmount.Text;
                        cmd.Parameters["@payment_method"].Value = DropDownListPaymentMethod.Text;
                        cmd.Parameters["@plan_id"].Value = TextBoxPlanID.Text;

                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void ButtonCashback_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["milestone3"].ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("dbo.Payment_wallet_cashback", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 30;
                        SqlCommandBuilder.DeriveParameters(cmd);

                        cmd.Parameters["@mobile_num"].Value = Request.Cookies["Mobil"].Value;
                        cmd.Parameters["@payment_id"].Value = TextBoxPaymentID.Text;
                        cmd.Parameters["@benefit_id"].Value = TextBoxBenefitID.Text;

                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void ButtonRecharge_Click(object sender, EventArgs e)
        {
            try
            {
                string mobileNumber = Request.Cookies["Mobil"]?.Value;
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["milestone3"].ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand comm = conn.CreateCommand())
                    {
                        comm.CommandType = CommandType.Text;
                        comm.CommandText = "EXEC Initiate_balance_payment @mobile_num, @amount, @payment_method";

                        comm.Parameters.Add(new SqlParameter("@amount", decimal.Parse(TextBoxRechargeAmount.Text.Trim())));
                        comm.Parameters.Add(new SqlParameter("@payment_method", "cash"));

                        int rowsAffected = comm.ExecuteNonQuery();
                    }
                    conn.Close();
                }

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void ButtonRedeemVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["milestone3"].ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("dbo.Redeem_voucher_points", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 30;
                        SqlCommandBuilder.DeriveParameters(cmd);

                        cmd.Parameters["@mobile_num"].Value = Request.Cookies["Mobil"].Value;
                        cmd.Parameters["@voucher_id"].Value = TextBoxVoucherID.Text;

                        cmd.ExecuteNonQuery();
                    }
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('An error occurred: " + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("customer_component1.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("customer_component2.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}