using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class orders : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadSellerOrders();
        }
    }

    private void LoadSellerOrders()
    {
        int sellerId = Convert.ToInt32(Session["SellerID"]);

        using (SqlConnection con = new SqlConnection(cs))
        {

            SqlDataAdapter da = new SqlDataAdapter(@"

SELECT 
O.OrderID,
P.ProductName,
OI.Quantity,
OI.Price,
(OI.Quantity * OI.Price) AS Total,
O.OrderStatus,
O.CreatedDate,

SA.FirstName,
SA.LastName,
SA.Address,
SA.City,
SA.State,
SA.Zipcode,
SA.Phone

FROM Orders O

INNER JOIN OrderItems OI ON O.OrderID = OI.OrderID
INNER JOIN Products P ON OI.ProductID = P.ProductID
INNER JOIN Shops S ON P.ShopID = S.ShopID
LEFT JOIN ShippingAddresses SA ON O.OrderID = SA.OrderID

WHERE S.SellerID = @sid

ORDER BY O.OrderID DESC

", con);

            da.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvOrders.DataSource = dt;
            gvOrders.DataBind();
        }
    }

    // FILTER ORDERS

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        int sellerId = Convert.ToInt32(Session["SellerID"]);

        using (SqlConnection con = new SqlConnection(cs))
        {

            SqlDataAdapter da = new SqlDataAdapter(@"

SELECT 
O.OrderID,
P.ProductName,
OI.Quantity,
OI.Price,
(OI.Quantity * OI.Price) AS Total,
O.OrderStatus,
O.CreatedDate,

SA.FirstName,
SA.LastName,
SA.Address,
SA.City,
SA.State,
SA.Zipcode,
SA.Phone

FROM Orders O

INNER JOIN OrderItems OI ON O.OrderID = OI.OrderID
INNER JOIN Products P ON OI.ProductID = P.ProductID
INNER JOIN Shops S ON P.ShopID = S.ShopID
LEFT JOIN ShippingAddresses SA ON O.OrderID = SA.OrderID

WHERE S.SellerID=@sid
AND CAST(O.CreatedDate AS DATE) BETWEEN @from AND @to

ORDER BY O.OrderID DESC

", con);

            da.SelectCommand.Parameters.AddWithValue("@sid", sellerId);
            da.SelectCommand.Parameters.AddWithValue("@from", txtFromDate.Text);
            da.SelectCommand.Parameters.AddWithValue("@to", txtToDate.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvOrders.DataSource = dt;
            gvOrders.DataBind();

            ViewState["OrderData"] = dt;
        }
    }


    // EXPORT EXCEL

    protected void btnExport_Click(object sender, EventArgs e)
    {

        DataTable dt = ViewState["OrderData"] as DataTable;

        if (dt == null)
        {
            LoadSellerOrders();
            return;
        }

        Response.Clear();
        Response.Buffer = true;

        Response.AddHeader("content-disposition",
        "attachment;filename=SellerOrders.xls");

        Response.Charset = "";
        Response.ContentType = "application/vnd.ms-excel";

        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);

        GridView gv = new GridView();
        gv.DataSource = dt;
        gv.DataBind();

        gv.RenderControl(hw);

        Response.Output.Write(sw.ToString());
        Response.Flush();
        Response.End();
    }

    public override void VerifyRenderingInServerForm(System.Web.UI.Control control)
    {
    }
}