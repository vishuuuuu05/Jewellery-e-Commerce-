using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class manageslider : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadSliders();
        }
    }

    //--------------------------------
    // LOAD SLIDERS
    //--------------------------------
    private void LoadSliders()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM HomeSliders ORDER BY SliderID DESC", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvSliders.DataSource = dt;
            gvSliders.DataBind();
        }
    }

    //--------------------------------
    // GRID COMMANDS
    //--------------------------------
    protected void gvSliders_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int sliderId = Convert.ToInt32(e.CommandArgument);

        if (e.CommandName == "deleteRow")
        {
            DeleteSlider(sliderId);
        }

        if (e.CommandName == "toggle")
        {
            ToggleSlider(sliderId);
        }

        LoadSliders();
    }

    //--------------------------------
    // DELETE SLIDER
    //--------------------------------
    private void DeleteSlider(int id)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM HomeSliders WHERE SliderID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }

    //--------------------------------
    // TOGGLE ACTIVE
    //--------------------------------
    private void ToggleSlider(int id)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
UPDATE HomeSliders
SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
WHERE SliderID=@id", con);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}