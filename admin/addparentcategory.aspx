<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="addparentcategory.aspx.cs" Inherits="addparentcategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.parent-wrapper{
    max-width:550px;
    margin:50px auto;
    background:#fff;
    padding:35px;
    border-radius:10px;
    box-shadow:0 6px 30px rgba(0,0,0,.06);
}

.parent-title{
    text-align:center;
    margin-bottom:25px;
    font-family:'Cormorant Infant', serif;
}

.form-control{
    width:100%;
    height:45px;
    border:1px solid #ddd;
    border-radius:6px;
    padding-left:10px;
    margin-bottom:18px;
}

.btn-save{
    width:100%;
    height:48px;
    border:none;
    background:#735c54;
    color:#fff;
    border-radius:6px;
    font-size:16px;
}

.btn-save:hover{
    background:#5c463f;
}

</style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="parent-wrapper">

<h2 class="parent-title">Add Parent Category</h2>

<label>Parent Category Name</label>
<asp:TextBox ID="txtParent"
runat="server"
CssClass="form-control"
placeholder="Example: Gold"/>

<label>Category Image</label>
<asp:FileUpload ID="fuParent"
runat="server"
CssClass="form-control"/>

<asp:Button ID="btnSave"
runat="server"
Text="Create Parent Category"
CssClass="btn-save"
OnClick="btnSave_Click"/>

</div>


</asp:Content>

