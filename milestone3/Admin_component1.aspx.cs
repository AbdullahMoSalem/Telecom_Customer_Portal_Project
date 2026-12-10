using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace milestone3
{
    public partial class Admin_component1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand("select [nationalID],[first_name],[last_name],[email],[address],[date_of_birth],[mobileNo],[account_type],[status],[start_date],[balance],[points] from dbo.allCustomerAccounts");
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Connection = conn;

            string temp = "";
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                temp += "<br/>";
                temp += "nationalID: " + reader["nationalID"].ToString() + "<br/>";
                temp += "first_name: " + reader["first_name"].ToString() + "<br/>";
                temp += "last_name: " + reader["last_name"].ToString() + "<br/>";
                temp += "email: " + reader["email"].ToString() + "<br/>";
                temp += "address: " + reader["address"].ToString() + "<br/>";
                temp += "date_of_birth: " + reader["date_of_birth"].ToString() + "<br/>";
                temp += "mobileNo: " + reader["mobileNo"].ToString() + "<br/>";
                temp += "account_type: " + reader["account_type"].ToString() + "<br/>";
                temp += "status: " + reader["status"].ToString() + "<br/>";
                temp += "start_date: " + reader["start_date"].ToString() + "<br/>";
                temp += "balance: " + reader["balance"].ToString() + "<br/>";
                temp += "points: " + reader["points"].ToString() + "<br/>";
                temp += "<br/>";
            }

            reader.Close();

            SqlCommand cmd2 = new SqlCommand("select [shopID],[address],[working_hours],[voucherID],[value] from dbo.PhysicalStoreVouchers");
            cmd2.CommandType = System.Data.CommandType.Text;
            cmd2.Connection = conn;

            string temp2 = "";
            temp2 += "<br/>";
            SqlDataReader reader2 = cmd2.ExecuteReader();
            while (reader2.Read())
            {
                temp2 += "<br/>";
                temp2 += "shopID: " + reader2["shopID"].ToString() + "<br/>";
                temp2 += "address: " + reader2["address"].ToString() + "<br/>";
                temp2 += "working_hours: " + reader2["working_hours"].ToString() + "<br/>";
                temp2 += "voucherID: " + reader2["voucherID"].ToString() + "<br/>";
                temp2 += "value: " + reader2["value"].ToString() + "<br/>";
                temp2 += "<br/>";
            }

            reader2.Close();

            SqlCommand cmd3 = new SqlCommand("select [ticketID],[mobileNo],[issue_description],[priority_level],[status] from dbo.allResolvedTickets");
            cmd3.CommandType = System.Data.CommandType.Text;
            cmd3.Connection = conn;

            string temp3 = "";
            temp3 += "<br/>";
            SqlDataReader reader3 = cmd3.ExecuteReader();
            while (reader3.Read())
            {
                temp3 += "<br/>";
                temp3 += "ticketID: " + reader3["ticketID"].ToString() + "<br/>";
                temp3 += "mobileNo: " + reader3["mobileNo"].ToString() + "<br/>";
                temp3 += "issue_description: " + reader3["issue_description"].ToString() + "<br/>";
                temp3 += "priority_level: " + reader3["priority_level"].ToString() + "<br/>";
                temp3 += "status: " + reader3["status"].ToString() + "<br/>";
                temp3 += "<br/>";

            }
            reader3.Close();

            SqlCommand cmd4 = new SqlCommand("SELECT dbo.Subscription.mobileNo, dbo.Subscription.planID,dbo.Service_plan.name  FROM dbo.Subscription INNER JOIN dbo.Service_plan ON dbo.Subscription.planID = dbo.Service_plan.planID");
            cmd4.CommandType = System.Data.CommandType.Text;
            cmd4.Connection = conn;

            string temp4 = "";
            temp4 += "<br/>";
            SqlDataReader reader4 = cmd4.ExecuteReader();
            while (reader4.Read())
            {
                temp4 += "<br/>";
                temp4 += "mobileNo: " + reader4["mobileNo"].ToString() + "<br/>";
                temp4 += "planID: " + reader4["planID"].ToString() + "<br/>";
                temp4 += "name: " + reader4["name"].ToString() + "<br/>";
                temp4 += "<br/>";

            }
            reader4.Close();








            conn.Close();

            Customer_profiles.Text = temp;
            physical_stores_vouchers.Text = temp2;
            resolved_tickets.Text = temp3;
            customer_subscribtion.Text = temp4;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            invalidmsg.Text = "";
            Button1_output.Text = "";

            
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                
                conn.Open();

               
                string inputPlanId = planid.Text;
                string inputDate = date.Text;

                
                if (string.IsNullOrEmpty(inputPlanId) || string.IsNullOrEmpty(inputDate))
                {
                    invalidmsg.Text = "Please enter valid Plan ID and Date.";
                    return;
                }

                
                string query = @" SELECT * FROM dbo.Account_Plan_date(@sub_date, @plan_id)";

                
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@sub_date", SqlDbType.Date)).Value = DateTime.Parse(inputDate);
                cmd.Parameters.Add(new SqlParameter("@plan_id", SqlDbType.Int)).Value = int.Parse(inputPlanId);

                
                SqlDataReader reader = cmd.ExecuteReader();

                string output = ""; 
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        
                        output += "<br/>";
                        output += "MobileNo: " + reader["mobileNo"].ToString() + "<br/>";
                        output += "PlanID: " + reader["planID"].ToString() + "<br/>";
                        output += "Plan Name: " + reader["name"].ToString() + "<br/>";
                        output += "<br/>";
                    }

                    
                    Button1_output.Text = output;
                }
                else
                {
                    invalidmsg.Text = "No records found for the given Plan ID and Date.";
                }

                reader.Close();
            }
            catch (FormatException ex)
            {
                // Handle invalid input formats
                invalidmsg.Text = "Invalid input format. Please check Plan ID and Date.";
            }
            catch (Exception ex)
            {
                // Handle other errors
                invalidmsg.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                // Close the connection
                conn.Close();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            invalidmsg2.Text = "";
            Button2_output.Text = "";

            
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                // Open the database connection
                conn.Open();

                
                string inputMobileNo = mobNo.Text;
                string inputStartDate = startdate.Text;

                
                if (string.IsNullOrEmpty(inputMobileNo) || string.IsNullOrEmpty(inputStartDate))
                {
                    invalidmsg2.Text = "Please enter a valid Mobile Number and Start Date.";
                    return;
                }

                
                string query = @"SELECT * FROM dbo.Account_Usage_Plan(@mobile_num, @start_date)";

                
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@mobile_num", SqlDbType.Char, 11)).Value = inputMobileNo;
                cmd.Parameters.Add(new SqlParameter("@start_date", SqlDbType.Date)).Value = DateTime.Parse(inputStartDate);

                
                SqlDataReader reader = cmd.ExecuteReader();

                string output = ""; 
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        
                        output += "<br/>";
                        output += "Plan ID: " + reader["planID"].ToString() + "<br/>";
                        output += "Total Data: " + reader["total data"].ToString() + " MB<br/>";
                        output += "Total Minutes: " + reader["total mins"].ToString() + "<br/>";
                        output += "Total SMS: " + reader["total SMS"].ToString() + "<br/>";
                        output += "<br/>";
                    }

                   
                    Button2_output.Text = output;
                    Button2_output.Visible = true; 
                }
                else
                {
                    invalidmsg2.Text = "No usage records found for the given Mobile Number and Start Date.";
                }

                reader.Close();
            }
            catch (FormatException ex)
            {
                // Handle invalid input formats
                invalidmsg2.Text = "Invalid input format. Please check the Mobile Number and Start Date.";
            }
            catch (Exception ex)
            {
                // Handle other errors
                invalidmsg2.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                // Close the connection
                conn.Close();
            }
        }
        protected void Button3_Click1(object sender, EventArgs e)
        {
            
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                // Open the database connection
                conn.Open();

                
                string inputMobileNo = TextBox1.Text;
                string inputPlanId = TextBox2.Text;

                
                if (string.IsNullOrEmpty(inputMobileNo) || string.IsNullOrEmpty(inputPlanId))
                {
                    invalidmsg3.Text = "Please enter a valid Mobile Number and Plan ID.";
                    return;
                }

                
                SqlCommand cmd = new SqlCommand("Benefits_Account", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@mobile_num", SqlDbType.Char, 11)).Value = inputMobileNo;
                cmd.Parameters.Add(new SqlParameter("@plan_id", SqlDbType.Int)).Value = int.Parse(inputPlanId);

                
                cmd.ExecuteNonQuery();

            }
            catch (FormatException ex)
            {
                // Handle invalid input formats
                invalidmsg3.Text = "Invalid input format. Please check the Mobile Number and Plan ID.";
            }
            catch (Exception ex)
            {
                // Handle other errors
                invalidmsg3.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                // Close the connection
                conn.Close();
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                // Open the database connection
                conn.Open();

                
                string query = "SELECT benefitID, description, validity_date, status, mobileNo FROM allBenefits";

                SqlCommand cmd = new SqlCommand(query, conn);

                
                SqlDataReader reader = cmd.ExecuteReader();

                string output = ""; 
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        
                        output += "<br/>";
                        output += "Benefit ID: " + reader["benefitID"].ToString() + "<br/>";
                        output += "Description: " + reader["description"].ToString() + "<br/>";
                        output += "Validity Date: " + reader["validity_date"].ToString() + "<br/>";
                        output += "Status: " + reader["status"].ToString() + "<br/>";
                        output += "Mobile Number: " + reader["mobileNo"].ToString() + "<br/>";
                        output += "<br/>";
                    }

                    
                    Button4_output.Text = output;
                    Button4_output.Visible = true; 
                }
                else
                {
                    invalidmsg4.Text = "No active benefits available.";
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during the process
                invalidmsg4.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                conn.Close();
            }
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            
            invalidmsg5.Text = "";
            Button5_output.Text = "";

            
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                
                conn.Open();

                
                string inputMobileNo = mobileNosms.Text;

                
                if (string.IsNullOrEmpty(inputMobileNo))
                {
                    invalidmsg5.Text = "Please enter a valid Mobile Number.";
                    return;
                }

                
                string query = "SELECT * FROM dbo.Account_SMS_Offers(@mobile_num)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@mobile_num", SqlDbType.Char, 11)).Value = inputMobileNo;

                
                SqlDataReader reader = cmd.ExecuteReader();

                string output = ""; 
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        
                        output += "<br/>";
                        output += "Benefit ID: " + reader["benefitID"].ToString() + "<br/>";
                        output += "SMS Offered: " + reader["SMS_offered"].ToString() + "<br/>";
                        output += "<br/>";
                    }

                    
                    Button5_output.Text = output;
                    Button5_output.Visible = true; 
                }
                else
                {
                    Button5_output.Text = "No SMS offers found for the given Mobile Number.";
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during the process
                invalidmsg5.Text = "An error occurred: " + ex.Message;
            }
            finally
            {
                // Close the connection after the operation is done
                conn.Close();
            }
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            Response.Redirect("admin_component2.aspx");
        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}