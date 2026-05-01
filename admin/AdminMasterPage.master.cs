using System;
using System.IO;
using System.Web.UI;
using System.Web.UI.HtmlControls;

public partial class admin_AdminMasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["AdminID"] == null)
        {
            Response.Redirect("~/admin/adminlogin.aspx");
        }

        if (!IsPostBack)
        {
            SetActiveMenu();
        }
    }

    private void SetActiveMenu()
    {
        string currentPage = Path.GetFileName(Request.Url.AbsolutePath).ToLower();

        HighlightLinks(this, currentPage);
    }

    private void HighlightLinks(Control parent, string currentPage)
    {
        foreach (Control control in parent.Controls)
        {
            // Check if control is <a runat="server">
            HtmlAnchor anchor = control as HtmlAnchor;

            if (anchor != null && anchor.Attributes["data-page"] != null)
            {
                string pageName = anchor.Attributes["data-page"].ToLower();

                if (pageName == currentPage)
                {
                    anchor.Attributes["class"] = "active";
                }
            }

            // Recursive check for nested controls
            if (control.HasControls())
            {
                HighlightLinks(control, currentPage);
            }
        }
    }
}