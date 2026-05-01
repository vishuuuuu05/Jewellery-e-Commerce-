<%@ Page Title="" Language="C#" MasterPageFile="~/admin/AdminMasterPage.master" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

<style>

.dashboard{
padding:25px;
background:#f4f6fb;
}

/* ================= STATS ================= */

.stats-grid{
display:grid;
grid-template-columns:repeat(4,1fr);
gap:18px;
margin-bottom:25px;
}

.stat-card{
padding:22px;
border-radius:12px;
color:white;
box-shadow:0 8px 20px rgba(0,0,0,.08);
text-align:center;
transition:.2s;
}

.stat-card:hover{
transform:translateY(-4px);
box-shadow:0 12px 25px rgba(0,0,0,.15);
}

.stat-title{
font-size:13px;
opacity:.9;
margin-bottom:6px;
}

.stat-number{
font-size:28px;
font-weight:700;
}

/* CARD COLORS */

.card-users{
background:linear-gradient(135deg,#4e73df,#224abe);
}

.card-sellers{
background:linear-gradient(135deg,#1cc88a,#17a673);
}

.card-shops{
background:linear-gradient(135deg,#36b9cc,#2c9faf);
}

.card-products{
background:linear-gradient(135deg,#f6c23e,#dda20a);
}

.card-orders{
background:linear-gradient(135deg,#e74a3b,#be2617);
}

.card-pending{
background:linear-gradient(135deg,#858796,#60616f);
}

.card-pending-sellers{
background:linear-gradient(135deg,#fd7e14,#d65c00);
}

.card-revenue{
background:linear-gradient(135deg,#20c997,#198754);
}

/* ================= GRID ================= */

.dashboard-grid{
display:grid;
grid-template-columns:1fr 1fr;
gap:22px;
}

/* ================= CARDS ================= */

.table-card,
.chart-card{
background:#fff;
padding:22px;
border-radius:12px;
box-shadow:0 6px 20px rgba(0,0,0,.05);
}

.table-card h3,
.chart-card h3{
margin-bottom:12px;
font-size:18px;
font-weight:600;
}

/* ================= TABLE ================= */

.table-card table{
width:100%;
border-collapse:collapse;
font-size:13px;
}

.table-card th{
background:#735c54;
color:#fff;
padding:10px;
text-align:left;
}

.table-card td{
padding:10px;
border-bottom:1px solid #eee;
}

.table-card tr:hover{
background:#fafafa;
}

/* ================= RESPONSIVE ================= */

@media(max-width:1100px){

.stats-grid{
grid-template-columns:repeat(2,1fr);
}

.dashboard-grid{
grid-template-columns:1fr;
}

}

</style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="dashboard">

<!-- ================= STATS ================= -->

<div class="stats-grid">

<div class="stat-card card-users">
<div class="stat-title">Total Users</div>
<div class="stat-number"><asp:Label ID="lblUsers" runat="server"/></div>
</div>

<div class="stat-card card-sellers">
<div class="stat-title">Total Sellers</div>
<div class="stat-number"><asp:Label ID="lblSellers" runat="server"/></div>
</div>

<div class="stat-card card-shops">
<div class="stat-title">Total Shops</div>
<div class="stat-number"><asp:Label ID="lblShops" runat="server"/></div>
</div>

<div class="stat-card card-products">
<div class="stat-title">Total Products</div>
<div class="stat-number"><asp:Label ID="lblProducts" runat="server"/></div>
</div>

<div class="stat-card card-orders">
<div class="stat-title">Total Orders</div>
<div class="stat-number"><asp:Label ID="lblOrders" runat="server"/></div>
</div>

<div class="stat-card card-pending">
<div class="stat-title">Pending Orders</div>
<div class="stat-number"><asp:Label ID="lblPendingOrders" runat="server"/></div>
</div>

<div class="stat-card card-pending-sellers">
<div class="stat-title">Pending Sellers</div>
<div class="stat-number"><asp:Label ID="lblPendingSellers" runat="server"/></div>
</div>

<div class="stat-card card-revenue">
<div class="stat-title">Total Revenue</div>
<div class="stat-number">₹<asp:Label ID="lblRevenue" runat="server"/></div>
</div>

</div>

<!-- ================= CHARTS ================= -->

<div class="dashboard-grid">

<div class="chart-card">

<h3>Order Status</h3>

<canvas id="orderChart"></canvas>

</div>

<div class="chart-card">

<h3>Monthly Revenue</h3>

<canvas id="revenueChart"></canvas>

</div>

</div>

<!-- ================= TABLES ================= -->

<div class="dashboard-grid">

<div class="table-card">

<h3>Top Selling Shops</h3>

<asp:GridView ID="gvTopShops" runat="server" AutoGenerateColumns="false">

<Columns>

<asp:BoundField DataField="ShopName" HeaderText="Shop"/>
<asp:BoundField DataField="TotalOrders" HeaderText="Orders"/>
<asp:BoundField DataField="Revenue" HeaderText="Revenue"/>

</Columns>

</asp:GridView>

</div>

<div class="table-card">

<h3>Top Selling Products</h3>

<asp:GridView ID="gvTopProducts" runat="server" AutoGenerateColumns="false">

<Columns>

<asp:BoundField DataField="ProductName" HeaderText="Product"/>
<asp:BoundField DataField="ShopName" HeaderText="Shop"/>
<asp:BoundField DataField="TotalSold" HeaderText="Sold"/>

</Columns>

</asp:GridView>

</div>

<div class="table-card">

<h3>Top Sellers</h3>

<asp:GridView ID="gvTopSellers" runat="server" AutoGenerateColumns="false">

<Columns>

<asp:BoundField DataField="FullName" HeaderText="Seller"/>
<asp:BoundField DataField="ShopName" HeaderText="Shop"/>
<asp:BoundField DataField="Revenue" HeaderText="Revenue"/>

</Columns>

</asp:GridView>

</div>

<div class="table-card">

<h3>Top Customers</h3>

<asp:GridView ID="gvTopCustomers" runat="server" AutoGenerateColumns="false">

<Columns>

<asp:BoundField DataField="FullName" HeaderText="Customer"/>
<asp:BoundField DataField="Orders" HeaderText="Orders"/>

</Columns>

</asp:GridView>

</div>

</div>

</div>


<script>

    new Chart(document.getElementById("orderChart"),{
        type:'pie',
        data:{
            labels:['Pending','Processing','Shipped','Delivered'],
            datasets:[{
                data:<%=orderStatusData%>,
    backgroundColor:['#f6c23e','#36b9cc','#4e73df','#1cc88a']
}]
}
 


new Chart(document.getElementById("revenueChart"),{
    type:'bar',
    data:{
        labels:<%=monthLabels%>,
    datasets:[{
        label:'Revenue',
        data:<%=monthRevenue%>,
backgroundColor:'#4e73df'
}]
}
});

</script>

</asp:Content>