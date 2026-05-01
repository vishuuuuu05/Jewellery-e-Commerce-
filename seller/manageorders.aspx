<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master"
AutoEventWireup="true" CodeFile="manageorders.aspx.cs" Inherits="manageorders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="container-fluid" style="padding:25px;">

<h2>Manage Orders</h2>
<hr />
    <asp:Label ID="lblMessage" runat="server"></asp:Label>

<asp:GridView ID="gvManageOrders"
runat="server"
CssClass="table table-bordered table-striped"
AutoGenerateColumns="False"
OnRowCommand="gvManageOrders_RowCommand"
DataKeyNames="OrderID"
EmptyDataText="No Orders Found">

<Columns>

<asp:BoundField DataField="OrderID" HeaderText="Order ID" />

<asp:BoundField DataField="ProductName" HeaderText="Product" />

<asp:BoundField DataField="Quantity" HeaderText="Qty" />

<asp:BoundField DataField="Price"
HeaderText="Price"
DataFormatString="₹ {0:F2}" />

<asp:BoundField DataField="OrderStatus"
HeaderText="Current Status" />

<asp:BoundField DataField="CreatedDate"
HeaderText="Order Date"
DataFormatString="{0:dd MMM yyyy}" />

<asp:TemplateField HeaderText="Change Status">

<ItemTemplate>

<asp:DropDownList ID="ddlStatus"
runat="server"
CssClass="form-control">

<asp:ListItem Value="Pending">Pending</asp:ListItem>
<asp:ListItem Value="Processing">Processing</asp:ListItem>
<asp:ListItem Value="Shipped">Shipped</asp:ListItem>
<asp:ListItem Value="Delivered">Delivered</asp:ListItem>
<asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>

</asp:DropDownList>

<br />

<asp:Button
ID="btnUpdate"
runat="server"
Text="Update"
CssClass="btn btn-primary btn-sm"
CommandName="UpdateStatus"
CommandArgument='<%# Container.DataItemIndex %>' />

</ItemTemplate>

</asp:TemplateField>

</Columns>

</asp:GridView>

</div>

</asp:Content>