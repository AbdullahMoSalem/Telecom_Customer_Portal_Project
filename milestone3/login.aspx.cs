using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;

namespace milestone3
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void Login(object sender, EventArgs e)
        {
            string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                string mobileNo = username.Text;
                string pass = password.Text;

                // Demo admin account for this course project (no real data). See README.
                if (mobileNo == "Admin" && pass == "123")
                {
                    Response.Redirect("admin_component1.aspx");
                }
                else {
                    // Query to call the scalar function
                    string query = "SELECT dbo.AccountLoginValidation(@mobile_num, @pass)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.Add(new SqlParameter("@mobile_num", mobileNo));
                    cmd.Parameters.Add(new SqlParameter("@pass", pass));

                    conn.Open();
                    // Execute the scalar function and get the result
                    bool isValid = (bool)cmd.ExecuteScalar();

                    if (isValid)
                    {
                        Response.Redirect("customer_component1.aspx");
                    }
                    else
                    {
                        Response.Write("Incorrect mobile number or password. Please try again.");
                    }
                }
            }
            catch (SqlException ex)
            {
                Response.Write("A database error occurred: " + ex.Message);
            }
            catch (Exception ex)
            {
                Response.Write("An unexpected error occurred: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }


    }
}

