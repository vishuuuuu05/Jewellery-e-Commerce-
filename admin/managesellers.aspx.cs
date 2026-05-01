using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_Default : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadSellers();
    }

    private void LoadSellers()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            SqlDataAdapter da = new SqlDataAdapter(@"

            SELECT U.UserID, U.FullName, U.Email, U.Phone,
                   S.ShopName, S.IsApproved
            FROM Users U
            INNER JOIN Sellers S ON U.UserID = S.UserID
            WHERE U.Role='Seller'
            ORDER BY S.IsApproved ASC

            ", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            gvSellers.DataSource = dt;
            gvSellers.DataBind();
        }
    }

    protected void gvSellers_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
    {
        int userID = Convert.ToInt32(e.CommandArgument);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            if (e.CommandName == "ApproveSeller")
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Sellers SET IsApproved=1, IsRejected=0 WHERE UserID=@id", con);

                cmd.Parameters.AddWithValue("@id", userID);
                cmd.ExecuteNonQuery();
            }

            else if (e.CommandName == "RejectSeller")
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Sellers SET IsApproved=0, IsRejected=1 WHERE UserID=@id", con);

                cmd.Parameters.AddWithValue("@id", userID);
                cmd.ExecuteNonQuery();
            }

         
        }

        LoadSellers();
    }
}