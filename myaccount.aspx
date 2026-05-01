<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="myaccount.aspx.cs" Inherits="myaccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>
        /* MY ACCOUNT */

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


/* cards */

.accountCard{
background:#fff;
padding:35px;
text-align:center;
box-shadow:0 3px 15px rgba(0,0,0,.05);
transition:.3s;
}

.accountCard:hover{
transform:translateY(-6px);
}

.accountCard h2{
font-size:38px;
color:#c1a89f;
margin-bottom:5px;
}


/* profile */

.accountProfile{
background:#fff;
padding:30px;
box-shadow:0 3px 15px rgba(0,0,0,.05);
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

<a href="myaccount.aspx" class="accountLink active">
    <i class="fas fa-home"></i> Dashboard
</a>

<a href="myorder.aspx" class="accountLink">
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

<asp:LinkButton 
ID="btnLogout"
runat="server"
CssClass="accountLink logout"
OnClick="btnLogout_Click">

<i class="fas fa-sign-out-alt"></i> Logout

</asp:LinkButton>

</div>
</div>


<!-- DASHBOARD -->
<div class="col-md-9">

<h2 class="mb30">Dashboard</h2>

<div class="row">

<!-- ORDERS -->
<div class="col-md-4">
<div class="accountCard">

<h2>
<asp:Literal ID="litOrders" runat="server"></asp:Literal>
</h2>

<p>Total Orders</p>

</div>
</div>

<!-- WISHLIST -->
<div class="col-md-4">
<div class="accountCard">

<h2>
<asp:Literal ID="litWishlist" runat="server"></asp:Literal>
</h2>

<p>Wishlist Items</p>

</div>
</div>

<!-- CART -->
<div class="col-md-4">
<div class="accountCard">

<h2>
<asp:Literal ID="litCart" runat="server"></asp:Literal>
</h2>

<p>Items in Cart</p>

</div>
</div>

</div>


<!-- PROFILE -->
<div class="accountProfile mt30">

<h3>Profile Info</h3>

<p><b>Name:</b>
<asp:Literal ID="litName" runat="server"></asp:Literal>
</p>

<p><b>Email:</b>
<asp:Literal ID="litEmail" runat="server"></asp:Literal>
</p>

<p><b>Phone:</b>
<asp:Literal ID="litPhone" runat="server"></asp:Literal>
</p>

</div>

</div>
</div>
</div>
</section>



</asp:Content>

