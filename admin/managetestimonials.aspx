<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="managetestimonials.aspx.cs" Inherits="managetestimonials" %>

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

.testimonial-table{
width:100%;
background:#fff;
box-shadow:0 5px 25px rgba(0,0,0,.05);
border-radius:8px;
overflow:hidden;
border-collapse:collapse;
}

.testimonial-table th{
background:#735c54;
color:#fff;
padding:14px;
text-align:left;
}

.testimonial-table td{
padding:12px;
border-bottom:1px solid #eee;
vertical-align:middle;
}

.testimonial-img{
width:60px;
height:60px;
border-radius:50%;
object-fit:cover;
}

.status-approved{
color:#28a745;
font-weight:600;
}

.status-pending{
color:#ff9800;
font-weight:600;
}
.action-buttons{
display:flex;
gap:8px;
align-items:center;
}

.action-buttons .btn{
padding:6px 12px;
border-radius:5px;
font-size:13px;
text-decoration:none;
display:inline-block;
}

.btn-approve{
background:#28a745;
color:#fff;
}

.btn-hide{
background:#ffc107;
color:#000;
}

.btn-delete{
background:#dc3545;
color:#fff;
}
.btn-delete:hover{
background:#c82333;
}

</style>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="pageWrapper">

<h2 class="pageTitle">Manage Testimonials</h2>

<asp:GridView 
ID="gvTestimonial"
runat="server"
AutoGenerateColumns="false"
CssClass="testimonial-table"
OnRowCommand="gvTestimonial_RowCommand">

<Columns>

<asp:BoundField DataField="CustomerName" HeaderText="Customer"/>

<asp:BoundField DataField="Message" HeaderText="Message"/>

<asp:TemplateField HeaderText="Image">
<ItemTemplate>
<img src='<%# Eval("CustomerImage") %>' class="testimonial-img"/>
</ItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Status">
<ItemTemplate>

<%# Convert.ToBoolean(Eval("IsApproved")) 
? "<span class='status-approved'>Approved</span>" 
: "<span class='status-pending'>Pending</span>" %>

</ItemTemplate>

</asp:TemplateField>

<asp:TemplateField HeaderText="Actions">
<ItemTemplate>

<div class="action-buttons">

<asp:LinkButton 
ID="btnApprove"
runat="server"
Text="Approve"
CommandName="Approve"
CommandArgument='<%# Eval("TestimonialID") %>'
CssClass="btn btn-approve" />

<asp:LinkButton 
ID="btnHide"
runat="server"
Text="Hide"
CommandName="Hide"
CommandArgument='<%# Eval("TestimonialID") %>'
CssClass="btn btn-hide" />

<asp:LinkButton 
ID="btnDelete"
runat="server"
Text="Delete"
CommandName="DeleteT"
CommandArgument='<%# Eval("TestimonialID") %>'
CssClass="btn btn-delete"
OnClientClick="return confirm('Delete testimonial?');"/>

</div>

</ItemTemplate>
</asp:TemplateField>

</Columns>

</asp:GridView>

</div>

</asp:Content>