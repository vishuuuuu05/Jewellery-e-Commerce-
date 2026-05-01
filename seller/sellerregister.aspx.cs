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

public partial class seller_sellerregister : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;


    protected void Page_Load(object sender, EventArgs e)
    {

    }


    protected void btnRegister_Click(object sender, EventArgs e)
    {
        if (txtPassword.Text != txtConfirmPassword.Text)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Passwords do not match');", true);
            return;
        }

        string hashedPassword = HashPassword(txtPassword.Text);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // 🔥 CHECK duplicate email
            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email=@Email OR Phone=@Phone", con);
            checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
            checkCmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

            int exists = (int)checkCmd.ExecuteScalar();

            if (exists > 0)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Email or Phone already exists!');", true);
                return;
            }

            // 🔥 TRANSACTION (VERY IMPORTANT)
            SqlTransaction tran = con.BeginTransaction();

            try
            {
                // Insert into Users
                SqlCommand userCmd = new SqlCommand(@"
                INSERT INTO Users
                (FullName, Email, Phone, PasswordHash, Role)
                OUTPUT INSERTED.UserID
                VALUES
                (@FullName, @Email, @Phone, @PasswordHash, 'Seller')", con, tran);

                userCmd.Parameters.AddWithValue("@FullName", txtName.Text.Trim());
                userCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                userCmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                userCmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                int userID = (int)userCmd.ExecuteScalar();

                // Insert into Sellers
                SqlCommand sellerCmd = new SqlCommand(@"
                INSERT INTO Sellers
                (UserID, ShopName)
                VALUES
                (@UserID, @ShopName)", con, tran);

                sellerCmd.Parameters.AddWithValue("@UserID", userID);
                sellerCmd.Parameters.AddWithValue("@ShopName", txtShop.Text.Trim());

                sellerCmd.ExecuteNonQuery();

                tran.Commit();

                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Seller Registered Successfully! Wait for admin approval.'); window.location='SellersLogin.aspx';", true);
            }
            catch
            {
                tran.Rollback();
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Something went wrong!');", true);
            }
        }
    }

    // 🔥 SHA256 HASH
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