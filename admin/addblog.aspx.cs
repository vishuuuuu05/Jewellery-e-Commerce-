using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

public partial class addblog : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string imagePath = "";

        //--------------------------------
        // IMAGE UPLOAD
        //--------------------------------

        if (fuImage.HasFile)
        {
            string folder = "~/admin/uploads/blog/";
            string file = Guid.NewGuid() + Path.GetExtension(fuImage.FileName);

            fuImage.SaveAs(Server.MapPath(folder + file));

            imagePath = "admin/uploads/blog/" + file;
        }

        //--------------------------------
        // INSERT
        //--------------------------------

        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = @"
INSERT INTO Blogs
(Title,Author,BlogImage,ShortDescription,FullDescription)
VALUES
(@t,@a,@img,@s,@f)";

            SqlCommand cmd = new SqlCommand(q, con);

            cmd.Parameters.AddWithValue("@t", txtTitle.Text);
            cmd.Parameters.AddWithValue("@a",
                string.IsNullOrEmpty(txtAuthor.Text) ? "Admin" : txtAuthor.Text);

            cmd.Parameters.AddWithValue("@img", imagePath);
            cmd.Parameters.AddWithValue("@s", txtShort.Text);
            cmd.Parameters.AddWithValue("@f", txtFull.Text);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        Response.Write("<script>alert('Blog Published');</script>");

        txtTitle.Text = "";
        txtShort.Text = "";
        txtFull.Text = "";
    }
}
