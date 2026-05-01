using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class index : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    // Add this HashSet for wishlist tracking
    HashSet<int> wishlistProducts = new HashSet<int>();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadWishlist(); // Add this line
            LoadShops();
            LoadSliders();
            LoadCategories();
            LoadTestimonials();
            LoadFeaturedProducts();
        }
        else
        {
            LoadWishlist(); // Add this line for postbacks
        }
    }

    //------------------------------------------------
    // WISHLIST METHODS (EXACTLY LIKE PRODUCTS PAGE)
    //------------------------------------------------
    private void LoadWishlist()
    {
        wishlistProducts.Clear();

        if (Session["UserID"] == null)
            return;

        using (SqlConnection conn = new SqlConnection(cs))
        {
            string q = "SELECT ProductID FROM Wishlist WHERE UserID=@uid";
            SqlCommand cmd = new SqlCommand(q, conn);
            cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
                wishlistProducts.Add(Convert.ToInt32(dr["ProductID"]));
        }
    }

    protected bool IsInWishlist(int productId)
    {
        return wishlistProducts.Contains(productId);
    }

    protected void rptProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "wishlist")
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("login.aspx?returnUrl=" + Request.RawUrl);
                return;
            }

            int productId = Convert.ToInt32(e.CommandArgument);
            int userId = Convert.ToInt32(Session["UserID"]);

            bool added = ToggleWishlist(userId, productId);

            LoadWishlist();
            LoadFeaturedProducts(); // Refresh the products to update heart icons

            ClientScript.RegisterStartupScript(this.GetType(),
                "wish",
                added ? "alert('Added to wishlist ❤️');"
                      : "alert('Removed from wishlist');",
                true);
        }
    }

    private bool ToggleWishlist(int userId, int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM Wishlist WHERE UserID=@uid AND ProductID=@pid", conn);

            check.Parameters.AddWithValue("@uid", userId);
            check.Parameters.AddWithValue("@pid", productId);

            int exists = (int)check.ExecuteScalar();

            if (exists > 0)
            {
                SqlCommand del = new SqlCommand(
                    "DELETE FROM Wishlist WHERE UserID=@uid AND ProductID=@pid", conn);

                del.Parameters.AddWithValue("@uid", userId);
                del.Parameters.AddWithValue("@pid", productId);
                del.ExecuteNonQuery();
                return false;
            }

            SqlCommand ins = new SqlCommand(
                "INSERT INTO Wishlist(UserID,ProductID,AddedDate) VALUES(@uid,@pid,GETDATE())", conn);

            ins.Parameters.AddWithValue("@uid", userId);
            ins.Parameters.AddWithValue("@pid", productId);
            ins.ExecuteNonQuery();
            return true;
        }
    }

    private void LoadSliders()
    {


        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"

        SELECT *
        FROM HomeSliders
        WHERE IsActive = 1
        ORDER BY SliderID DESC

        ", con);

            System.Data.DataTable dt = new System.Data.DataTable();
            da.Fill(dt);

            rptSlider.DataSource = dt;
            rptSlider.DataBind();
        }
    }

    private void LoadCategories()
    {


        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"

     SELECT 
C.CategoryID,
C.CategoryName,
C.CategoryImage,

(
    SELECT COUNT(*)
    FROM Products P
    WHERE 
        P.Category = C.CategoryName

        OR

        P.Category IN
        (
            SELECT CategoryName
            FROM Categories
            WHERE ParentCategoryID = C.CategoryID
        )

) AS ProductCount

FROM Categories C

WHERE C.ParentCategoryID IS NULL


        ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptCategories.DataSource = dt;
            rptCategories.DataBind();
        }
    }

    private void LoadFeaturedProducts()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 8

P.ProductID,
P.ProductName,
P.Price,

-- 🔥 NULL SAFE OLD PRICE
ISNULL(P.OldPrice, P.Price + 1000) AS OldPrice,

P.Category,

SH.ShopID,
SH.ShopName,

(
    SELECT TOP 1 ImageURL
    FROM ProductImages
    WHERE ProductID = P.ProductID
    AND IsPrimary = 1
) AS MainImage,

ISNULL(
(
    SELECT TOP 1 ImageURL
    FROM ProductImages
    WHERE ProductID = P.ProductID
    AND IsPrimary = 0
),
(
    SELECT TOP 1 ImageURL
    FROM ProductImages
    WHERE ProductID = P.ProductID
    AND IsPrimary = 1
)
) AS HoverImage

FROM Products P
INNER JOIN Shops SH ON P.ShopID = SH.ShopID
ORDER BY P.ProductID DESC

", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptProducts.DataSource = dt;
            rptProducts.DataBind();
        }
    }

    private void LoadShops()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"

SELECT 

S.ShopID,
S.ShopName,
ISNULL(S.ShopLogo,'/images/no-shop.png') ShopLogo

FROM Shops S

WHERE EXISTS
(
    SELECT 1 
    FROM Products P
    WHERE P.ShopID = S.ShopID
)

ORDER BY S.ShopID DESC

", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptShops.DataSource = dt;
            rptShops.DataBind();
        }
    }


    private void LoadTestimonials()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"

        SELECT TOP 5
        CustomerName,
        CustomerImage,
        Message

        FROM Testimonials

        WHERE IsApproved = 1
        AND IsActive = 1

        ORDER BY TestimonialID DESC

        ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            //--------------------------------
            // Bind BOTH repeaters
            //--------------------------------

            rptTestiContent.DataSource = dt;
            rptTestiContent.DataBind();

            rptTestiThumb.DataSource = dt;
            rptTestiThumb.DataBind();
        }
    }

    //------------------------------------------------
    // ADD TO CART LOGIC (EXACTLY LIKE PRODUCTS PAGE)
    //------------------------------------------------
    protected void lnkAddToCart_Click(object sender, EventArgs e)
    {
        LinkButton btn = (LinkButton)sender;
        int productId = Convert.ToInt32(btn.CommandArgument);

        AddToCart(productId, 1);

        ScriptManager.RegisterStartupScript(this, GetType(),
            "cart", "alert('Product added to cart');", true);
    }

    private void AddToCart(int productId, int quantity)
    {
        object userIdObj = Session["UserID"];
        int? userId = userIdObj != null ? Convert.ToInt32(userIdObj) : (int?)null;
        string guestId = userId == null ? GetGuestID() : null;

        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            string query = @"
IF EXISTS (SELECT 1 FROM ShoppingCart 
           WHERE (UserID=@UserID OR GuestID=@GuestID) 
           AND ProductID=@ProductID)

UPDATE ShoppingCart
SET Quantity = Quantity + @Qty
WHERE (UserID=@UserID OR GuestID=@GuestID)
AND ProductID=@ProductID

ELSE

INSERT INTO ShoppingCart
(UserID,GuestID,ProductID,Quantity,AddedDate)
VALUES(@UserID,@GuestID,@ProductID,@Qty,GETDATE())";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@UserID", (object)userId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@GuestID", (object)guestId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ProductID", productId);
            cmd.Parameters.AddWithValue("@Qty", quantity);

            cmd.ExecuteNonQuery();
        }
    }

    private string GetGuestID()
    {
        if (Session["GuestID"] == null)
            Session["GuestID"] = Guid.NewGuid().ToString();

        return Session["GuestID"].ToString();
    }
}