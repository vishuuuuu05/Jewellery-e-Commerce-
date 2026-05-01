<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="manageblogs.aspx.cs" Inherits="manageblogs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<style>

.adminCard{
max-width:1100px;
margin:auto;
background:#fff;
padding:35px;
box-shadow:0 5px 30px rgba(0,0,0,.06);
border-radius:8px;
}

.adminTitle{
margin-bottom:20px;
}

.table{
width:100%;
border-collapse:collapse;
}

.table th{
background:#f5f5f5;
padding:12px;
text-align:left;
}

.table td{
padding:12px;
border-top:1px solid #eee;
}

.blog-img{
width:100px;
border-radius:6px;
}

.btn-delete{
background:#e74c3c;
color:#fff;
border:none;
padding:6px 12px;
border-radius:5px;
cursor:pointer;
}

.btn-status{
background:#27ae60;
color:#fff;
border:none;
padding:6px 12px;
border-radius:5px;
cursor:pointer;
}

.btn-status.off{
background:#999;
}

</style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="adminCard">

<h2 class="adminTitle">Manage Blogs</h2>

<asp:GridView 
ID="gvBlogs"
runat="server"
AutoGenerateColumns="false"
CssClass="table"
DataKeyNames="BlogID"
OnRowCommand="gvBlogs_RowCommand">

<Columns>

<asp:BoundField DataField="BlogID" HeaderText="ID" />

<asp:TemplateField HeaderText="Image">
<ItemTemplate>
<img src='<%# ResolveUrl("~/" + Eval("BlogImage")) %>' class="blog-img"/>
</ItemTemplate>
</asp:TemplateField>

<asp:BoundField DataField="Title" HeaderText="Title" />

<asp:BoundField DataField="Author" HeaderText="Author" />

<asp:BoundField DataField="CreatedDate" HeaderText="Date"
DataFormatString="{0:dd MMM yyyy}" />

<asp:TemplateField HeaderText="Status">
<ItemTemplate>

<asp:Button ID="Button1"
runat="server"
Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>'
CommandName="toggle"
CommandArgument='<%# Eval("BlogID") %>'
CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn-status" : "btn-status off" %>' />

</ItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Delete">
<ItemTemplate>

<asp:Button ID="Button2"
runat="server"
Text="Delete"
CommandName="deleteRow"
CommandArgument='<%# Eval("BlogID") %>'
CssClass="btn-delete"/>

</ItemTemplate>
</asp:TemplateField>

</Columns>

</asp:GridView>

</div>

</asp:Content>