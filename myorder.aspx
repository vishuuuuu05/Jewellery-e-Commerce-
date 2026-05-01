<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="myorder.aspx.cs" Inherits="myorder" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

        
.accountSidebar{
background:#fff;
padding:30px;
box-shadow:0 3px 15px rgba(0,0,0,.05);
}

.accountTitle{
font-family:'Cormorant Infant',serif;
margin-bottom:25px;
}

.accountLink{
display:block;
padding:12px 0;
border-bottom:1px solid #eee;
color:#444;
font-weight:600;
transition:.3s;
}

.accountLink i{
margin-right:10px;
color:#c1a89f;
}

.accountLink:hover{
padding-left:10px;
color:#c1a89f;
}

.accountLink.active{
color:#c1a89f;
}

.logout{
color:#d9534f;
border:none;
}


        /* ORDER */

.orderItem{
display:flex;
align-items:center;
border-top:1px solid #eee;
padding:15px 0;
}

.orderItem img{
width:70px;
margin-right:15px;
}

.orderInfo h4{
margin:0;
font-size:16px;
}

.progress{
height:8px;
background:#eee;
border-radius:20px;
overflow:hidden;
}

.progress-bar{
background:#c1a89f;
height:100%;
transition:.4s;
}

.accountCard{
background:#fff;
padding:25px;
border-radius:10px;
box-shadow:0 4px 12px rgba(0,0,0,.05);
}


    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div style="height:120px;background:#735c54;"></div>


    <section class="contentRowPad">
<div class="container">
<div class="row">

<!-- SIDEBAR (SAME) -->
<div class="col-md-3">

<div class="accountSidebar">

<h3 class="accountTitle">My Account</h3>

<a href="myaccount.aspx" class="accountLink">
<i class="fas fa-home"></i> Dashboard
</a>

<a href="myorder.aspx" class="accountLink active">
<i class="fas fa-box"></i> My Orders
</a>

<a href="mywishlist.aspx" class="accountLink">
<i class="fas fa-heart"></i> Wishlist
</a>

<a href="addresses.aspx" class="accountLink">
<i class="fas fa-map-marker-alt"></i> Addresses
</a>

<a href="changepassword.aspx" class="accountLink">
<i class="fas fa-lock"></i> Change Password
</a>

</div>
</div>



<!-- ORDERS -->
<div class="col-md-9">

<h2 class="mb30">My Orders</h2>

<asp:Repeater ID="rptOrders" runat="server"
OnItemDataBound="rptOrders_ItemDataBound"
OnItemCommand="rptOrders_ItemCommand">

<ItemTemplate>

<div class="accountCard mb30">

<!-- TOP -->
<div class="row">

<div class="col-md-6">
<b>Order #:</b> <%# Eval("OrderID") %>
<br />
<b>Date:</b> <%# Eval("CreatedDate","{0:dd MMM yyyy}") %>
</div>

<div class="col-md-6 text-right">
<b>Total:</b> ₹ <%# Eval("TotalAmount") %>
<br />
<b>Status:</b> <%# Eval("OrderStatus") %>
    <br />
   
    <asp:LinkButton 
    ID="btnCancel"
    runat="server"
    Text="Cancel Order"
    CssClass="btn btn-primary btn-sm mt10"
    CommandName="cancel"
    CommandArgument='<%# Eval("OrderID") %>'
    Visible="true"
/>
    <br />
    <br />


</div>


</div>

<!-- PROGRESS -->
<div class="orderProgress mt20">

<div class="progress">
<div id="progressBar" runat="server"
class="progress-bar"
style="width:0%">
</div>
</div>

</div>

<!-- ITEMS -->
<asp:Repeater ID="rptItems" runat="server">

<ItemTemplate>

<div class="orderItem">

<img src='<%# Eval("ImageURL") %>' />

<div class="orderInfo">
<h4><%# Eval("ProductName") %></h4>
₹ <%# Eval("Price") %>  
Qty: <%# Eval("Quantity") %>
</div>

</div>

</ItemTemplate>

</asp:Repeater>

</div>

</ItemTemplate>
</asp:Repeater>

</div>
</div>
</div>
</section>


</asp:Content>

