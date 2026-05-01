<%@ Page 
Title="My Wishlist | Regalia"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="wishlist.aspx.cs"
Inherits="wishlist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<meta name="robots" content="noindex, nofollow">

<meta name="description" content="View and manage products saved in your Regalia wishlist.">

<link rel="canonical" href="https://yourdomain.com/wishlist.aspx">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">   

    <section id="breadcrumbRow" class="row">
    <h2>wishlist</h2>
    <div class="row pageTitle m0">
        <div class="container">
            <h4 class="fleft">wishlist</h4>
            <ul class="breadcrumb">
                <li><a href="index.aspx">home</a></li>
                <li class="active">wishlist</li>
            </ul>
        </div>
    </div>
</section>

<section class="row contentRowPad">
<div class="container">

<div class="cartPage">
<h3 class="heading pageHeading">Your Wishlist</h3>

<div class="table-responsive cartTable row m0">

<table class="table">

<thead>
<tr>
<th class="productImage">Product image</th>
<th class="productName">Product name</th>
<th>price</th>
<th>stock</th>
<th>add to cart</th>
<th>remove</th>
</tr>
</thead>

<tbody>

<asp:Repeater ID="rptWishlist" runat="server" OnItemCommand="rptWishlist_ItemCommand">
<ItemTemplate>

<tr>







<td class="productImage">
<img src='<%# Eval("ImageURL") %>' style="width:80px;height:80px;object-fit:cover;" />
</td>

<td class="productName">

<h6 class="heading"><%# Eval("ProductName") %></h6>

<div class="row descList m0">
<dl class="dl-horizontal">

<dt>Category :</dt>
<dd><%# Eval("Category") %></dd>

<dt>Price :</dt>
<dd>₹ <%# Eval("Price","{0:0.00}") %>/-</dd>

</dl>
</div>

</td>

<td class="price">
₹ <%# Eval("Price","{0:0.00}") %>/-
</td>

<td>
<%# Convert.ToInt32(Eval("Stock")) > 0 
? "<span style='color:green;font-weight:bold;'>In Stock</span>" 
: "<span style='color:red;font-weight:bold;'>Out of Stock</span>" %>
</td>

<td>

<asp:LinkButton ID="btnMoveToCart"
runat="server"
CssClass="btn btn-primary btn-sm"
CommandName="moveToCart"
CommandArgument='<%# Eval("ProductID") %>'>

Add to Cart

</asp:LinkButton>

</td>

<td>

<asp:LinkButton ID="btnRemove"
runat="server"
CssClass="btn btn-primary btn-sm"
CommandName="remove"
CommandArgument='<%# Eval("WishlistID") %>'>

<i class="fa fa-trash"></i>

</asp:LinkButton>

</td>

</tr>

</ItemTemplate>
</asp:Repeater>

</tbody>

</table>

</div>

<!----------- EMPTY WISHLIST MESSAGE ----------->

<asp:Panel ID="pnlEmpty" runat="server" Visible="false">

<div style="text-align:center;padding:60px;">
<h3>Your wishlist is empty 💔</h3>

<a href="products.aspx" class="btn btn-primary btn-lg">
Start Shopping
</a>

</div>

</asp:Panel>

</div>
</div>
</section>


</asp:Content>

