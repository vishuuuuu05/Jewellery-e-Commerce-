using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Mail;

public partial class forgotpassword : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnSendOTP_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //---------------------------------------
            // CHECK EMAIL EXISTS
            //---------------------------------------

            SqlCommand check = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Email=@Email", con);

            check.Parameters.AddWithValue("@Email", email);

            int exists = (int)check.ExecuteScalar();

            if (exists == 0)
            {
                Alert("Email not registered.");
                return;
            }

            //---------------------------------------
            // GENERATE OTP
            //---------------------------------------

            string otp = GenerateOTP();

            SqlCommand cmd = new SqlCommand(@"

UPDATE Users
SET EmailOTP=@OTP,
OTPExpiry=DATEADD(MINUTE,10,GETDATE())
WHERE Email=@Email

", con);

            cmd.Parameters.AddWithValue("@OTP", otp);
            cmd.Parameters.AddWithValue("@Email", email);

            cmd.ExecuteNonQuery();

            //---------------------------------------
            // SEND EMAIL
            //---------------------------------------

            SendOTP(email, otp);

            Session["ResetEmail"] = email;

            Response.Redirect("resetotp.aspx");
        }
    }

    //---------------------------------------
    // OTP GENERATOR
    //---------------------------------------

    private string GenerateOTP()
    {
        Random r = new Random();
        return r.Next(100000, 999999).ToString();
    }

    //---------------------------------------
    // SEND EMAIL
    //---------------------------------------

    private void SendOTP(string email, string otp)
    {
        MailMessage msg = new MailMessage();
        msg.To.Add(email);
        msg.Subject = "Password Reset OTP";
        msg.Body = "Your OTP for password reset is: " + otp + "\nValid for 10 minutes.";

        SmtpClient smtp = new SmtpClient();
        smtp.Send(msg);
    }

    //---------------------------------------
    // ALERT
    //---------------------------------------

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}