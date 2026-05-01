<%@ Page 
Title="My Addresses | Regalia Account"
Language="C#" 
MasterPageFile="~/UserMasterPage.master"
AutoEventWireup="true"
CodeFile="addresses.aspx.cs"
Inherits="addresses" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <meta name="robots" content="noindex, nofollow" />

<meta name="description" content="Manage your saved shipping addresses in your Regalia account. Add, edit, or remove delivery addresses easily." />

<link rel="canonical" href="https://yourdomain.com/addresses.aspx" />
  <style>
      /* PAGE BACKGROUND */

.contentRowPad{
background:#f9f7f6;
padding:50px 0;
}


/* SIDEBAR */

.accountSidebar{
background:#fff;
padding:30px;
border-radius:12px;
box-shadow:0 8px 30px rgba(0,0,0,.04);
transition:.3s;
}

.accountSidebar:hover{
transform:translateY(-3px);
}


/* TITLE */

.accountTitle{
font-family:'Cormorant Infant',serif;
font-size:26px;
letter-spacing:.5px;
margin-bottom:25px;
border-bottom:1px solid #eee;
padding-bottom:10px;
}


/* LINKS */

.accountLink{
display:block;
padding:14px 0;
border-bottom:1px solid #f1f1f1;
color:#444;
font-weight:600;
transition:.25s;
position:relative;
}

.accountLink:hover{
padding-left:14px;
color:#c1a89f;
}

.accountLink.active{
color:#c1a89f;
}

.accountLink.active:before{
content:"";
position:absolute;
left:-30px;
top:0;
height:100%;
width:4px;
background:#c1a89f;
border-radius:5px;
}


/* CARD */

.accountCard{
background:#fff;
padding:28px;
border-radius:14px;
box-shadow:0 10px 40px rgba(0,0,0,.05);
transition:.25s;
}

.accountCard:hover{
transform:translateY(-5px);
}


/* BUTTON */

.btn-dark{
background:#111;
border:none;
padding:12px 22px;
border-radius:8px;
font-weight:600;
letter-spacing:.5px;
transition:.25s;
}

.btn-dark:hover{
background:#c1a89f;
}


/* INPUTS */

.form-control{
height:48px;
border-radius:8px;
border:1px solid #e6e6e6;
box-shadow:none;
transition:.2s;
}

.form-control:focus{
border-color:#c1a89f;
box-shadow:0 0 0 2px rgba(193,168,159,.15);
}


/* MULTILINE */

textarea.form-control{
height:90px;
}


/* LABEL */

label{
font-weight:600;
margin-bottom:6px;
}


/* DEFAULT BADGE */

.badge{
padding:6px 12px;
font-size:12px;
border-radius:20px;
background:#111 !important;
}


/* SMALL BUTTONS */

.btn-outline-dark{
border-radius:6px;
padding:6px 14px;
}

.btn-outline-danger{
border-radius:6px;
padding:6px 14px;
}


/* HEADING */

.mb30{
margin-bottom:30px;
font-family:'Cormorant Infant',serif;
}


/* SPACING */

.mt10{margin-top:10px;}
.mt15{margin-top:15px;}
.mb20{margin-bottom:20px;}
.mb30{margin-bottom:30px;}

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

<a href="myaccount.aspx" class="accountLink">
Dashboard
</a>

<a href="myorder.aspx" class="accountLink">
My Orders
</a>

<a href="mywishlist.aspx" class="accountLink">
Wishlist
</a>

<a href="addresses.aspx" class="accountLink active">
Addresses
</a>

<a href="changepassword.aspx" class="accountLink">
Change Password
</a>

</div>
</div>



<!-- ADDRESS AREA -->
<div class="col-md-9">

<h2 class="mb30">My Addresses</h2>

<!-- ADD BUTTON -->
<asp:Button 
ID="btnNew"
runat="server"
Text="+ Add New Address"
CssClass="btn btn-primary mb20"
OnClick="btnNew_Click"/>



<!-- FORM -->
<asp:Panel ID="pnlForm" runat="server" Visible="false">

<div class="accountCard mb30">

<asp:HiddenField ID="hfAddressID" runat="server"/>

<div class="row">

<div class="col-md-6">
<label>Name</label>
<asp:TextBox ID="txtName" runat="server" CssClass="form-control"/>
</div>

<div class="col-md-6">
<label>Phone</label>
<asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"/>
</div>

<div class="col-md-12 mt15">
<label>Address</label>
<asp:TextBox ID="txtAddress" runat="server"
CssClass="form-control"
TextMode="MultiLine"/>
</div>

<div class="col-md-4 mt15">
<label>City</label>
<asp:TextBox ID="txtCity" runat="server" CssClass="form-control"/>
</div>

<div class="col-md-4 mt15">
<label>State</label>
<asp:TextBox ID="txtState" runat="server" CssClass="form-control"/>
</div>

<div class="col-md-4 mt15">
<label>Pincode</label>
<asp:TextBox ID="txtPincode" runat="server" CssClass="form-control"/>
</div>

</div>

<asp:CheckBox 
ID="chkDefault"
runat="server"
Text=" Set as default address"
CssClass="mt15"/>

<br /><br />

<asp:Button 
ID="btnSave"
runat="server"
Text="Save Address"
CssClass="btn btn-dark"
OnClick="btnSave_Click"/>

</div>
</asp:Panel>



<!-- ADDRESS LIST -->

<asp:Repeater ID="rptAddress" runat="server"
OnItemCommand="rptAddress_ItemCommand">

<ItemTemplate>

<div class="accountCard mb20">

<b><%# Eval("FullName") %></b>
(<%# Eval("Phone") %>)<br/>

<%# Eval("AddressLine") %>,  
<%# Eval("City") %>,  
<%# Eval("State") %> -  
<%# Eval("Pincode") %>

<br/><br/>

<%# Convert.ToBoolean(Eval("IsDefault")) 
? "<span class='badge bg-dark'>Default</span>" : "" %>

<div class="mt10">

<asp:LinkButton ID="LinkButton1" 
runat="server"
CommandName="edit"
CommandArgument='<%# Eval("AddressID") %>'
CssClass="btn btn-sm btn-outline-dark">
Edit
</asp:LinkButton>

<asp:LinkButton ID="LinkButton2" 
runat="server"
CommandName="delete"
CommandArgument='<%# Eval("AddressID") %>'
CssClass="btn btn-sm btn-outline-danger">
Delete
</asp:LinkButton>

</div>

</div>

</ItemTemplate>
</asp:Repeater>

</div>
</div>
</div>
</section>


</asp:Content>

