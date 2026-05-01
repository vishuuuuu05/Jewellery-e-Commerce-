<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="managecontactmessages.aspx.cs" Inherits="managecontactmessages" %>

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

.msgCard{
background:#fff;
padding:20px 22px;
margin-bottom:18px;
border-radius:8px;
box-shadow:0 4px 18px rgba(0,0,0,.06);
transition:.2s;
}

.msgCard:hover{
box-shadow:0 6px 25px rgba(0,0,0,.08);
}

.unread{
border-left:6px solid #c1a89f;
background:#fcf8f6;
}

.msgHeader{
font-weight:700;
font-size:18px;
margin-bottom:4px;
}

.msgEmail{
color:#888;
font-size:13px;
margin-bottom:8px;
}

.msgDate{
float:right;
color:#aaa;
font-size:13px;
}

.msgBody{
margin-top:10px;
color:#555;
line-height:1.5;
}

.btnRow{
margin-top:15px;
}

.btn{
padding:6px 12px;
font-size:13px;
border-radius:5px;
text-decoration:none;
}

.btn-read{
background:#444;
color:#fff;
border:none;
}

.btn-read:hover{
background:#222;
}

.btn-delete{
background:#e74c3c;
color:#fff;
border:none;
}

.btn-delete:hover{
background:#c0392b;
}

</style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="pageWrapper">

<h2 class="pageTitle">Contact Messages</h2>

<asp:Repeater ID="rptMessages" runat="server"
OnItemCommand="rptMessages_ItemCommand">

<ItemTemplate>

<div class='msgCard <%# Convert.ToBoolean(Eval("IsRead")) ? "" : "unread" %>'>

<div class="msgHeader">
<%# Eval("Name") %>

<span class="msgDate">
<%# Convert.ToDateTime(Eval("CreatedDate")).ToString("dd MMM yyyy") %>
</span>
</div>

<div class="msgEmail">
<%# Eval("Email") %> | <b><%# Eval("Subject") %></b>
</div>

<div class="msgBody">
<%# Eval("Message") %>
</div>

<div class="btnRow">

<asp:LinkButton 
ID="btnRead"
runat="server"
CommandName="read"
CommandArgument='<%# Eval("ContactID") %>'
CssClass="btn btn-read">
Mark Read
</asp:LinkButton>
    &nbsp;

<asp:LinkButton 
ID="btnDelete"
runat="server"
CommandName="delete"
CommandArgument='<%# Eval("ContactID") %>'
CssClass="btn btn-delete"
OnClientClick="return confirm('Delete this message?');">
Delete
</asp:LinkButton>

</div>

</div>

</ItemTemplate>

</asp:Repeater>

</div>

</asp:Content>