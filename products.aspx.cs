using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Linq;

public partial class products : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    int pageSize
    {
        get
        {
            if (ddlShow != null)
                return Convert.ToInt32(ddlShow.SelectedValue);

            return 9;
        }
    }
    HashSet<int> wishlistProducts = new HashSet<int>();

    public int PageIndex
    {
        get { return ViewState["PageIndex"] == null ? 0 : (int)ViewState["PageIndex"]; }
        set { ViewState["PageIndex"] = value; }
    }

    //------------------------------------------------
    // PAGE LOAD
    //------------------------------------------------
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PageIndex = 0;
            LoadWishlist();
            LoadSidebarCategories();   // NEW
            LoadProducts(ddlSort.SelectedValue);
        }
        else
        {
            LoadWishlist();
        }
    }

    //------------------------------------------------
    // LOAD SIDEBAR CATEGORY CHECKBOX
    //------------------------------------------------
    private void LoadSidebarCategories()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
        SELECT TOP 4 Category
        FROM Products
        WHERE IsActive = 1
        GROUP BY Category
        ORDER BY COUNT(*) DESC", con);

            chkCategory.DataSource = cmd.ExecuteReader();
            chkCategory.DataTextField = "Category";
            chkCategory.DataValueField = "Category";
            chkCategory.DataBind();
        }
    }
    //------------------------------------------------
    // LOAD WISHLIST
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

    //------------------------------------------------
    // LOAD PRODUCTS (FULL FILTER SUPPORT)
    //------------------------------------------------
    private void LoadProducts(string sort)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            string orderBy = "p.CreatedDate DESC";
            if (sort == "priceLow") orderBy = "p.Price ASC";
            if (sort == "priceHigh") orderBy = "p.Price DESC";

            string query = @"
SELECT 
p.ProductID,
p.ProductName,
p.Price,
ISNULL(p.OldPrice, p.Price + 1000) AS OldPrice,
p.Category,
p.Size,
p.Weight,
ISNULL(
 (SELECT TOP 1 ImageURL FROM ProductImages 
  WHERE ProductID=p.ProductID 
  ORDER BY IsPrimary DESC),
'/images/no-image.png') ImageURL,

(SELECT TOP 1 ImageURL FROM ProductImages 
 WHERE ProductID=p.ProductID 
 AND IsPrimary=0
 ORDER BY ImageID ASC) HoverImage

FROM Products p
WHERE p.IsActive=1
";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            //--------------------------------
            // SHOP FILTER
            //--------------------------------
            string shopId = Request.QueryString["shopid"];
            int shopIdInt;

            if (!string.IsNullOrEmpty(shopId) && int.TryParse(shopId, out shopIdInt))
            {
                query += " AND p.ShopID = @shopId";
                cmd.Parameters.AddWithValue("@shopId", shopIdInt);
            }

            //--------------------------------
            // CATEGORY FILTER (QUERYSTRING)
            //--------------------------------
            string catId = Request.QueryString["catid"];
            int catIdInt;

            if (!string.IsNullOrEmpty(catId) && int.TryParse(catId, out catIdInt))
            {
                string catQuery = "SELECT CategoryName FROM Categories WHERE CategoryID=@cid";
                SqlCommand catCmd = new SqlCommand(catQuery, con);
                catCmd.Parameters.AddWithValue("@cid", catIdInt);

                object catNameObj = catCmd.ExecuteScalar();

                if (catNameObj != null)
                {
                    query += " AND p.Category LIKE @catName";
                    cmd.Parameters.AddWithValue("@catName", "%" + catNameObj.ToString() + "%");
                }
            }

            //--------------------------------
            // SEARCH FILTER
            //--------------------------------
            string search = Request.QueryString["search"];
            if (!string.IsNullOrEmpty(search))
            {
                query += " AND (p.ProductName LIKE @search OR p.Category LIKE @search)";
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
            }

            //--------------------------------
            // SIDEBAR CATEGORY FILTER
            //--------------------------------
            var selectedCategories = chkCategory.Items.Cast<ListItem>()
                .Where(i => i.Selected)
                .Select(i => i.Value)
                .ToList();

            if (selectedCategories.Count > 0)
            {
                query += " AND p.Category IN (" +
                         string.Join(",", selectedCategories.Select((s, i) => "@cat" + i)) + ")";

                for (int i = 0; i < selectedCategories.Count; i++)
                {
                    cmd.Parameters.AddWithValue("@cat" + i, selectedCategories[i]);
                }
            }

            //--------------------------------
            // SIZE FILTER
            //--------------------------------
            //--------------------------------
            // SIZE FILTER (TEXTBOX BASED)
            //--------------------------------
            //--------------------------------
            // SIZE FILTER (CORRECT MATCH)
            //--------------------------------
            if (!string.IsNullOrEmpty(txtSizeFilter.Text))
            {
                string[] sizes = txtSizeFilter.Text.Split(',');

                query += " AND (";

                for (int i = 0; i < sizes.Length; i++)
                {
                    if (i > 0) query += " OR ";

                    query += "(',' + p.Size + ',') LIKE @size" + i;

                    cmd.Parameters.AddWithValue(
                        "@size" + i,
                        "%," + sizes[i].Trim() + ",%"
                    );
                }

                query += ")";
            }


            //--------------------------------
            // PRICE FILTER
            //--------------------------------
            decimal minPrice, maxPrice;

            if (decimal.TryParse(txtMinPrice.Text, out minPrice))
            {
                query += " AND p.Price >= @minPrice";
                cmd.Parameters.AddWithValue("@minPrice", minPrice);
            }

            if (decimal.TryParse(txtMaxPrice.Text, out maxPrice))
            {
                query += " AND p.Price <= @maxPrice";
                cmd.Parameters.AddWithValue("@maxPrice", maxPrice);
            }

            //--------------------------------
            // WEIGHT FILTER
            //--------------------------------
            foreach (ListItem item in chkWeight.Items)
            {
                if (item.Selected)
                {
                    if (item.Value == "1-5g")
                        query += " AND p.Weight BETWEEN 1 AND 5";

                    if (item.Value == "5-10g")
                        query += " AND p.Weight BETWEEN 5 AND 10";

                    if (item.Value == "10-20g")
                        query += " AND p.Weight BETWEEN 10 AND 20";
                }
            }

            //--------------------------------
            // RATING FILTER
            //--------------------------------
            if (!string.IsNullOrEmpty(rblRating.SelectedValue))
            {
                query += @" AND 
(
SELECT AVG(CAST(Rating AS FLOAT)) 
FROM ProductReviews 
WHERE ProductID = p.ProductID 
AND IsApproved=1
) >= @rating";

                cmd.Parameters.AddWithValue("@rating",
                    Convert.ToInt32(rblRating.SelectedValue));
            }

            //--------------------------------
            // SORT + PAGINATION
            //--------------------------------
            query += @"
ORDER BY " + orderBy + @"
OFFSET @offset ROWS
FETCH NEXT @pageSize ROWS ONLY";

            cmd.CommandText = query;

            cmd.Parameters.AddWithValue("@offset", PageIndex * pageSize);
            cmd.Parameters.AddWithValue("@pageSize", pageSize);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptProducts.DataSource = dt;
            rptProducts.DataBind();

            lblPage.Text = "Page " + (PageIndex + 1);
            btnPrev.Enabled = PageIndex > 0;
            btnNext.Enabled = dt.Rows.Count == pageSize;
        }
    }

    //------------------------------------------------
    // FILTER BUTTON
    //------------------------------------------------
    protected void btnFilter_Click(object sender, EventArgs e)
    {
        PageIndex = 0;
        LoadProducts(ddlSort.SelectedValue);
    }

    //------------------------------------------------
    // SORT + PAGINATION
    //------------------------------------------------
    protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
    {
        PageIndex = 0;
        LoadProducts(ddlSort.SelectedValue);
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        PageIndex++;
        LoadProducts(ddlSort.SelectedValue);
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        if (PageIndex > 0) PageIndex--;
        LoadProducts(ddlSort.SelectedValue);
    }

    //------------------------------------------------
    // WISHLIST
    //------------------------------------------------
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
            LoadProducts(ddlSort.SelectedValue);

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

    protected void ddlShow_SelectedIndexChanged(object sender, EventArgs e)
    {
        PageIndex = 0;
        LoadProducts(ddlSort.SelectedValue);
    }
}