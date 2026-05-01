using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class managecontactmessages : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadMessages();
    }

    private void LoadMessages()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
            SELECT *
            FROM ContactMessages
            ORDER BY CreatedDate DESC";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptMessages.DataSource = dt;
            rptMessages.DataBind();
        }
    }

    //-----------------------------------
    // ACTIONS
    //-----------------------------------

    protected void rptMessages_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
    {
        int id = Convert.ToInt32(e.CommandArgument);

        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------
            // MARK READ
            //--------------------------------

            if (e.CommandName == "read")
            {
                SqlCommand cmd = new SqlCommand(
                "UPDATE ContactMessages SET IsRead=1 WHERE ContactID=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            //--------------------------------
            // DELETE
            //--------------------------------

            if (e.CommandName == "delete")
            {
                SqlCommand cmd = new SqlCommand(
                "DELETE FROM ContactMessages WHERE ContactID=@id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        LoadMessages();
    }

}