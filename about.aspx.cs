using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class about : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadTestimonials();
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtMsg.Text))
        {
            Response.Write("<script>alert('All fields are required.')</script>");
            return;
        }

        string imgPath = "";

        if (!fuImg.HasFile)
        {
            Response.Write("<script>alert('Please upload image.')</script>");
            return;
        }

        string[] allowedExt = { ".jpg", ".jpeg", ".png", ".webp" };
        string ext = Path.GetExtension(fuImg.FileName).ToLower();

        if (!allowedExt.Contains(ext))
        {
            Response.Write("<script>alert('Only JPG, PNG, WEBP allowed.')</script>");
            return;
        }

        if (fuImg.PostedFile.ContentLength > 2 * 1024 * 1024)
        {
            Response.Write("<script>alert('Max 2MB image allowed.')</script>");
            return;
        }

        string folder = Server.MapPath("/admin/uploads/testimonials/");

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string file = Guid.NewGuid() + ext;
        fuImg.SaveAs(Path.Combine(folder, file));

        imgPath = "/admin/uploads/testimonials/" + file;

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
            INSERT INTO Testimonials
            (CustomerName, CustomerImage, Message, IsApproved)
            VALUES
            (@name, @img, @msg, 0)
        ", con);

            cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
            cmd.Parameters.AddWithValue("@img", imgPath);
            cmd.Parameters.AddWithValue("@msg", txtMsg.Text.Trim());

            cmd.ExecuteNonQuery();
        }

        Response.Write("<script>alert('Review submitted successfully!')</script>");

        txtName.Text = "";
        txtMsg.Text = "";
    }
    private void LoadTestimonials()
    {


        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"

        SELECT TOP 4
        CustomerName,
        CustomerImage,
        Message

        FROM Testimonials

        WHERE IsApproved = 1
        AND IsActive = 1

        ORDER BY TestimonialID DESC

        ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptTestimonials.DataSource = dt;
            rptTestimonials.DataBind();
        }
    }


}