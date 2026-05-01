using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

public partial class checkout : System.Web.UI.Page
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
            LoadCheckout();
    }

    //-----------------------------------------
    // LOAD SELECTED CART ITEMS
    //-----------------------------------------

    private void LoadCheckout()
    {
        List<int> selectedCart = Session["SelectedCart"] as List<int>;

        if (selectedCart == null || selectedCart.Count == 0)
        {
            Response.Redirect("cart.aspx");
            return;
        }

        string ids = string.Join(",", selectedCart);

        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"
            SELECT 
            c.CartID,
            p.ProductID,
            p.ProductName,
            p.Price,
            c.Quantity
            FROM ShoppingCart c
            JOIN Products p ON c.ProductID = p.ProductID
            WHERE c.UserID=@UID
            AND c.CartID IN (" + ids + ")";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UID", Session["UserID"]);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);

            if (dt.Rows.Count == 0)
            {
                Response.Redirect("cart.aspx");
                return;
            }

            rptCheckout.DataSource = dt;
            rptCheckout.DataBind();

            decimal total = 0;

            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["Price"]) *
                         Convert.ToInt32(row["Quantity"]);
            }

            litTotal.Text = total.ToString("0.00");
        }
    }

    //-----------------------------------------
    // PLACE ORDER
    //-----------------------------------------

    protected void btnPlaceOrder_Click(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        List<int> selectedCart = Session["SelectedCart"] as List<int>;

        if (selectedCart == null || selectedCart.Count == 0)
        {
            Response.Redirect("cart.aspx");
            return;
        }

        string ids = string.Join(",", selectedCart);

        int userId = Convert.ToInt32(Session["UserID"]);

        using (SqlConnection conn = new SqlConnection(cs))
        {
            conn.Open();

            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                //---------------------------------
                // GET CART ITEMS
                //---------------------------------

                SqlCommand cartCmd = new SqlCommand(@"
                SELECT 
                sc.CartID,
                sc.ProductID,
                p.Price,
                sc.Quantity,
                p.Stock
                FROM ShoppingCart sc
                JOIN Products p ON sc.ProductID = p.ProductID
                WHERE sc.UserID=@UID
                AND sc.CartID IN (" + ids + ")", conn, tran);

                cartCmd.Parameters.AddWithValue("@UID", userId);

                DataTable cart = new DataTable();
                new SqlDataAdapter(cartCmd).Fill(cart);

                if (cart.Rows.Count == 0)
                    throw new Exception("No items found.");

                //---------------------------------
                // CHECK STOCK
                //---------------------------------

                foreach (DataRow r in cart.Rows)
                {
                    int stock = Convert.ToInt32(r["Stock"]);
                    int qty = Convert.ToInt32(r["Quantity"]);

                    if (qty > stock)
                        throw new Exception("Product stock not available.");
                }

                //---------------------------------
                // TOTAL
                //---------------------------------

                decimal total = 0;

                foreach (DataRow r in cart.Rows)
                {
                    total += Convert.ToDecimal(r["Price"]) *
                             Convert.ToInt32(r["Quantity"]);
                }

                //---------------------------------
                // CREATE ORDER
                //---------------------------------

                SqlCommand orderCmd = new SqlCommand(@"
                INSERT INTO Orders(UserID,TotalAmount,PaymentMethod)
                OUTPUT INSERTED.OrderID
                VALUES(@UID,@Total,'COD')", conn, tran);

                orderCmd.Parameters.AddWithValue("@UID", userId);
                orderCmd.Parameters.AddWithValue("@Total", total);

                int orderId = (int)orderCmd.ExecuteScalar();

                //---------------------------------
                // ORDER ITEMS
                //---------------------------------

                foreach (DataRow r in cart.Rows)
                {
                    int productId = Convert.ToInt32(r["ProductID"]);
                    int qty = Convert.ToInt32(r["Quantity"]);
                    decimal price = Convert.ToDecimal(r["Price"]);

                    SqlCommand itemCmd = new SqlCommand(@"
                    INSERT INTO OrderItems
                    (OrderID,ProductID,Price,Quantity)
                    VALUES(@OID,@PID,@Price,@Qty)", conn, tran);

                    itemCmd.Parameters.AddWithValue("@OID", orderId);
                    itemCmd.Parameters.AddWithValue("@PID", productId);
                    itemCmd.Parameters.AddWithValue("@Price", price);
                    itemCmd.Parameters.AddWithValue("@Qty", qty);

                    itemCmd.ExecuteNonQuery();

                    //---------------------------------
                    // REDUCE STOCK
                    //---------------------------------

                    SqlCommand stockCmd = new SqlCommand(@"
                    UPDATE Products
                    SET Stock = Stock - @Qty
                    WHERE ProductID=@PID", conn, tran);

                    stockCmd.Parameters.AddWithValue("@Qty", qty);
                    stockCmd.Parameters.AddWithValue("@PID", productId);

                    stockCmd.ExecuteNonQuery();
                }

                //---------------------------------
                // SHIPPING ADDRESS
                //---------------------------------

                SqlCommand addCmd = new SqlCommand(@"
                INSERT INTO ShippingAddresses
                (OrderID,FirstName,LastName,Address,City,State,Zipcode,Phone)
                VALUES
                (@OID,@FN,@LN,@ADD,@City,@State,@Zip,@Phone)", conn, tran);

                addCmd.Parameters.AddWithValue("@OID", orderId);
                addCmd.Parameters.AddWithValue("@FN", txtFirstName.Text.Trim());
                addCmd.Parameters.AddWithValue("@LN", txtLastName.Text.Trim());
                addCmd.Parameters.AddWithValue("@ADD", txtAddress.Text.Trim());
                addCmd.Parameters.AddWithValue("@City", txtCity.Text.Trim());
                addCmd.Parameters.AddWithValue("@State", txtState.Text.Trim());
                addCmd.Parameters.AddWithValue("@Zip", txtZip.Text.Trim());
                addCmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());

                addCmd.ExecuteNonQuery();

                //---------------------------------
                // CLEAR CART
                //---------------------------------

                SqlCommand clearCmd = new SqlCommand(
                "DELETE FROM ShoppingCart WHERE UserID=@UID AND CartID IN (" + ids + ")",
                conn, tran);

                clearCmd.Parameters.AddWithValue("@UID", userId);

                clearCmd.ExecuteNonQuery();

                //---------------------------------
                // SESSION CLEAR
                //---------------------------------

                Session["SelectedCart"] = null;

                tran.Commit();

                Response.Redirect("thankyou.aspx?order=" + orderId);
            }
            catch (Exception ex)
            {
                tran.Rollback();
                Response.Write("<h2>Error:</h2>" + ex.Message);
            }
        }
    }
}