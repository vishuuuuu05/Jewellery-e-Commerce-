<%@ Page Language="C#" AutoEventWireup="true" CodeFile="adminlogin.aspx.cs" Inherits="admin_adminlogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">

<title>Admin Login</title>

<style>

body{
margin:0;
font-family:Segoe UI;
background:#f4f4f4;
display:flex;
justify-content:center;
align-items:center;
height:100vh;
}

/* LOGIN CARD */

.login-card{
width:380px;
background:#fff;
padding:40px;
border-radius:10px;
box-shadow:0 15px 40px rgba(0,0,0,.08);
text-align:center;
}

.login-title{
font-size:24px;
font-weight:600;
margin-bottom:25px;
color:#333;
}

/* INPUT */

.form-control{
width:100%;
height:45px;
border:1px solid #ddd;
border-radius:6px;
padding-left:12px;
margin-bottom:18px;
font-size:14px;
}

.form-control:focus{
border-color:#735c54;
outline:none;
box-shadow:0 0 8px rgba(115,92,84,.15);
}

/* BUTTON */

.btn-login{
width:100%;
height:45px;
background:#735c54;
color:#fff;
border:none;
border-radius:6px;
font-size:15px;
font-weight:600;
cursor:pointer;
transition:.3s;
}

.btn-login:hover{
background:#5b463f;
}

/* LOGO */

.logo{
font-size:20px;
font-weight:700;
margin-bottom:10px;
color:#735c54;
}

.admin-text{
font-size:13px;
color:#888;
margin-bottom:25px;
}

.error{
color:red;
font-size:13px;
margin-top:10px;
}

</style>

</head>

<body>

<form id="form1" runat="server">

<div class="login-card">

<div class="logo">JewelleryDuniya</div>
<div class="admin-text">Admin Panel Login</div>

<h2 class="login-title">Admin Login</h2>

<asp:TextBox 
ID="txtEmail" 
runat="server" 
CssClass="form-control"
placeholder="Admin Email">
</asp:TextBox>

<asp:TextBox 
ID="txtPassword" 
runat="server" 
CssClass="form-control"
TextMode="Password"
placeholder="Password">
</asp:TextBox>

<asp:Button 
ID="btnLogin"
runat="server"
Text="Login"
CssClass="btn-login"
OnClick="btnLogin_Click" />

<br />

<asp:Label 
ID="lblMsg"
runat="server"
CssClass="error">
</asp:Label>

</div>

</form>

</body>
</html>