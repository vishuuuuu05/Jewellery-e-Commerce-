<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="singleblog.aspx.cs" Inherits="singleblog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     
    <section id="breadcrumbRow" class="row">
        <h2>sinlge post</h2>
        <div class="row pageTitle m0">
            <div class="container">
                <h4 class="fleft">sinlge post</h4>
                <ul class="breadcrumb">
                    <li><a href="index.html">home</a></li>
                    <li class="active">sinlge post</li>
                </ul>
            </div>
        </div>
    </section>
    
    <section class="row contentRowPad">
        <div class="container">
            <div class="row">
                <div class="col-sm-12 col-md-12 mx-auto">                    
                    <div class="blog single_post">

    <div class="row m0 titleRow">

        <!-- DATE -->
        <div class="fleft date">
            <asp:Literal ID="litDay" runat="server"></asp:Literal>
            <span>
                <asp:Literal ID="litMonth" runat="server"></asp:Literal>
            </span>
        </div>

        <!-- TITLE -->
        <div class="fleft titlePart">

            <h4 class="blogTitle heading">
                <asp:Literal ID="litTitle" runat="server"></asp:Literal>
            </h4>

            <p class="m0">
                By <a href="#">
                    <asp:Literal ID="litAuthor" runat="server"></asp:Literal>
                </a>
            </p>

        </div>
    </div>


    <!-- IMAGE -->
    <div class="row m0 featureImg">
        <asp:Image ID="imgBlog"
            runat="server"
            Width="100%" />
    </div>

                     <!-- SHORT DESCRIPTION -->
<div class="row m0 excerpt">
    <asp:Literal ID="litshortdesc" runat="server"></asp:Literal>
</div>
<br />

    <!-- FULL BLOG -->
    <div class="row m0 excerpt">
        <asp:Literal ID="litFullDesc" runat="server"></asp:Literal>
    </div>

</div>
 <!--Blog Row End-->
                  
                </div>
                
            </div>
        </div>
    </section>


    

</asp:Content>

