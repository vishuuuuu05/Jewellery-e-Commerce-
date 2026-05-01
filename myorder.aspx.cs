using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class myorder : System.Web.UI.Page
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
            LoadOrders();
    }

    private void LoadOrders()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"

SELECT *
FROM Orders
WHERE UserID=@uid
ORDER BY OrderID DESC
";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptOrders.DataSource = dt;
            rptOrders.DataBind();
        }
    }

    protected void rptOrders_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item ||
            e.Item.ItemType == ListItemType.AlternatingItem)
        {
            DataRowView row = (DataRowView)e.Item.DataItem;

            int orderId = Convert.ToInt32(row["OrderID"]);
            string status = row["OrderStatus"].ToString();

            //------------------------------------------------
            // LOAD ITEMS
            //------------------------------------------------

            Repeater rptItems =
                (Repeater)e.Item.FindControl("rptItems");

            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"

SELECT 
oi.*,
p.ProductName,

ISNULL(
(SELECT TOP 1 ImageURL
 FROM ProductImages
 WHERE ProductID=p.ProductID),
'/images/no-image.png') ImageURL

FROM OrderItems oi
JOIN Products p ON oi.ProductID=p.ProductID

WHERE oi.OrderID=@oid
";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@oid", orderId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                rptItems.DataSource = dt;
                rptItems.DataBind();
            }

            //------------------------------------------------
            // PROGRESS BAR
            //------------------------------------------------

            System.Web.UI.HtmlControls.HtmlGenericControl bar =
            (System.Web.UI.HtmlControls.HtmlGenericControl)
            e.Item.FindControl("progressBar");

            int progress = 0;

            switch (status)
            {
                case "Pending": progress = 20; break;
                case "Processing": progress = 40; break;
                case "Shipped": progress = 70; break;
                case "Delivered": progress = 100; break;
                case "Cancelled": progress = 100; break;
            }

            bar.Attributes["style"] = "width:" + progress + "%";

            LinkButton btnCancel = (LinkButton)e.Item.FindControl("btnCancel");

            if (btnCancel != null)
            {
                status = status.ToLower();

                if (status == "pending" || status == "processing")
                {
                    btnCancel.Visible = true;
                }
                else
                {
                    btnCancel.Visible = false;
                }
            }
        }
    }

    protected void rptOrders_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "cancel")
        {
            int orderId = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(@"
UPDATE Orders
SET OrderStatus='Cancelled'
WHERE OrderID=@oid
AND UserID=@uid
AND OrderStatus NOT IN ('Shipped','Delivered')", con);

                cmd.Parameters.AddWithValue("@oid", orderId);
                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);

                cmd.ExecuteNonQuery();
            }

            LoadOrders();
        }
    }


}