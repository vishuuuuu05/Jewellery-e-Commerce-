using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;

public partial class shopsettings : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadShopDetails();
        }
    }

    private void LoadShopDetails()
    {
        int sellerId = Convert.ToInt32(Session["SellerID"]);

        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlCommand cmd = new SqlCommand(@"
SELECT *
FROM Shops
WHERE SellerID=@sid", con);

            cmd.Parameters.AddWithValue("@sid", sellerId);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtShopName.Text = dr["ShopName"].ToString();
                txtDescription.Text = dr["Description"].ToString();
                txtAddress.Text = dr["Address"].ToString();
                txtCity.Text = dr["City"].ToString();
                txtState.Text = dr["State"].ToString();
                txtPincode.Text = dr["Pincode"].ToString();
                chkIsActive.Checked = Convert.ToBoolean(dr["IsActive"]);

                if (!string.IsNullOrEmpty(dr["ShopLogo"].ToString()))
                {
                    imgLogo.ImageUrl = dr["ShopLogo"].ToString();
                }
            }
        }
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        int sellerId = Convert.ToInt32(Session["SellerID"]);
        string logoPath = "";

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            // Get existing logo if no new upload
            SqlCommand getLogo = new SqlCommand(
                "SELECT ShopLogo FROM Shops WHERE SellerID=@sid", con);

            getLogo.Parameters.AddWithValue("@sid", sellerId);
            object existingLogo = getLogo.ExecuteScalar();

            logoPath = existingLogo != null ? existingLogo.ToString() : "";

            // Upload new logo if selected
            if (fuLogo.HasFile)
            {
                string folder = "~/uploads/shops/";
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fuLogo.FileName);
                string fullPath = Server.MapPath(folder + fileName);

                if (!Directory.Exists(Server.MapPath(folder)))
                {
                    Directory.CreateDirectory(Server.MapPath(folder));
                }

                fuLogo.SaveAs(fullPath);
                logoPath = folder + fileName;
            }

            SqlCommand cmd = new SqlCommand(@"
UPDATE Shops
SET ShopName=@name,
    Description=@desc,
    ShopLogo=@logo,
    Address=@address,
    City=@city,
    State=@state,
    Pincode=@pin,
    IsActive=@active
WHERE SellerID=@sid", con);

            cmd.Parameters.AddWithValue("@name", txtShopName.Text.Trim());
            cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
            cmd.Parameters.AddWithValue("@logo", logoPath);
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("@city", txtCity.Text.Trim());
            cmd.Parameters.AddWithValue("@state", txtState.Text.Trim());
            cmd.Parameters.AddWithValue("@pin", txtPincode.Text.Trim());
            cmd.Parameters.AddWithValue("@active", chkIsActive.Checked);
            cmd.Parameters.AddWithValue("@sid", sellerId);

            cmd.ExecuteNonQuery();

            lblMessage.Text = "Shop updated successfully!";
        }

        LoadShopDetails();
    }
}