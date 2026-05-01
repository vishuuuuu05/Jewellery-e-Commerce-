using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Collections.Generic;

public partial class cart : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        // GuestID generate only once
        if (Session["GuestID"] == null)
            Session["GuestID"] = Guid.NewGuid().ToString();

        if (!IsPostBack)
            LoadCart();
    }

    // ================= LOAD CART =================

    private void LoadCart()
    {
        object userId = Session["UserID"];
        string guestId = Session["GuestID"].ToString();

        using (SqlConnection con = new SqlConnection(cs))
        {
            string query;

            // Separate logic to avoid NULL comparison issues
            if (userId != null)
            {
                query = @"
SELECT 
c.CartID,
p.ProductName,
p.Price,
p.Stock,
c.Quantity,
c.Variation,
(SELECT TOP 1 ImageURL 
 FROM ProductImages 
 WHERE ProductID=p.ProductID AND IsPrimary=1) ImageURL
FROM ShoppingCart c
JOIN Products p ON c.ProductID=p.ProductID
WHERE c.UserID=@uid";
            }
            else
            {
                query = @"
SELECT 
c.CartID,
p.ProductName,
p.Price,
p.Stock,
c.Quantity,
c.Variation,
(SELECT TOP 1 ImageURL 
 FROM ProductImages 
 WHERE ProductID=p.ProductID AND IsPrimary=1) ImageURL
FROM ShoppingCart c
JOIN Products p ON c.ProductID=p.ProductID
WHERE c.GuestID=@guest";
            }

            SqlCommand cmd = new SqlCommand(query, con);

            if (userId != null)
                cmd.Parameters.AddWithValue("@uid", userId);
            else
                cmd.Parameters.AddWithValue("@guest", guestId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptCart.DataSource = dt;
            rptCart.DataBind();

            // Calculate grand total
            decimal total = 0;

            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["Price"]) *
                         Convert.ToInt32(row["Quantity"]);
            }

            litGrandTotal.Text = total.ToString("0.00");
        }
    }

    // ================= REMOVE ITEM =================

    protected void rptCart_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "remove")
        {
            int cartId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ShoppingCart WHERE CartID=@id", con);

                cmd.Parameters.AddWithValue("@id", cartId);
                cmd.ExecuteNonQuery();
            }

            LoadCart();
        }
    }

    // ================= AJAX QUANTITY UPDATE =================

    [WebMethod]
    public static void UpdateCartQuantity(int cartId, int qty)
    {
        string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Get stock
            SqlCommand stockCmd = new SqlCommand(@"
SELECT p.Stock
FROM ShoppingCart c
JOIN Products p ON c.ProductID=p.ProductID
WHERE c.CartID=@id", con);

            stockCmd.Parameters.AddWithValue("@id", cartId);

            object stockObj = stockCmd.ExecuteScalar();
            if (stockObj == null) return;

            int stock = Convert.ToInt32(stockObj);

            if (qty > stock) qty = stock;
            if (qty <= 0) qty = 1;

            SqlCommand cmd = new SqlCommand(@"
UPDATE ShoppingCart
SET Quantity=@q
WHERE CartID=@id", con);

            cmd.Parameters.AddWithValue("@q", qty);
            cmd.Parameters.AddWithValue("@id", cartId);

            cmd.ExecuteNonQuery();
        }
    }

    // ================= SELECTED ITEMS =================

    [WebMethod]
    public static void SetSelectedCart(List<int> cartIds)
    {
        System.Web.HttpContext.Current.Session["SelectedCart"] = cartIds;
    }
}