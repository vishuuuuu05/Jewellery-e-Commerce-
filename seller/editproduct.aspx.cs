using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;

public partial class editproduct : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    //------------------------------------------------

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["SellerID"] == null)
            Response.Redirect("SellersLogin.aspx");

        if (!IsPostBack)
        {
            if (Request.QueryString["id"] == null)
                Response.Redirect("manageproducts.aspx");

            hfProductID.Value = Request.QueryString["id"];

            LoadCategories();
            LoadProduct();
            LoadImages();
        }
    }

    //------------------------------------------------
    // LOAD PRODUCT
    //------------------------------------------------

    private void LoadProduct()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT *
                FROM Products
                WHERE ProductID=@id", con);

            cmd.Parameters.Add("@id", SqlDbType.Int)
                .Value = Convert.ToInt32(hfProductID.Value);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtName.Text = dr["ProductName"].ToString();
                txtPrice.Text = dr["Price"].ToString();
                txtStock.Text = dr["Stock"].ToString();
                txtDesc.Text = dr["Description"].ToString();

                ddlCategory.SelectedValue = dr["Category"].ToString();
            }
        }
    }

    //------------------------------------------------
    // LOAD IMAGES
    //------------------------------------------------

    private void LoadImages()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT ImageID, ImageURL, IsPrimary
                FROM ProductImages
                WHERE ProductID=@id", con);

            da.SelectCommand.Parameters.Add("@id", SqlDbType.Int)
                .Value = Convert.ToInt32(hfProductID.Value);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptImages.DataSource = dt;
            rptImages.DataBind();
        }
    }

    //------------------------------------------------
    // DELETE IMAGE + AUTO FIX PRIMARY
    //------------------------------------------------

    protected void rptImages_ItemCommand(object source,
        System.Web.UI.WebControls.RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "DeleteImage")
        {
            int imageID = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                //--------------------------------
                // GET IMAGE PATH
                //--------------------------------

                SqlCommand get = new SqlCommand(
                    "SELECT ImageURL FROM ProductImages WHERE ImageID=@id", con);

                get.Parameters.Add("@id", SqlDbType.Int).Value = imageID;

                object obj = get.ExecuteScalar();

                if (obj != null)
                {
                    string fullPath = Server.MapPath(obj.ToString());

                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }

                //--------------------------------
                // DELETE IMAGE
                //--------------------------------

                SqlCommand del = new SqlCommand(
                    "DELETE FROM ProductImages WHERE ImageID=@id", con);

                del.Parameters.Add("@id", SqlDbType.Int).Value = imageID;
                del.ExecuteNonQuery();

                //--------------------------------
                // ENSURE PRIMARY EXISTS
                //--------------------------------

                SqlCommand fixPrimary = new SqlCommand(@"

                IF NOT EXISTS (
                    SELECT 1 FROM ProductImages 
                    WHERE ProductID=@pid AND IsPrimary=1
                )
                BEGIN
                    UPDATE TOP(1) ProductImages
                    SET IsPrimary = 1
                    WHERE ProductID=@pid
                END

                ", con);

                fixPrimary.Parameters.Add("@pid", SqlDbType.Int)
                    .Value = Convert.ToInt32(hfProductID.Value);

                fixPrimary.ExecuteNonQuery();
            }

            LoadImages();
        }
    }

    //------------------------------------------------
    // UPDATE PRODUCT
    //------------------------------------------------

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        decimal price;
        int stock;

        if (!decimal.TryParse(txtPrice.Text, out price))
        {
            Alert("Enter valid price");
            return;
        }

        if (!int.TryParse(txtStock.Text, out stock))
        {
            Alert("Enter valid stock");
            return;
        }

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------
            // UPDATE PRODUCT
            //--------------------------------

            SqlCommand cmd = new SqlCommand(@"
                UPDATE Products
                SET ProductName=@name,
                    Category=@cat,
                    Price=@price,
                    Stock=@stock,
                    Description=@desc
                WHERE ProductID=@id", con);

            cmd.Parameters.Add("@name", SqlDbType.VarChar, 200)
                .Value = txtName.Text.Trim();

            cmd.Parameters.Add("@cat", SqlDbType.VarChar, 100)
                .Value = ddlCategory.SelectedValue;

            cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = price;
            cmd.Parameters["@price"].Precision = 10;
            cmd.Parameters["@price"].Scale = 2;

            cmd.Parameters.Add("@stock", SqlDbType.Int).Value = stock;

            cmd.Parameters.Add("@desc", SqlDbType.VarChar)
                .Value = txtDesc.Text.Trim();

            cmd.Parameters.Add("@id", SqlDbType.Int)
                .Value = Convert.ToInt32(hfProductID.Value);

            cmd.ExecuteNonQuery();

            //--------------------------------
            // IMAGE UPLOAD WITH PRIMARY LOGIC
            //--------------------------------

            string folder = Server.MapPath("/admin/uploads/products/");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // Check primary exists
            SqlCommand check = new SqlCommand(@"
                SELECT COUNT(*)
                FROM ProductImages
                WHERE ProductID=@id AND IsPrimary=1", con);

            check.Parameters.Add("@id", SqlDbType.Int)
                .Value = Convert.ToInt32(hfProductID.Value);

            bool primaryExists = (int)check.ExecuteScalar() > 0;
            bool firstImage = !primaryExists;

            foreach (HttpPostedFile file in fuImages.PostedFiles)
            {
                if (file.ContentLength == 0)
                    continue;

                string ext = Path.GetExtension(file.FileName).ToLower();

                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                    continue;

                string fname = Guid.NewGuid() + ext;

                file.SaveAs(Path.Combine(folder, fname));

                SqlCommand img = new SqlCommand(@"
                    INSERT INTO ProductImages
                    (ProductID, ImageURL, IsPrimary)
                    VALUES (@pid, @url, @primary)", con);

                img.Parameters.Add("@pid", SqlDbType.Int)
                    .Value = Convert.ToInt32(hfProductID.Value);

                img.Parameters.Add("@url", SqlDbType.VarChar)
                    .Value = "/admin/uploads/products/" + fname;

                img.Parameters.Add("@primary", SqlDbType.Bit)
                    .Value = firstImage;

                img.ExecuteNonQuery();

                firstImage = false;
            }

            Response.Redirect("manageproducts.aspx");
        }
    }

    //------------------------------------------------

    private void LoadCategories()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT CategoryName FROM Categories WHERE IsActive=1",
                con);

            ddlCategory.DataSource = cmd.ExecuteReader();
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryName";
            ddlCategory.DataBind();
        }
    }

    //------------------------------------------------

    private void Alert(string msg)
    {
        msg = msg.Replace("'", "\\'");

        ClientScript.RegisterStartupScript(
            this.GetType(),
            "alert",
            "alert('" + msg + "');",
            true);
    }
}
