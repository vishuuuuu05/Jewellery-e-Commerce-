using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addcategory : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadParentCategories();
    }

    //--------------------------------------------------

    private void LoadParentCategories()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
        SELECT CategoryID, CategoryName 
        FROM Categories 
        WHERE ParentCategoryID IS NULL
        ORDER BY CategoryName
        ", con);

            SqlDataReader dr = cmd.ExecuteReader();

            ddlParent.DataSource = dr;
            ddlParent.DataTextField = "CategoryName";
            ddlParent.DataValueField = "CategoryID";
            ddlParent.DataBind();

            // ⭐ MOST IMPORTANT LINE
            ddlParent.Items.Insert(0, new ListItem("Main Category", "0"));
        }
    }

    //--------------------------------------------------

    protected void btnSave_Click(object sender, EventArgs e)
    {
        if (txtCategory.Text.Trim() == "")
        {
            Response.Write("<script>alert('Enter category name');</script>");
            return;
        }

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //----------------------------------
            // DUPLICATE CHECK (VERY IMPORTANT)
            //----------------------------------

            SqlCommand check = new SqlCommand(@"
        SELECT COUNT(*) 
        FROM Categories 
        WHERE CategoryName=@name
        AND 
        (
            (@parent = 0 AND ParentCategoryID IS NULL)
            OR
            (ParentCategoryID = @parent)
        )
        ", con);

            int parentID = Convert.ToInt32(ddlParent.SelectedValue);

            check.Parameters.AddWithValue("@name", txtCategory.Text.Trim());
            check.Parameters.AddWithValue("@parent", parentID);

            int exists = (int)check.ExecuteScalar();

            if (exists > 0)
            {
                Response.Write("<script>alert('Category already exists');</script>");
                return;
            }

            //----------------------------------
            // INSERT
            //----------------------------------

            SqlCommand cmd = new SqlCommand(@"

        INSERT INTO Categories
        (CategoryName, ParentCategoryID)

        VALUES
        (@name, @parent)

        ", con);

            cmd.Parameters.AddWithValue("@name", txtCategory.Text.Trim());

            if (parentID == 0)
                cmd.Parameters.AddWithValue("@parent", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@parent", parentID);

            cmd.ExecuteNonQuery();

            Response.Write("<script>alert('Category Added Successfully');</script>");

            txtCategory.Text = "";
            ddlParent.SelectedIndex = 0;
        }
    }
}