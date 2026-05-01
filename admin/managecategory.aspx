<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="managecategory.aspx.cs" Inherits="managecategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.cat-wrapper{
    max-width:1100px;
    margin:40px auto;
    background:#fff;
    padding:30px;
    border-radius:10px;
    box-shadow:0 8px 30px rgba(0,0,0,.05);
}

.cat-title{
    font-size:26px;
    margin-bottom:20px;
}

.cat-table{
    width:100%;
}

.cat-table th{
    background:#735c54;
    color:#fff;
    padding:12px;
}

.cat-table td{
    padding:10px;
    border-bottom:1px solid #eee;
}

.subcat{
    padding-left:40px;
    color:#666;
}

.btn-add{
    background:#28a745;
    color:#fff;
    border:none;
    padding:6px 12px;
}

.btn-delete{
    background:#dc3545;
    color:#fff;
    border:none;
    padding:6px 12px;
}

</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="cat-wrapper">

<h2 class="cat-title">Manage Categories</h2>

<asp:GridView ID="gvCategories"
runat="server"
AutoGenerateColumns="False"
CssClass="cat-table"
OnRowCommand="gvCategories_RowCommand">

<Columns>

<asp:BoundField DataField="CategoryName"
HeaderText="Category"/>

<asp:TemplateField HeaderText="Type">
<ItemTemplate>
<%# Convert.ToInt32(Eval("ParentCategoryID")) == 0 
? "Main Category" : "Sub Category" %>
</ItemTemplate>
</asp:TemplateField>

<asp:TemplateField>
<ItemTemplate>

<asp:Button ID="Button1" runat="server"
Text="Add Sub"
CommandName="AddSub"
CommandArgument='<%# Eval("CategoryID") %>'
CssClass="btn-add"/>

<asp:Button ID="Button2" runat="server"
Text="Delete"
CommandName="DeleteCat"
CommandArgument='<%# Eval("CategoryID") %>'
CssClass="btn-delete"
OnClientClick="return confirm('Delete category?');"/>

</ItemTemplate>
</asp:TemplateField>

</Columns>
</asp:GridView>

</div>


</asp:Content>

