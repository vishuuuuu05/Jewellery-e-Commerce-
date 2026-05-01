<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true" CodeFile="checkout.aspx.cs" Inherits="checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

  <style>

/* ===== PAGE SPACING ===== */
.checkoutForm {
    margin-top: 40px;
}

/* ===== CARD STYLE (COMMON) ===== */
.shippingCard,
.orderSummaryRow {
    background: #ffffff;
    padding: 30px;
    border-radius: 12px;
    box-shadow: 0 15px 40px rgba(0,0,0,0.06);
}

/* ===== SHIPPING SECTION ===== */
.shippingCard .heading {
    margin-bottom: 25px;
    font-weight: 600;
    font-size: 20px;
}

.checkoutForm .form-control {
    margin-bottom: 18px;
    border-radius: 8px;
    padding: 12px;
    border: 1px solid #ddd;
    font-size: 14px;
    transition: 0.25s;
}

.checkoutForm .form-control:focus {
    border-color: #d4af37;
    box-shadow: 0 0 8px rgba(212,175,55,0.35);
}

/* ===== ORDER SUMMARY ===== */
.orderSummaryRow {
    position: sticky;
    top: 30px;
}

.orderSummary .heading {
    margin-bottom: 20px;
    font-weight: 600;
    font-size: 20px;
}

.orderSummary table {
    margin-bottom: 0;
}

.orderSummary thead th {
    border-bottom: 2px solid #eee;
    font-weight: 600;
}

.orderSummary tbody tr td {
    padding: 10px 0;
}

.orderSummary tfoot td {
    padding-top: 20px;
    font-size: 16px;
}

/* ===== TOTAL STYLE ===== */
.orderSummary tfoot b {
    color: #d4af37;
    font-size: 18px;
}

/* ===== PAYMENT MODE ===== */
.paymentMethodMode {
    margin-top: 50px;
    background: #ffffff;
    padding: 25px;
    border-radius: 10px;
    box-shadow: 0 10px 30px rgba(0,0,0,0.05);
}

.paymentMethodMode h4 {
    margin-bottom: 15px;
}

.paymentMethodMode label {
    font-size: 15px;
    cursor: pointer;
}

/* ===== PLACE ORDER BUTTON ===== */
.filled {
    padding: 14px 40px;
    border-radius: 8px;
    font-weight: 600;
    font-size: 15px;
    margin-top: 25px;
    transition: 0.3s;
}

.filled:hover {
    transform: translateY(-2px);
    box-shadow: 0 10px 25px rgba(0,0,0,0.1);
}

/* ===== RESPONSIVE ===== */
@media (max-width: 768px) {

.shippingCard {
    margin-bottom: 30px;
}

.orderSummaryRow {
    position: static;
}

}

</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<section id="breadcrumbRow" class="row">
    <h2>checkout</h2>
    <div class="row pageTitle m0">
        <div class="container">
            <h4 class="fleft">checkout</h4>
        </div>
    </div>
</section>

<section class="row contentRowPad">
<div class="container">

<div class="row checkoutForm">

<!---------------- SHIPPING ---------------->

<div class="col-sm-6 shippingCard">
<h4 class="heading">Shipping Address</h4>

<div class="row">
<div class="col-sm-6 ">
<asp:TextBox ID="txtFirstName" runat="server"
CssClass="form-control" placeholder="First Name"/>
</div>

<div class="col-sm-6">
<asp:TextBox ID="txtLastName" runat="server"
CssClass="form-control" placeholder="Last Name"/>
</div>
</div>

<asp:TextBox ID="txtAddress" runat="server"
CssClass="form-control" placeholder="Address"/>

<asp:TextBox ID="txtCity" runat="server"
CssClass="form-control" placeholder="Town / City"/>

<asp:TextBox ID="txtState" runat="server"
CssClass="form-control" placeholder="State"/>

<div class="row">
<div class="col-sm-6">
<asp:TextBox ID="txtZip" runat="server"
CssClass="form-control" placeholder="ZIP Code"/>
</div>

<div class="col-sm-6">
<asp:TextBox ID="txtPhone" runat="server"
CssClass="form-control" placeholder="Phone"/>
</div>
</div>

</div>

<!---------------- ORDER SUMMARY ---------------->

<div class="col-sm-5 orderSummaryRow  fright">

<div class="row orderSummary m0">
<h4 class="heading">Order summary</h4>

<div class="table-responsive">
<table class="table table-condensed">

<thead>
<tr>
<th>Products</th>
<th>Total</th>
</tr>
</thead>

<tbody>

<asp:Repeater ID="rptCheckout" runat="server">
<ItemTemplate>

<tr>
<td>
<%# Eval("ProductName") %> × <%# Eval("Quantity") %>
</td>

<td>
₹ <%# (Convert.ToDecimal(Eval("Price")) *
Convert.ToInt32(Eval("Quantity"))).ToString("0.00") %>/-
</td>
</tr>

</ItemTemplate>
</asp:Repeater>

</tbody>

<tfoot>
<tr>
<td><b>Order Total</b></td>
<td><b>₹ <asp:Literal ID="litTotal" runat="server"></asp:Literal>/-</b></td>
</tr>
</tfoot>

</table>
</div>
</div>
</div>

</div>

<!---------------- PAYMENT ---------------->

<div class="row m0 paymentMethodMode">
<div class="col-sm-12">
<h4 class="heading">Payment Mode</h4>

<label style="font-weight:bold;">
<input type="radio" checked="checked"/>
Cash On Delivery (COD)
</label>

</div>
</div>

<!---------------- PLACE ORDER ---------------->

<div class="row m0">
<div class="col-sm-12">

<asp:Button ID="btnPlaceOrder"
runat="server"
Text="Place Order"
CssClass="btn btn-primary filled btn-sm"
OnClick="btnPlaceOrder_Click"/>

</div>
</div>

</div>
</section>

</asp:Content>
