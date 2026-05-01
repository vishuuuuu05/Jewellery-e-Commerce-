<%@ Page 
Title="Blog | Regalia Jewellery Tips, Fashion & Styling Guide"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="blog.aspx.cs"
Inherits="blog" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <meta name="description" content="Read the latest jewellery trends, fashion styling tips, and buying guides on the Regalia blog. Discover expert advice and inspiration." />

<meta name="keywords" content="jewellery blog, fashion blog, jewellery styling tips, jewellery buying guide, Regalia blog" />

<link rel="canonical" href="https://yourdomain.com/blog.aspx" />

<meta property="og:title" content="Regalia Blog - Jewellery & Fashion Tips" />
<meta property="og:description" content="Explore jewellery trends, styling tips, and fashion insights from Regalia." />
<meta property="og:type" content="website" />
<meta property="og:url" content="https://yourdomain.com/blog.aspx" />
<meta property="og:image" content="https://yourdomain.com/images/blog-banner.jpg" />

    <style>

.blogExcerpt{
display:-webkit-box;
-webkit-line-clamp:2;
-webkit-box-orient:vertical;
overflow:hidden;
line-height:1.6;
height:3.2em;
color:#666;
}

/* IMAGE FIX */
.featureImg img{
width:100%;
height:260px;
object-fit:cover;
}

</style>

    <style>

.blogPagination{
display:flex;
justify-content:center;
align-items:center;
gap:25px;
margin-top:60px;
}

.pageBtn{
padding:10px 22px;
border:1px solid #ddd;
background:#fff;
color:#333;
font-weight:600;
transition:.3s;
text-decoration:none;
}

.pageBtn:hover{
background:#c1a89f;
color:#fff;
border-color:#c1a89f;
}

.pageNumber{
font-weight:700;
font-size:18px;
}

</style>



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

      <section id="breadcrumbRow" class="row">
         <h2>blog</h2>
         <div class="row pageTitle m0">
            <div class="container">
               <h4 class="fleft">blog</h4>
               <ul class="breadcrumb">
                  <li><a href="index.html">home</a></li>
                  <li class="active">blog</li>
               </ul>
            </div>
         </div>
      </section>
      <section class="row contentRowPad">
         <div class="container">
            <div class="row">

              <asp:Repeater ID="rptBlogs" runat="server">

<ItemTemplate>

<div class="col-sm-4 col-md-4 blog">

<div class="row m0 titleRow">

<div class="fleft date">
<%# Eval("CreatedDate","{0:dd}") %>
<span><%# Eval("CreatedDate","{0:MMM}") %></span>
</div>

<div class="fleft titlePart">

<a href='singleblog.aspx?id=<%# Eval("BlogID") %>'>
<h4 class="blogTitle heading">
<%# Eval("Title") %>
</h4>
</a>

<p class="m0">
By <a href="#"><%# Eval("Author") %></a>
</p>

</div>

<div class="row m0 featureImg">
<img src='<%# Eval("BlogImage") %>' />
</div>

<div class="row m0 excerpt blogExcerpt">
    <%# Eval("ShortDescription") %>
</div>


</div>
</div>

</ItemTemplate>

</asp:Repeater>

                


            </div>
         </div>

          <div class="blogPagination">

<asp:LinkButton 
ID="btnPrev"
runat="server"
OnClick="btnPrev_Click"
CssClass="pageBtn">
← Previous
</asp:LinkButton>

<span class="pageNumber">
<asp:Label ID="lblPage" runat="server"/>
</span>

<asp:LinkButton 
ID="btnNext"
runat="server"
OnClick="btnNext_Click"
CssClass="pageBtn">
Next →
</asp:LinkButton>

</div>


      </section>

</asp:Content>

