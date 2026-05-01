using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class manageblogs : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadBlogs();
        }
    }

    //--------------------------------
    // LOAD BLOGS
    //--------------------------------
    private void LoadBlogs()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Blogs ORDER BY BlogID DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvBlogs.DataSource = dt;
            gvBlogs.DataBind();
        }
    }

    //--------------------------------
    // GRID COMMANDS
    //--------------------------------
    protected void gvBlogs_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int blogId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "deleteRow")
        {
            DeleteBlog(blogId);
        }

        if (e.CommandName == "toggle")
        {
            ToggleBlog(blogId);
        }

        LoadBlogs();
    }

    //--------------------------------
    // DELETE BLOG
    //--------------------------------
    private void DeleteBlog(int id)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Blogs WHERE BlogID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }

    //--------------------------------
    // ACTIVE / INACTIVE
    //--------------------------------
    private void ToggleBlog(int id)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
UPDATE Blogs
SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
WHERE BlogID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}