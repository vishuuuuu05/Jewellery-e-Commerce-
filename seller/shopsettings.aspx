<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="shopsettings.aspx.cs" Inherits="shopsettings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="container-fluid" style="padding:25px;">

    <h2>Shop Settings</h2>
    <hr />

    <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>

    <div class="row">

        <div class="col-md-6">

            <div class="form-group">
                <label>Shop Name</label>
                <asp:TextBox ID="txtShopName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Description</label>
                <asp:TextBox ID="txtDescription" runat="server"
                    TextMode="MultiLine"
                    Rows="4"
                    CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Upload Logo</label>
                <asp:FileUpload ID="fuLogo" runat="server" />
                <br />
                <asp:Image ID="imgLogo" runat="server"
                    Width="120"
                    Style="margin-top:10px;" />
            </div>

        </div>

        <div class="col-md-6">

            <div class="form-group">
                <label>Address</label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>City</label>
                <asp:TextBox ID="txtCity" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>State</label>
                <asp:TextBox ID="txtState" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <label>Pincode</label>
                <asp:TextBox ID="txtPincode" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="form-group">
                <asp:CheckBox ID="chkIsActive" runat="server" Text="Shop Active" />
            </div>

        </div>

    </div>

    <br />

    <asp:Button ID="btnSave"
        runat="server"
        Text="Save Changes"
        CssClass="btn btn-primary"
        OnClick="btnSave_Click" />

</div>

</asp:Content>

