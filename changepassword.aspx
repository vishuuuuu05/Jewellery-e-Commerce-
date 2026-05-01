<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true" CodeFile="changepassword.aspx.cs"
Inherits="changepassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<style>

    
.accountSidebar{
background:#fff;
padding:30px;
box-shadow:0 3px 15px rgba(0,0,0,.05);
}

.accountTitle{
font-family:'Cormorant Infant',serif;
margin-bottom:25px;
}

.accountLink{
display:block;
padding:12px 0;
border-bottom:1px solid #eee;
color:#444;
font-weight:600;
transition:.3s;
}

.accountLink i{
margin-right:10px;
color:#c1a89f;
}

.accountLink:hover{
padding-left:10px;
color:#c1a89f;
}

.accountLink.active{
color:#c1a89f;
}

.logout{
color:#d9534f;
border:none;
}


.passwordCard{
background:#fff;
padding:35px;
border-radius:14px;
box-shadow:0 10px 40px rgba(0,0,0,.05);
max-width:600px;
}

.form-control{
height:48px;
border-radius:8px;
}

</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div style="height:120px;background:#735c54;"></div>


<section class="contentRowPad">
<div class="container">
<div class="row">

<!-- SIDEBAR -->
<div class="col-md-3">

<div class="accountSidebar">

<h3 class="accountTitle">My Account</h3>

<a href="myaccount.aspx" class="accountLink">Dashboard</a>
<a href="myorder.aspx" class="accountLink">My Orders</a>
<a href="mywishlist.aspx" class="accountLink">Wishlist</a>
<a href="addresses.aspx" class="accountLink">Addresses</a>

<a href="changepassword.aspx" class="accountLink active">
Change Password
</a>

</div>
</div>



<!-- FORM -->
<div class="col-md-9">

<h2 class="mb30">Change Password</h2>

<div class="passwordCard">

<label>Current Password</label>
<asp:TextBox ID="txtOld"
runat="server"
TextMode="Password"
CssClass="form-control"/>

<br/>

<label>New Password</label>
<asp:TextBox ID="txtNew"
runat="server"
TextMode="Password"
CssClass="form-control"/>

<br/>

<label>Confirm Password</label>
<asp:TextBox ID="txtConfirm"
runat="server"
TextMode="Password"
CssClass="form-control"/>

<br/>

<asp:Button
ID="btnChange"
runat="server"
Text="Update Password"
CssClass="btn btn-primary"
OnClick="btnChange_Click"/>

</div>
</div>
</div>
</div>
</section>

</asp:Content>
