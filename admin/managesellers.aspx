<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="managesellers.aspx.cs" Inherits="admin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>

.page-title{
    font-size:28px;
    margin-bottom:20px;
    font-family:'Cormorant Infant', serif;
}

.seller-table{
    width:100%;
    background:#fff;
    box-shadow:0 5px 25px rgba(0,0,0,.05);
}

.seller-table th{
    background:#735c54;
    color:#fff;
    padding:14px;
}

.seller-table td{
    padding:12px;
    border-bottom:1px solid #eee;
}

.btn-approve{
    background:#28a745;
    border:none;
    color:#fff;
    padding:6px 14px;
}

.btn-reject{
    background:#dc3545;
    border:none;
    color:#fff;
    padding:6px 14px;
}

.btn-visit{
    background:#c1a89f;
    border:none;
    color:#fff;
    padding:6px 14px;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <h2 class="page-title">Seller Approval Panel</h2>

<asp:GridView ID="gvSellers"
    runat="server"
    AutoGenerateColumns="False"
    CssClass="seller-table"
    OnRowCommand="gvSellers_RowCommand">

    <Columns>

        <asp:BoundField DataField="UserID" HeaderText="Seller ID"/>
        <asp:BoundField DataField="FullName" HeaderText="Name"/>
        <asp:BoundField DataField="Email" HeaderText="Email"/>
        <asp:BoundField DataField="Phone" HeaderText="Phone"/>
        <asp:BoundField DataField="ShopName" HeaderText="Shop"/>

        <asp:TemplateField HeaderText="Status">
            <ItemTemplate>
                <%# Convert.ToBoolean(Eval("IsApproved")) 
                    ? "<span style='color:green'>Approved</span>" 
                    : "<span style='color:orange'>Pending</span>" %>
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField>
            <ItemTemplate>

                <asp:Button ID="Button1" runat="server"
                    Text="Approve"
                    CommandName="ApproveSeller"
                    CommandArgument='<%# Eval("UserID") %>'
                    CssClass="btn-approve" />

                <asp:Button ID="Button2" runat="server"
                    Text="Reject"
                    CommandName="RejectSeller"
                    CommandArgument='<%# Eval("UserID") %>'
                    CssClass="btn-reject" />

             

            </ItemTemplate>
        </asp:TemplateField>

    </Columns>

</asp:GridView>

</asp:Content>

