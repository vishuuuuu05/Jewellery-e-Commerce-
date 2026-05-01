using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addslider : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (!fuSlider.HasFile)
            return;

        string folder = Server.MapPath("~/admin/uploads/sliders/");

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string ext = Path.GetExtension(fuSlider.FileName).ToLower();

        if (ext != ".jpg" && ext != ".png" && ext != ".jpeg")
            return;

        string fname = Guid.NewGuid() + ext;

        fuSlider.SaveAs(Path.Combine(folder, fname));

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"

            INSERT INTO HomeSliders
            (Title1, Title2, ButtonText, ButtonLink, ImageURL)
            VALUES
            (@t1,@t2,@btn,@link,@img)

            ", con);

            cmd.Parameters.AddWithValue("@t1", txtTitle1.Text);
            cmd.Parameters.AddWithValue("@t2", txtTitle2.Text);
            cmd.Parameters.AddWithValue("@btn", txtBtn.Text);
            cmd.Parameters.AddWithValue("@link", txtLink.Text);
            cmd.Parameters.AddWithValue("@img",
                "/admin/uploads/sliders/" + fname);

            cmd.ExecuteNonQuery();
        }
    }
}