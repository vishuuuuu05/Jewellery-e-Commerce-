using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Mail;

public partial class sellerforgotpassword : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnSendOTP_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string otp = GenerateOTP();

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Check seller exists
            SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email=@Email AND Role='Seller'", con);
            check.Parameters.AddWithValue("@Email", email);

            int exists = (int)check.ExecuteScalar();

            if (exists == 0)
            {
                Alert("Seller email not found!");
                return;
            }

            // Save OTP
            SqlCommand cmd = new SqlCommand(@"
UPDATE Users
SET EmailOTP=@OTP,
OTPExpiry=DATEADD(MINUTE,10,GETDATE())
WHERE Email=@Email", con);

            cmd.Parameters.AddWithValue("@OTP", otp);
            cmd.Parameters.AddWithValue("@Email", email);

            cmd.ExecuteNonQuery();

            SendOTP(email, otp);

            Session["SellerResetEmail"] = email;

            Response.Redirect("sellerresetotp.aspx");
        }
    }

    private string GenerateOTP()
    {
        Random r = new Random();
        return r.Next(100000, 999999).ToString();
    }

    private void SendOTP(string email, string otp)
    {
        MailMessage msg = new MailMessage();
        msg.To.Add(email);
        msg.Subject = "Seller Password Reset OTP";
        msg.Body = "Your OTP is: " + otp + "\nValid for 10 minutes.";

        SmtpClient smtp = new SmtpClient();
        smtp.Send(msg);
    }

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}