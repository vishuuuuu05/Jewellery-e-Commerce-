using System;
using System.Data.SqlClient;
using System.Configuration;

public partial class singleblog : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string slug = Request.QueryString["slug"];
            string id = Request.QueryString["id"];

            if (!string.IsNullOrEmpty(slug))
                LoadBlogBySlug(slug);

            else if (!string.IsNullOrEmpty(id))
                LoadBlogByID(Convert.ToInt32(id));

            else
                Response.Redirect("blog.aspx");
        }
    }

    //------------------------------------------------
    // LOAD BY SLUG (SEO URL)
    //------------------------------------------------

    private void LoadBlogBySlug(string slug)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = @"
            SELECT *
            FROM Blogs
            WHERE Slug=@slug
            AND IsActive=1";

            SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@slug", slug);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                Response.Redirect("blog.aspx");
                return;
            }

            BindBlog(dr);
        }
    }

    //------------------------------------------------
    // LOAD BY ID (fallback)
    //------------------------------------------------

    private void LoadBlogByID(int id)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = @"
            SELECT *
            FROM Blogs
            WHERE BlogID=@id
            AND IsActive=1";

            SqlCommand cmd = new SqlCommand(q, con);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                Response.Redirect("blog.aspx");
                return;
            }

            BindBlog(dr);
        }
    }

    //------------------------------------------------
    // BIND DATA
    //------------------------------------------------

    private void BindBlog(SqlDataReader dr)
    {
        DateTime created = Convert.ToDateTime(dr["CreatedDate"]);

        litDay.Text = created.Day.ToString();
        litMonth.Text = created.ToString("MMM");

        litTitle.Text = dr["Title"].ToString();
        litAuthor.Text = dr["Author"].ToString();

        litFullDesc.Text = dr["FullDescription"].ToString();
        litshortdesc.Text = dr["ShortDescription"].ToString();


        string img = dr["BlogImage"].ToString();

        if (string.IsNullOrEmpty(img))
            imgBlog.ImageUrl = "/images/no-image.png";
        else
            imgBlog.ImageUrl = img;

        //--------------------------------
        // SEO TITLE 🔥
        //--------------------------------

        Page.Title = dr["Title"].ToString();
    }
}
