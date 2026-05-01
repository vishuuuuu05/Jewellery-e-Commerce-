using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class manageproducts : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["SellerID"] == null)
            Response.Redirect("SellersLogin.aspx");

        if (!IsPostBack)
            LoadProducts();
    }

    //------------------------------------------------

    private void LoadProducts()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"

            SELECT 
            P.ProductID,
            P.ProductName,
            P.Price,
            P.Stock,
           
            PI.ImageURL

            FROM Products P

            LEFT JOIN ProductImages PI
            ON P.ProductID = PI.ProductID
            AND PI.IsPrimary = 1

            INNER JOIN Shops S ON P.ShopID = S.ShopID
            INNER JOIN Sellers Sel ON S.SellerID = Sel.SellerID

            WHERE Sel.UserID = @uid

            ORDER BY P.ProductID DESC

            ", con);

            da.SelectCommand.Parameters.AddWithValue("@uid", Session["SellerID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvProducts.DataSource = dt;
            gvProducts.DataBind();
        }
    }

    //------------------------------------------------

    protected void gvProducts_RowCommand(object sender,
        System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int productID = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "DeleteProduct")
        {
            DeleteProduct(productID);
        }

        if (e.CommandName == "EditProduct")
        {
            Response.Redirect("editproduct.aspx?id=" + productID);
        }

        if (e.CommandName == "VisitProduct")
        {
            Response.Redirect("../singleproduct.aspx?id=" + productID);
        }
    }

    //------------------------------------------------

    private void DeleteProduct(int productID)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlTransaction tran = con.BeginTransaction();

            try
            {
                // 1️⃣ Delete from ShoppingCart
                SqlCommand cart = new SqlCommand(
                    "DELETE FROM ShoppingCart WHERE ProductID=@id", con, tran);

                cart.Parameters.AddWithValue("@id", productID);
                cart.ExecuteNonQuery();


                // 2️⃣ Delete from Wishlist (agar hai to)
                SqlCommand wish = new SqlCommand(
                    "DELETE FROM Wishlist WHERE ProductID=@id", con, tran);

                wish.Parameters.AddWithValue("@id", productID);
                wish.ExecuteNonQuery();


                // 3️⃣ Delete from ProductImages
                SqlCommand img = new SqlCommand(
                    "DELETE FROM ProductImages WHERE ProductID=@id", con, tran);

                img.Parameters.AddWithValue("@id", productID);
                img.ExecuteNonQuery();


                // 4️⃣ Finally delete Product
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Products WHERE ProductID=@id", con, tran);

                cmd.Parameters.AddWithValue("@id", productID);
                cmd.ExecuteNonQuery();


                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        LoadProducts();
    }
}