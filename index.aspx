<%@ Page 
Title="Regalia Jewellery Store | Buy Rings, Necklaces, Earrings Online"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="index.aspx.cs"
Inherits="index" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <meta name="description" content="Regalia is an online jewellery store offering premium rings, necklaces, earrings and fashion accessories at the best prices. Shop from trusted sellers." />

<meta name="keywords" content="online jewellery store, buy rings online, necklaces, earrings, jewellery shop india, regalia jewellery" />

<link rel="canonical" href="https://yourdomain.com/" />

<meta property="og:title" content="Regalia Jewellery Store" />
<meta property="og:description" content="Shop premium jewellery, rings, necklaces and accessories online at Regalia." />
<meta property="og:type" content="website" />
<meta property="og:url" content="https://yourdomain.com/" />
<meta property="og:image" content="https://yourdomain.com/images/home-banner.jpg" />

    <style>

      
        .product-card {
    border: 1px solid #eee;
    padding: 15px;
    transition: 0.3s;
    background: #fff;
    position: relative;
    margin-top: 20px;
}

.product-card:hover {
    box-shadow: 0 5px 20px rgba(0,0,0,0.08);
}

.image-wrapper {
    position: relative;
    overflow: hidden;
}

.image-wrapper img {
    width: 100%;
    transition: 0.4s ease;
}

.hover-img {
    position: absolute;
    top: 0;
    left: 0;
    opacity: 0;
}

.product-card:hover .main-img {
    transform: scale(1.1);
    opacity: 0;
}

.product-card:hover .hover-img {
    opacity: 1;
    transform: scale(1.1);
}

.wishlist-top {
    position: absolute;
    top: 10px;
    right: 10px;
    background: white;
    padding: 6px;
    border-radius: 50%;
}

.product-info {
    margin-top: 15px;
}

.category {
    font-size: 13px;
    color: #888;
}

.product-name {
    font-weight: 600;
    margin: 5px 0;
}

.price {
    font-weight: bold;
    font-size: 16px;
    margin-bottom: 10px;
}


.old-price {
    text-decoration: line-through;
    color:#999;
    font-size:14px;
}

.new-price {
    color:#c8a96a;
    font-weight:600;
}

.bottom-row {
    margin-bottom: 10px;
}

.add-btn {
    background: black;
    color: white;
    padding: 6px 12px;
    text-decoration: none;
    font-size: 13px;
}

.shop-name {
    font-size: 13px;
    color: #777;
}


#regalia {
    background:#fafafa;

    padding-bottom: 40px !important;


}

.shop-card {
    background:#fff;
    border-radius:16px;
    padding:18px 10px;
    text-align:center;
    transition:.3s;
    border:1px solid #eee;
    height:100%;
}

.shop-card:hover {
    transform:translateY(-6px);
    box-shadow:0 15px 35px rgba(0,0,0,0.08);
}

.shop-logo {
    width:75px;
    height:75px;
    margin:0 auto 12px;
    border-radius:50%;
    overflow:hidden;
    background:#f5f5f5;
    display:flex;
    align-items:center;
    justify-content:center;
}

.shop-logo img {
    width:100%;
    height:100%;
    object-fit:cover;
}

.shop-name a {
    font-size:14px;
    font-weight:600;
    color:#4a3f3b;
    text-decoration:none;
    display:block;
    margin-bottom:10px;
}

.shop-name a:hover {
    color:#c8a96a;
}

.browse-btn {
    display:inline-block;
    padding:6px 14px;
    font-size:12px;
    border-radius:20px;
    background:#c8a96a;
    color:#fff;
    text-decoration:none;
    transition:.3s;
}

.browse-btn:hover {
    background:#a8894f;
}
/* Discount Badge */
.discount-badge {
    position:absolute;
    top:12px;
    left:12px;
    background:#e63946;
    color:#fff;
    padding:6px 10px;
    font-size:12px;
    font-weight:600;
    border-radius:20px;
    box-shadow:0 5px 15px rgba(0,0,0,.15);
    z-index:2;
}

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    

     <section id="slider" class="row">
<div class="hero_screen slider_1 owl-carousel">

<asp:Repeater ID="rptSlider" runat="server">
<ItemTemplate>

<div class="owl-item">

<img src='<%# Eval("ImageURL") %>' alt="">

<div class="text_lines row m0">
<div class="container text-left">

<h3><%# Eval("Title1") %></h3>
<h2><%# Eval("Title2") %></h2>

<h4>
<a class="theme_btn with_i"
href='<%# Eval("ButtonLink") %>'>

<i class="fas fa-plus-circle"></i>
<%# Eval("ButtonText") %>

</a>
</h4>

</div>
</div>

</div>

</ItemTemplate>
</asp:Repeater>

</div>
</section>

      <!--Slider-->  

    
      


      <section id="ring_sec" class="ring_sec rs_withgap ">
         <div id="trigger" class="container ">
            <div class="row">
               <div class="col-md-6 col-lg-4  diamond_j_cont">
                  <div  class="diamond_j">
                  </div>
                  <div class="diamond_b">
                     <img alt="" class="img-responsive"  src="images/ring.png">
                  </div>
               </div>
               <div   class="col-md-6  col-lg-7  ring_cont">
                  <h3>ABOUT REGALIA</h3>
                  <p>Lorem ipsum dolor sit amet, consectetur adipiscing elit. In pellentesque, diam viverra lacinia sodales, elit turpis consequat sapien, nec feugiat ex urna quis libero. Sed vel purus iaculis, lobortis neque vel, commodo enim. Quisque sollicitudin arcu ullamcorper libero consectetur commodo. </p>
                  <p>
                     lobortis neque vel, commodo enim!
                  </p>
                  <a  class="com_btn" href="products.aspx">Start shopping</a>
               </div>
            </div>
         </div>
      </section>

                  <section id="featureCategory" class="row contentRowPad pt-0">
            <div class="container-fluid">

            <div class="row m0 sectionTitle">
            <h3>our featured categories</h3>
            <h5>make easy shop with our categories</h5>
            </div>

            <div class="owl-carousel featureCats row m0">

            <asp:Repeater ID="rptCategories" runat="server">
            <ItemTemplate>

            <div class="item">
            <div class="row m0 imgHov">

            <img src='<%# Eval("CategoryImage") %>' alt="">

            <div class="row m0 hovArea">
            <i class="fas fa-heart-o"></i><br>

            <h4><%# Eval("ProductCount") %> items</h4>

            <a href='products.aspx?catid=<%# Eval("CategoryID") %>'>
            shop now
            </a>

            </div>
            </div>

            <div class="cat_h">
            <a href='products.aspx?catid=<%# Eval("CategoryID") %>'>

            <h4><%# Eval("CategoryName") %></h4>
            <span>See the Collection</span>

            </a>
            </div>

            </div>

            </ItemTemplate>
            </asp:Repeater>

            </div>
            </div>
            </section>

    
      <section id="featureProducts" class="row contentRowPad pt-0" >
<div class="container-fluid">

<div class="row sectionTitle">
<h3>featured products</h3>
<h5>know more about our latest collection</h5>
</div>

<div class="row m0">

    
<asp:Repeater ID="rptProducts" runat="server" OnItemCommand="rptProducts_ItemCommand">

<ItemTemplate>


<div class="col-sm-3 product">
<div class="product-card">

    <!-- IMAGE AREA -->
    <div class="image-wrapper">

        <a href='singleproduct.aspx?id=<%# Eval("ProductID") %>'>

            <img class="main-img"
                 src='<%# Eval("MainImage") %>' />

            <img class="hover-img"
                 src='<%# Eval("HoverImage") ?? Eval("MainImage") %>' />

        </a>

        <!-- DISCOUNT BADGE -->
<div class="discount-badge">
    <%# 
        Math.Round(
            (
                (Convert.ToDecimal(Eval("OldPrice")) - 
                 Convert.ToDecimal(Eval("Price")))
                / Convert.ToDecimal(Eval("OldPrice"))
            ) * 100
        ) 
    %>% OFF
</div>

        <!-- Wishlist icon top-right -->
        <div class="wishlist-top">
            <asp:LinkButton 
                ID="btnWishlist"
                runat="server"
                CommandName="wishlist"
                CommandArgument='<%# Eval("ProductID") %>'
                CssClass="wishlist-btn">

                <i class='<%# IsInWishlist(Convert.ToInt32(Eval("ProductID"))) 
                    ? "fas fa-heart text-danger" 
                    : "far fa-heart" %>'></i>

            </asp:LinkButton>
        </div>

    </div>

    <!-- PRODUCT INFO -->
    <div class="product-info">

        <div class="category">
            <%# Eval("Category") %>
        </div>

        <div class="product-name">
            <a href='singleproduct.aspx?id=<%# Eval("ProductID") %>'>
                <%# Eval("ProductName") %>
            </a>
        </div>

        <div class="price">

    <!-- Old Increased Price (Crossed) -->
    <span class="old-price">
        ₹<%# Convert.ToDecimal(Eval("OldPrice")).ToString("0.00") %>/-
    </span>
            &nbsp;
            
    <!-- Actual Price -->
    <span class="new-price">
        ₹<%# Convert.ToDecimal(Eval("Price")).ToString("0.00") %>/-
    </span>

</div>

        <div class="bottom-row">

            <asp:LinkButton ID="lnkAddToCart"
                runat="server"
                CommandArgument='<%# Eval("ProductID") %>'
                OnClick="lnkAddToCart_Click"
                CssClass="add-btn">
                Add to Cart
            </asp:LinkButton>

        </div>

        <!-- SHOP NAME -->
        <div class="shop-name">
            <a href='products.aspx?shopid=<%# Eval("ShopID") %>'>
                <%# Eval("ShopName") %>
            </a>
        </div>

    </div>

</div>
</div>

</ItemTemplate>

</asp:Repeater>

</div>
</div>
</section>

   
      <!--Feature Categories-->
      <section id="regalia" class="row contentRowPad pt-0 pb-0">
<div class="container-fluid">

<div class="row sectionTitle text-center mb-4">
<h3>Shop by Shops</h3>
<h5>Shop over our best shops</h5>
</div>

<div class="row">

<asp:Repeater ID="rptShops" runat="server">

<ItemTemplate>

<div class="col-6 col-sm-4 col-md-3 col-lg-2 mb-4">
    <div class="shop-card">

        <div class="shop-logo">
            <img src='<%# Eval("ShopLogo") %>' alt="">
        </div>

        <div class="shop-name">
            <a href='products.aspx?shopid=<%# Eval("ShopID") %>'>
                <%# Eval("ShopName") %>
            </a>
        </div>

        <div class="shop-btn">
            <a href='products.aspx?shopid=<%# Eval("ShopID") %>' 
               class="browse-btn">
               Browse Now
            </a>
        </div>

    </div>
</div>

</ItemTemplate>

</asp:Repeater>

</div>
</div>
</section>

      <!--Feature Products 4 Collumn-->
      <section id="testimonialTabs" class="row contentRowPad pt-0">
<div class="container">

<div class="row sectionTitle">
    <h3>some words from our customers</h3>
    <h5>we satisfied more than 700 customers</h5>
</div>

<div class="row text-center">

<!-- TAB CONTENT -->
<div class="tab-content testiTabContent">

<asp:Repeater ID="rptTestiContent" runat="server">

<ItemTemplate>

<div role="tabpanel"
class='tab-pane <%# Container.ItemIndex==0 ? "active" : "" %>'
id='testi<%# Container.ItemIndex+1 %>'>

<p>
<span class="t_q_start">“</span>
<%# Eval("Message") %>
<span class="t_q_end">”</span>
</p>

<h5 class="customerName">
<%# Eval("CustomerName") %>
</h5>

</div>

</ItemTemplate>

</asp:Repeater>

</div>



<!-- THUMBNAILS -->
<ul class="nav nav-tabs" role="tablist" id="testiTab">

<asp:Repeater ID="rptTestiThumb" runat="server">

<ItemTemplate>

<li role="presentation"
class='<%# Container.ItemIndex==0 ? "active" : "" %>'>

<a href='#testi<%# Container.ItemIndex+1 %>'
aria-controls='testi<%# Container.ItemIndex+1 %>'
role="tab"
data-toggle="tab">

<img src='<%# 
Eval("CustomerImage")==DBNull.Value || Eval("CustomerImage").ToString()=="" 
? "images/testimonial/default.png"
: Eval("CustomerImage") %>' alt="">

</a>



</li>

</ItemTemplate>

</asp:Repeater>

<li class="tab_arrow"></li>

</ul>

</div>
</div>
</section>

 

</asp:Content>

