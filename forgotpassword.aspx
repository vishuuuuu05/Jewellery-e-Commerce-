<%@ Page Language="C#" AutoEventWireup="true" CodeFile="forgotpassword.aspx.cs" Inherits="forgotpassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Forgot Password</title>

<style>

body{
font-family:'Segoe UI';
background:url('images/slider/slider1.jpg') center/cover no-repeat;
height:100vh;
margin:0;
display:flex;
align-items:center;
justify-content:center;
}

.overlay{
background:rgba(0,0,0,.65);
position:absolute;
top:0;
left:0;
right:0;
bottom:0;
}

.box{
position:relative;
width:420px;
background:#fff;
padding:40px;
border-radius:10px;
box-shadow:0 15px 40px rgba(0,0,0,.3);
text-align:center;
}

h2{
margin-bottom:25px;
color:#333;
}

.form-control{
width:100%;
height:45px;
border:1px solid #ddd;
border-radius:6px;
padding-left:12px;
margin-bottom:20px;
font-size:14px;
}

.btn{
width:100%;
height:45px;
border:none;
background:#c8a96a;
color:#fff;
border-radius:30px;
font-weight:600;
cursor:pointer;
transition:.3s;
}

.btn:hover{
background:#b59655;
}

.logo{
margin-bottom:20px;
font-size:28px;
font-weight:700;
color:#c8a96a;
}

</style>

</head>

<body>

<div class="overlay"></div>

<form id="Form1" runat="server">

<div class="box">

<div class="logo">Regalia</div>

<h2>Forgot Password</h2>

<asp:TextBox 
ID="txtEmail"
runat="server"
CssClass="form-control"
placeholder="Enter your email" />

<asp:Button
ID="btnSendOTP"
runat="server"
CssClass="btn"
Text="Send OTP"
OnClick="btnSendOTP_Click"/>

</div>

</form>

</body>
</html>