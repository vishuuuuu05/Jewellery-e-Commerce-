using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addresses : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;



    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] == null)
        {
            Response.Redirect("login.aspx");
            return;
        }

        if (!IsPostBack)
            LoadAddresses();
    }


    private void LoadAddresses()
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            string q = @"SELECT * 
                     FROM UserAddresses
                     WHERE UserID=@uid
                     ORDER BY IsDefault DESC, AddressID DESC";

            SqlDataAdapter da = new SqlDataAdapter(q, con);
            da.SelectCommand.Parameters.AddWithValue("@uid", Session["UserID"]);

            DataTable dt = new DataTable();
            da.Fill(dt);

            rptAddress.DataSource = dt;
            rptAddress.DataBind();
        }
    }

    protected void btnNew_Click(object sender, EventArgs e)
    {
        pnlForm.Visible = true;
        hfAddressID.Value = "";
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //------------------------------------------------
            // DEFAULT RESET
            //------------------------------------------------

            if (chkDefault.Checked)
            {
                SqlCommand reset = new SqlCommand(
                "UPDATE UserAddresses SET IsDefault=0 WHERE UserID=@uid", con);

                reset.Parameters.AddWithValue("@uid", Session["UserID"]);
                reset.ExecuteNonQuery();
            }

            //------------------------------------------------
            // INSERT
            //------------------------------------------------

            if (string.IsNullOrEmpty(hfAddressID.Value))
            {
                SqlCommand cmd = new SqlCommand(@"

INSERT INTO UserAddresses
(UserID,FullName,Phone,AddressLine,City,State,Pincode,IsDefault)

VALUES
(@uid,@name,@phone,@addr,@city,@state,@pin,@def)

", con);

                cmd.Parameters.AddWithValue("@uid", Session["UserID"]);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text);
                cmd.Parameters.AddWithValue("@city", txtCity.Text);
                cmd.Parameters.AddWithValue("@state", txtState.Text);
                cmd.Parameters.AddWithValue("@pin", txtPincode.Text);
                cmd.Parameters.AddWithValue("@def", chkDefault.Checked);

                cmd.ExecuteNonQuery();
            }

            //------------------------------------------------
            // UPDATE
            //------------------------------------------------

            else
            {
                SqlCommand cmd = new SqlCommand(@"

UPDATE UserAddresses
SET FullName=@name,
Phone=@phone,
AddressLine=@addr,
City=@city,
State=@state,
Pincode=@pin,
IsDefault=@def

WHERE AddressID=@id
", con);

                cmd.Parameters.AddWithValue("@id", hfAddressID.Value);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text);
                cmd.Parameters.AddWithValue("@city", txtCity.Text);
                cmd.Parameters.AddWithValue("@state", txtState.Text);
                cmd.Parameters.AddWithValue("@pin", txtPincode.Text);
                cmd.Parameters.AddWithValue("@def", chkDefault.Checked);

                cmd.ExecuteNonQuery();
            }
        }

        pnlForm.Visible = false;
        LoadAddresses();
    }

    protected void rptAddress_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();

            //--------------------------------
            // DELETE
            //--------------------------------

            if (e.CommandName == "delete")
            {
                SqlCommand cmd = new SqlCommand(
                "DELETE FROM UserAddresses WHERE AddressID=@id", con);

                cmd.Parameters.AddWithValue("@id", e.CommandArgument);
                cmd.ExecuteNonQuery();
            }

            //--------------------------------
            // EDIT
            //--------------------------------

            if (e.CommandName == "edit")
            {
                SqlCommand cmd = new SqlCommand(
                "SELECT * FROM UserAddresses WHERE AddressID=@id", con);

                cmd.Parameters.AddWithValue("@id", e.CommandArgument);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    hfAddressID.Value = dr["AddressID"].ToString();
                    txtName.Text = dr["FullName"].ToString();
                    txtPhone.Text = dr["Phone"].ToString();
                    txtAddress.Text = dr["AddressLine"].ToString();
                    txtCity.Text = dr["City"].ToString();
                    txtState.Text = dr["State"].ToString();
                    txtPincode.Text = dr["Pincode"].ToString();
                    chkDefault.Checked = Convert.ToBoolean(dr["IsDefault"]);

                    pnlForm.Visible = true;
                }
            }
        }

        LoadAddresses();
    }


}