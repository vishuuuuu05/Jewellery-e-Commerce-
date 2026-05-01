using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;

public partial class addproducts : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    //--------------------------------------------

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["SellerID"] == null)
            Response.Redirect("SellersLogin.aspx");

        if (!IsPostBack)
            LoadCategories();
    }

    //--------------------------------------------

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (txtName.Text.Trim() == "")
        {
            Alert("Enter product name");
            return;
        }

        if (ddlCategory.SelectedIndex == 0)
        {
            Alert("Select category");
            return;
        }

        decimal weight, making, price, oldPrice;
        int stock;

        if (!decimal.TryParse(txtWeight.Text.Trim(), out weight))
        {
            Alert("Enter valid weight");
            return;
        }

        if (!decimal.TryParse(txtMaking.Text.Trim(), out making))
        {
            Alert("Enter valid making charges");
            return;
        }

        if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
        {
            Alert("Enter valid price");
            return;
        }

        // 🔥 Old Price Validation
        if (!decimal.TryParse(txtOldPrice.Text.Trim(), out oldPrice))
        {
            Alert("Enter valid old price");
            return;
        }

        if (oldPrice < price)
        {
            Alert("Old price must be greater than or equal to price");
            return;
        }

        if (!int.TryParse(txtStock.Text.Trim(), out stock))
        {
            Alert("Enter valid stock");
            return;
        }

        if (!fuMain.HasFile)
        {
            Alert("Main image required");
            return;
        }

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------------------
            // GET SHOP ID
            //--------------------------------------------

            SqlCommand shopCmd = new SqlCommand(@"
                SELECT ShopID 
                FROM Shops S
                INNER JOIN Sellers Sel ON S.SellerID = Sel.SellerID
                WHERE Sel.UserID=@uid", con);

            shopCmd.Parameters.Add("@uid", SqlDbType.Int)
                   .Value = Convert.ToInt32(Session["SellerID"]);

            object shopObj = shopCmd.ExecuteScalar();

            if (shopObj == null)
            {
                Alert("Create shop first!");
                return;
            }

            int shopID = Convert.ToInt32(shopObj);

            //--------------------------------------------
            // INSERT PRODUCT
            //--------------------------------------------

            SqlCommand cmd = new SqlCommand(@"
            INSERT INTO Products
            (ShopID, ProductName, Category, Gender,
             Purity, Weight, MakingCharges, StoneType,
             Size, Price, OldPrice, Stock, Description)

            OUTPUT INSERTED.ProductID

            VALUES
            (@ShopID, @Name, @Cat, @Gender,
             @Purity, @Weight, @Making,
             @Stone, @Size, @Price, @OldPrice, @Stock, @Desc)
            ", con);

            cmd.Parameters.Add("@ShopID", SqlDbType.Int).Value = shopID;

            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 200)
                .Value = txtName.Text.Trim();

            cmd.Parameters.Add("@Cat", SqlDbType.VarChar, 100)
                .Value = ddlCategory.SelectedItem.Text;

            cmd.Parameters.Add("@Gender", SqlDbType.VarChar, 20)
                .Value = ddlGender.SelectedValue;

            cmd.Parameters.Add("@Purity", SqlDbType.VarChar, 20)
                .Value = txtPurity.Text.Trim();

            cmd.Parameters.Add("@Weight", SqlDbType.Decimal).Value = weight;
            cmd.Parameters["@Weight"].Precision = 10;
            cmd.Parameters["@Weight"].Scale = 2;

            cmd.Parameters.Add("@Making", SqlDbType.Decimal).Value = making;
            cmd.Parameters["@Making"].Precision = 10;
            cmd.Parameters["@Making"].Scale = 2;

            cmd.Parameters.Add("@Stone", SqlDbType.VarChar, 100)
                .Value = txtStone.Text.Trim();

            cmd.Parameters.Add("@Size", SqlDbType.VarChar, 100)
                .Value = txtSize.Text.Trim();

            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
            cmd.Parameters["@Price"].Precision = 10;
            cmd.Parameters["@Price"].Scale = 2;

            cmd.Parameters.Add("@OldPrice", SqlDbType.Decimal).Value = oldPrice;
            cmd.Parameters["@OldPrice"].Precision = 10;
            cmd.Parameters["@OldPrice"].Scale = 2;

            cmd.Parameters.Add("@Stock", SqlDbType.Int).Value = stock;

            cmd.Parameters.Add("@Desc", SqlDbType.VarChar)
                .Value = txtDesc.Text.Trim();

            int productID = (int)cmd.ExecuteScalar();

            //--------------------------------------------
            // IMAGE UPLOAD
            //--------------------------------------------

            string folder = Server.MapPath("/admin/uploads/products/");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            SaveImage(con, fuMain.PostedFile, folder, productID, true);

            foreach (HttpPostedFile file in fuImages.PostedFiles)
            {
                SaveImage(con, file, folder, productID, false);
            }

            //--------------------------------------------
            // REDIRECT
            //--------------------------------------------

            Response.Redirect("addproducts.aspx?success=1");
        }
    }

    //--------------------------------------------
    // IMAGE METHOD
    //--------------------------------------------

    private void SaveImage(SqlConnection con,
                           HttpPostedFile file,
                           string folder,
                           int productID,
                           bool isPrimary)
    {
        if (file == null || file.ContentLength == 0)
            return;

        string ext = Path.GetExtension(file.FileName).ToLower();

        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            return;

        string fileName = Guid.NewGuid() + ext;
        string fullPath = Path.Combine(folder, fileName);

        file.SaveAs(fullPath);

        SqlCommand img = new SqlCommand(@"
            INSERT INTO ProductImages
            (ProductID, ImageURL, IsPrimary)
            VALUES (@pid, @url, @primary)", con);

        img.Parameters.Add("@pid", SqlDbType.Int).Value = productID;
        img.Parameters.Add("@url", SqlDbType.VarChar)
            .Value = "/admin/uploads/products/" + fileName;
        img.Parameters.Add("@primary", SqlDbType.Bit).Value = isPrimary;

        img.ExecuteNonQuery();
    }

    //--------------------------------------------

    private void LoadCategories()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT CategoryID, CategoryName
                FROM Categories
                WHERE ParentCategoryID IS NOT NULL
                AND IsActive = 1
                ORDER BY CategoryName", con);

            ddlCategory.DataSource = cmd.ExecuteReader();
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryName";
            ddlCategory.DataBind();

            ddlCategory.Items.Insert(0,
                new System.Web.UI.WebControls.ListItem("-- Select Category --", "0"));
        }
    }

    //--------------------------------------------

    private void Alert(string msg)
    {
        Response.Write("<script>alert('" + msg + "')</script>");
    }
}