<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="addslider.aspx.cs" Inherits="addslider" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<style>

.slider-wrapper{
    max-width:600px;
    margin:40px auto;
    background:#fff;
    padding:35px;
    box-shadow:0 5px 30px rgba(0,0,0,.06);
    border-radius:8px;
}

.slider-title{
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

<div class="slider-wrapper">

<h2 class="slider-title">Add Homepage Slider</h2>

<label>Small Title</label>
<asp:TextBox ID="txtTitle1"
runat="server"
CssClass="form-control" />

<label>Main Title</label>
<asp:TextBox ID="txtTitle2"
runat="server"
CssClass="form-control" />

<label>Button Text</label>
<asp:TextBox ID="txtBtn"
runat="server"
CssClass="form-control" />

<label>Button Link</label>
<asp:TextBox ID="txtLink"
runat="server"
CssClass="form-control" />

<label>Slider Image</label>
<div class="file-upload">
<asp:FileUpload ID="fuSlider"
runat="server" />
</div>

<asp:Button ID="btnSave"
runat="server"
Text="Upload Slider"
CssClass="btn-save"
OnClick="btnSave_Click"/>

</div>

</asp:Content>