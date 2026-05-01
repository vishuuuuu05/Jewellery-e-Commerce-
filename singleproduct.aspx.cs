using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;


public partial class singleproduct : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            int productId;

            // SAFE querystring parsing
            if (!int.TryParse(Request.QueryString["id"], out productId))
            {
                Response.Redirect("products.aspx");
                return;
            }

            LoadProductDetails(productId);
            LoadProductImages(productId);
        
            LoadProductVariations(productId);
            LoadProductReviews(productId);
            LoadRelatedProducts(productId);
            FillUserData();

            if (Session["UserID"] != null)
            {
                LoadWishlistIcon(
                    Convert.ToInt32(Request.QueryString["id"]),
                    Convert.ToInt32(Session["UserID"])
                );
            }

        }


    }

    private string GetGuestID()
    {
        if (Session["GuestID"] == null)
        {
            Session["GuestID"] = Guid.NewGuid().ToString();
        }

        return Session["GuestID"].ToString();
    }


    // ================= PRODUCT DETAILS =================

    private void LoadProductDetails(int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"
            SELECT 
                p.*,
                s.ShopName,
                c.CategoryName,
                (SELECT COUNT(*) FROM ProductReviews 
                 WHERE ProductID = p.ProductID AND IsApproved = 1) as ReviewCount,
                (SELECT AVG(CAST(Rating as DECIMAL(3,2))) 
                 FROM ProductReviews 
                 WHERE ProductID = p.ProductID AND IsApproved = 1) as AvgRating
            FROM Products p
            LEFT JOIN Shops s ON p.ShopID = s.ShopID
            LEFT JOIN Categories c ON p.Category = c.CategoryName
            WHERE p.ProductID = @ProductID AND p.IsActive = 1";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                Response.Redirect("products.aspx");
                return;
            }

            // SAFE NULL HANDLING
            string name = reader["ProductName"] as string ?? "";
            decimal price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0;
            decimal making = reader["MakingCharges"] != DBNull.Value ? Convert.ToDecimal(reader["MakingCharges"]) : 0;
            int stock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0;
            decimal avgRating = reader["AvgRating"] != DBNull.Value ? Convert.ToDecimal(reader["AvgRating"]) : 0;
            int reviewCount = reader["ReviewCount"] != DBNull.Value ? Convert.ToInt32(reader["ReviewCount"]) : 0;

            decimal total = price + making;

            // HTML ENCODE (XSS SAFE)
            litProductName.Text = Server.HtmlEncode(name);
            litProductName2.Text = Server.HtmlEncode(name);
            litDescription.Text = Server.HtmlEncode(reader["Description"] as string ?? "");
            litFullDescription.Text = Server.HtmlEncode(reader["Description"] as string ?? "");
            litCategory.Text = Server.HtmlEncode(reader["CategoryName"] as string ?? "");
            litShopName.Text = Server.HtmlEncode(reader["ShopName"] as string ?? "");

            litTotalPrice.Text = "₹" + total.ToString("F2");

            litStockStatus.Text = stock > 0 ? "In Stock" : "Out of Stock";
            lblStock.CssClass = stock > 0 ? "stock-in" : "stock-out";

            litProductCode.Text = reader["ProductID"].ToString();
            litPurity.Text = Server.HtmlEncode(reader["Purity"] as string ?? "");
            litWeight.Text = (reader["Weight"] ?? "0") + "g";
            litStoneType.Text = Server.HtmlEncode(reader["StoneType"] as string ?? "");

            LoadRatingStars(avgRating);

            litReviewCount.Text = reviewCount + " Review(s)";
            litReviewCountTab.Text = reviewCount + " Review(s)";

            hfProductId.Value = productId.ToString();
        }
    }

    // ================= IMAGES =================

    private void LoadProductImages(int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"
            SELECT ISNULL(ImageURL,'/images/no-image.png') ImageURL
            FROM ProductImages
            WHERE ProductID=@ProductID
            ORDER BY IsPrimary DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string url = reader["ImageURL"].ToString();

                litProductImages.Text += "<li><img src='" + url + "'></li>";
                litProductThumbs.Text += "<li><img class='img-thumbnail' src='" + url + "'></li>";
            }
        }
    }

    // ================= ATTRIBUTES =================

   
    // ================= VARIATIONS =================

    private void LoadProductVariations(int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = "SELECT Size FROM Products WHERE ProductID=@ProductID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ProductID", productId);

            conn.Open();

            object sizeObj = cmd.ExecuteScalar();

            ddlVariations.Items.Clear();

            if (sizeObj != null && sizeObj != DBNull.Value)
            {
                string sizeData = sizeObj.ToString().Trim();

                if (!string.IsNullOrEmpty(sizeData))
                {
                    // split comma separated sizes
                    string[] sizes = sizeData.Split(',');

                    foreach (string s in sizes)
                    {
                        string cleanSize = s.Trim();

                        if (!string.IsNullOrEmpty(cleanSize))
                            ddlVariations.Items.Add(cleanSize);
                    }
                }
            }

            // 🔥 If no size found → Standard
            if (ddlVariations.Items.Count == 0)
            {
                ddlVariations.Items.Add("Standard");
            }
        }
    }

    // ================= REVIEWS =================

    private void LoadProductReviews(int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"
            SELECT r.Rating, r.ReviewText, r.CreatedDate, u.FullName
            FROM ProductReviews r
            LEFT JOIN Users u ON r.UserID=u.UserID
            WHERE r.ProductID=@ProductID AND r.IsApproved=1
            ORDER BY r.CreatedDate DESC";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                litReviews.Text +=
                "<div class='row m0 reviewBody'>" +
                "<span class='bold'>" + reader["Rating"] + "</span> out of 5<br>" +
                "<span class='bold'>" + Server.HtmlEncode(reader["FullName"].ToString()) + "</span> - " +
                Convert.ToDateTime(reader["CreatedDate"]).ToString("MMMM dd, yyyy") +
                "<p>" + Server.HtmlEncode(reader["ReviewText"].ToString()) + "</p></div>";
            }
        }
    }

    // ================= RELATED =================

    private void LoadRelatedProducts(int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"

SELECT TOP 4 
p.ProductID,
p.ProductName,
p.Price,

-- OldPrice agar NULL ho to Price + 1000
CASE 
WHEN p.OldPrice IS NULL OR p.OldPrice = 0
THEN p.Price + 1000
ELSE p.OldPrice
END AS OldPrice,

p.Category,

-- Discount %
CASE 
WHEN (CASE 
        WHEN p.OldPrice IS NULL OR p.OldPrice = 0 
        THEN p.Price + 1000 
        ELSE p.OldPrice 
      END) > 0
THEN 
(
    (
        (CASE 
            WHEN p.OldPrice IS NULL OR p.OldPrice = 0 
            THEN p.Price + 1000 
            ELSE p.OldPrice 
         END) - p.Price
    ) * 100
) /
(
    CASE 
        WHEN p.OldPrice IS NULL OR p.OldPrice = 0 
        THEN p.Price + 1000 
        ELSE p.OldPrice 
    END
)
ELSE 0
END AS DiscountPercent,

(SELECT TOP 1 ImageURL 
 FROM ProductImages 
 WHERE ProductID = p.ProductID AND IsPrimary = 1) AS PrimaryImage

FROM Products p

WHERE p.ProductID != @ProductID
AND p.Category = (
        SELECT Category 
        FROM Products 
        WHERE ProductID = @ProductID
)
AND p.IsActive = 1

ORDER BY NEWID()
";

            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            da.SelectCommand.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptRelatedProducts.DataSource = dt;
            rptRelatedProducts.DataBind();
        }
    }
    // ================= CART =================

    protected void btnAddToCart_Click(object sender, EventArgs e)
    {
        int productId = Convert.ToInt32(hfProductId.Value);
        int quantity = Convert.ToInt32(txtQuantity.Text);
        string variation = ddlVariations.SelectedValue;

        //------------------------------------------------
        // GET USER / GUEST
        //------------------------------------------------

        object userIdObj = Session["UserID"];
        int? userId = userIdObj != null ? Convert.ToInt32(userIdObj) : (int?)null;

        string guestId = null;

        if (userId == null)
            guestId = GetGuestID();


        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            string query = @"

DECLARE @stock INT
SELECT @stock = Stock FROM Products WHERE ProductID=@ProductID

IF(@stock IS NULL OR @stock <= 0)
    RETURN

IF(@Qty > @stock)
    SET @Qty = @stock


-----------------------------------------
-- USER CART
-----------------------------------------

IF(@UserID IS NOT NULL)
BEGIN

    IF EXISTS (
        SELECT 1 FROM ShoppingCart 
        WHERE UserID=@UserID 
        AND ProductID=@ProductID
        AND Variation=@Var   -- ✅ FIX
    )

        UPDATE ShoppingCart
        SET Quantity =
        CASE 
            WHEN Quantity + @Qty > @stock THEN @stock
            ELSE Quantity + @Qty
        END
        WHERE UserID=@UserID 
        AND ProductID=@ProductID
        AND Variation=@Var   -- ✅ FIX

    ELSE

        INSERT INTO ShoppingCart
        (UserID,ProductID,Quantity,Variation,AddedDate)
        VALUES(@UserID,@ProductID,@Qty,@Var,GETDATE())

END


-----------------------------------------
-- GUEST CART
-----------------------------------------

ELSE
BEGIN

    IF EXISTS (
        SELECT 1 FROM ShoppingCart 
        WHERE GuestID=@GuestID 
        AND ProductID=@ProductID
        AND Variation=@Var   -- ✅ FIX
    )

        UPDATE ShoppingCart
        SET Quantity =
        CASE 
            WHEN Quantity + @Qty > @stock THEN @stock
            ELSE Quantity + @Qty
        END
        WHERE GuestID=@GuestID 
        AND ProductID=@ProductID
        AND Variation=@Var   -- ✅ FIX

    ELSE

        INSERT INTO ShoppingCart
        (GuestID,ProductID,Quantity,Variation,AddedDate)
        VALUES(@GuestID,@ProductID,@Qty,@Var,GETDATE())

END
";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@UserID",
                (object)userId ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@GuestID",
                (object)guestId ?? DBNull.Value);

            cmd.Parameters.AddWithValue("@ProductID", productId);
            cmd.Parameters.AddWithValue("@Qty", quantity);
            cmd.Parameters.AddWithValue("@Var", variation ?? "Standard");

            cmd.ExecuteNonQuery();
        }

        ScriptManager.RegisterStartupScript(this, GetType(),
            "cart", "alert('Product added to cart');", true);
    }
    // ================= WISHLIST =================
    private bool ToggleWishlist(int userId, int productId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            //----------------------------------
            // CHECK EXISTS
            //----------------------------------

            SqlCommand check = new SqlCommand(@"
        SELECT COUNT(*) FROM Wishlist
        WHERE UserID=@UID AND ProductID=@PID", conn);

            check.Parameters.AddWithValue("@UID", userId);
            check.Parameters.AddWithValue("@PID", productId);

            int exists = (int)check.ExecuteScalar();

            //----------------------------------
            // REMOVE
            //----------------------------------

            if (exists > 0)
            {
                SqlCommand del = new SqlCommand(@"
            DELETE FROM Wishlist
            WHERE UserID=@UID AND ProductID=@PID", conn);

                del.Parameters.AddWithValue("@UID", userId);
                del.Parameters.AddWithValue("@PID", productId);

                del.ExecuteNonQuery();

                return false; // removed
            }

            //----------------------------------
            // INSERT
            //----------------------------------

            SqlCommand ins = new SqlCommand(@"
        INSERT INTO Wishlist(UserID,ProductID,AddedDate)
        VALUES(@UID,@PID,GETDATE())", conn);

            ins.Parameters.AddWithValue("@UID", userId);
            ins.Parameters.AddWithValue("@PID", productId);

            ins.ExecuteNonQuery();

            return true; // added
        }
    }

    protected void btnAddToWishlist_Click(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.ToString()));
            return;
        }

        int productId = Convert.ToInt32(Request.QueryString["id"]);
        int userId = Convert.ToInt32(Session["UserID"]);

        bool added = ToggleWishlist(userId, productId);

        //----------------------------------
        // CHANGE ICON
        //----------------------------------

        if (added)
        {
            iconWish.Attributes["class"] = "fas fa-heart"; // filled
            ClientScript.RegisterStartupScript(this.GetType(), "wish",
            "alert('Added to wishlist ❤️');", true);
        }
        else
        {
            iconWish.Attributes["class"] = "far fa-heart"; // outline
            ClientScript.RegisterStartupScript(this.GetType(), "wish",
            "alert('Removed from wishlist');", true);
        }
    }

    private void LoadWishlistIcon(int productId, int userId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand(@"
        SELECT COUNT(*) FROM Wishlist
        WHERE UserID=@UID AND ProductID=@PID", conn);

            cmd.Parameters.AddWithValue("@UID", userId);
            cmd.Parameters.AddWithValue("@PID", productId);

            conn.Open();

            int exists = (int)cmd.ExecuteScalar();

            if (exists > 0)
                iconWish.Attributes["class"] = "fas fa-heart";
            else
                iconWish.Attributes["class"] = "far fa-heart";
        }
    }


    // ================= REVIEW SAVE =================

    private void SaveReview(int productId, int userId, int rating, string reviewText)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"INSERT INTO ProductReviews
            (ProductID,UserID,Rating,ReviewText,CreatedDate)
            VALUES(@PID,@UID,@Rating,@Text,GETDATE())";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.Add("@PID", SqlDbType.Int).Value = productId;
            cmd.Parameters.Add("@UID", SqlDbType.Int).Value = userId;
            cmd.Parameters.Add("@Rating", SqlDbType.Int).Value = rating;
            cmd.Parameters.Add("@Text", SqlDbType.VarChar).Value = reviewText;

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    private void LoadRatingStars(decimal avgRating)
    {
        int fullStars = (int)Math.Floor(avgRating);
        bool halfStar = (avgRating - fullStars) >= 0.5m;
        int emptyStars = 5 - fullStars - (halfStar ? 1 : 0);

        string html = "";

        // full stars
        for (int i = 0; i < fullStars; i++)
            html += "<i class='fas fa-star'></i>";

        // half star
        if (halfStar)
            html += "<i class='fas fa-star-half-alt'></i>";

        // empty stars
        for (int i = 0; i < emptyStars; i++)
            html += "<i class='far fa-star'></i>";

        litRatingStars.Text = html;
    }


    protected void btnSubmitReview_Click(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.ToString()));
            return;
        }

        int productId = Convert.ToInt32(Request.QueryString["id"]);
        int userId = Convert.ToInt32(Session["UserID"]);
        int rating = Convert.ToInt32(hfRating.Value);
        string reviewText = txtReview.Text.Trim();

        if (rating == 0)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "rating",
                "alert('Please select rating');", true);
            return;
        }

        if (reviewText == "")
        {
            ClientScript.RegisterStartupScript(this.GetType(), "review",
                "alert('Write review first');", true);
            return;
        }

        SaveReview(productId, userId, rating, reviewText);

        ClientScript.RegisterStartupScript(this.GetType(), "done",
            "alert('Review submitted! Waiting for admin approval.');", true);

        txtReview.Text = "";
        hfRating.Value = "0";
    }

    private void FillUserData()
    {
        if (Session["UserID"] != null)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = "SELECT FullName,Email FROM Users WHERE UserID=@id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@id", Session["UserID"]);

                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtReviewerName.Text = dr["FullName"].ToString();
                    txtReviewerEmail.Text = dr["Email"].ToString();

                    txtReviewerName.ReadOnly = true;
                    txtReviewerEmail.ReadOnly = true;
                }
            }
        }
        else
        {
            // guest user
            txtReviewerName.ReadOnly = false;
            txtReviewerEmail.ReadOnly = false;

            txtReviewerName.Attributes["placeholder"] = "Enter your name";
            txtReviewerEmail.Attributes["placeholder"] = "Enter your email";

        }
    }

    protected void btnWishRelated_Command(object sender, CommandEventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx?returnUrl=" + Server.UrlEncode(Request.Url.ToString()));
            return;
        }

        int productId = Convert.ToInt32(e.CommandArgument);
        int userId = Convert.ToInt32(Session["UserID"]);

        bool added = ToggleWishlist(userId, productId);

        if (added)
        {
            ScriptManager.RegisterStartupScript(this, GetType(),
            "wish", "alert('Added to wishlist ❤️');", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(),
            "wish", "alert('Removed from wishlist');", true);
        }

        // refresh related products
        LoadRelatedProducts(Convert.ToInt32(Request.QueryString["id"]));
    }
    protected void rptRelatedProducts_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item ||
            e.Item.ItemType == ListItemType.AlternatingItem)
        {
            if (Session["UserID"] == null)
                return;

            int userId = Convert.ToInt32(Session["UserID"]);

            DataRowView row = (DataRowView)e.Item.DataItem;
            int productId = Convert.ToInt32(row["ProductID"]);

            HtmlGenericControl icon =
            (HtmlGenericControl)e.Item.FindControl("iconRelatedWish");

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM Wishlist 
            WHERE UserID=@uid AND ProductID=@pid", con);

                cmd.Parameters.AddWithValue("@uid", userId);
                cmd.Parameters.AddWithValue("@pid", productId);

                con.Open();

                int exists = (int)cmd.ExecuteScalar();

                if (exists > 0)
                    icon.Attributes["class"] = "fas fa-heart";
                else
                    icon.Attributes["class"] = "far fa-heart";
            }
        }
    }

}


