<%@ Page Language="C#" AutoEventWireup="true" CodeFile="sellerslogin.aspx.cs" Inherits="seller_sellerslogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
     <style>

.login-wrapper{
    width:100%;
    min-height:100vh;
    display:flex;
    justify-content:center;
    align-items:center;
    background:#f8f1e8;
}

.login-card{
    width:420px;
    background:#fff;
    padding:40px;
    border-radius:8px;
    box-shadow:0 10px 40px rgba(0,0,0,.08);
}

.login-card h2{
    text-align:center;
    margin-bottom:25px;
    font-family:'Cormorant Infant', serif;
}

.form-control{
    width:100%;
    height:45px;
    border:1px solid #ddd;
    margin-bottom:18px;
    padding-left:12px;
    border-radius:4px;
}

.btn-login{
    width:100%;
    height:48px;
    border:none;
    background:#c1a89f;
    color:#fff;
    font-weight:600;
    transition:.3s;
}

.btn-login:hover{
    background:#91786f;
}

.extra-links{
    display:flex;
    justify-content:space-between;
    margin-top:15px;
    font-size:14px;
}

</style>

        
<div class="login-wrapper">

    <div class="login-card">

        <h2>Seller Login</h2>

        <asp:TextBox ID="txtEmail"
            runat="server"
            CssClass="form-control"
            placeholder="Email or Phone" />

        <asp:TextBox ID="txtPassword"
            runat="server"
            CssClass="form-control"
            TextMode="Password"
            placeholder="Password" />

        <asp:Button ID="btnLogin"
            runat="server"
            Text="Login"
            CssClass="btn-login"
            OnClick="btnLogin_Click" />

        <div class="extra-links">
            <a href="sellerforgotpassword.aspx">Forgot Password?</a>
            <a href="SellerRegister.aspx">Not a Seller</a>
        </div>

    </div>

</div>

    </form>
</body>
</html>
