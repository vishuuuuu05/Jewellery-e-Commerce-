using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserMasterPage : System.Web.UI.MasterPage
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadWishlistCount();
            LoadCartCount();
            LoadTopShops();
            LoadCategories();
            LoadFooterBlogs();
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string keyword = txtSearch.Text.Trim();

        if (!string.IsNullOrEmpty(keyword))
        {
            Response.Redirect("products.aspx?search=" + Server.UrlEncode(keyword));
        }
    }

    private void LoadWishlistCount()
    {
        if (Session["UserID"] == null)
        {
            lblWishlistCount.Text = "0";
            return;
        }

        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = "SELECT COUNT(*) FROM Wishlist WHERE UserID=@uid";
            SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

            con.Open();
            int count = (int)cmd.ExecuteScalar();

            lblWishlistCount.Text = count.ToString();
        }
    }
    private void LoadCartCount()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = "";

            if (Session["UserID"] != null)
            {
                query = "SELECT SUM(Quantity) FROM ShoppingCart WHERE UserID=@uid";
            }
            else if (Session["GuestID"] != null)
            {
                query = "SELECT SUM(Quantity) FROM ShoppingCart WHERE GuestID=@gid";
            }
            else
            {
                lblCartCount.Text = "0";
                return;
            }

            SqlCommand cmd = new SqlCommand(query, con);

            if (Session["UserID"] != null)
                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);
            else
                cmd.Parameters.AddWithValue("@gid", Session["GuestID"]);

            con.Open();

            object result = cmd.ExecuteScalar();

            lblCartCount.Text = result != DBNull.Value && result != null
                ? result.ToString()
                : "0";
        }
    }

    private void LoadTopShops()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
SELECT TOP 6 ShopID, ShopName
FROM Shops
WHERE IsActive = 1
ORDER BY CreatedDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptTopShops.DataSource = dt;
            rptTopShops.DataBind();
        }
    }

    private void LoadCategories()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
SELECT CategoryID, CategoryName
FROM Categories
WHERE IsActive = 1
AND ParentCategoryID IS NULL
ORDER BY CategoryName";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptCategories.DataSource = dt;
            rptCategories.DataBind();
        }
    }

    private void LoadFooterBlogs()
    {
        string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
SELECT TOP 3 BlogID, Title, BlogImage
FROM Blogs
WHERE IsActive = 1
ORDER BY CreatedDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptFooterBlogs.DataSource = dt;
            rptFooterBlogs.DataBind();
        }
    }

}
