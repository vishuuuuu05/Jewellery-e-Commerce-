using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Net.Mail;

public partial class register : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            Alert("Passwords do not match!");
            return;
        }

        if (txtPassword.Text.Length < 6)
        {
            Alert("Password must be at least 6 characters.");
            return;
        }

        string hashedPassword = HashPassword(txtPassword.Text.Trim());
        string otp = GenerateOTP();

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //------------------------------------------------
            // DUPLICATE CHECK
            //------------------------------------------------

            SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Email=@Email OR Phone=@Phone", con);

            check.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            check.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

            int exists = (int)check.ExecuteScalar();

            if (exists > 0)
            {
                Alert("Email or Phone already exists!");
                return;
            }

            //------------------------------------------------
            // INSERT USER WITH OTP
            //------------------------------------------------

            SqlCommand cmd = new SqlCommand(@"

INSERT INTO Users
(FullName, Email, Phone, PasswordHash, Role, IsEmailVerified, EmailOTP, OTPExpiry)

VALUES
(@Name, @Email, @Phone, @Pass, 'User', 0, @OTP, DATEADD(MINUTE,10,GETDATE()))

", con);

            cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@Pass", hashedPassword);
            cmd.Parameters.AddWithValue("@OTP", otp);

            cmd.ExecuteNonQuery();

            //------------------------------------------------
            // SEND OTP MAIL
            //------------------------------------------------

            SendOTP(txtEmail.Text.Trim(), otp);

            Session["VerifyEmail"] = txtEmail.Text.Trim();

            Response.Redirect("verifyotp.aspx");
        }
    }

    //------------------------------------------------
    // OTP GENERATOR
    //------------------------------------------------

    private string GenerateOTP()
    {
        Random r = new Random();
        return r.Next(100000, 999999).ToString();
    }

    //------------------------------------------------
    // SEND EMAIL
    //------------------------------------------------

    private void SendOTP(string email, string otp)
    {
        MailMessage msg = new MailMessage();
        msg.To.Add(email);
        msg.Subject = "OTP Verification";
        msg.Body = "Your OTP is: " + otp + "\nValid for 10 minutes.";

        SmtpClient smtp = new SmtpClient();
        smtp.Send(msg);
    }

    //------------------------------------------------
    // PASSWORD HASH
    //------------------------------------------------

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

    //------------------------------------------------
    // ALERT
    //------------------------------------------------

    private void Alert(string msg)
    {
        ClientScript.RegisterStartupScript(this.GetType(),
        "alert", "alert('" + msg + "');", true);
    }
}
