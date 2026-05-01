using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class manageratings : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadReviews();
    }

    //---------------------------------------------------

    private void LoadReviews()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
            SELECT r.ReviewID,
                   r.Rating,
                   r.ReviewText,
                   p.ProductName,
                   u.FullName
            FROM ProductReviews r
            JOIN Products p ON r.ProductID = p.ProductID
            JOIN Users u ON r.UserID = u.UserID
            WHERE r.IsApproved = 0
            ORDER BY r.CreatedDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            rptReviews.DataSource = dt;
            rptReviews.DataBind();
        }
    }

    //---------------------------------------------------

    protected void rptReviews_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
    {
        int id = Convert.ToInt32(e.CommandArgument);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            if (e.CommandName == "approve")
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE ProductReviews SET IsApproved = 1 WHERE ReviewID=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            else if (e.CommandName == "reject")
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE ProductReviews SET IsApproved = 0 WHERE ReviewID=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            else if (e.CommandName == "delete")
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM ProductReviews WHERE ReviewID=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        LoadReviews();
    }

    //---------------------------------------------------

    public string GetStars(int rating)
    {
        string stars = "";

        for (int i = 0; i < rating; i++)
            stars += "<span class='star'>★</span>";

        return stars;
    }
}
