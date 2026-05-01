using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

public partial class sellershop : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        // ✅ Seller login check
        if (Session["SellerID"] == null)
            Response.Redirect("SellersLogin.aspx");

        if (!IsPostBack)
        {
            LoadSellerShopName();
            CheckShopExists(); // 🔥 Prevent multiple shops
        }
    }

    //--------------------------------------------------

    private void LoadSellerShopName()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT ShopName FROM Sellers WHERE UserID=@uid", con);

            cmd.Parameters.AddWithValue("@uid", Session["SellerID"]);

            object result = cmd.ExecuteScalar();

            if (result != null)
            {
                txtShopName.Text = result.ToString();
                txtShopName.ReadOnly = true; // prevent editing
            }
        }
    }

    //--------------------------------------------------

    private void CheckShopExists()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT COUNT(*) 
                FROM Shops S
                INNER JOIN Sellers Sel ON S.SellerID = Sel.SellerID
                WHERE Sel.UserID=@uid", con);

            cmd.Parameters.AddWithValue("@uid", Session["SellerID"]);

            int exists = (int)cmd.ExecuteScalar();

            if (exists > 0)
            {
                Response.Write("<script>alert('Shop already created!');window.location='SellerDashboard.aspx';</script>");
            }
        }
    }

    //--------------------------------------------------

    protected void btnSave_Click(object sender, EventArgs e)
    {
        string logoPath = "";

        //---------------------------------------------
        // ✅ FILE UPLOAD WITH VALIDATION
        //---------------------------------------------

        if (fuLogo.HasFile)
        {
            string ext = Path.GetExtension(fuLogo.FileName).ToLower();

            // 🔥 Allow only images
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            {
                Response.Write("<script>alert('Only JPG, JPEG, PNG allowed');</script>");
                return;
            }

            // 🔥 Limit size (2MB)
            if (fuLogo.PostedFile.ContentLength > 2097152)
            {
                Response.Write("<script>alert('File must be under 2MB');</script>");
                return;
            }

            string folderPath = Server.MapPath("/admin/uploads/ShopLogos/");

            // ✅ Auto create folder
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = Guid.NewGuid() + ext;

            string fullPath = Path.Combine(folderPath, fileName);

            fuLogo.SaveAs(fullPath);

            logoPath = "/admin/uploads/ShopLogos/" + fileName;
        }

        //---------------------------------------------

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //-----------------------------------------
            // ✅ GET SellerID SAFELY
            //-----------------------------------------

            SqlCommand getSeller = new SqlCommand(
                "SELECT SellerID FROM Sellers WHERE UserID=@uid", con);

            getSeller.Parameters.AddWithValue("@uid", Session["SellerID"]);

            object sellerObj = getSeller.ExecuteScalar();

            if (sellerObj == null)
            {
                Response.Write("<script>alert('Seller not found');</script>");
                return;
            }

            int sellerID = Convert.ToInt32(sellerObj);

            //-----------------------------------------
            // ✅ INSERT SHOP
            //-----------------------------------------

            SqlCommand cmd = new SqlCommand(@"

                INSERT INTO Shops
                (SellerID, ShopName, ShopLogo, Description,
                 Address, City, State, Pincode)

                VALUES
                (@SellerID, @ShopName, @Logo, @Desc,
                 @Address, @City, @State, @Pincode)

            ", con);

            cmd.Parameters.AddWithValue("@SellerID", sellerID);
            cmd.Parameters.AddWithValue("@ShopName", txtShopName.Text.Trim());
            cmd.Parameters.AddWithValue("@Logo", logoPath);
            cmd.Parameters.AddWithValue("@Desc", txtDescription.Text.Trim());
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim());
            cmd.Parameters.AddWithValue("@State", txtState.Text.Trim());
            cmd.Parameters.AddWithValue("@Pincode", txtPincode.Text.Trim());

            cmd.ExecuteNonQuery();

            Response.Write("<script>alert('Shop Created Successfully!');window.location='SellerDashboard.aspx';</script>");
        }
    }
}
