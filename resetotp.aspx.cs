using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class resetotp : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        string email = Session["ResetEmail"].ToString();

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) FROM Users
WHERE Email=@Email
AND EmailOTP=@OTP
AND OTPExpiry > GETDATE()", con);

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@OTP", txtOTP.Text.Trim());

            int valid = (int)cmd.ExecuteScalar();

            if (valid == 0)
            {
                Alert("Invalid or expired OTP.");
                return;
            }

            Response.Redirect("resetpassword.aspx");
        }
    }

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}