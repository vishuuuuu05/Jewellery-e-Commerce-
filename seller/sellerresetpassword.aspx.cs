using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public partial class sellerresetpassword : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (Session["SellerResetEmail"] == null)
        {
            Response.Redirect("sellerforgotpassword.aspx");
        }

        if (txtPass.Text != txtConfirm.Text)
        {
            Alert("Passwords do not match!");
            return;
        }

        if (txtPass.Text.Length < 6)
        {
            Alert("Password must be at least 6 characters.");
            return;
        }

        string email = Session["SellerResetEmail"].ToString();
        string hashed = HashPassword(txtPass.Text.Trim());

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
UPDATE Users
SET PasswordHash=@Pass,
EmailOTP=NULL,
OTPExpiry=NULL
WHERE Email=@Email", con);

            cmd.Parameters.AddWithValue("@Pass", hashed);
            cmd.Parameters.AddWithValue("@Email", email);

            cmd.ExecuteNonQuery();
        }

        Session.Remove("SellerResetEmail");

        Alert("Password reset successful!");
        Response.Redirect("sellerslogin.aspx");
    }

    private string HashPassword(string password)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes(password));

            StringBuilder builder = new StringBuilder();

            foreach (byte b in bytes)
                builder.Append(b.ToString("x2"));

            return builder.ToString();
        }
    }

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}