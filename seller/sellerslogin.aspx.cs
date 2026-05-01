using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class seller_sellerslogin : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string hashedPassword = HashPassword(txtPassword.Text);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // ✅ FIXED QUERY - Now getting both UserID and SellerID
            SqlCommand cmd = new SqlCommand(@"
            SELECT 
                U.UserID,
                S.SellerID,  -- Added this!
                S.IsApproved
            FROM Users U
            INNER JOIN Sellers S ON U.UserID = S.UserID
            WHERE 
                (U.Email=@Login OR U.Phone=@Login)
                AND U.PasswordHash=@Password
                AND U.Role='Seller'
                AND U.IsActive=1
        ", con);

            cmd.Parameters.AddWithValue("@Login", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Password", hashedPassword);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                bool approved = Convert.ToBoolean(dr["IsApproved"]);

                if (!approved)
                {
                    ClientScript.RegisterStartupScript(this.GetType(),
                        "alert",
                        "alert('Your seller account is not approved yet!');",
                        true);
                    return;
                }

                // ✅ FIXED - Store the CORRECT SellerID from database
                Session["SellerID"] = dr["SellerID"].ToString();  // This will be 1002
                Session["UserID"] = dr["UserID"].ToString();      // Store UserID separately if needed
                Session["SellerLoggedIn"] = true;

                Response.Redirect("SellerDashboard.aspx");
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(),
                    "alert",
                    "alert('Invalid login credentials');",
                    true);
            }
        }
    }
    private string HashPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));

            StringBuilder builder = new StringBuilder();

            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));

            return builder.ToString();
        }
    }
}
