using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MessManagement
{
    public partial class Admin : System.Web.UI.Page
    {
        private string connectionstring = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["id"] == null)
            {
                Response.Redirect("Login.aspx");
            }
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


        protected void btn_add_data(object sender, EventArgs e)
		{			
			Response.Redirect("AddStudents.aspx");
		}


        protected void btn_show_data(object sender, EventArgs e)
        {
            LoadStudentData(); // Load student data
            GridView1.Visible = true;  // Show student details
            GridView2.Visible = false; // Hide payment details
            GridView3.Visible = false;
        }
        // Method to load data into GridView-------------------------------------
        private void LoadStudentData()
        {
            string query = "SELECT * FROM Student"; // Adjust query based on your table structure
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
            }
        }


        protected void btn_payment_details(object sender, EventArgs e)
        {
            LoadPaymentData();
            GridView1.Visible = false; // Hide the student GridView
            GridView2.Visible = true;
            GridView3.Visible = false;
        }
        // Load payment data into GridView2
        private void LoadPaymentData()
        {
            string query = "SELECT * FROM Payment"; // Adjust query based on your Payment table structure
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView2.DataSource = dt;
                    GridView2.DataBind();
                }
            }
        }



        protected void btn_audit(object sender, EventArgs e)
        {
            LoadAuditData();
            GridView1.Visible = false; // Hide the student GridView
            GridView2.Visible = false;
            GridView3.Visible = true;
        }
        // Load payment data into GridView3
        private void LoadAuditData()
        {
            string query = "SELECT * FROM Audit"; // Adjust query based on your Payment table structure
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView3.DataSource = dt;
                    GridView3.DataBind();
                }
            }
        }



        //EDIT-----------------------------------------
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            LoadStudentData(); // Reload data to show edit controls
        }


        //CANCEL--------------------------------------------
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1; // Cancel edit mode
            LoadStudentData();
        }


        //UPDATE------------------------------------------
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
			// Clear the error message
			error_msg.Text = "";

			GridViewRow row = GridView1.Rows[e.RowIndex];
            string studentId = GridView1.DataKeys[e.RowIndex].Value.ToString();
            string studentName = ((TextBox)row.Cells[1].Controls[0]).Text; // Update column index based on your grid
            string studentContact = ((TextBox)row.Cells[2].Controls[0]).Text;
            string studentEmail = ((TextBox)row.Cells[3].Controls[0]).Text;
            string collegeName = ((TextBox)row.Cells[4].Controls[0]).Text;
            string hostelName = ((TextBox)row.Cells[5].Controls[0]).Text;


			if (string.IsNullOrWhiteSpace(studentName))
			{
				error_msg.Text = "Student Name is required.";
				return;
			}

			if (string.IsNullOrWhiteSpace(studentContact) || !Regex.IsMatch(studentContact, @"^\d{10}$"))
			{
				error_msg.Text = "Contact number is required and must be a valid 10-digit number.";
				return;
			}

			if (string.IsNullOrWhiteSpace(studentName))
			{
				error_msg.Text = "Email is required.";
				return;
			}

			// Convert email to lowercase
			string email = studentEmail.Trim().ToLower();

			// Validate email format
			if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
			{
				error_msg.Text = "Enter a valid email address.";
				return;
			}

			if (string.IsNullOrWhiteSpace(studentName))
			{
				error_msg.Text = "College Name is required.";
				return;
			}

			if (string.IsNullOrWhiteSpace(studentName))
			{
				error_msg.Text = "Hostel Name is required.";
				return;
			}

			using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();
                string query = "UPDATE Student SET stud_name = @stud_name, stud_contact = @stud_contact, stud_email = @stud_email, stud_clg_name = @stud_clg_name, stud_hostel_name = @stud_hostel_name WHERE stud_id = @stud_id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@stud_id", studentId);
                    cmd.Parameters.AddWithValue("@stud_name", studentName);
                    cmd.Parameters.AddWithValue("@stud_contact", studentContact);
                    cmd.Parameters.AddWithValue("@stud_email", studentEmail);
                    cmd.Parameters.AddWithValue("@stud_clg_name", collegeName);
                    cmd.Parameters.AddWithValue("@stud_hostel_name", hostelName);

                    cmd.ExecuteNonQuery();
                }
            }

            GridView1.EditIndex = -1; // Exit edit mode
            LoadStudentData(); // Refresh data
        }


        //DELETE---------------------------------------------
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRecord")
            {
                string studentId = e.CommandArgument.ToString();

                using (SqlConnection conn = new SqlConnection(connectionstring))
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM Student WHERE stud_id = @stud_id";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@stud_id", studentId);
                        try
                        {
                            cmd.ExecuteNonQuery();
                        }
                        catch (SqlException ex)
                        {
                            error_msg.Text = "Error: " + ex.Message; // Handle foreign key constraint errors
                            return;
                        }
                    }
                }
                LoadStudentData(); // Refresh GridView
            }
        }



        



    }
}