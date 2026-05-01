using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public partial class resetpassword : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnReset_Click(object sender, EventArgs e)
    {
        if (txtPass.Text != txtConfirm.Text)
        {
            Alert("Passwords do not match.");
            return;
        }

        string email = Session["ResetEmail"].ToString();

        string hash = HashPassword(txtPass.Text);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
UPDATE Users
SET PasswordHash=@Pass,
EmailOTP=NULL,
OTPExpiry=NULL
WHERE Email=@Email", con);

            cmd.Parameters.AddWithValue("@Pass", hash);
            cmd.Parameters.AddWithValue("@Email", email);

            cmd.ExecuteNonQuery();
        }

        Alert("Password reset successful.");
        Response.Redirect("login.aspx");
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

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}