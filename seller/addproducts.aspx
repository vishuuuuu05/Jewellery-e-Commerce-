<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="addproducts.aspx.cs" Inherits="addproducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

   <style>

/* ===== WRAPPER FIX ===== */
.product-wrapper{
    max-width:100%;
    margin:0 auto;
    background:#ffffff;
    padding:50px 60px;
    border-radius:18px;
    box-shadow:0 25px 60px rgba(0,0,0,.08);
}

/* ===== PAGE TITLE ===== */
.product-wrapper h2{
    text-align:center;
    font-size:26px;
    font-weight:600;
    margin-bottom:45px;
    letter-spacing:1px;
    color:#4a3f3b;
}

/* ===== GRID ===== */
.form-grid{
    display:grid;
    grid-template-columns:1fr 1fr;
    gap:25px 30px;
}

/* ===== LABEL ===== */
label{
    font-weight:600;
    font-size:13px;
    margin-bottom:6px;
    display:block;
    color:#555;
}

/* ===== INPUT ===== */
.form-control{
    width:100%;
    height:46px;
    border:1px solid #ddd;
    border-radius:10px;
    padding:0 15px;
    background:#fafafa;
    transition:.3s;
}

.form-control:focus{
    outline:none;
    border-color:#c8a96a;
    background:#fff;
    box-shadow:0 0 8px rgba(200,169,106,.25);
}

/* ===== TEXTAREA ===== */
textarea.form-control{
    height:120px;
    padding-top:10px;
}

/* ===== FULL WIDTH ===== */
.full-width{
    grid-column:1 / -1;
}

/* ===== UPLOAD BOX ===== */
.upload-box{
    border:2px dashed #e4e4e4;
    padding:25px;
    border-radius:14px;
    background:#fbfbfb;
    transition:.3s;
}

.upload-box:hover{
    border-color:#c8a96a;
    background:#fff;
}

/* ===== BUTTON ===== */
.btn-save{
    width:100%;
    height:52px;
    border:none;
    background:#c8a96a;
    color:#fff;
    font-size:15px;
    font-weight:600;
    border-radius:12px;
    margin-top:35px;
    transition:.3s;
}

.btn-save:hover{
    background:#a8894f;
    box-shadow:0 15px 35px rgba(0,0,0,.12);
}

/* ===== RESPONSIVE ===== */
@media(max-width:992px){
.form-grid{
    grid-template-columns:1fr;
}
.product-wrapper{
    padding:35px;
}
}

</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="product-wrapper">

<h2>Add Jewellery Product</h2>

<div class="form-grid">

<div>
<label>Product Name</label>
<asp:TextBox ID="txtName" runat="server" CssClass="form-control"/>
</div>

<div>
<label>Category</label>
<asp:DropDownList ID="ddlCategory"
runat="server"
CssClass="form-control">
</asp:DropDownList>

</div>

<div>
<label>Gender</label>
<asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control">
    <asp:ListItem>Women</asp:ListItem>
    <asp:ListItem>Men</asp:ListItem>
    <asp:ListItem>Unisex</asp:ListItem>
</asp:DropDownList>
</div>

<div>
<label>Purity</label>
<asp:TextBox ID="txtPurity" runat="server" CssClass="form-control"/>
</div>

<div>
<label>Weight (grams)</label>
<asp:TextBox ID="txtWeight" runat="server" CssClass="form-control"/>
</div>

<div>
<label>Making Charges</label>
<asp:TextBox ID="txtMaking" runat="server" CssClass="form-control"/>
</div>

<div>
<label>Stone Type</label>
<asp:TextBox ID="txtStone" runat="server" CssClass="form-control"/>
</div>

    <div>
<label>Size</label>
<asp:TextBox ID="txtSize" runat="server" CssClass="form-control"
Placeholder="Example: 6, 7, 8 or 2.4, 2.6" />
</div>

<div>
<label>Price</label>
<asp:TextBox ID="txtPrice" runat="server" CssClass="form-control"/>
</div>

    <div>
<label>Old Price (MRP)</label>
<asp:TextBox ID="txtOldPrice" runat="server" CssClass="form-control"/>
</div>

<div>
<label>Stock</label>
<asp:TextBox ID="txtStock" runat="server" CssClass="form-control"/>
</div>

<div class="full-width">
<label>Description</label>
<asp:TextBox ID="txtDesc" runat="server"
TextMode="MultiLine"
CssClass="form-control"/>
</div>

<div class="full-width upload-box">
<label>Main Image</label>
<asp:FileUpload ID="fuMain" runat="server" CssClass="form-control"/>
</div>

<div class="full-width upload-box">
<label>More Images</label>
<asp:FileUpload ID="fuImages" runat="server"
AllowMultiple="true"
CssClass="form-control"/>
</div>

</div>

<asp:Button ID="btnAdd"
runat="server"
Text="Add Product"
OnClick="btnAdd_Click"
CssClass="btn-save"/>

</div>



</asp:Content>

