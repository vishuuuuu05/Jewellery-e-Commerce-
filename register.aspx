<%@ Page 
Title="Create Account | Regalia"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="register.aspx.cs"
Inherits="register" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <meta name="robots" content="noindex, nofollow">

<meta name="description" content="Create your Regalia account to start shopping jewellery, manage orders and save your wishlist.">

<link rel="canonical" href="https://yourdomain.com/register.aspx">

<style>
.register-wrapper{
    width:100%;
    min-height:100vh;
    display:flex;
    justify-content:center;
    align-items:center;
    background:#f8f1e8;
}

.register-card{
    width:480px;
    background:#fff;
    padding:40px;
    border-radius:8px;
    box-shadow:0 10px 40px rgba(0,0,0,.08);
}

.register-card h2{
    font-family:'Cormorant Infant', serif;
    margin-bottom:25px;
    text-align:center;
}

.form-control{
    width:100%;
    height:45px;
    border:1px solid #ddd;
    margin-bottom:18px;
    padding-left:12px;
    border-radius:4px;
}

.btn-register{
    width:100%;
    height:48px;
    border:none;
    background:#c1a89f;
    color:#fff;
    font-weight:600;
}

.btn-register:hover{
    background:#91786f;
}

.login-link{
    text-align:center;
    margin-top:15px;
}
</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="register-wrapper">
<div class="register-card">

<h2>Create Your Account</h2>

<asp:TextBox ID="txtName" runat="server"
CssClass="form-control"
placeholder="Full Name" />

<asp:TextBox ID="txtEmail" runat="server"
CssClass="form-control"
placeholder="Email Address" />

<asp:TextBox ID="txtPhone" runat="server"
CssClass="form-control"
placeholder="Phone Number" />

<asp:TextBox ID="txtPassword" runat="server"
CssClass="form-control"
TextMode="Password"
placeholder="Password" />

<asp:TextBox ID="txtConfirmPassword" runat="server"
CssClass="form-control"
TextMode="Password"
placeholder="Confirm Password" />

<asp:Button ID="btnRegister"
runat="server"
Text="Register Now"
CssClass="btn-register"
OnClick="btnRegister_Click" />

<div class="login-link">
Already have an account?
<a href="login.aspx">Login</a>
</div>

</div>
</div>

</asp:Content>
