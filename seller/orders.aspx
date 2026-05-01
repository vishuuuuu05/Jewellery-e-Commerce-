<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="orders.aspx.cs" Inherits="orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="container-fluid" style="padding:25px;">

<h2>My Orders</h2>
<hr />

<!-- DATE FILTER -->

<div class="row" style="margin-bottom:20px;">

<div class="col-md-3">
<label>From Date</label>
<asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
</div>

<div class="col-md-3">
<label>To Date</label>
<asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
</div>

<div class="col-md-3" style="margin-top:25px;">
<asp:Button ID="btnFilter" runat="server" Text="Filter Orders"
CssClass="btn btn-primary"
OnClick="btnFilter_Click" />
</div>

<div class="col-md-3" style="margin-top:25px;">
<asp:Button ID="btnExport" runat="server" Text="Export Excel"
CssClass="btn btn-primary"
OnClick="btnExport_Click" />
</div>

</div>


<!-- ORDERS GRID -->

<asp:GridView ID="gvOrders"
runat="server"
CssClass="table table-bordered table-striped"
AutoGenerateColumns="False"
EmptyDataText="No Orders Found">

<Columns>

<asp:BoundField DataField="OrderID" HeaderText="Order ID" />
<asp:BoundField DataField="ProductName" HeaderText="Product" />
<asp:BoundField DataField="Quantity" HeaderText="Qty" />

<asp:BoundField DataField="Price"
HeaderText="Price"
DataFormatString="₹ {0:F2}" />

<asp:BoundField DataField="Total"
HeaderText="Total"
DataFormatString="₹ {0:F2}" />

<asp:BoundField DataField="OrderStatus" HeaderText="Status" />

<asp:BoundField DataField="CreatedDate"
HeaderText="Order Date"
DataFormatString="{0:dd MMM yyyy}" />

<asp:TemplateField HeaderText="Delivery Address">

<ItemTemplate>

<strong>
<%# Eval("FirstName") %> <%# Eval("LastName") %>
</strong>
<br />

<%# Eval("Address") %>,
<%# Eval("City") %>,
<%# Eval("State") %> -
<%# Eval("Zipcode") %>
<br />

📞 <%# Eval("Phone") %>

</ItemTemplate>

</asp:TemplateField>

</Columns>

</asp:GridView>

</div>

</asp:Content>