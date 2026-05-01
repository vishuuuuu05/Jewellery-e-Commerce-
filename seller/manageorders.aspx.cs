using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Text;
using System.Web.UI;

public partial class manageorders : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["SellerID"] == null)
        {
            Response.Redirect("sellerslogin.aspx");
            return;
        }

        if (!IsPostBack)
        {
            LoadOrders();
        }
    }

    //----------------------------------------
    // LOAD SELLER ORDERS
    //----------------------------------------

    private void LoadOrders()
    {
        try
        {
            int sellerId = Convert.ToInt32(Session["SellerID"]);

            using (SqlConnection con = new SqlConnection(cs))
            {
                // First check if seller has any shops
                string checkShops = "SELECT COUNT(*) FROM Shops WHERE SellerID = @sid";
                SqlCommand cmdCheck = new SqlCommand(checkShops, con);
                cmdCheck.Parameters.AddWithValue("@sid", sellerId);

                con.Open();
                int shopCount = (int)cmdCheck.ExecuteScalar();
                con.Close();

                if (shopCount == 0)
                {
                    ShowMessage("You don't have any shops yet. Please create a shop first.", "info");
                    return;
                }

                // Load orders
                string query = @"
                    SELECT DISTINCT
                        O.OrderID,
                        ISNULL(P.ProductName, 'Product Not Available') as ProductName,
                        OI.Quantity,
                        OI.Price,
                        ISNULL(O.OrderStatus, 'Pending') as OrderStatus,
                        O.CreatedDate
                    FROM OrderItems OI
                    INNER JOIN Orders O ON OI.OrderID = O.OrderID
                    LEFT JOIN Products P ON OI.ProductID = P.ProductID
                    INNER JOIN Shops S ON P.ShopID = S.ShopID
                    WHERE S.SellerID = @sid
                    ORDER BY O.OrderID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@sid", sellerId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("No orders found for your shop yet.", "info");
                }

                gvManageOrders.DataSource = dt;
                gvManageOrders.DataBind();
            }
        }
        catch (Exception ex)
        {
            ShowMessage("Error loading orders: " + ex.Message, "error");
        }
    }

    //----------------------------------------
    // SHOW MESSAGE
    //----------------------------------------

    private void ShowMessage(string message, string type)
    {
        lblMessage.Text = message;
        lblMessage.Visible = true;

        switch (type)
        {
            case "success":
                lblMessage.CssClass = "message-box message-success";
                break;
            case "error":
                lblMessage.CssClass = "message-box message-error";
                break;
            default:
                lblMessage.CssClass = "message-box message-info";
                break;
        }
    }

    //----------------------------------------
    // ROW DATA BOUND - SET CURRENT STATUS
    //----------------------------------------

    protected void gvManageOrders_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            DropDownList ddlStatus = (DropDownList)e.Row.FindControl("ddlStatus");
            if (ddlStatus != null)
            {
                string currentStatus = DataBinder.Eval(e.Row.DataItem, "OrderStatus").ToString();
                if (ddlStatus.Items.FindByValue(currentStatus) != null)
                {
                    ddlStatus.SelectedValue = currentStatus;
                }
            }
        }
    }

    //----------------------------------------
    // UPDATE ORDER STATUS
    //----------------------------------------

    protected void gvManageOrders_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "UpdateStatus")
        {
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                int orderId = Convert.ToInt32(gvManageOrders.DataKeys[rowIndex].Values["OrderID"]);

                GridViewRow row = gvManageOrders.Rows[rowIndex];
                DropDownList ddlStatus = (DropDownList)row.FindControl("ddlStatus");

                if (ddlStatus != null)
                {
                    string newStatus = ddlStatus.SelectedValue;

                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Orders SET OrderStatus=@status WHERE OrderID=@oid", con);
                        cmd.Parameters.AddWithValue("@status", newStatus);
                        cmd.Parameters.AddWithValue("@oid", orderId);
                        cmd.ExecuteNonQuery();
                    }

                    // Send email notification
                    SendOrderStatusEmail(orderId, newStatus);

                    ShowMessage("Order status updated successfully!", "success");
                    LoadOrders(); // Refresh the grid
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error updating order: " + ex.Message, "error");
            }
        }
    }

    //----------------------------------------
    // SEND STATUS EMAIL WITH INVOICE
    //----------------------------------------

    private void SendOrderStatusEmail(int orderId, string status)
    {
        try
        {
            DataTable dt = GetOrderDetails(orderId);
            if (dt == null || dt.Rows.Count == 0) return;

            string email = dt.Rows[0]["Email"].ToString();
            string name = dt.Rows[0]["FirstName"] + " " + dt.Rows[0]["LastName"];

            string address = dt.Rows[0]["Address"].ToString();
            string city = dt.Rows[0]["City"].ToString();
            string state = dt.Rows[0]["State"].ToString();
            string zip = dt.Rows[0]["Zipcode"].ToString();

            string shopName = dt.Rows[0]["ShopName"].ToString();
            string shopAddress = dt.Rows[0]["ShopAddress"].ToString();

            // Build product table HTML
            StringBuilder rows = new StringBuilder();
            decimal total = 0;

            foreach (DataRow r in dt.Rows)
            {
                decimal price = Convert.ToDecimal(r["Price"]);
                int qty = Convert.ToInt32(r["Quantity"]);
                decimal line = price * qty;
                total += line;

                rows.Append("<tr>");
                rows.Append("<td style='padding:10px;border:1px solid #eee'>" + r["ProductName"] + "</td>");
                rows.Append("<td style='padding:10px;border:1px solid #eee'>₹" + price.ToString("0.00") + "</td>");
                rows.Append("<td style='padding:10px;border:1px solid #eee'>" + qty + "</td>");
                rows.Append("<td style='padding:10px;border:1px solid #eee'>₹" + line.ToString("0.00") + "</td>");
                rows.Append("</tr>");
            }

            // Email template
            string body = @"
<div style='background:#f7f4f1;padding:40px;font-family:Segoe UI'>
<div style='max-width:700px;margin:auto;background:#ffffff;border-radius:8px'>
<div style='background:#735c54;padding:25px;text-align:center;color:white'>
<h2>Order Update</h2>
</div>

<div style='padding:35px'>

<p>Hello <b>" + name + @"</b>,</p>

<p>Your order <b>#" + orderId + @"</b> status has been updated.</p>

<h3 style='color:#735c54'>New Status : " + status + @"</h3>

<b>Shop Details</b>
<p>" + shopName + @"</p>
<p>" + shopAddress + @"</p>

<b>Shipping Address</b>
<p>" + name + @"</p>
<p>" + address + @"<br>" + city + @" , " + state + @" - " + zip + @"</p>

<table style='width:100%;border-collapse:collapse;margin-top:25px'>
<tr style='background:#f2ece8'>
<th style='padding:10px;border:1px solid #eee'>Product</th>
<th style='padding:10px;border:1px solid #eee'>Price</th>
<th style='padding:10px;border:1px solid #eee'>Qty</th>
<th style='padding:10px;border:1px solid #eee'>Total</th>
</tr>" + rows.ToString() + @"
</table>

<div style='text-align:right;margin-top:20px'>
<h3>Grand Total : ₹" + total.ToString("0.00") + @"</h3>
</div>

</div>
</div>
</div>";

            // Send email
            MailMessage mail = new MailMessage();
            mail.To.Add(email);
            mail.Subject = "Order #" + orderId + " Status Updated";
            mail.Body = body;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient();
            smtp.Send(mail);
        }
        catch (Exception ex)
        {
            // Log email error but don't show to user
            System.Diagnostics.Debug.WriteLine("Email Error: " + ex.Message);
        }
    }

    //----------------------------------------
    // GET ORDER DETAILS FOR EMAIL
    //----------------------------------------

    private DataTable GetOrderDetails(int orderId)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
                SELECT 
                    U.Email,
                    SA.FirstName,
                    SA.LastName,
                    SA.Address,
                    SA.City,
                    SA.State,
                    SA.Zipcode,
                    P.ProductName,
                    OI.Quantity,
                    OI.Price,
                    S.ShopName,
                    S.Address AS ShopAddress
                FROM Orders O
                INNER JOIN Users U ON O.UserID = U.UserID
                INNER JOIN ShippingAddresses SA ON O.OrderID = SA.OrderID
                INNER JOIN OrderItems OI ON O.OrderID = OI.OrderID
                INNER JOIN Products P ON OI.ProductID = P.ProductID
                INNER JOIN Shops S ON P.ShopID = S.ShopID
                WHERE O.OrderID = @oid";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@oid", orderId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
    }


}