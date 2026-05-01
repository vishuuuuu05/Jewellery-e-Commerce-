<%@ Page 
Title="About Regalia Jewellery Store | Premium Jewellery & Accessories"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="about.aspx.cs"
Inherits="about" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


    <meta name="description" content="Learn about Regalia Jewellery Store, our journey, mission, and commitment to providing premium jewellery and accessories with high quality and trusted service." />

<meta name="keywords" content="about regalia, jewellery store about us, regalia jewellery brand, online jewellery shop story" />
    
<link rel="canonical" href="https://yourdomain.com/about.aspx" />

<meta property="og:title" content="About Regalia Jewellery Store" />
<meta property="og:description" content="Discover the story behind Regalia and how we deliver premium jewellery and fashion accessories." />
<meta property="og:type" content="website" />
<meta property="og:url" content="https://yourdomain.com/about.aspx" />
<meta property="og:image" content="https://yourdomain.com/images/og-about.jpg" />


    <style>
        .testimonial-wrapper{
    width:100%;
    margin:40px 0;
    padding:60px 8%;
    background:#ffffff;
    box-shadow:0 10px 40px rgba(0,0,0,.05);
}

/* GRID for professional layout */
.testimonial-grid{
    display:grid;
    grid-template-columns:1fr 1fr;
    gap:25px;
}

/* message full row */
.full-width{
    grid-column:1 / -1;
}

.form-control{
    width:100%;
    height:50px;
    border:1px solid #e2e2e2;
    border-radius:8px;
    padding-left:14px;
    font-size:15px;
}

textarea.form-control{
    height:140px;
    padding-top:12px;
}

.btn-save{
    width:260px;
    height:52px;
    border:none;
    background:#735c54;
    color:#fff;
    border-radius:10px;
    font-size:16px;
    cursor:pointer;
}

/* center button */
.btn-area{
    text-align:center;
    margin-top:10px;
}

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <!--Header-->
      <section id="breadcrumbRow" class="row">
         <h2>About us</h2>
         <div class="row pageTitle m0">
            <div class="container">
               <h4 class="fleft">About us</h4>
               <ul class="breadcrumb">
                  <li><a href="index.html">home</a></li>
                  <li class="active">about us</li>
               </ul>
            </div>
         </div>
      </section>
      <section id="whatWeDid" class="row contentRowPad">
         <div class="container">
            <div class="row">
               <div class="col-sm-6 tab_menu">
                  <div class="row m0">
                     <ul class="nav navbar-right" role="tablist" id="myTab">
                        <li role="presentation" class="active"><a href="#wwd2021" aria-controls="wwd2021" role="tab" data-toggle="tab">2021</a></li>
                        <li role="presentation"><a href="#wwd2020" aria-controls="wwd2020" role="tab" data-toggle="tab">2020</a></li>
                        <li role="presentation"><a href="#wwd2019" aria-controls="wwd2019" role="tab" data-toggle="tab">2019</a></li>
                        <li role="presentation"><a href="#wwd2018" aria-controls="wwd2018" role="tab" data-toggle="tab">2018</a></li>
                     </ul>
                  </div>
               </div>
               <div class="col-sm-6 tab-contents">
                  <div class="tab-content">
                     <div role="tabpanel" class="tab-pane active" id="wwd2021">
                        <h3>What we did in 2021</h3>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                     </div>
                     <div role="tabpanel" class="tab-pane" id="wwd2020">
                        <h3>What we did in 2020</h3>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                     </div>
                     <div role="tabpanel" class="tab-pane" id="wwd2019">
                        <h3>What we did in 2019</h3>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                     </div>
                     <div role="tabpanel" class="tab-pane" id="wwd2018">
                        <h3>What we did in 2018</h3>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                        <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.to help our lovely customers.</p>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </section>
      <section id="hww" class="row contentRowPad">
         <div class="container">
            <h3>how we work</h3>
            <div class="col-sm-4">
               <h5><span>01.</span> Planning</h5>
               <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
            </div>
            <div class="col-sm-4">
               <h5><span>02.</span> Designing</h5>
               <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
            </div>
            <div class="col-sm-4">
               <h5><span>03.</span> Shipping</h5>
               <p>We provide the best Quality of products to you.We are always here to help our lovely customers.We ship our products anywhere with more secure.</p>
            </div>
         </div>
      </section>
     
      <section id="testimonialTabs" class="row contentRowPad">
<div class="container">

<div class="row sectionTitle">
    <h3>some words from our customers</h3>
    <h5>we satisfied more than 700 customers</h5>
</div>

<div class="row">

<asp:Repeater ID="rptTestimonials" runat="server">

<ItemTemplate>

<div class="col-sm-6">
    <div class="row m0 testimonialStyle2">
        <div class="testiInner">

            <p>
            “ <%# Eval("Message") %> ”
            </p>

            <div class="row m0 clientInfo">

                <div class="thumbnail">
                    <img src='<%# 
                        string.IsNullOrEmpty(Eval("CustomerImage").ToString()) 
                        ? "images/testimonial/default.png" 
                        : Eval("CustomerImage").ToString()
                    %>' alt="">
                </div>

                <div class="clientName">
                    <%# Eval("CustomerName") %>
                </div>

            </div>

        </div>
    </div>
</div>

</ItemTemplate>

</asp:Repeater>

</div>
</div>
</section>

      <!--Testimonial Tabs-->
      
    <div class="testimonial-wrapper">

<h2 style="text-align:center;margin-bottom:40px;">
Share Your Experience
</h2>

<div class="testimonial-grid">

<asp:TextBox ID="txtName"
runat="server"
CssClass="form-control"
placeholder="Your Name" />

<asp:FileUpload ID="fuImg"
runat="server"
CssClass="form-control"/>

<asp:TextBox ID="txtMsg"
runat="server"
TextMode="MultiLine"
CssClass="form-control full-width"
placeholder="Write your experience..." />

</div>



<div class="btn-area">
<asp:Button ID="btnSubmit"
runat="server"
Text="Submit Review"
CssClass="btn-save"
OnClick="btnSubmit_Click"/>

</div>

</div>



</asp:Content>

