<%@ Page Title="" Language="C#" MasterPageFile="~/UserMasterPage.master" AutoEventWireup="true" CodeFile="cart.aspx.cs" Inherits="cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />

<section id="breadcrumbRow" class="row">
    <h2>cart</h2>
</section>

<section class="row contentRowPad">
<div class="container">
<div class="cartPage">

<h3 class="heading pageHeading">Shopping cart</h3>

<div class="table-responsive cartTable row m0">
<table class="table">

<thead>
<tr>
<th style="width:8%">Select</th>
<th style="width:12%">Image</th>
<th style="width:28%">Product</th>
<th style="width:15%">Price</th>
<th style="width:15%">Quantity</th>
<th style="width:15%">Total</th>
<th style="width:15%">Remove</th>
</tr>
</thead>

<tbody>

<asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
<ItemTemplate>
<tr>

<td>
<input type="checkbox" class="cartSelect"
data-cartid='<%# Eval("CartID") %>' />
</td>

<td>
<img src='<%# Eval("ImageURL") %>' 
style="width:70px; height:70px; object-fit:cover;" />
</td>

<td>
<h6><%# Eval("ProductName") %></h6>
<small>Variation : <%# Eval("Variation") %></small>
</td>

<td class="price">
₹ <%# Convert.ToDecimal(Eval("Price")).ToString("0.00") %>/-
</td>

<td>
<asp:TextBox ID="txtQty"
runat="server"
Text='<%# Eval("Quantity") %>'
Width="60"
CssClass="form-control qtyBox"
TextMode="Number"
min="1"
data-cartid='<%# Eval("CartID") %>' />
</td>

<td class="price rowTotal">
₹ <%# (Convert.ToDecimal(Eval("Price")) * Convert.ToInt32(Eval("Quantity"))).ToString("0.00") %>/-
</td>

<td>
<asp:LinkButton ID="btnRemove"
runat="server"
CommandName="remove"
CommandArgument='<%# Eval("CartID") %>'
CssClass="btn btn-sm btn-default">
<i class="fa fa-trash"></i>
</asp:LinkButton>
</td>

<asp:HiddenField ID="hfCartID"
runat="server"
Value='<%# Eval("CartID") %>' />

</tr>
</ItemTemplate>
</asp:Repeater>

</tbody>

</table>
</div>

<div>
Grand Total : ₹ <span id="grandTotal"><asp:Literal ID="litGrandTotal" runat="server"></asp:Literal>/-</span>
</div>

<button type="button" class="btn btn-default" onclick="goToCheckout()">
Proceed to Checkout
</button>

</div>
</div>
</section>

<script>

    function goToCheckout() {

        let selected = document.querySelectorAll(".cartSelect:checked");

        if (selected.length === 0) {
            alert("Please select at least one item");
            return;
        }

        let ids = [];

        selected.forEach(function (item) {
            ids.push(parseInt(item.getAttribute("data-cartid")));
        });

        PageMethods.SetSelectedCart(ids, function () {
            window.location = "checkout.aspx";
        });
    }

    document.addEventListener("input", function (e) {

        if (e.target.classList.contains("qtyBox")) {

            let row = e.target.closest("tr");

            let priceText = row.querySelector(".price").innerText.replace("₹", "").trim();
            let price = parseFloat(priceText);

            let qty = parseInt(e.target.value);
            let cartId = e.target.getAttribute("data-cartid");

            if (isNaN(qty) || qty < 1) {
                qty = 1;
                e.target.value = 1;
            }

            let rowTotal = price * qty;
            row.querySelector(".rowTotal").innerText = "₹ " + rowTotal.toFixed(2);

            updateGrandTotal();

            PageMethods.UpdateCartQuantity(parseInt(cartId), qty);
        }
    });

    function updateGrandTotal() {

        let selected = document.querySelectorAll(".cartSelect:checked");

        let grand = 0;

        selected.forEach(function (checkbox) {

            let row = checkbox.closest("tr");
            let totalCell = row.querySelector(".rowTotal");

            let val = parseFloat(totalCell.innerText.replace("₹", "").trim());

            if (!isNaN(val))
                grand += val;
        });

        document.getElementById("grandTotal").innerText = grand.toFixed(2);
    }

    document.addEventListener("change", function (e) {
        if (e.target.classList.contains("cartSelect")) {
            updateGrandTotal();
        }
    });

</script>

</asp:Content>