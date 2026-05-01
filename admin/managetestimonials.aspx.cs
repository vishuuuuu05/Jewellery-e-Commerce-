using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class managetestimonials : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadTestimonials();
    }

    private void LoadTestimonials()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"

            SELECT *
            FROM Testimonials
            ORDER BY TestimonialID DESC

            ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvTestimonial.DataSource = dt;
            gvTestimonial.DataBind();
        }
    }

    protected void gvTestimonial_RowCommand(object sender,
GridViewCommandEventArgs e)
{
    int id = Convert.ToInt32(e.CommandArgument);

    using (SqlConnection con = new SqlConnection(cs))
    {
        con.Open();

        //--------------------------------

        if (e.CommandName == "Approve")
        {
            SqlCommand cmd = new SqlCommand(
            "UPDATE Testimonials SET IsApproved=1, IsActive=1 WHERE TestimonialID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        //--------------------------------

        if (e.CommandName == "Hide")
        {
            SqlCommand cmd = new SqlCommand(
            "UPDATE Testimonials SET IsActive=0 WHERE TestimonialID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        //--------------------------------

        if (e.CommandName == "DeleteT")
        {
            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Testimonials WHERE TestimonialID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    LoadTestimonials();
}
}


