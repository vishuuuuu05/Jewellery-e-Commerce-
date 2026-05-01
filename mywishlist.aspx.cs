using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class mywishlist : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        if (!IsPostBack)
            LoadWishlist();
    }

    private void LoadWishlist()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"

SELECT 
w.WishlistID,
p.ProductID,
p.ProductName,
p.Price,

ISNULL(
(SELECT TOP 1 ImageURL
 FROM ProductImages
 WHERE ProductID=p.ProductID
 ORDER BY IsPrimary DESC),
'/images/no-image.png') ImageURL

FROM Wishlist w
JOIN Products p ON w.ProductID=p.ProductID

WHERE w.UserID=@uid
ORDER BY w.WishlistID DESC
";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            pnlEmpty.Visible = dt.Rows.Count == 0;

            rptWishlist.DataSource = dt;
            rptWishlist.DataBind();
        }
    }

    protected void rptWishlist_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------
            // REMOVE
            //--------------------------------

            if (e.CommandName == "remove")
            {
                SqlCommand cmd = new SqlCommand(
                "DELETE FROM Wishlist WHERE WishlistID=@id", con);

                cmd.Parameters.AddWithValue("@id", e.CommandArgument);
                cmd.ExecuteNonQuery();
            }

            //--------------------------------
            // MOVE TO CART
            //--------------------------------

            if (e.CommandName == "move")
            {
                int productId = Convert.ToInt32(e.CommandArgument);

                SqlCommand cmd = new SqlCommand(@"

IF EXISTS
(
SELECT 1 FROM ShoppingCart
WHERE UserID=@uid
AND ProductID=@pid
)

UPDATE ShoppingCart
SET Quantity = Quantity + 1

WHERE UserID=@uid
AND ProductID=@pid

ELSE

INSERT INTO ShoppingCart
(UserID,ProductID,Quantity,AddedDate)
VALUES(@uid,@pid,1,GETDATE())


", con);

                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);
                cmd.Parameters.AddWithValue("@pid", productId);

                cmd.ExecuteNonQuery();
            }
        }

        LoadWishlist();
    }





}