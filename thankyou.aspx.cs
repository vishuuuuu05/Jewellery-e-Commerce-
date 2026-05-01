using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Web;
using System.Web.UI;

public partial class thankyou : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["order"] == null)
        {
            Response.Redirect("products.aspx");
            return;
        }

        if (!IsPostBack)
        {
            int orderId;

            if (!int.TryParse(Request.QueryString["order"], out orderId))
            {
                Response.Redirect("products.aspx");
                return;
            }

            litOrderID.Text = orderId.ToString();

            LoadOrderProducts(orderId);
        }
    }


    //--------------------------------------
    // LOAD ORDER PRODUCTS
    //--------------------------------------

    private void LoadOrderProducts(int orderId)
    {
        using (SqlConnection conn = new SqlConnection(cs))
        {
            string query = @"

SELECT 
p.ProductName,
oi.Price,
oi.Quantity,

u.Email,
u.FullName,

sa.FirstName,
sa.LastName,
sa.Address,
sa.City,
sa.State,
sa.Zipcode,

s.ShopName,
s.Address AS ShopAddress

FROM OrderItems oi

JOIN Products p ON oi.ProductID = p.ProductID
JOIN Orders o ON oi.OrderID = o.OrderID
JOIN Users u ON o.UserID = u.UserID

JOIN ShippingAddresses sa ON o.OrderID = sa.OrderID
JOIN Shops s ON p.ShopID = s.ShopID

WHERE oi.OrderID=@OID
";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OID", orderId);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            rptOrderProducts.DataSource = dt;
            rptOrderProducts.DataBind();

            decimal total = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal price = Convert.ToDecimal(row["Price"]);
                int qty = Convert.ToInt32(row["Quantity"]);

                total += price * qty;
            }

            litGrandTotal.Text = total.ToString("0.00");

            SendInvoiceEmail(orderId, dt);
        }
    }


    //--------------------------------------
    // SEND EMAIL INVOICE
    //--------------------------------------

    private void SendInvoiceEmail(int orderId, DataTable dt)
    {
        if (dt.Rows.Count == 0) return;

        string email = dt.Rows[0]["Email"].ToString();
        string name = dt.Rows[0]["FirstName"] + " " + dt.Rows[0]["LastName"];

        string address = dt.Rows[0]["Address"].ToString();
        string city = dt.Rows[0]["City"].ToString();
        string state = dt.Rows[0]["State"].ToString();
        string pincode = dt.Rows[0]["Zipcode"].ToString();

        string shopName = dt.Rows[0]["ShopName"].ToString();
        string shopAddress = dt.Rows[0]["ShopAddress"].ToString();

        //-----------------------------------
        // BUILD PRODUCT TABLE
        //-----------------------------------

        string rows = "";
        decimal total = 0;

        foreach (DataRow r in dt.Rows)
        {
            decimal price = Convert.ToDecimal(r["Price"]);
            int qty = Convert.ToInt32(r["Quantity"]);
            decimal lineTotal = price * qty;

            total += lineTotal;

            rows += "<tr>" +
                    "<td style='padding:10px;border:1px solid #eee'>" + r["ProductName"] + "</td>" +
                    "<td style='padding:10px;border:1px solid #eee;text-align:center'>₹" + price.ToString("0.00") + "</td>" +
                    "<td style='padding:10px;border:1px solid #eee;text-align:center'>" + qty + "</td>" +
                    "<td style='padding:10px;border:1px solid #eee;text-align:center'>₹" + lineTotal.ToString("0.00") + "</td>" +
                    "</tr>";
        }

        //-----------------------------------
        // HTML EMAIL TEMPLATE
        //-----------------------------------

        string body = @"

<div style='background:#f7f4f1;padding:40px;font-family:Segoe UI,Arial'>

<div style='max-width:700px;margin:auto;background:#ffffff;border-radius:8px;
box-shadow:0 10px 25px rgba(0,0,0,0.08);overflow:hidden'>

<!-- HEADER -->
<div style='background:#735c54;padding:25px;text-align:center;color:white'>

<img src='https://yourdomain.com/images/logo.png'
style='height:60px;margin-bottom:10px'/>

<h2 style='margin:0;font-weight:500;letter-spacing:1px'>
Order Confirmation
</h2>

<p style='margin-top:5px;font-size:14px;color:#f3e9e5'>
Premium Jewellery Store
</p>

</div>


<!-- CONTENT -->
<div style='padding:35px'>

<p style='font-size:16px'>
Hello <b>" + name + @"</b>,
</p>

<p style='color:#666'>
Your order <b>#" + orderId + @"</b> has been placed successfully.
</p>


<!-- SHOP DETAILS -->
<div style='background:#faf7f5;padding:15px;border-radius:6px;margin-top:20px'>

<b style='color:#735c54'>Shop Details</b>

<p style='margin:5px 0;font-weight:600'>
" + shopName + @"
</p>

<p style='margin:0;color:#666;font-size:14px'>
" + shopAddress + @"
</p>

</div>


<!-- SHIPPING ADDRESS -->
<div style='background:#faf7f5;padding:15px;border-radius:6px;margin-top:15px'>

<b style='color:#735c54'>Shipping Address</b>

<p style='margin:5px 0;font-weight:600'>
" + name + @"
</p>

<p style='margin:0;color:#666;font-size:14px'>
" + address + @"<br>
" + city + @" , " + state + @" - " + pincode + @"
</p>

</div>


<!-- ORDER TABLE -->
<table style='width:100%;border-collapse:collapse;margin-top:25px'>

<tr style='background:#f2ece8;color:#444'>

<th style='padding:12px;border:1px solid #eee;text-align:left'>
Product
</th>

<th style='padding:12px;border:1px solid #eee'>
Price
</th>

<th style='padding:12px;border:1px solid #eee'>
Qty
</th>

<th style='padding:12px;border:1px solid #eee'>
Total
</th>

</tr>

" + rows + @"

</table>


<!-- TOTAL -->
<div style='text-align:right;margin-top:25px'>

<h3 style='color:#735c54;margin:0'>
Grand Total : ₹" + total.ToString("0.00") + @"
</h3>

</div>


<p style='margin-top:30px;color:#777'>
We will notify you when your order ships.
</p>

</div>


<!-- FOOTER -->
<div style='background:#faf7f5;padding:20px;text-align:center;font-size:13px;color:#777'>

© " + DateTime.Now.Year + @" JewelleryDuniya

</div>

</div>

</div>
";

        //-----------------------------------
        // SEND EMAIL
        //-----------------------------------

        MailMessage mail = new MailMessage();
        mail.To.Add(email);
        mail.Subject = "Order Invoice #" + orderId;
        mail.Body = body;
        mail.IsBodyHtml = true;

        SmtpClient smtp = new SmtpClient();
        smtp.Send(mail);
    }
}