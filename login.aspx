<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" UnobtrusiveValidationMode="None" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="login-wrapper" style="padding-top: 100px;">

    <div class="login-card">

        <h2>User Login</h2>

        <asp:TextBox ID="txtEmail"
            runat="server"
            CssClass="form-control"
            placeholder="Email or Phone" />

        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" 
            ControlToValidate="txtEmail"
            runat="server"
            ErrorMessage="Enter Email or Phone"
            ForeColor="Red" />

        <asp:TextBox ID="txtPassword"
            runat="server"
            CssClass="form-control"
            TextMode="Password"
            placeholder="Password" />

        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" 
            ControlToValidate="txtPassword"
            runat="server"
            ErrorMessage="Enter Password"
            ForeColor="Red" />

        <asp:Button ID="btnLogin"
            runat="server"
            Text="Login"
            CssClass="btn-login"
            OnClick="btnLogin_Click" />

        <div class="extra-links">
            <a href="forgotpassword.aspx">Forgot Password?</a>
            <a href="seller/SellerRegister.aspx">Become a Seller</a>
        </div>

        <asp:Label ID="lblMsg"
            runat="server"
            ForeColor="Red"></asp:Label>

    </div>

</div>


</asp:Content>

