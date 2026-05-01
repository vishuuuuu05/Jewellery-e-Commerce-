using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class sellerresetotp : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        if (Session["SellerResetEmail"] == null)
        {
            Response.Redirect("sellerforgotpassword.aspx");
        }

        string email = Session["SellerResetEmail"].ToString();
        string otp = txtOTP.Text.Trim();

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
SELECT COUNT(*) 
FROM Users
WHERE Email=@Email
AND EmailOTP=@OTP
AND OTPExpiry > GETDATE()", con);

            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@OTP", otp);

            int valid = (int)cmd.ExecuteScalar();

            if (valid == 1)
            {
                Response.Redirect("sellerresetpassword.aspx");
            }
            else
            {
                Alert("Invalid or expired OTP!");
            }
        }
    }

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}