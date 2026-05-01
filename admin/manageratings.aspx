<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="manageratings.aspx.cs" Inherits="manageratings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<style>

.pageWrapper{
max-width:1000px;
margin:auto;
}

.pageTitle{
margin-bottom:25px;
font-weight:600;
}

.review-card{
padding:22px;
border:1px solid #eee;
margin-bottom:18px;
border-radius:8px;
background:#fff;
box-shadow:0 4px 18px rgba(0,0,0,.05);
transition:.2s;
}

.review-card:hover{
box-shadow:0 6px 25px rgba(0,0,0,.08);
}

.review-header{
font-size:16px;
font-weight:600;
margin-bottom:6px;
}

.review-user{
font-size:13px;
color:#888;
margin-bottom:10px;
}

.review-rating{
margin-bottom:10px;
}

.star{
color:#f4b400;
font-size:16px;
}

.review-text{
color:#555;
line-height:1.5;
margin-bottom:15px;
}

.btn{
padding:6px 14px;
border:none;
cursor:pointer;
border-radius:5px;
font-size:13px;
margin-right:6px;
}

.approve{
background:#28a745;
color:white;
}

.approve:hover{
background:#218838;
}

.reject{
background:#ffc107;
color:#333;
}

.reject:hover{
background:#e0a800;
}

.delete{
background:#dc3545;
color:white;
}

.delete:hover{
background:#c82333;
}

</style>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="pageWrapper">

<h2 class="pageTitle">Pending Reviews</h2>

<asp:Repeater ID="rptReviews" runat="server" OnItemCommand="rptReviews_ItemCommand">

<ItemTemplate>

<div class="review-card">

<div class="review-header">
Product: <%# Eval("ProductName") %>
</div>

<div class="review-user">
User: <%# Eval("FullName") %>
</div>

<div class="review-rating">
Rating: <%# GetStars(Convert.ToInt32(Eval("Rating"))) %>
</div>

<div class="review-text">
<%# Eval("ReviewText") %>
</div>

<asp:Button 
ID="btnApprove"
runat="server"
Text="Approve"
CssClass="btn approve"
CommandName="approve"
CommandArgument='<%# Eval("ReviewID") %>' />

<asp:Button 
ID="btnReject"
runat="server"
Text="Reject"
CssClass="btn reject"
CommandName="reject"
CommandArgument='<%# Eval("ReviewID") %>' />

<asp:Button 
ID="btnDelete"
runat="server"
Text="Delete"
CssClass="btn delete"
CommandName="delete"
CommandArgument='<%# Eval("ReviewID") %>' />

</div>

</ItemTemplate>

</asp:Repeater>

</div>

</asp:Content>