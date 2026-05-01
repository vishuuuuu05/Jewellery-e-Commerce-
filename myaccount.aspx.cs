using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class myaccount : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        //------------------------------------------------
        // LOGIN PROTECTION
        //------------------------------------------------

        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadDashboard();
            LoadUserInfo();
        }
    }

    //------------------------------------------------
    // DASHBOARD COUNTS
    //------------------------------------------------

    private void LoadDashboard()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            int userId = Convert.ToInt32(Session["UserID"]);

            //------------------------------------------------
            // ORDERS
            //------------------------------------------------

            SqlCommand orders = new SqlCommand(
                "SELECT COUNT(*) FROM Orders WHERE UserID=@uid", con);

            orders.Parameters.AddWithValue("@uid", userId);

            litOrders.Text = orders.ExecuteScalar().ToString();


            //------------------------------------------------
            // WISHLIST
            //------------------------------------------------

            SqlCommand wish = new SqlCommand(
                "SELECT COUNT(*) FROM Wishlist WHERE UserID=@uid", con);

            wish.Parameters.AddWithValue("@uid", userId);

            litWishlist.Text = wish.ExecuteScalar().ToString();


            //------------------------------------------------
            // CART
            //------------------------------------------------

            SqlCommand cart = new SqlCommand(
                "SELECT COUNT(*) FROM ShoppingCart WHERE UserID=@uid", con);

            cart.Parameters.AddWithValue("@uid", userId);

            litCart.Text = cart.ExecuteScalar().ToString();
        }
    }

    //------------------------------------------------
    // USER INFO
    //------------------------------------------------

    private void LoadUserInfo()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = @"SELECT FullName,Email,Phone 
                         FROM Users 
                         WHERE UserID=@id";

            SqlCommand cmd = new SqlCommand(q, con);

            cmd.Parameters.AddWithValue("@id", Session["UserID"]);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                litName.Text = dr["FullName"].ToString();
                litEmail.Text = dr["Email"].ToString();
                litPhone.Text = dr["Phone"].ToString();
            }
        }
    }

    //------------------------------------------------
    // LOGOUT
    //------------------------------------------------

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();

        Response.Redirect("login.aspx");
    }
}
