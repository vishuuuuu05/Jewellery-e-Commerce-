using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Security.Cryptography;
using System.Text;

public partial class login : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string hashedPassword = HashPassword(txtPassword.Text.Trim());

        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
            SELECT UserID, FullName, Role
            FROM Users
            WHERE (Email=@login OR Phone=@login)
            AND PasswordHash=@pass
            AND IsActive=1
            AND IsEmailVerified=1";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@login", txtEmail.Text.Trim());
            cmd.Parameters.AddWithValue("@pass", hashedPassword);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int userId = Convert.ToInt32(dr["UserID"]);

                Session["UserID"] = userId;
                Session["UserName"] = dr["FullName"].ToString();
                Session["Role"] = dr["Role"].ToString();

                dr.Close(); // VERY IMPORTANT

                //------------------------------------
                // 🔥 UPDATE LAST LOGIN
                //------------------------------------
                SqlCommand update = new SqlCommand(
                    "UPDATE Users SET LastLogin=GETDATE() WHERE UserID=@id", con);

                update.Parameters.AddWithValue("@id", userId);
                update.ExecuteNonQuery();

                //------------------------------------
                // 🔥 MERGE GUEST CART
                //------------------------------------
                MergeCart(userId);

                //------------------------------------
                // 🔥 RESET GUEST ID (VERY IMPORTANT)
                //------------------------------------
                Session["GuestID"] = Guid.NewGuid().ToString();

                //------------------------------------
                // REDIRECT
                //------------------------------------
                if (Session["Role"].ToString() == "Seller")
                    Response.Redirect("seller/dashboard.aspx");
                else
                    Response.Redirect("index.aspx");
            }
            else
            {
                lblMsg.Text = "Invalid credentials OR Email not verified!";
            }
        }
    }

    //------------------------------------------------
    // 🔥 MERGE CART (PRO LEVEL)
    //------------------------------------------------

    private void MergeCart(int userId)
    {
        if (Session["GuestID"] == null)
            return;

        string guestId = Session["GuestID"].ToString();

        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                //-----------------------------------------
                // 1️⃣ Merge same Product + Variation
                //-----------------------------------------

                SqlCommand mergeQty = new SqlCommand(@"

UPDATE uc
SET uc.Quantity = uc.Quantity + gc.Quantity
FROM ShoppingCart uc
JOIN ShoppingCart gc
ON uc.ProductID = gc.ProductID
AND uc.Variation = gc.Variation   -- ✅ IMPORTANT
WHERE uc.UserID=@uid
AND gc.GuestID=@guest",

                conn, tran);

                mergeQty.Parameters.AddWithValue("@uid", userId);
                mergeQty.Parameters.AddWithValue("@guest", guestId);

                mergeQty.ExecuteNonQuery();


                //-----------------------------------------
                // 2️⃣ Move remaining guest items
                //-----------------------------------------

                SqlCommand moveGuest = new SqlCommand(@"

UPDATE gc
SET gc.UserID=@uid,
    gc.GuestID=NULL
FROM ShoppingCart gc
WHERE gc.GuestID=@guest
AND NOT EXISTS
(
    SELECT 1
    FROM ShoppingCart uc
    WHERE uc.UserID=@uid
    AND uc.ProductID=gc.ProductID
    AND uc.Variation=gc.Variation   -- ✅ IMPORTANT
)",

                conn, tran);

                moveGuest.Parameters.AddWithValue("@uid", userId);
                moveGuest.Parameters.AddWithValue("@guest", guestId);

                moveGuest.ExecuteNonQuery();


                tran.Commit();
            }
            catch
            {
                tran.Rollback();
            }
        }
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
}
