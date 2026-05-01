<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true" CodeFile="thankyou.aspx.cs" Inherits="thankyou" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


    <style>

/* ===== BACKGROUND ===== */
.thank-wrapper{
    width:100%;
    padding:80px 0;
    background:#f6f3ef;
}

/* ===== CARD ===== */
.thank-card{
    max-width:950px;
    margin:auto;
    background:#ffffff;
    padding:60px;
    border-radius:18px;
    box-shadow:0 25px 70px rgba(0,0,0,.08);
}

/* ===== SUCCESS ICON ===== */
.success-icon{
    width:110px;
    height:110px;
    margin:0 auto;
    background:linear-gradient(135deg,#28a745,#1e7e34);
    border-radius:50%;
    display:flex;
    align-items:center;
    justify-content:center;
    font-size:50px;
    color:#fff;
    box-shadow:0 15px 40px rgba(40,167,69,.3);
}

/* ===== TITLE ===== */
.thank-title{
    text-align:center;
    font-size:34px;
    font-weight:700;
    margin-top:25px;
    letter-spacing:0.5px;
}

/* ===== ORDER ID ===== */
.order-id{
    text-align:center;
    color:#777;
    margin-top:10px;
    margin-bottom:40px;
    font-size:15px;
}

.order-id b{
    color:#000;
}

/* ===== TABLE ===== */
.table{
    margin-bottom:0;
}

.table thead th{
    background:#fafafa;
    border-bottom:2px solid #eee;
    font-weight:600;
}

.table tbody tr td{
    vertical-align:middle;
}

/* ===== GRAND TOTAL ===== */
.grand-total{
    font-size:22px;
    font-weight:700;
    color:#c8a96a;
    text-align:right;
    margin-top:25px;
    padding-top:20px;
    border-top:2px solid #eee;
}

/* ===== BUTTON ===== */
.btn-shop{
    color: white !important;
    margin-top:40px;
    padding:14px 45px;
    font-weight:800;
    border-radius:10px;
    background:linear-gradient(#c1a89f);
    border:none;
    transition:0.3s;
  
}

.btn-shop:hover{
    transform:translateY(-3px);
    box-shadow:0 15px 40px rgba(0,0,0,.15);
}

/* ===== RESPONSIVE ===== */
@media(max-width:768px){

.thank-card{
    padding:35px;
}

.grand-total{
    text-align:left;
}

}

</style>



</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div style="height:120px;background:#735c54;"></div>

<section class="thank-wrapper">

<div class="thank-card">

<div class="success-icon">
✔
</div>

<div class="thank-title">
Thank You For Your Order!
</div>

<div class="order-id">
Order ID :
<b>#<asp:Literal ID="litOrderID" runat="server"></asp:Literal></b>
</div>

<!------------ PRODUCTS ------------>

<div class="table-responsive">

<table class="table table-bordered">

<thead>
<tr>
<th>Product</th>
<th>Price</th>
<th>Quantity</th>
<th>Total</th>
</tr>
</thead>

<tbody>

<asp:Repeater ID="rptOrderProducts" runat="server">
<ItemTemplate>

<tr>
<td>
<%# Eval("ProductName") %>
</td>

<td>
₹ <%# Convert.ToDecimal(Eval("Price")).ToString("0.00") %>/-
</td>

<td>
<%# Eval("Quantity") %>
</td>

<td>
₹ <%# (Convert.ToDecimal(Eval("Price")) *
Convert.ToInt32(Eval("Quantity"))).ToString("0.00") %>/-
</td>

</tr>

</ItemTemplate>
</asp:Repeater>

</tbody>

</table>

</div>

<div class="grand-total">
Grand Total : ₹ <asp:Literal ID="litGrandTotal" runat="server"></asp:Literal>/-
</div>

<div style="text-align:center;">
<a href="products.aspx" class="btn btn-primary btn-lg btn-shop">
Continue Shopping
</a>
</div>

</div>

</section>

</asp:Content>
