using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class admin_adminlogin : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"SELECT AdminID 
                             FROM AdminUsers
                             WHERE Email=@email 
                             AND Password=@pass";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

            con.Open();

            object adminId = cmd.ExecuteScalar();

            if (adminId != null)
            {
                Session["AdminID"] = adminId.ToString();

                Response.Redirect("dashboard.aspx");
            }
            else
            {
                lblMsg.Text = "Invalid email or password";
            }
        }
    }
}