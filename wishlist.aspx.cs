using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class wishlist : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
            Response.Redirect("login.aspx");

        if (!IsPostBack)
            LoadWishlist();
    }


    private void LoadWishlist()
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"

SELECT 
w.WishlistID,
p.ProductID,
p.ProductName,
p.Price,
p.Stock,
p.Category,
(SELECT TOP 1 ImageURL 
 FROM ProductImages 
 WHERE ProductID=p.ProductID 
 AND IsPrimary=1) ImageURL

FROM Wishlist w
JOIN Products p ON w.ProductID = p.ProductID
WHERE w.UserID=@UID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UID", Session["UserID"]);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);

            if (dt.Rows.Count == 0)
                pnlEmpty.Visible = true;

            rptWishlist.DataSource = dt;
            rptWishlist.DataBind();
        }
    }

    protected void rptWishlist_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            //---------------------------------------
            // REMOVE FROM WISHLIST
            //---------------------------------------

            if (e.CommandName == "remove")
            {
                SqlCommand cmd = new SqlCommand(
                "DELETE FROM Wishlist WHERE WishlistID=@ID AND UserID=@UID", conn);

                cmd.Parameters.AddWithValue("@ID", e.CommandArgument);
                cmd.Parameters.AddWithValue("@UID", Session["UserID"]);

                cmd.ExecuteNonQuery();

                ScriptManager.RegisterStartupScript(this, GetType(),
                "wish", "alert('Removed from wishlist');", true);
            }

            //---------------------------------------
            // MOVE TO CART
            //---------------------------------------

            if (e.CommandName == "moveToCart")
            {
                SqlCommand cmd = new SqlCommand(@"

IF EXISTS (SELECT 1 FROM ShoppingCart 
WHERE UserID=@UID AND ProductID=@PID)

UPDATE ShoppingCart
SET Quantity = Quantity + 1
WHERE UserID=@UID AND ProductID=@PID

ELSE

INSERT INTO ShoppingCart(UserID,ProductID,Quantity)
VALUES(@UID,@PID,1)
 
", conn);

                cmd.Parameters.AddWithValue("@UID", Session["UserID"]);
                cmd.Parameters.AddWithValue("@PID", e.CommandArgument);

                cmd.ExecuteNonQuery();

                ScriptManager.RegisterStartupScript(this, GetType(),
                "cart", "alert('Product moved to cart successfully!');", true);
            }
        }

        LoadWishlist();
    }


}