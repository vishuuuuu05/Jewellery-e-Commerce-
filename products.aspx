<%@ Page 
Title="Jewellery Collection | Rings, Necklaces, Earrings | Regalia"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="products.aspx.cs"
Inherits="products" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">\


    <meta name="description" content="Browse Regalia jewellery collection including rings, necklaces, earrings and accessories. Shop premium jewellery from trusted sellers." />

<meta name="keywords" content="jewellery collection, rings online, necklaces online, earrings shop, jewellery products" />

<link rel="canonical" href="https://yourdomain.com/products.aspx" />

<meta property="og:title" content="Regalia Jewellery Collection" />
<meta property="og:description" content="Discover premium jewellery collections including rings, necklaces and accessories." />
<meta property="og:type" content="website" />
<meta property="og:url" content="https://yourdomain.com/products.aspx" />
<meta property="og:image" content="https://yourdomain.com/images/product-banner.jpg" />

    <style>
        /* ================= GLOBAL ================= */
body {
    background:#f8f8f8;
}
      

/* ================= PRODUCT CARD ================= */
.product-card {
    background:#fff;
    border-radius:18px;
    padding:18px;
    transition:.35s ease;
    border:1px solid #f0f0f0;
    height:100%;
    margin-top: 20px;
}

.product-card:hover {
    transform:translateY(-8px);
    box-shadow:0 25px 45px rgba(0,0,0,.08);
}

/* IMAGE */
.image-wrapper {
    position:relative;
    overflow:hidden;
    border-radius:14px;
}

.image-wrapper img {
    width:100%;
    transition:.4s ease;
}

.hover-img {
    position:absolute;
    top:0;
    left:0;
    opacity:0;
}

.product-card:hover .main-img {
    transform:scale(1.08);
    opacity:0;
}

.product-card:hover .hover-img {
    opacity:1;
    transform:scale(1.08);
}

/* PRODUCT INFO */
.product-info {
    margin-top:18px;
}

.category {
    font-size:12px;
    color:#999;
    letter-spacing:.5px;
    text-transform:uppercase;
}

.product-name {
    font-weight:600;
    font-size:15px;
    margin:6px 0 8px;
    color:#333;
    min-height:40px;
}

.price {
    display:flex;
    align-items:center;
    gap:10px;
}

.old-price {
    text-decoration: line-through;
    color:#999;
    font-size:14px;
}

.new-price {
    font-size:18px;
    font-weight:700;
    color:#c8a96a;
}

/* ================= SIDEBAR ================= */
.filter-sidebar {
    background:#fff;
    padding:25px;
    border-radius:16px;
    border:1px solid #eee;
    position:sticky;
    top:100px;
}

.filter-title {
    font-weight:700;
    margin-bottom:20px;
    font-size:18px;
}

.filter-box {
    margin-bottom:25px;
}

.filter-box h5 {
    font-size:13px;
    margin-bottom:12px;
    font-weight:600;
    color:#555;
    text-transform:uppercase;
}

.filter-checklist label {
    display:block;
    font-size:13px;
    margin-bottom:8px;
    cursor:pointer;
    transition:.2s;
}

.filter-checklist label:hover {
    color:#c8a96a;
}

/* INPUTS */
.filter-sidebar .form-control {
    border-radius:10px;
    border:1px solid #ddd;
    height:40px;
}

.filter-sidebar .form-control:focus {
    border-color:#c8a96a;
    box-shadow:0 0 8px rgba(200,169,106,.25);
}

/* APPLY BUTTON */
#ContentPlaceHolder1_btnApplyFilter {
    background:#c8a96a;
    border:none;
    border-radius:30px;
    height:45px;
    font-weight:600;
    transition:.3s;
}

#ContentPlaceHolder1_btnApplyFilter:hover {
    background:#a8894f;
}

/* ================= SORT BAR ================= */
.sort-bar {
    background:#fff;
    padding:18px 20px;
    border-radius:14px;
    border:1px solid #eee;
    margin-bottom:20px;
}

/* ================= PAGINATION ================= */
.btn-default {
    border-radius:25px;
    padding:8px 20px;
    border:1px solid #ddd;
    background:#fff;
    transition:.3s;
}

.btn-default:hover {
    background:#c8a96a;
    color:#fff;
    border-color:#c8a96a;
}

/* ================= HORIZONTAL FILTER CHIPS ================= */

.filter-chips {
    display:flex;
    flex-wrap:wrap;
    gap:10px;
}

.filter-chips input[type="checkbox"] {
    display:none;
}

.filter-chips label {
    padding:8px 16px;
    border-radius:30px;
    border:1px solid #ddd;
    background:#f9f9f9;
    font-size:10px;
    cursor:pointer;
    transition:.3s ease;
    margin:0;
    margin-left: 3px;
}

/* Hover */
.filter-chips label:hover {
    border-color:#c8a96a;
    color:#c8a96a;
}

/* Selected Style */
.filter-chips input[type="checkbox"]:checked + label {
    background:#c8a96a;
    color:#fff;
    border-color:#c8a96a;

}

.discount-badge {
    position:absolute;
    top:12px;
    left:12px;
    background:#e63946;
    color:#fff;
    padding:6px 12px;
    font-size:12px;
    font-weight:600;
    border-radius:20px;
    box-shadow:0 5px 15px rgba(0,0,0,.15);
    z-index:2;
}

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>


      <section id="breadcrumbRow" class="row">
        <h2>product page</h2>
        <div class="row pageTitle m0">
            <div class="container">
                <h4 class="fleft">product page</h4>
                <ul class="breadcrumb">
                    <li><a href="index.html">home</a></li>
                    <li class="active">product page</li>
                </ul>
            </div>
        </div>
    </section>
       
   <section class="row contentRowPad">
<div class="container-fluid">

<div class="row">

    <!-- ================= SIDEBAR FILTER ================= -->
    <div class="col-md-3">

        <div class="filter-sidebar">

            <h4 class="filter-title">Filters</h4>

            <!-- CATEGORY FILTER -->
            <div class="filter-box">
                <h5>Category</h5>
               <asp:CheckBoxList ID="chkCategory"
    runat="server"
    RepeatDirection="Horizontal"
    CssClass="filter-chips">
</asp:CheckBoxList>
            </div>

            <!-- PRICE FILTER -->
            <div class="filter-box">
                <h5>Price</h5>

                <asp:TextBox ID="txtMinPrice"
                    runat="server"
                    CssClass="form-control mb-2"
                    placeholder="Min Price" />
                <br />
                <asp:TextBox ID="txtMaxPrice"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Max Price" />
            </div>

            <!-- SIZE FILTER -->
            <div class="filter-box">
                <h5>Size</h5>
              <asp:TextBox ID="txtSizeFilter"
    runat="server"
    CssClass="form-control"
    placeholder="Enter sizes (comma separated) e.g. 6,7,8" />
            </div>

            <!-- WEIGHT FILTER -->
            <div class="filter-box">
                <h5>Weight (grams)</h5>
               <asp:CheckBoxList ID="chkWeight"
    runat="server"
    RepeatDirection="Horizontal"
    CssClass="filter-chips">
    <asp:ListItem Value="1-5g">1-5g</asp:ListItem>
    <asp:ListItem Value="5-10g">5-10g</asp:ListItem>
    <asp:ListItem Value="10-20g">10-20g</asp:ListItem>
</asp:CheckBoxList>
            </div>

            <!-- RATING FILTER -->
            <div class="filter-box">
                <h5>Rating</h5>
                <asp:RadioButtonList ID="rblRating" runat="server">
                    <asp:ListItem Value="5">★★★★★</asp:ListItem>
                    <asp:ListItem Value="4">★★★★ & Up</asp:ListItem>
                    <asp:ListItem Value="3">★★★ & Up</asp:ListItem>
                </asp:RadioButtonList>
            </div>

            <asp:Button ID="btnApplyFilter"
                runat="server"
                Text="Apply Filters"
                CssClass="btn btn-dark w-100 mt-3"
                OnClick="btnFilter_Click" />

        </div>

    </div>

    <!-- ================= PRODUCTS AREA ================= -->
    <div class="col-md-9">

        <!-- SORT ROW -->
        <div class="sort-bar">
           <div class="row">

    <div class="col-sm-6">
        <asp:DropDownList ID="ddlSort"
            runat="server"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlSort_SelectedIndexChanged"
            CssClass="form-control">

            <asp:ListItem Value="new">Newest</asp:ListItem>
            <asp:ListItem Value="priceLow">Price: Low to High</asp:ListItem>
            <asp:ListItem Value="priceHigh">Price: High to Low</asp:ListItem>

        </asp:DropDownList>
    </div>

    <div class="col-sm-6">
        <asp:DropDownList ID="ddlShow"
            runat="server"
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlShow_SelectedIndexChanged"
            CssClass="form-control">

            <asp:ListItem Value="6">Show 6</asp:ListItem>
            <asp:ListItem Value="9" Selected="True">Show 9</asp:ListItem>
            <asp:ListItem Value="15">Show 15</asp:ListItem>

        </asp:DropDownList>
    </div>

</div>
        </div>

        <!-- PRODUCT GRID -->
        <div class="row mt-4">

            <asp:Repeater ID="rptProducts" runat="server"
                OnItemCommand="rptProducts_ItemCommand">

                <ItemTemplate>

                <div class="col-md-4 col-sm-6 mb-4">
                <div class="product-card">

                  <div class="image-wrapper">

    <!-- Discount Badge -->
    <%# 
        Convert.ToDecimal(Eval("OldPrice")) > Convert.ToDecimal(Eval("Price")) 
        ? "<div class='discount-badge'>" + 
            Math.Round(
                (
                    (Convert.ToDecimal(Eval("OldPrice")) - 
                     Convert.ToDecimal(Eval("Price")))
                    / Convert.ToDecimal(Eval("OldPrice"))
                ) * 100
            ) + "% OFF</div>"
        : ""
    %>

    <a href='singleproduct.aspx?id=<%# Eval("ProductID") %>'>
        <img class="main-img"
             src='<%# Eval("ImageURL") %>' />
        <img class="hover-img"
             src='<%# Eval("HoverImage") ?? Eval("ImageURL") %>' />
    </a>

</div>

                    <div class="product-info">

                        <div class="category">
                            <%# Eval("Category") %>
                        </div>
                          <a href='singleproduct.aspx?id=<%# Eval("ProductID") %>'>
                        <div class="product-name">
                            <%# Eval("ProductName") %>
                        </div>
                              </a>
                      <div class="price">

    <span class="old-price">
        ₹<%# Convert.ToDecimal(Eval("OldPrice")).ToString("0.00") %>/-
    </span>

    <span class="new-price">
        ₹<%# Convert.ToDecimal(Eval("Price")).ToString("0.00") %>/-
    </span>

</div>

                    </div>

                </div>
                </div>

                </ItemTemplate>

            </asp:Repeater>

        </div>

    </div>

</div>


</div>

        <div class="row text-center" style="margin-top:40px; margin-right: 0;">

<asp:LinkButton 
ID="btnPrev"
runat="server"
CssClass="btn btn-default"
OnClick="btnPrev_Click">
Previous
</asp:LinkButton>

&nbsp;&nbsp;

<asp:Label 
ID="lblPage"
runat="server"
Font-Bold="true"
Font-Size="16px" />

&nbsp;&nbsp;

<asp:LinkButton 
ID="btnNext"
runat="server"
CssClass="btn btn-default"
OnClick="btnNext_Click">
Next
</asp:LinkButton>

</div>


</section>


</asp:Content>

