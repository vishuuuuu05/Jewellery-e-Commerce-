using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

public partial class contact : System.Web.UI.Page
{
    string cs = ConfigurationManager.ConnectionStrings["MyCon"].ConnectionString;

    protected void btnSend_Click(object sender, EventArgs e)
    {
        lblMsg.Text = "";
        lblMsg.ForeColor = System.Drawing.Color.Red;

        // Trim all values
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim();
        string subject = txtSubject.Text.Trim();
        string message = txtMessage.Text.Trim();

        //--------------------------------
        // REQUIRED FIELD VALIDATION
        //--------------------------------
        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(subject) ||
            string.IsNullOrWhiteSpace(message))
        {
            lblMsg.Text = "All fields are required!";
            return;
        }

        //--------------------------------
        // NAME VALIDATION (Only letters + space)
        //--------------------------------
        if (!Regex.IsMatch(name, @"^[a-zA-Z\s]{2,50}$"))
        {
            lblMsg.Text = "Name should contain only letters (2-50 characters).";
            return;
        }

        //--------------------------------
        // EMAIL FORMAT VALIDATION
        //--------------------------------
        string emailPattern = @"^[a-zA-Z0-9._%+-]+@gmail\.com$";

        if (!Regex.IsMatch(email, emailPattern))
        {
            lblMsg.Text = "Enter valid Gmail address (example@gmail.com).";
            return;
        }

        //--------------------------------
        // SUBJECT LENGTH CHECK
        //--------------------------------
        if (subject.Length < 3)
        {
            lblMsg.Text = "Subject must be at least 3 characters.";
            return;
        }

        //--------------------------------
        // MESSAGE LENGTH CHECK
        //--------------------------------
        if (message.Length < 10)
        {
            lblMsg.Text = "Message must be at least 10 characters.";
            return;
        }

        //--------------------------------
        // INSERT INTO DATABASE
        //--------------------------------
        using (SqlConnection con = new SqlConnection(cs))
        {
            string query = @"
            INSERT INTO ContactMessages
            (Name,Email,Subject,Message)
            VALUES
            (@Name,@Email,@Subject,@Message)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Subject", subject);
            cmd.Parameters.AddWithValue("@Message", message);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        //--------------------------------
        // SUCCESS
        //--------------------------------
        lblMsg.ForeColor = System.Drawing.Color.Green;
        lblMsg.Text = "Message sent successfully!";

        txtName.Text = "";
        txtEmail.Text = "";
        txtSubject.Text = "";
        txtMessage.Text = "";
    }
}