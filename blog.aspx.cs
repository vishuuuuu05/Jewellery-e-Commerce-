using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class blog : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    int pageSize = 6;

    public int PageIndex
    {
        get
        {
            if (ViewState["PageIndex"] == null)
                return 0;

            return (int)ViewState["PageIndex"];
        }
        set { ViewState["PageIndex"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            PageIndex = 0;
            LoadBlogs();
        }
    }

    private void LoadBlogs()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = @"

SELECT *
FROM Blogs
WHERE IsActive=1

ORDER BY CreatedDate DESC

OFFSET @off ROWS
FETCH NEXT @size ROWS ONLY";

            SqlCommand cmd = new SqlCommand(q, con);

            cmd.Parameters.AddWithValue("@off", PageIndex * pageSize);
            cmd.Parameters.AddWithValue("@size", pageSize);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptBlogs.DataSource = dt;
            rptBlogs.DataBind();

            lblPage.Text = "Page " + (PageIndex + 1);

            btnPrev.Enabled = PageIndex > 0;
            btnNext.Enabled = dt.Rows.Count == pageSize;
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        PageIndex++;
        LoadBlogs();
    }

    protected void btnPrev_Click(object sender, EventArgs e)
    {
        if (PageIndex > 0)
            PageIndex--;

        LoadBlogs();
    }
}
