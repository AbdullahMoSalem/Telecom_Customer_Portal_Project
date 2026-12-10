using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication2
{
    public partial class customer_component2 : System.Web.UI.Page
    {
        string connStr = WebConfigurationManager.ConnectionStrings["milestone3"].ToString();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        private void BindDataToGridView(SqlDataReader reader)
        {
            DataTable dataTable = new DataTable();
            dataTable.Load(reader);
            resultGridView.DataSource = dataTable;
            resultGridView.DataBind();
        }

        protected void ViewActiveBenefits(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM [allBenefits]";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                BindDataToGridView(reader);
            }
        }

        protected void ViewUnresolvedTickets(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(nationalID.Text))
            {
                resultGridView.DataSource = null;
                resultGridView.DataBind();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "EXEC Ticket_Account_Customer @NationalID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NationalID", nationalID.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                BindDataToGridView(reader);
            }
        }

        protected void ViewHighestVoucher(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(accountID.Text))
            {
                resultGridView.DataSource = null;
                resultGridView.DataBind();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "EXEC Account_Highest_Voucher @mobile_num";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mobile_num", accountID.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                BindDataToGridView(reader);
            }
        }

        protected void ViewRemainingAccount(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Text1.Text) || string.IsNullOrEmpty(planname.Text))
            {
                resultGridView.DataSource = null;
                resultGridView.DataBind();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT dbo.Remaining_plan_amount(@mobile_num, @plan_name)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mobile_num", Text1.Text);
                cmd.Parameters.AddWithValue("@plan_name", planname.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                BindDataToGridView(reader);
            }
        }

        protected void ViewExtraAmount(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(accountIDExtra.Text) || string.IsNullOrEmpty(Text2.Text))
            {
                resultGridView.DataSource = null;
                resultGridView.DataBind();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT dbo.Extra_plan_amount(@mobile_num, @plan_name)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mobile_num", accountIDExtra.Text);
                cmd.Parameters.AddWithValue("@plan_name", Text2.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                BindDataToGridView(reader);
            }
        }

        protected void ViewTop10Payments(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(accountIDTop10.Text))
            {
                resultGridView.DataSource = null;
                resultGridView.DataBind();
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "EXEC Top_Successful_Payments @mobile_num";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mobile_num", accountIDTop10.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                BindDataToGridView(reader);
            }
        }

        protected void customer1(object sender, EventArgs e)
        {
            Response.Redirect("customer_component1.aspx");
        }

        protected void customer3(object sender, EventArgs e)
        {
            Response.Redirect("customer_component3.aspx");
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}