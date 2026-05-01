using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public partial class dashboard : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    public string orderStatusData = "[0,0,0,0]";
    public string monthLabels = "[]";
    public string monthRevenue = "[]";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadStats();
            LoadTopShops();
            LoadTopProducts();
            LoadTopSellers();
            LoadTopCustomers();
            LoadCharts();
        }
    }

    void LoadStats()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            lblUsers.Text = Execute(con, "SELECT COUNT(*) FROM Users");
            lblSellers.Text = Execute(con, "SELECT COUNT(*) FROM Sellers");
            lblShops.Text = Execute(con, "SELECT COUNT(*) FROM Shops");
            lblProducts.Text = Execute(con, "SELECT COUNT(*) FROM Products");
            lblOrders.Text = Execute(con, "SELECT COUNT(*) FROM Orders");

            lblPendingOrders.Text = Execute(con,
                "SELECT COUNT(*) FROM Orders WHERE OrderStatus='Pending'");

            lblPendingSellers.Text = Execute(con,
                "SELECT COUNT(*) FROM Sellers WHERE IsApproved=0");

            SqlCommand cmd = new SqlCommand(
                "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders", con);

            lblRevenue.Text = Convert.ToDecimal(cmd.ExecuteScalar()).ToString("0.00");
        }
    }

    string Execute(SqlConnection con, string q)
    {
        SqlCommand cmd = new SqlCommand(q, con);
        return cmd.ExecuteScalar().ToString();
    }

    void LoadTopShops()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 5
s.ShopName,
COUNT(oi.OrderItemID) TotalOrders,
SUM(oi.Price*oi.Quantity) Revenue
FROM OrderItems oi
JOIN Products p ON oi.ProductID=p.ProductID
JOIN Shops s ON p.ShopID=s.ShopID
GROUP BY s.ShopName
ORDER BY Revenue DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            gvTopShops.DataSource = dt;
            gvTopShops.DataBind();
        }
    }

    void LoadTopProducts()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 5
p.ProductName,
s.ShopName,
SUM(oi.Quantity) TotalSold
FROM OrderItems oi
JOIN Products p ON oi.ProductID=p.ProductID
JOIN Shops s ON p.ShopID=s.ShopID
GROUP BY p.ProductName,s.ShopName
ORDER BY TotalSold DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            gvTopProducts.DataSource = dt;
            gvTopProducts.DataBind();
        }
    }

    void LoadTopSellers()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 5
u.FullName,
s.ShopName,
SUM(oi.Price*oi.Quantity) Revenue
FROM OrderItems oi
JOIN Products p ON oi.ProductID=p.ProductID
JOIN Shops s ON p.ShopID=s.ShopID
JOIN Sellers se ON s.SellerID=se.SellerID
JOIN Users u ON se.UserID=u.UserID
GROUP BY u.FullName,s.ShopName
ORDER BY Revenue DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            gvTopSellers.DataSource = dt;
            gvTopSellers.DataBind();
        }
    }

    void LoadTopCustomers()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 5
u.FullName,
COUNT(o.OrderID) Orders
FROM Orders o
JOIN Users u ON o.UserID=u.UserID
GROUP BY u.FullName
ORDER BY Orders DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            gvTopCustomers.DataSource = dt;
            gvTopCustomers.DataBind();
        }
    }

    void LoadCharts()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
SELECT
SUM(CASE WHEN OrderStatus='Pending' THEN 1 ELSE 0 END),
SUM(CASE WHEN OrderStatus='Processing' THEN 1 ELSE 0 END),
SUM(CASE WHEN OrderStatus='Shipped' THEN 1 ELSE 0 END),
SUM(CASE WHEN OrderStatus='Delivered' THEN 1 ELSE 0 END)
FROM Orders", con);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                orderStatusData = "[" +
                    dr[0] + "," +
                    dr[1] + "," +
                    dr[2] + "," +
                    dr[3] + "]";
            }

            dr.Close();

            SqlCommand m = new SqlCommand(@"
SELECT DATENAME(MONTH,CreatedDate),
SUM(TotalAmount)
FROM Orders
GROUP BY DATENAME(MONTH,CreatedDate),MONTH(CreatedDate)
ORDER BY MONTH(CreatedDate)", con);

            SqlDataReader r = m.ExecuteReader();

            StringBuilder labels = new StringBuilder("[");
            StringBuilder data = new StringBuilder("[");

            while (r.Read())
            {
                labels.Append("'" + r[0].ToString() + "',");
                data.Append(r[1].ToString() + ",");
            }

            labels.Append("]");
            data.Append("]");

            monthLabels = labels.ToString().Replace(",]", "]");
            monthRevenue = data.ToString().Replace(",]", "]");
        }
    }
}