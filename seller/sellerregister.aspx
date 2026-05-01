<%@ Page Language="C#" AutoEventWireup="true" CodeFile="sellerregister.aspx.cs" Inherits="seller_sellerregister" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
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
            transition:.3s;
        }

        .btn-register:hover{
            background:#91786f;
        }

        .login-link{
            text-align:center;
            margin-top:15px;
        }
    </style>

        <div class="register-wrapper">

    <div class="register-card">

        <h2>Become a Seller</h2>

        <asp:TextBox ID="txtName" runat="server"
            CssClass="form-control"
            placeholder="Full Name" />

        <asp:TextBox ID="txtEmail" runat="server"
            CssClass="form-control"
            placeholder="Email" />

        <asp:TextBox ID="txtPhone" runat="server"
            CssClass="form-control"
            placeholder="Phone Number" />

        <asp:TextBox ID="txtShop" runat="server"
            CssClass="form-control"
            placeholder="Shop Name" />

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
            Text="Register Seller"
            CssClass="btn-register"
            OnClick="btnRegister_Click" />

        <div class="login-link">
            Already a seller?
            <a href="sellerslogin.aspx">Login</a>
        </div>

    </div>

</div>

    </form>
</body>
</html>
