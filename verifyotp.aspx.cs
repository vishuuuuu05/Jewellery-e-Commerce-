using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class verifyotp : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Direct access block
        if (Session["VerifyEmail"] == null)
        {
            Response.Redirect("register.aspx");
        }
    }

    protected void btnVerify_Click(object sender, EventArgs e)
    {
        string email = Session["VerifyEmail"].ToString();
        string otp = txtOTP.Text.Trim();

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"

SELECT EmailOTP, OTPExpiry
FROM Users
WHERE Email=@Email

", con);

            cmd.Parameters.AddWithValue("@Email", email);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string dbOTP = reader["EmailOTP"].ToString();
                DateTime expiry = Convert.ToDateTime(reader["OTPExpiry"]);

                //------------------------------------------------
                // OTP CHECK
                //------------------------------------------------

                if (otp != dbOTP)
                {
                    Alert("Invalid OTP!");
                    return;
                }

                //------------------------------------------------
                // EXPIRY CHECK
                //------------------------------------------------

                if (DateTime.Now > expiry)
                {
                    Alert("OTP expired! Please register again.");
                    return;
                }

                reader.Close();

                //------------------------------------------------
                // VERIFY USER
                //------------------------------------------------

                SqlCommand verify = new SqlCommand(@"

UPDATE Users
SET IsEmailVerified=1,
EmailOTP=NULL,
OTPExpiry=NULL
WHERE Email=@Email

", con);

                verify.Parameters.AddWithValue("@Email", email);
                verify.ExecuteNonQuery();

                Session.Remove("VerifyEmail");

                ClientScript.RegisterStartupScript(this.GetType(),
                "alert",
                "alert('Email verified successfully! Please login.');window.location='login.aspx';",
                true);
            }
        }
    }

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}
