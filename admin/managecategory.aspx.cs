using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class managecategory : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadCategories();
    }

    //------------------------------------------------

    private void LoadCategories()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"

            SELECT 
            CategoryID,
            CategoryName,
            ISNULL(ParentCategoryID,0) ParentCategoryID
            FROM Categories
            ORDER BY ParentCategoryID, CategoryName

            ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvCategories.DataSource = dt;
            gvCategories.DataBind();
        }
    }

    //------------------------------------------------

    protected void gvCategories_RowCommand(object sender,
        System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int catID = Convert.ToInt32(e.CommandArgument);

        //--------------------------------

        if (e.CommandName == "DeleteCat")
        {
            DeleteCategory(catID);
        }

        //--------------------------------

        if (e.CommandName == "AddSub")
        {
            Response.Redirect("AddCategory.aspx?parent=" + catID);
        }
    }

    //------------------------------------------------

    private void DeleteCategory(int catID)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------
            // DELETE CHILD FIRST
            //--------------------------------

            SqlCommand child = new SqlCommand(
                "DELETE FROM Categories WHERE ParentCategoryID=@id", con);

            child.Parameters.AddWithValue("@id", catID);
            child.ExecuteNonQuery();

            //--------------------------------
            // DELETE PARENT
            //--------------------------------

            SqlCommand parent = new SqlCommand(
                "DELETE FROM Categories WHERE CategoryID=@id", con);

            parent.Parameters.AddWithValue("@id", catID);
            parent.ExecuteNonQuery();
        }

        LoadCategories();
    }
}