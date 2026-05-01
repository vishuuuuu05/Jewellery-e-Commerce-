using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

public partial class changepassword : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
            Response.Redirect("login.aspx");
    }


    //------------------------------------------------
    // HASH (USE YOUR LOGIC)
    //------------------------------------------------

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


    //------------------------------------------------
    // CHANGE PASSWORD
    //------------------------------------------------

    protected void btnChange_Click(object sender, EventArgs e)
    {
        string oldPass = txtOld.Text.Trim();
        string newPass = txtNew.Text.Trim();
        string confirm = txtConfirm.Text.Trim();

        //--------------------------------
        // VALIDATION
        //--------------------------------

        if (newPass.Length < 6)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(), "p",
                "alert('Password must be at least 6 characters');",
                true);
            return;
        }

        if (newPass != confirm)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(), "p",
                "alert('Passwords do not match');",
                true);
            return;
        }

        string oldHash = HashPassword(oldPass);
        string newHash = HashPassword(newPass);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------
            // VERIFY OLD PASSWORD
            //--------------------------------

            string checkQuery = @"
SELECT COUNT(*) 
FROM Users
WHERE UserID=@uid
AND PasswordHash=@old";

            SqlCommand check = new SqlCommand(checkQuery, con);

            check.Parameters.AddWithValue("@uid", Session["UserID"]);
            check.Parameters.AddWithValue("@old", oldHash);

            int exists = (int)check.ExecuteScalar();

            if (exists == 0)
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(), "p",
                    "alert('Current password is incorrect');",
                    true);
                return;
            }

            //--------------------------------
            // UPDATE
            //--------------------------------

            string update = @"
UPDATE Users
SET PasswordHash=@new,
UpdatedDate=GETDATE()
WHERE UserID=@uid";

            SqlCommand cmd = new SqlCommand(update, con);

            cmd.Parameters.AddWithValue("@new", newHash);
            cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

            cmd.ExecuteNonQuery();
        }

        //--------------------------------
        // SUCCESS
        //--------------------------------

        txtOld.Text = "";
        txtNew.Text = "";
        txtConfirm.Text = "";

        ClientScript.RegisterStartupScript(
            this.GetType(), "p",
            "alert('Password changed successfully');",
            true);
    }
}
