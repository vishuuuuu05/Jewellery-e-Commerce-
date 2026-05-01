<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="verifyotp.aspx.cs" Inherits="verifyotp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.otp-wrapper{
    width:100%;
    min-height:100vh;
    display:flex;
    justify-content:center;
    align-items:center;
    background:#f8f1e8;
}

.otp-card{
    width:420px;
    background:#fff;
    padding:40px;
    border-radius:8px;
    box-shadow:0 10px 40px rgba(0,0,0,.08);
    text-align:center;
}

.otp-card h2{
    margin-bottom:20px;
}

.form-control{
    width:100%;
    height:45px;
    border:1px solid #ddd;
    margin-bottom:18px;
    padding-left:12px;
    border-radius:4px;
    text-align:center;
    font-size:20px;
    letter-spacing:4px;
}

.btn-verify{
    width:100%;
    height:48px;
    border:none;
    background:#c1a89f;
    color:#fff;
    font-weight:600;
}

.btn-verify:hover{
    background:#91786f;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="otp-wrapper">

<div class="otp-card">

<h2>Email Verification</h2>

<p>Enter the OTP sent to your email</p>

<asp:TextBox ID="txtOTP"
runat="server"
CssClass="form-control"
MaxLength="6"
placeholder="Enter OTP" />

<asp:Button ID="btnVerify"
runat="server"
Text="Verify OTP"
CssClass="btn-verify"
OnClick="btnVerify_Click" />

</div>
</div>

</asp:Content>

