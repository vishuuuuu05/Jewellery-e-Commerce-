using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Text;

public partial class sellerdashboard : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    public string chartLabels = "[]";
    public string chartData = "[]";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["SellerID"] == null)
        {
            Response.Redirect("sellerslogin.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadDashboard();
        }
    }

    private void LoadDashboard()
    {
        int sellerId = Convert.ToInt32(Session["SellerID"]);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //-----------------------------------
            // TOTAL PRODUCTS
            //-----------------------------------

            SqlCommand cmd1 = new SqlCommand(@"
SELECT COUNT(*)
FROM Products P
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid", con);

            cmd1.Parameters.AddWithValue("@sid", sellerId);

            lblTotalProducts.Text = Convert.ToString(cmd1.ExecuteScalar());


            //-----------------------------------
            // TOTAL ORDERS
            //-----------------------------------

            SqlCommand cmd2 = new SqlCommand(@"
SELECT COUNT(DISTINCT O.OrderID)
FROM Orders O
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid", con);

            cmd2.Parameters.AddWithValue("@sid", sellerId);

            lblTotalOrders.Text = Convert.ToString(cmd2.ExecuteScalar());


            //-----------------------------------
            // TOTAL SALES
            //-----------------------------------

            SqlCommand cmd3 = new SqlCommand(@"
SELECT ISNULL(SUM(OI.Price*OI.Quantity),0)
FROM OrderItems OI
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid", con);

            cmd3.Parameters.AddWithValue("@sid", sellerId);

            lblTotalSales.Text = Convert.ToDecimal(cmd3.ExecuteScalar()).ToString("0");


            //-----------------------------------
            // PENDING ORDERS
            //-----------------------------------

            SqlCommand cmd4 = new SqlCommand(@"
SELECT COUNT(*)
FROM Orders O
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
AND O.OrderStatus='Pending'", con);

            cmd4.Parameters.AddWithValue("@sid", sellerId);

            lblPendingOrders.Text = Convert.ToString(cmd4.ExecuteScalar());


            //-----------------------------------
            // TODAY REVENUE
            //-----------------------------------

            SqlCommand today = new SqlCommand(@"
SELECT ISNULL(SUM(OI.Price*OI.Quantity),0)
FROM Orders O
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
AND CAST(O.CreatedDate AS DATE)=CAST(GETDATE() AS DATE)", con);

            today.Parameters.AddWithValue("@sid", sellerId);

            lblTodayRevenue.Text = Convert.ToString(today.ExecuteScalar());


            //-----------------------------------
            // MONTH REVENUE
            //-----------------------------------

            SqlCommand month = new SqlCommand(@"
SELECT ISNULL(SUM(OI.Price*OI.Quantity),0)
FROM Orders O
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
AND MONTH(O.CreatedDate)=MONTH(GETDATE())
AND YEAR(O.CreatedDate)=YEAR(GETDATE())", con);

            month.Parameters.AddWithValue("@sid", sellerId);

            lblMonthRevenue.Text = Convert.ToString(month.ExecuteScalar());


            //-----------------------------------
            // RECENT PRODUCTS
            //-----------------------------------

            SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 5 ProductName,Price,Stock
FROM Products P
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
ORDER BY ProductID DESC", con);

            da.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvRecentProducts.DataSource = dt;
            gvRecentProducts.DataBind();


            //-----------------------------------
            // TOP PRODUCTS
            //-----------------------------------

            SqlDataAdapter da2 = new SqlDataAdapter(@"
SELECT TOP 5
P.ProductName,
SUM(OI.Quantity) TotalSold
FROM OrderItems OI
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
GROUP BY P.ProductName
ORDER BY TotalSold DESC", con);

            da2.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

            DataTable dt2 = new DataTable();
            da2.Fill(dt2);

            gvTopProducts.DataSource = dt2;
            gvTopProducts.DataBind();


            //-----------------------------------
            // TOP CUSTOMERS
            //-----------------------------------

            SqlDataAdapter cust = new SqlDataAdapter(@"
SELECT TOP 5
U.FullName,
COUNT(O.OrderID) TotalOrders
FROM Orders O
INNER JOIN Users U ON O.UserID=U.UserID
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
GROUP BY U.FullName
ORDER BY TotalOrders DESC", con);

            cust.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

            DataTable dt6 = new DataTable();
            cust.Fill(dt6);

            gvTopCustomers.DataSource = dt6;
            gvTopCustomers.DataBind();


            //-----------------------------------
            // LOW STOCK
            //-----------------------------------

            SqlDataAdapter low = new SqlDataAdapter(@"
SELECT ProductName,Stock
FROM Products P
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
AND Stock<=5", con);

            low.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

            DataTable dt4 = new DataTable();
            low.Fill(dt4);

            gvLowStock.DataSource = dt4;
            gvLowStock.DataBind();


            //-----------------------------------
            // LATEST ORDERS
            //-----------------------------------

            SqlDataAdapter latest = new SqlDataAdapter(@"
SELECT TOP 5
O.OrderID,
P.ProductName,
OI.Quantity,
O.OrderStatus
FROM Orders O
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
ORDER BY O.OrderID DESC", con);

            latest.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

            DataTable dt5 = new DataTable();
            latest.Fill(dt5);

            gvLatestOrders.DataSource = dt5;
            gvLatestOrders.DataBind();


            //-----------------------------------
            // MONTHLY SALES CHART
            //-----------------------------------

            SqlCommand chart = new SqlCommand(@"
SELECT
DATENAME(MONTH,O.CreatedDate) MonthName,
SUM(OI.Price*OI.Quantity) Sales
FROM Orders O
INNER JOIN OrderItems OI ON O.OrderID=OI.OrderID
INNER JOIN Products P ON OI.ProductID=P.ProductID
INNER JOIN Shops S ON P.ShopID=S.ShopID
WHERE S.SellerID=@sid
GROUP BY DATENAME(MONTH,O.CreatedDate),MONTH(O.CreatedDate)
ORDER BY MONTH(O.CreatedDate)", con);

            chart.Parameters.AddWithValue("@sid", sellerId);

            SqlDataReader dr = chart.ExecuteReader();

            StringBuilder labels = new StringBuilder();
            StringBuilder data = new StringBuilder();

            labels.Append("[");
            data.Append("[");

            while (dr.Read())
            {
                labels.Append("'" + dr["MonthName"].ToString() + "',");
                data.Append(dr["Sales"].ToString() + ",");
            }

            dr.Close();

            labels.Append("]");
            data.Append("]");

            chartLabels = labels.ToString().Replace(",]", "]");
            chartData = data.ToString().Replace(",]", "]");
        }
    }
}