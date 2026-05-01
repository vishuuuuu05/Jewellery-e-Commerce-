using System;
using System.IO;

public partial class seller_SellerMasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string currentPage = Path.GetFileName(Request.Url.AbsolutePath).ToLower();

        string[] allowedPages = { "sellerslogin.aspx", "sellerregister.aspx" };

        bool isAllowed = false;

        foreach (string page in allowedPages)
        {
            if (currentPage == page)
            {
                isAllowed = true;
                break;
            }
        }

        if (!isAllowed && Session["SellerID"] == null)
        {
            Response.Redirect("~/seller/SellersLogin.aspx");
        }

        SetActiveMenu(currentPage);
    }

    private void SetActiveMenu(string page)
    {
        switch (page)
        {
            case "sellerdashboard.aspx":
                lnkDashboard.Attributes["class"] = "active";
                break;

            case "sellershop.aspx":
                lnkShop.Attributes["class"] = "active";
                break;

            case "addproducts.aspx":
                lnkAddProduct.Attributes["class"] = "active";
                break;

            case "manageproducts.aspx":
                lnkManageProducts.Attributes["class"] = "active";
                break;

            case "orders.aspx":
                lnkOrders.Attributes["class"] = "active";
                break;

            case "manageorders.aspx":
                lnkManageOrders.Attributes["class"] = "active";
                break;

            case "shopsettings.aspx":
                lnkSettings.Attributes["class"] = "active";
                break;
        }
    }
}