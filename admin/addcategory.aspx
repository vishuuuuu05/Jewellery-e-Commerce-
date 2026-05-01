<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="addcategory.aspx.cs" Inherits="addcategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.cat-wrapper{
    max-width:600px;
    margin:40px auto;
    background:#fff;
    padding:35px;
    box-shadow:0 5px 30px rgba(0,0,0,.06);
    border-radius:8px;
}

.cat-title{
    text-align:center;
    margin-bottom:25px;
}

.form-control{
    width:100%;
    height:45px;
    margin-bottom:18px;
    border:1px solid #ddd;
    padding-left:10px;
    border-radius:6px;
}

.btn-save{
    width:100%;
    height:48px;
    border:none;
    background:#735c54;
    color:#fff;
    border-radius:6px;
}

</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

  <div class="cat-wrapper">

<h2 class="cat-title">Add Category</h2>

<label>Category Name</label>
<asp:TextBox ID="txtCategory"
runat="server"
CssClass="form-control" />

<label>Parent Category</label>
<asp:DropDownList ID="ddlParent"
runat="server"
CssClass="form-control">
</asp:DropDownList>

<asp:Button ID="btnSave"
runat="server"
Text="Add Category"
CssClass="btn-save"
OnClick="btnSave_Click"/>

</div>


</asp:Content>

