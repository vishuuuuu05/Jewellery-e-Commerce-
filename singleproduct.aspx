<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="singleproduct.aspx.cs" Inherits="singleproduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style>
        /* ================= GLOBAL ================= */
body {
    background:#f8f6f3;
}

.heading {
    font-weight:600;
    letter-spacing:.5px;
}

/* ================= IMAGE SECTION ================= */

#productImageSlider,
#productImageSliderNav {
    border-radius:18px;
    overflow:hidden;
}

#productImageSlider {
    background:#fff;
    padding:15px;
    box-shadow:0 20px 40px rgba(0,0,0,.05);
}

#productImageSliderNav {
    margin-top:15px;
}

/* ================= PRODUCT INFO ================= */

.singleProduct {
    background:#fff;
    padding:40px;
    border-radius:22px;
    box-shadow:0 30px 60px rgba(0,0,0,.06);
}

.price {
    margin:15px 0;
}

.product-price {
    font-size:30px;
    font-weight:700;
    color:#c8a96a;
}

.old-price {
    font-size:18px;
    text-decoration:line-through;
    color:#aaa;
    margin-right:10px;
}

.starsRow {
    margin-bottom:15px;
}

.stars i {
    color:#f4b400;
}

/* ================= PRODUCT DETAILS ================= */

.descList dt {
    font-weight:600;
    color:#444;
}

.descList dd {
    margin-bottom:8px;
    color:#777;
}

.shortDesc {
    margin:20px 0;
    color:#555;
    line-height:1.6;
}

/* ================= SIZE SELECT ================= */

.sizeSelect {
    border-radius:12px;
    border:1px solid #ddd;
    padding:8px 12px;
}

.sizeSelect:focus {
    border-color:#c8a96a;
    box-shadow:0 0 10px rgba(200,169,106,.25);
}

/* ================= BUTTONS ================= */


.btn-primary:hover {
    background:#a8894f;
}

.wce a {
    color:#555;
    font-weight:500;
    transition:.3s;
}

.wce a:hover {
    color:#c8a96a;
}

/* ================= QUANTITY ================= */

.quantity .form-control {
    border-radius:10px;
    width:80px;
    text-align:center;
}

/* ================= TABS ================= */

.nav-tabs {
    border:none;
    margin-top:50px;
}

.nav-tabs > li > a {
    border:none;
    background:#f2f2f2;
    border-radius:30px;
    margin-right:10px;
    padding:10px 20px;
    transition:.3s;
}

.nav-tabs > li.active > a,
.nav-tabs > li > a:hover {
    background:#c8a96a;
    color:#fff;
}

.shortcodeTabContent {
    background:#fff;
    padding:30px;
    border-radius:20px;
    box-shadow:0 25px 50px rgba(0,0,0,.05);
    margin-top:20px;
}

/* ================= REVIEW SECTION ================= */

.reviewAdd {
    margin-top:30px;
}

.reviewForm .form-control {
    border-radius:12px;
    border:1px solid #ddd;
}

.reviewForm .form-control:focus {
    border-color:#c8a96a;
    box-shadow:0 0 10px rgba(200,169,106,.25);
}

.star-rating span {
    font-size:28px;
    cursor:pointer;
    color:#ddd;
    transition:.2s;
}

.star-rating span.active,
.star-rating span:hover {
    color:#f4b400;
}

/* ================= RELATED PRODUCTS ================= */

.productInner {
    background:#fff;
    padding:18px;
    border-radius:18px;
    transition:.3s;
    box-shadow:0 15px 35px rgba(0,0,0,.04);
}

.productInner:hover {
    transform:translateY(-8px);
    box-shadow:0 25px 45px rgba(0,0,0,.08);
}

.proName {
    font-weight:600;
    margin-top:12px;
}

.proBuyBtn .btn {
    border-radius:30px;
    background:#c8a96a;
    border:none;
    color:#fff;
    padding:6px 18px;
}

.proBuyBtn .btn:hover {
    background:#a8894f;
}
    </style>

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
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <section id="breadcrumbRow" class="row">
        <div class="row pageTitle m0">
            <div class="container">
                <h4 class="fleft"><asp:Literal ID="litProductName" runat="server"></asp:Literal></h4>
                <ul class="breadcrumb">
                    <li><a href="index.html">Home</a></li>
                    <li><a href="products.aspx">Products</a></li>
                    <li class="active"><asp:Literal ID="litCategory" runat="server"></asp:Literal></li>
                </ul>
            </div>
        </div>
    </section>
    
    <section class="row contentRowPad">
        <div class="container">
            <div class="row singleProduct">
                <div class="col-sm-7 " >
                    <!-- Product Images Slider -->
                    <div class="row m0 flexslider" style="border: 1px solid #ccc;" id="productImageSlider">
                        <ul class="slides">
                            <asp:Literal ID="litProductImages" runat="server"></asp:Literal>
                        </ul>
                    </div>
                    
                    <!-- Product Thumbnails -->
                    <div class="row m0 flexslider" id="productImageSliderNav">
                        <ul class="slides">
                            <asp:Literal ID="litProductThumbs" runat="server"></asp:Literal>
                        </ul>
                    </div>
                </div>
                
                <div class="col-sm-5">
                    <div class="row m0">
                        <h4 class="heading"><asp:Literal ID="litProductName2" runat="server"></asp:Literal></h4>
                        
                        <!-- Price Display -->
                        <h3 class="heading price">
                            <asp:Literal ID="litTotalPrice" runat="server"></asp:Literal><span>/-</span>
                        </h3>
                        
                        <!-- Rating -->
                        <div class="row m0 starsRow">
                            <div class="stars fleft">
                                <asp:Literal ID="litRatingStars" runat="server"></asp:Literal>
                            </div>
                            <div class="fleft">
                                <asp:Literal ID="litReviewCount" runat="server"></asp:Literal>
                                <span>|</span> 
                                <a href="#review" data-toggle="tab">Add Your Review</a>
                            </div>
                        </div>
                        
                        <!-- Product Details -->
                        <div class="row descList m0">
                            <dl class="dl-horizontal">
                                <dt>Shop :</dt>
                                <dd><asp:Literal ID="litShopName" runat="server"></asp:Literal></dd>
                                <dt>Availability :</dt>
                                <dd>
                                    <asp:Label ID="lblStock" runat="server">
                                        <asp:Literal ID="litStockStatus" runat="server"></asp:Literal>
                                    </asp:Label>
                                </dd>
                                <dt>Product Code :</dt>
                                <dd><asp:Literal ID="litProductCode" runat="server"></asp:Literal></dd>
                                <dt>Purity :</dt>
                                <dd><asp:Literal ID="litPurity" runat="server"></asp:Literal></dd>
                                <dt>Weight :</dt>
                                <dd><asp:Literal ID="litWeight" runat="server"></asp:Literal></dd>
                                <dt>Stone Type :</dt>
                                <dd><asp:Literal ID="litStoneType" runat="server"></asp:Literal></dd>
                            </dl>
                        </div>
                        
                        <!-- Description -->
                        <div class="row m0 shortDesc">
                            <asp:Literal ID="litDescription" runat="server"></asp:Literal>
                        </div>
                        
                        <!-- Variations -->
                        <div class="row m0 form-inline">
                            <div class="form-group">
                                <label class="heading proAttr">Size :</label>
                                <asp:DropDownList ID="ddlVariations" runat="server" 
                                    CssClass="selectpicker sizeSelect form-control">
                                </asp:DropDownList>
                            </div>
                        </div>
                        
                        <!-- Action Buttons -->
                        <div class="row m0">
                            <ul class="list-inline wce">
                                <li>
                                 <asp:LinkButton ID="btnWishlist"
    runat="server"
    OnClick="btnAddToWishlist_Click"
    CommandArgument='<%# Eval("ProductID") %>'>

    <i id="iconWish" runat="server" class="far fa-heart"></i>
    Add to Wishlist

</asp:LinkButton>

                                </li>
                              
                            </ul>
                        </div>
                        
                        <!-- Add to Cart -->
                        <div class="row m0 qtyAtc">
                            <div class="fleft quantity">
                                <div class="fleft">Qty <span>=</span></div>
                                <div class="input-group spinner">
                                    <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Text="1" 
                                        TextMode="Number" min="1" max="10"></asp:TextBox>
                                   
                                </div>
                            </div>
                            <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" 
                                CssClass=" btn btn-primary  " OnClick="btnAddToCart_Click" />
                        </div>
                    </div>
                </div>
            </div>
            
            <!-- Product Tabs -->
            <div class="row m0 tabRow">
                <ul class="nav nav-tabs" role="tablist" id="shortcodeTab">
                    <li role="presentation" class="active">
                        <a href="#description" aria-controls="description" role="tab" data-toggle="tab">
                            <i class="fas fa-align-left"></i> Description
                        </a>
                    </li>
                    <li role="presentation">
                        <a href="#review" aria-controls="review" role="tab" data-toggle="tab">
                            <i class="fas fa-thumbs-up"></i> Reviews
                        </a>
                    </li>
                   
                </ul>
                
                <div class="tab-content shortcodeTabContent">
                    <!-- Description Tab -->
                    <div role="tabpanel" class="tab-pane row m0 active" id="description">
                        <div class="fleft desc">
                            <h5 class="heading">Product Details</h5>
                            <asp:Literal ID="litFullDescription" runat="server"></asp:Literal>
                        </div>
                    </div>
                    
                    <!-- Reviews Tab -->
                    <div role="tabpanel" class="tab-pane row m0" id="review">
                        <div class="row m0 reviewCount">
                            <asp:Literal ID="litReviewCountTab" runat="server"></asp:Literal>
                        </div>
                        
                        <!-- Existing Reviews -->
                        <asp:Literal ID="litReviews" runat="server"></asp:Literal>
                        
                        <!-- Add Review Form -->
                        <div class="row m0 reviewAdd">
                            <h4 class="heading">Add a Review</h4>
                            <div class="row m0 reviewForm">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <asp:TextBox ID="txtReviewerName" runat="server"
CssClass="form-control"
placeholder="Your Name *"
ReadOnly="true"></asp:TextBox>
                                    </div>
                                    <div class="col-sm-6">
                                       <asp:TextBox ID="txtReviewerEmail" runat="server"
CssClass="form-control"
placeholder="Your Name *"
ReadOnly="true"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12 ratingStars">
                                        Your Rating 
                                        <div class="star-rating">
                                           <span class="fas fa-star" data-rating="1"></span>
<span class="fas fa-star" data-rating="2"></span>
<span class="fas fa-star" data-rating="3"></span>
<span class="fas fa-star" data-rating="4"></span>
<span class="fas fa-star" data-rating="5"></span>

                                            <asp:HiddenField ID="hfRating" runat="server" Value="0" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <h4 class="heading">Your Review</h4>
                                        <asp:TextBox ID="txtReview" runat="server" 
                                            CssClass="form-control reviewText" TextMode="MultiLine" 
                                            Rows="5" placeholder="Write your review here..."></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-12">
                                        <asp:Button ID="btnSubmitReview" runat="server" 
                                            Text="Submit Review" CssClass="btn btn-primary filled" 
                                            OnClick="btnSubmitReview_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                   
                </div>
            </div>
            
            <!-- Related Products -->
          <div class="row shortcodesRow m0">

    <div class="row sectionTitle">
        <h3>Related Products</h3>
        <h5>You might also like these products</h5>
    </div>

    <asp:Repeater ID="rptRelatedProducts" runat="server" OnItemDataBound="rptRelatedProducts_ItemDataBound">
        <ItemTemplate>

            <div class="col-sm-3">

                <div class="product-card">

                    <!-- DISCOUNT BADGE -->
                  <div class="discount-badge">
    <%# Convert.ToInt32(Eval("DiscountPercent")) %>% OFF
</div>

                    <!-- IMAGE -->
                    <div class="image-wrapper">

                        <img class="main-img"
                             src='<%# Eval("PrimaryImage") %>'
                             alt='<%# Eval("ProductName") %>' />

                        <img class="hover-img"
                             src='<%# Eval("PrimaryImage") %>'
                             alt='<%# Eval("ProductName") %>' />

                        <!-- WISHLIST -->
                      <asp:LinkButton 
    ID="btnWishRelated"
    runat="server"
    CssClass="wishlist-top"
    CommandArgument='<%# Eval("ProductID") %>'
    OnCommand="btnWishRelated_Command">

    <i runat="server" id="iconRelatedWish" class="far fa-heart"></i>

</asp:LinkButton>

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

                        <!-- PRICE -->
                        <div class="price">

                            <span class="old-price">
                                ₹ <%# Convert.ToDecimal(Eval("OldPrice")).ToString("F2") %>/-
                            </span>

                            <span class="new-price">
                                ₹ <%# Convert.ToDecimal(Eval("Price")).ToString("F2") %>/-
                            </span>

                        </div>

                        <div class="bottom-row">
                            <a href='singleproduct.aspx?id=<%# Eval("ProductID") %>'
                               class="add-btn">
                               View Details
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
    
    <!-- Hidden Fields -->
    <asp:HiddenField ID="hfProductId" runat="server" />
    
    <!-- JavaScript for quantity spinner -->
    

    <script>

        Sys.Application.add_load(function () {

            $(".star-rating span").off("click").on("click", function () {

                var rating = $(this).data("rating");

                $("#<%= hfRating.ClientID %>").val(rating);

        $(".star-rating span").removeClass("active");

        $(this).prevAll().addBack().addClass("active");

    });

});

</script>




</asp:Content>