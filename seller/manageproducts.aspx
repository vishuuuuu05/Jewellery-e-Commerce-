<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="manageproducts.aspx.cs" Inherits="manageproducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.product-table{
    width:100%;
    background:#fff;
    box-shadow:0 5px 25px rgba(0,0,0,.05);
}

.product-table th{
    background:#735c54;
    color:#fff;
    padding:12px;
}

.product-table td{
    padding:10px;
    border-bottom:1px solid #eee;
}

.product-img{
    width:60px;
    height:60px;
    object-fit:cover;
    border-radius:6px;
}

.btn-edit{
    background:#28a745;
    color:#fff;
    border:none;
    padding:5px 10px;
}

.btn-delete{
    background:#dc3545;
    color:#fff;
    border:none;
    padding:5px 10px;
}

.btn-view{
    background:#c1a89f;
    color:#fff;
    border:none;
    padding:5px 10px;
}

</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <asp:GridView ID="gvProducts"
runat="server"
AutoGenerateColumns="False"
CssClass="product-table"
OnRowCommand="gvProducts_RowCommand">

<Columns>

<asp:TemplateField HeaderText="Image">
<ItemTemplate>
   <img src='<%# ResolveUrl(Eval("ImageURL").ToString()) %>' 
class="product-img"/>

</ItemTemplate>
</asp:TemplateField>

<asp:BoundField DataField="ProductName" HeaderText="Product"/>
<asp:BoundField DataField="Price" HeaderText="Price"/>
<asp:BoundField DataField="Stock" HeaderText="Stock"/>

<asp:TemplateField HeaderText="Actions">
<ItemTemplate>

<asp:Button ID="Button1" runat="server"
Text="Edit"
CommandName="EditProduct"
CommandArgument='<%# Eval("ProductID") %>'
CssClass="btn-edit"/>

<asp:Button ID="Button2" runat="server"
Text="Delete"
CommandName="DeleteProduct"
CommandArgument='<%# Eval("ProductID") %>'
CssClass="btn-delete"
OnClientClick="return confirm('Delete this product?');"/>

<asp:Button ID="Button3" runat="server"
Text="Visit"
CommandName="VisitProduct"
CommandArgument='<%# Eval("ProductID") %>'
CssClass="btn-view"/>

</ItemTemplate>
</asp:TemplateField>

</Columns>
</asp:GridView>


</asp:Content>

