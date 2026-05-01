<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="mywishlist.aspx.cs" Inherits="mywishlist" %>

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

<!-- SIDEBAR -->
<div class="col-md-3">

<div class="accountSidebar">

<h3 class="accountTitle">My Account</h3>

<a href="myaccount.aspx" class="accountLink">
<i class="fas fa-home"></i> Dashboard
</a>

<a href="myorder.aspx" class="accountLink">
<i class="fas fa-box"></i> My Orders
</a>

<a href="mywishlist.aspx" class="accountLink active">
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



<!-- WISHLIST -->
<div class="col-md-9">

<h2 class="mb30">My Wishlist</h2>

<asp:Panel ID="pnlEmpty" runat="server" Visible="false">

<div class="accountCard text-center">
<h3>Your wishlist is empty ❤️</h3>
<p>Add products you love.</p>

<a href="products.aspx" class="btn btn-dark mt20">
Start Shopping
</a>
</div>

</asp:Panel>



<asp:Repeater ID="rptWishlist" runat="server"
OnItemCommand="rptWishlist_ItemCommand">

<ItemTemplate>

<div class="accountCard mb20">

<div class="row align-items-center">

<div class="col-md-2">
<img src='<%# Eval("ImageURL") %>' 
style="width:80px;">
</div>

<div class="col-md-4">
<h4><%# Eval("ProductName") %></h4>
₹ <%# Eval("Price") %>
</div>

<div class="col-md-3">

<asp:LinkButton ID="LinkButton1"
runat="server"
CommandName="move"
CommandArgument='<%# Eval("ProductID") %>'
CssClass="btn btn-dark">

Move to Cart

</asp:LinkButton>

</div>

<div class="col-md-3 text-right">

<asp:LinkButton ID="LinkButton2"
runat="server"
CommandName="remove"
CommandArgument='<%# Eval("WishlistID") %>'
CssClass="btn btn-outline-danger">

Remove

</asp:LinkButton>

</div>

</div>
</div>

</ItemTemplate>
</asp:Repeater>

</div>
</div>
</div>
</section>


</asp:Content>

