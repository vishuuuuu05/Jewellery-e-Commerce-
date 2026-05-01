<%@ Page Language="C#" AutoEventWireup="true" CodeFile="resetpassword.aspx.cs" Inherits="resetpassword" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<title>Reset Password</title>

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
}

.form-control{
width:100%;
height:45px;
border:1px solid #ddd;
border-radius:6px;
padding-left:12px;
margin-bottom:18px;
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
}

.btn:hover{
background:#b59655;
}

</style>

</head>

<body>

<div class="overlay"></div>

<form id="Form1" runat="server">

<div class="box">

<h2>Reset Password</h2>

<asp:TextBox
ID="txtPass"
runat="server"
CssClass="form-control"
TextMode="Password"
placeholder="New Password"/>

<asp:TextBox
ID="txtConfirm"
runat="server"
CssClass="form-control"
TextMode="Password"
placeholder="Confirm Password"/>

<asp:Button
ID="btnReset"
runat="server"
CssClass="btn"
Text="Reset Password"
OnClick="btnReset_Click"/>

</div>

</form>

</body>
</html>