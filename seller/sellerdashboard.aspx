<%@ Page Title="" Language="C#" MasterPageFile="~/seller/SellerMasterPage.master" AutoEventWireup="true" CodeFile="sellerdashboard.aspx.cs" Inherits="sellerdashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

<script src="https://cdn.jsdelivr.net/npm/chart.js"></script>

<style>

.dashboard-title{
font-weight:600;
margin-bottom:25px;
}

/* STAT CARDS */

.stat-card{
border-radius:10px;
padding:20px;
color:white;
box-shadow:0 4px 15px rgba(0,0,0,0.1);
margin-bottom:20px;
display:flex;
justify-content:space-between;
align-items:center;
height:100px;
}

.stat-text h4{
font-size:14px;
margin:0;
}

.stat-text h2{
margin:5px 0 0;
font-weight:600;
}

.stat-icon{
font-size:28px;
opacity:.8;
}

/* COLORS */

.bg1{background:#4e73df;}
.bg2{background:#1cc88a;}
.bg3{background:#f6c23e;}
.bg4{background:#e74a3b;}
.bg5{background:#36b9cc;}
.bg6{background:#858796;}

/* PANELS */

.dashboard-panel{
background:#fff;
border-radius:10px;
padding:20px;
box-shadow:0 3px 10px rgba(0,0,0,0.08);
margin-bottom:25px;
height:100%;
}

.section-title{
font-weight:600;
margin-bottom:15px;
}

.alert-badge{
background:red;
color:white;
padding:3px 8px;
border-radius:5px;
font-size:12px;
margin-left:5px;
}

</style>

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="container-fluid">

<h2 class="dashboard-title">Seller Dashboard</h2>

<!-- ================= STATS ================= -->

<div class="row">

<div class="col-md-2">
<div class="stat-card bg1">
<div class="stat-text">
<h4>Total Products</h4>
<h2><asp:Label ID="lblTotalProducts" runat="server"></asp:Label></h2>
</div>
<i class="fa fa-box stat-icon"></i>
</div>
</div>

<div class="col-md-2">
<div class="stat-card bg2">
<div class="stat-text">
<h4>Total Orders</h4>
<h2><asp:Label ID="lblTotalOrders" runat="server"></asp:Label></h2>
</div>
<i class="fa fa-shopping-cart stat-icon"></i>
</div>
</div>

<div class="col-md-2">
<div class="stat-card bg3">
<div class="stat-text">
<h4>Total Sales</h4>
<h2>₹ <asp:Label ID="lblTotalSales" runat="server"></asp:Label></h2>
</div>
<i class="fa fa-rupee-sign stat-icon"></i>
</div>
</div>

<div class="col-md-2">
<div class="stat-card bg4">
<div class="stat-text">
<h4>Pending</h4>
<h2><asp:Label ID="lblPendingOrders" runat="server"></asp:Label></h2>
</div>
<i class="fa fa-clock stat-icon"></i>
</div>
</div>

<div class="col-md-2">
<div class="stat-card bg5">
<div class="stat-text">
<h4>Today Revenue</h4>
<h2>₹ <asp:Label ID="lblTodayRevenue" runat="server"></asp:Label></h2>
</div>
<i class="fa fa-chart-line stat-icon"></i>
</div>
</div>

<div class="col-md-2">
<div class="stat-card bg6">
<div class="stat-text">
<h4>This Month</h4>
<h2>₹ <asp:Label ID="lblMonthRevenue" runat="server"></asp:Label></h2>
</div>
<i class="fa fa-calendar stat-icon"></i>
</div>
</div>

</div>


<!-- ================= SALES CHART ================= -->

<div class="row">

<div class="col-md-8">

<div class="dashboard-panel">

<h4 class="section-title">Monthly Sales</h4>

<canvas id="salesChart"></canvas>

</div>

</div>


<div class="col-md-4">

<div class="dashboard-panel">

<h4 class="section-title">Order Status</h4>

<canvas id="orderChart"></canvas>

</div>

</div>

</div>


<!-- ================= PRODUCTS ================= -->

<div class="row">

<div class="col-md-6">

<div class="dashboard-panel">

<h4 class="section-title">Top Selling Products</h4>

<asp:GridView ID="gvTopProducts"
runat="server"
CssClass="table table-bordered"
AutoGenerateColumns="False">

<Columns>
<asp:BoundField DataField="ProductName" HeaderText="Product"/>
<asp:BoundField DataField="TotalSold" HeaderText="Sold"/>
</Columns>

</asp:GridView>

</div>

</div>


<div class="col-md-6">

<div class="dashboard-panel">

<h4 class="section-title">Recent Products</h4>

<asp:GridView ID="gvRecentProducts"
runat="server"
CssClass="table table-bordered"
AutoGenerateColumns="False">

<Columns>
<asp:BoundField DataField="ProductName" HeaderText="Product"/>
<asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="₹ {0:F2}"/>
<asp:BoundField DataField="Stock" HeaderText="Stock"/>
</Columns>

</asp:GridView>

</div>

</div>

</div>




<!-- ================= STOCK + ORDERS ================= -->

<div class="row">

<div class="col-md-6">

<div class="dashboard-panel">

<h4 class="section-title">
Low Stock Products 🔴
<span class="alert-badge">Alert</span>
</h4>

<asp:GridView ID="gvLowStock"
runat="server"
CssClass="table table-bordered"
AutoGenerateColumns="False">

<Columns>
<asp:BoundField DataField="ProductName" HeaderText="Product"/>
<asp:BoundField DataField="Stock" HeaderText="Stock"/>
</Columns>

</asp:GridView>

</div>

</div>


<div class="col-md-6">

<div class="dashboard-panel">

<h4 class="section-title">Latest Orders 🔔</h4>

<asp:GridView ID="gvLatestOrders"
runat="server"
CssClass="table table-bordered"
AutoGenerateColumns="False">

<Columns>
<asp:BoundField DataField="OrderID" HeaderText="Order"/>
<asp:BoundField DataField="ProductName" HeaderText="Product"/>
<asp:BoundField DataField="Quantity" HeaderText="Qty"/>
<asp:BoundField DataField="OrderStatus" HeaderText="Status"/>
</Columns>

</asp:GridView>

</div>

</div>

</div>

    <!-- ================= CUSTOMERS ================= -->

<div class="row">

<div class="col-md-6">

<div class="dashboard-panel">

<h4 class="section-title">Top Customers 🟢</h4>

<asp:GridView ID="gvTopCustomers"
runat="server"
CssClass="table table-bordered"
AutoGenerateColumns="False">

<Columns>
<asp:BoundField DataField="FullName" HeaderText="Customer"/>
<asp:BoundField DataField="TotalOrders" HeaderText="Orders"/>
</Columns>

</asp:GridView>

</div>

</div>

</div>


</div>



<script>

    var ctx=document.getElementById('salesChart').getContext('2d');

    new Chart(ctx,{
        type:'line',
        data:{
            labels:<%= chartLabels %>,
    datasets:[{
        label:'Sales',
        data:<%= chartData %>,
borderWidth:2,
tension:0.3
}]
}
});

var orderChart=document.getElementById('orderChart').getContext('2d');

new Chart(orderChart,{
    type:'pie',
    data:{
        labels:['Pending','Processing','Shipped','Delivered'],
        datasets:[{
            data:[12,8,5,20],
            backgroundColor:[
            '#f6c23e',
            '#36b9cc',
            '#4e73df',
            '#1cc88a'
            ]
        }]
    }
});

</script>

</asp:Content>