<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="editproduct.aspx.cs" Inherits="editproduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.product-wrapper{
    max-width:900px;
    margin:40px auto;
    background:#ffffff;
    padding:40px;
    border-radius:12px;
    box-shadow:0 10px 40px rgba(0,0,0,.06);
}

.product-wrapper h2{
    text-align:center;
    margin-bottom:30px;
    font-family:'Cormorant Infant', serif;
    letter-spacing:1px;
}

.form-grid{
    display:grid;
    grid-template-columns:1fr 1fr;
    gap:20px;
}

.form-group{
    display:flex;
    flex-direction:column;
}

.full{
    grid-column:1 / -1;
}

.form-control{
    height:45px;
    border:1px solid #e3e3e3;
    border-radius:6px;
    padding-left:12px;
    transition:.2s;
}

textarea.form-control{
    height:110px;
    padding-top:10px;
}

.form-control:focus{
    outline:none;
    border-color:#c1a89f;
    box-shadow:0 0 5px rgba(193,168,159,.4);
}

label{
    font-weight:600;
    margin-bottom:6px;
}

.section-title{
    margin:35px 0 10px;
    font-size:18px;
    font-weight:600;
}

.image-card{
    display:inline-block;
    margin:10px;
    background:#fafafa;
    padding:10px;
    border-radius:8px;
    box-shadow:0 4px 15px rgba(0,0,0,.05);
}

.image-card img{
    width:120px;
    height:120px;
    object-fit:cover;
    border-radius:6px;
}

.btn-delete{
    margin-top:6px;
    background:#dc3545;
    border:none;
    color:#fff;
    padding:5px 12px;
    border-radius:5px;
    cursor:pointer;
}

.btn-delete:hover{
    background:#b02a37;
}

.upload-box{
    border:2px dashed #ddd;
    padding:20px;
    border-radius:10px;
    background:#fafafa;
}

.btn-update{
    width:100%;
    height:50px;
    border:none;
    background:#c1a89f;
    color:#fff;
    font-size:16px;
    border-radius:10px;
    margin-top:25px;
    transition:.3s;
}

.btn-update:hover{
    background:#a98d84;
}

</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="product-wrapper">

<h2>Edit Product</h2>

<asp:HiddenField ID="hfProductID" runat="server"/>

<div class="form-grid">

<div class="form-group">
<label>Product Name</label>
<asp:TextBox ID="txtName" runat="server" CssClass="form-control"/>
</div>

<div class="form-group">
<label>Category</label>
<asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control"/>
</div>

<div class="form-group">
<label>Price</label>
<asp:TextBox ID="txtPrice" runat="server" CssClass="form-control"/>
</div>

<div class="form-group">
<label>Stock</label>
<asp:TextBox ID="txtStock" runat="server" CssClass="form-control"/>
</div>

<div class="form-group full">
<label>Description</label>
<asp:TextBox ID="txtDesc"
runat="server"
TextMode="MultiLine"
CssClass="form-control"/>
</div>

</div>

<div class="section-title">Existing Images</div>

<asp:Repeater ID="rptImages"
runat="server"
OnItemCommand="rptImages_ItemCommand">

<ItemTemplate>

<div class="image-card">

<img src='<%# Eval("ImageURL") %>' />

<br />

<asp:Button ID="Button1"
runat="server"
Text="Delete"
CommandName="DeleteImage"
CommandArgument='<%# Eval("ImageID") %>'
CssClass="btn-delete"
OnClientClick="return confirm('Delete image?');"/>

</div>

</ItemTemplate>

</asp:Repeater>

<div class="section-title">Add New Images</div>

<div class="upload-box">
<asp:FileUpload ID="fuImages"
runat="server"
AllowMultiple="true"/>
</div>

<asp:Button ID="btnUpdate"
runat="server"
Text="Update Product"
CssClass="btn-update"
OnClick="btnUpdate_Click"/>

</div>


</asp:Content>

