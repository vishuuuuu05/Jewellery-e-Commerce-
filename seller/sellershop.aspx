<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="sellershop.aspx.cs" Inherits="sellershop" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.shop-wrapper{
    max-width:700px;
    margin:40px auto;
    background:#fff;
    padding:35px;
    box-shadow:0 5px 30px rgba(0,0,0,.05);
}

.shop-title{
    font-size:26px;
    margin-bottom:25px;
    text-align:center;
}

.form-control{
    width:100%;
    height:45px;
    margin-bottom:18px;
    border:1px solid #ddd;
    padding-left:10px;
}

textarea.form-control{
    height:100px;
}

.btn-save{
    width:100%;
    height:48px;
    border:none;
    background:#c1a89f;
    color:#fff;
    font-weight:600;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="shop-wrapper">

    <h2 class="shop-title">Create Your Shop</h2>

    <asp:TextBox ID="txtShopName" runat="server"
        CssClass="form-control"
        placeholder="Shop Name" />

    <asp:TextBox ID="txtDescription" runat="server"
        CssClass="form-control"
        TextMode="MultiLine"
        placeholder="Shop Description" />

    <asp:FileUpload ID="fuLogo" runat="server"
        CssClass="form-control" />

    <asp:TextBox ID="txtAddress" runat="server"
        CssClass="form-control"
        placeholder="Address" />

    <asp:TextBox ID="txtCity" runat="server"
        CssClass="form-control"
        placeholder="City" />

    <asp:TextBox ID="txtState" runat="server"
        CssClass="form-control"
        placeholder="State" />

    <asp:TextBox ID="txtPincode" runat="server"
        CssClass="form-control"
        placeholder="Pincode" />

    <asp:Button ID="btnSave"
        runat="server"
        Text="Create Shop"
        CssClass="btn-save"
        OnClick="btnSave_Click" />

</div>

</asp:Content>

