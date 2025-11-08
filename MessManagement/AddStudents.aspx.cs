using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MessManagement
{
	public partial class AddStudents : System.Web.UI.Page
	{
        private string connectionstring = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
		{
            // Clear error and success messages on initial page load
            error_msg.Text = "";
            success_msg.Text = "";

            if (Session["id"] == null)
			{
				Response.Redirect("Login.aspx");
			}
			LoadNextStudentID();
		}

        protected void btn_logout(object sender, EventArgs e)
        {
            if (Session["audit_id"] != null)
            {
                int audit_id = Convert.ToInt32(Session["audit_id"]);
                DateTime logout_time = DateTime.Now;

                // Update the logout time in the Audit table
                UpdateLogoutTime(audit_id, logout_time);
            }

            // Clear session and redirect to Home.aspx or Login.aspx
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Home.aspx");
        }

        private void UpdateLogoutTime(int audit_id, DateTime logout_time)
        {
            string qry = "UPDATE Audit SET logout_time = @logout_time WHERE audit_id = @audit_id";

            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand(qry, conn))
                {
                    cmd.Parameters.AddWithValue("@logout_time", logout_time);
                    cmd.Parameters.AddWithValue("@audit_id", audit_id);

                    conn.Open();
                    cmd.ExecuteNonQuery(); // Execute the update query
                }
            }
        }


        private void LoadNextStudentID()
		{


			using (SqlConnection connection = new SqlConnection(connectionstring))
			{
				connection.Open();
				string query = "SELECT ISNULL(MAX(stud_id), 0) + 1 FROM Student";
				SqlCommand command = new SqlCommand(query, connection);
				int nextID = Convert.ToInt32(command.ExecuteScalar());

				stud_id.Text = nextID.ToString();  // Display the next ID (optional)

			}
		}


		protected void btn_save(object sender, EventArgs e)
		{
			error_msg.Text = "";
			// Validate the inputs

			if (string.IsNullOrWhiteSpace(stud_name.Text))
			{
				error_msg.Text = "Student Name is required.";
				return;
			}

			if (string.IsNullOrWhiteSpace(stud_contact.Text) || !Regex.IsMatch(stud_contact.Text, @"^\d{10}$"))
			{
				error_msg.Text = "Contact number is required and must be a valid 10-digit number.";
				return;
			}

			if (string.IsNullOrWhiteSpace(stud_email.Text))
			{
				error_msg.Text = "Email is required.";
				return;
			}

			// Convert email to lowercase
			string email = stud_email.Text.Trim().ToLower();

			// Validate email format
			if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
			{
				error_msg.Text = "Enter a valid email address.";
				return;
			}

			if (string.IsNullOrWhiteSpace(stud_clg_name.Text))
			{
				error_msg.Text = "College Name is required.";
				return;
			}

			if (string.IsNullOrWhiteSpace(stud_hostel_name.Text))
			{
				error_msg.Text = "Hostel Name is required.";
				return;
			}


			// Define SQL query to insert data into Students table
			string query = "INSERT INTO Student (stud_id, stud_name, stud_contact, stud_email, stud_clg_name, stud_hostel_name) " +
						   "VALUES (@stud_id, @stud_name, @stud_contact, @stud_email, @stud_clg_name, @stud_hostel_name)";

			// Use try-catch to handle potential errors
			try
			{
				// Establish SQL connection
				using (SqlConnection connection = new SqlConnection(connectionstring))
				{
					// Open the connection
					connection.Open();

					// Create SQL command with parameters
					using (SqlCommand command = new SqlCommand(query, connection))
					{
						// Add parameters to the SQL command
						command.Parameters.AddWithValue("@stud_id", stud_id.Text.Trim());
						command.Parameters.AddWithValue("@stud_name", stud_name.Text.Trim());
						command.Parameters.AddWithValue("@stud_contact", stud_contact.Text.Trim());
						command.Parameters.AddWithValue("@stud_email", email);
						command.Parameters.AddWithValue("@stud_clg_name", stud_clg_name.Text.Trim());
						command.Parameters.AddWithValue("@stud_hostel_name", stud_hostel_name.Text.Trim());

						// Execute the command
						int rowsAffected = command.ExecuteNonQuery();

						// Check if the insertion was successful
						if (rowsAffected > 0)
						{
							error_msg.Text = "";
							success_msg.Text = "Student added successfully!";							
							
							stud_name.Text = "";
							stud_contact.Text = "";
							stud_email.Text = "";
							stud_clg_name.Text = "";
							stud_hostel_name.Text = "";
							LoadNextStudentID();
						}
						else
						{
							error_msg.Text = "Failed to add student.";
						}
					}
				}
			}
			catch (Exception ex)
			{
				// Display the error message
				error_msg.Text = "An error occurred: " + ex.Message;
			}
		}

		protected void btn_back(object sender, EventArgs e)
		{
			// Redirect to the previous page or another page
			Response.Redirect("Admin.aspx"); // Replace 'HomePage.aspx' with the actual page URL
		}



	}
}