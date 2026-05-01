<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="addblog.aspx.cs" Inherits="addblog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<style>

.blog-wrapper{
    max-width:700px;
    margin:40px auto;
    background:#fff;
    padding:35px;
    box-shadow:0 5px 30px rgba(0,0,0,.06);
    border-radius:8px;
}

.blog-title{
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

textarea.form-control{
    height:140px;
    padding-top:10px;
}

.file-upload{
    margin-bottom:18px;
}

.btn-save{
    width:100%;
    height:48px;
    border:none;
    background:#735c54;
    color:#fff;
    border-radius:6px;
    font-weight:600;
}

.btn-save:hover{
    background:#5d4842;
}

</style>

</asp:Content>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="blog-wrapper">

<h2 class="blog-title">Add Blog</h2>

<label>Blog Title</label>
<asp:TextBox 
ID="txtTitle" 
runat="server"
CssClass="form-control" />

<label>Author</label>
<asp:TextBox 
ID="txtAuthor"
runat="server"
CssClass="form-control" />

<label>Blog Image</label>
<div class="file-upload">
<asp:FileUpload 
ID="fuImage" 
runat="server" />
</div>

<label>Short Description</label>
<asp:TextBox 
ID="txtShort"
runat="server"
CssClass="form-control" />

<label>Full Description</label>
<asp:TextBox 
ID="txtFull"
runat="server"
TextMode="MultiLine"
CssClass="form-control" />

<asp:Button
ID="btnSave"
runat="server"
Text="Publish Blog"
CssClass="btn-save"
OnClick="btnSave_Click"/>

</div>

</asp:Content>