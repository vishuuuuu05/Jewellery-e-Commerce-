using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;


public partial class addparentcategory : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string imgPath = "";

        //----------------------------------
        // IMAGE UPLOAD
        //----------------------------------

        if (fuParent.HasFile)
        {
            string ext = Path.GetExtension(fuParent.FileName).ToLower();

            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                Response.Write("<script>alert('Only image files allowed');</script>");
                return;
            }

            string folder = Server.MapPath("~/admin/uploads/categories/");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid() + ext;

            fuParent.SaveAs(folder + fileName);

            imgPath = "/admin/uploads/categories/" + fileName;
        }

        //----------------------------------
        // INSERT PARENT CATEGORY
        //----------------------------------

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // 🔥 Prevent duplicate category
            SqlCommand check = new SqlCommand(
                "SELECT COUNT(*) FROM Categories WHERE CategoryName=@name AND ParentCategoryID IS NULL",
                con);

            check.Parameters.AddWithValue("@name", txtParent.Text.Trim());

            int exists = (int)check.ExecuteScalar();

            if (exists > 0)
            {
                Response.Write("<script>alert('Parent category already exists');</script>");
                return;
            }

            SqlCommand cmd = new SqlCommand(@"

            INSERT INTO Categories
            (CategoryName, ParentCategoryID, CategoryImage)

            VALUES
            (@name, NULL, @img)

            ", con);

            cmd.Parameters.AddWithValue("@name", txtParent.Text.Trim());
            cmd.Parameters.AddWithValue("@img", imgPath);

            cmd.ExecuteNonQuery();

            Response.Write("<script>alert('Parent Category Created');</script>");
        }
    }
}