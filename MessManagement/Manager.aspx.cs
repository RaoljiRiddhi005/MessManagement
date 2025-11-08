using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace MessManagement
{
    public partial class Manager : System.Web.UI.Page
    {
        private string connectionstring = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Clear error and success messages on initial page load
            error_msg.Text = "";
            success_msg.Text = "";

            if (!IsPostBack)
			{
				LoadNextPaymentID();
			}

            if (!IsPostBack)
            {
                PopulateYearDropdown(ddl_pay_year);
                PopulateYearDropdown(ddl_bill_year);

            }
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



        //-------------------------------- FOR Attendance BUTTON ------------------------------------------------------------------------------------------------------------
        protected void btn_take_attend(object sender, EventArgs e)
        {
            panel_attendance.Visible = true;
			panel_mess_cut.Visible = false;
			panel_bills.Visible = false;
            panel_payment.Visible = false;

            string selectedDate = txt_date.Text.Trim();

            if (string.IsNullOrEmpty(selectedDate))
            {
                btn_mark_present.Visible = false;
            }
            else
                btn_mark_present.Visible = true;

        }


        protected void txt_date_TextChanged(object sender, EventArgs e)
        {
            string selectedDate = txt_date.Text.Trim();

            if (string.IsNullOrEmpty(selectedDate))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Please select a date!');", true);
                return;
            }
            btn_mark_present.Visible = true; // Show the button when a valid date is selected
            // Load the attendance table
            LoadAttendanceTable(selectedDate);
        }


        private void LoadAttendanceTable(string selectedDate)
        {
            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                string query = @"
            SELECT 
                s.stud_id, s.stud_name, 
                ISNULL(a.attend_role, 'None') AS attend_role
            FROM 
                Student s
            LEFT JOIN 
                Attendance a ON s.stud_id = a.stud_id AND a.date = @SelectedDate";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SelectedDate", selectedDate);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gv_attendance.DataSource = dt;
                gv_attendance.DataBind();
            }
        }


        protected void gv_attendance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "MarkAbsent")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                string studentId = gv_attendance.DataKeys[rowIndex].Values["stud_id"].ToString();
                string selectedDate = txt_date.Text.Trim();

                using (SqlConnection conn = new SqlConnection(connectionstring))
                {
                    conn.Open();

                    // Update or insert attendance record with stud_name from Student table
                    string query = @"
                MERGE INTO Attendance AS Target
                USING (
                    SELECT 
                        s.stud_id, 
                        s.stud_name, 
                        @date AS date 
                    FROM Student s 
                    WHERE s.stud_id = @stud_id
                ) AS Source
                ON (Target.stud_id = Source.stud_id AND Target.date = Source.date)
                WHEN MATCHED THEN
                    UPDATE SET attend_role = 'Absent'
                WHEN NOT MATCHED THEN
                    INSERT (stud_id, stud_name, date, attend_role)
                    VALUES (Source.stud_id, Source.stud_name, Source.date, 'Absent');";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@stud_id", studentId);
                    cmd.Parameters.AddWithValue("@date", selectedDate);

                    cmd.ExecuteNonQuery();
                }

                // Reload attendance table
                LoadAttendanceTable(selectedDate);
            }
        }


        protected void btn_mark_present_Click(object sender, EventArgs e)
        {
            string selectedDate = txt_date.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                conn.Open();

                string query = @"
            INSERT INTO Attendance (stud_id, stud_name, date, attend_role)
            SELECT 
                s.stud_id, 
                s.stud_name, 
                @SelectedDate, 
                'Present'
            FROM 
                Student s
            WHERE NOT EXISTS (
                SELECT 1 FROM Attendance a 
                WHERE a.stud_id = s.stud_id AND a.date = @SelectedDate
            );";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SelectedDate", selectedDate);
                cmd.ExecuteNonQuery();
            }

            // Reload attendance table
            LoadAttendanceTable(selectedDate);
        }


        protected void gv_attendance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string attendRole = DataBinder.Eval(e.Row.DataItem, "attend_role").ToString();

                Button btnAbsent = (Button)e.Row.FindControl("btnAbsent");
                if (attendRole == "Absent")
                {
                    e.Row.CssClass = "table-danger"; // Red row
                    if (btnAbsent != null)
                    {
                        btnAbsent.Enabled = false; // Disable button
                    }
                }
                else if (attendRole == "Present")
                {
                    e.Row.CssClass = "table-success"; // Green row
                    if (btnAbsent != null)
                    {
                        btnAbsent.Enabled = false; // Disable button
                    }
                }
            }
        }





		//-------------------------------- FOR MessCut BUTTON ------------------------------------------------------------------------------------------------------------
		protected void btn_mess_cut_Click(object sender, EventArgs e)
		{
			panel_attendance.Visible = false;
			panel_mess_cut.Visible = true;
			panel_bills.Visible = false;
			panel_payment.Visible = false;
            error_msg.Text = "";
            success_msg.Text = "";
		}


		protected void mc_stud_id_TextChanged(object sender, EventArgs e)
		{
			string studentId = mc_stud_id.Text.Trim();

			if (!string.IsNullOrEmpty(studentId))
			{
				using (SqlConnection conn = new SqlConnection(connectionstring))
				{
					string query = "SELECT stud_name FROM Student WHERE stud_id = @stud_id";
					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@stud_id", studentId);
						conn.Open();
						object result = cmd.ExecuteScalar();
						mc_stud_name.Text = result != null ? result.ToString() : "Student not found";
					}
				}
			}
		}


        protected void btn_submit_mess_cut_Click(object sender, EventArgs e)
        {
            // Clear the error message
            error_msg.Text = "";
            success_msg.Text = "";

            string studentId = mc_stud_id.Text.Trim();
            string studentName = mc_stud_name.Text.Trim();
            DateTime startDate, endDate;

            // Validate input
            if (string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(studentName) ||
                !DateTime.TryParse(mc_start_date.Text.Trim(), out startDate) ||
                !DateTime.TryParse(mc_end_date.Text.Trim(), out endDate))
            {
                error_msg.Text = "Please fill all fields with valid data.";
                return;
                //ShowMessage("Please fill all fields with valid data.", "danger");
                //return;
            }

            if (startDate <= DateTime.Now || endDate <= DateTime.Now || startDate > endDate)
            {
                error_msg.Text = "Please select valid future dates for the leave period.";
                return;
                //ShowMessage("Please select valid future dates for the leave period.", "danger");
                //return;
            }

            int totalDays = (endDate - startDate).Days + 1;
            if (totalDays <= 7)
            {
                error_msg.Text = "Leave period must be greater than 7 days.";
                return;
                //ShowMessage("Leave period must be greater than 7 days.", "danger");
                //return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionstring))
                {
                    conn.Open();

                    // Check if any dates overlap for the given student ID
                    string checkQuery = @"
                SELECT COUNT(1) 
                FROM Attendance 
                WHERE stud_id = @stud_id AND date BETWEEN @start_date AND @end_date";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.Add("@stud_id", SqlDbType.VarChar).Value = studentId;
                        checkCmd.Parameters.Add("@start_date", SqlDbType.Date).Value = startDate;
                        checkCmd.Parameters.Add("@end_date", SqlDbType.Date).Value = endDate;

                        int overlapCount = (int)checkCmd.ExecuteScalar();
                        if (overlapCount > 0)
                        {
                            error_msg.Text = "Mess cut for one or more selected dates is already taken.";
                            return;
                            //ShowMessage("Mess cut for one or more selected dates is already taken.", "danger");
                            //return;
                        }
                    }

                    // Prepare insert query
                    string insertQuery = @"
                INSERT INTO Attendance (stud_id, stud_name, date, attend_role) 
                VALUES (@stud_id, @stud_name, @date, 'Absent')";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.Add("@stud_id", SqlDbType.VarChar).Value = studentId;
                        insertCmd.Parameters.Add("@stud_name", SqlDbType.VarChar).Value = studentName;
                        insertCmd.Parameters.Add("@date", SqlDbType.Date);

                        for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
                        {
                            insertCmd.Parameters["@date"].Value = date;
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
                
                success_msg.Text = "Mess cut applied successfully for the selected dates.";               
                //ShowMessage("Mess cut applied successfully for the selected dates.", "success");

                // Clear the form
                mc_stud_id.Text = "";
                mc_stud_name.Text = "";
                mc_start_date.Text = "";
                mc_end_date.Text = "";
                //error_msg.Text = "";
                //success_msg.Text = "";
            }
            catch (Exception ex)
            {
                error_msg.Text = "An error occurred while processing your request. Please try again.";
                return;
                //ShowMessage("An error occurred while processing your request. Please try again.", "danger");
                // Log the exception (ex.Message) for debugging purposes.
            }
        }




        //private void ShowMessage(string message, string type)
        //{
        //    ClientScript.RegisterStartupScript(this.GetType(), "msg",
        //        $"document.getElementById('msg').innerHTML = `<div class='alert alert-{type}'>{message}</div>`;", true);
        //}





        //-------------------------------- FOR Bill BUTTON ------------------------------------------------------------------------------------------------------------
        protected void btn_bills_Click(object sender, EventArgs e)
		{
			panel_attendance.Visible = false;
            panel_mess_cut.Visible = false;
			panel_bills.Visible = true;            
            panel_payment.Visible = false;
		}


        private void PopulateYearDropdown(DropDownList dropdown)
        {
            dropdown.Items.Clear();
            int currentYear = DateTime.Now.Year;

            for (int i = 0; i < 5; i++)
            {
                dropdown.Items.Add(new ListItem((currentYear - i).ToString(), (currentYear - i).ToString()));
            }

            dropdown.SelectedValue = currentYear.ToString(); // Default to the current year
        }


		protected void btn_generate_Click(object sender, EventArgs e)
		{
			string selectedMonth = ddl_months.SelectedItem.Text; // Get selected month (e.g., "January")
			string selectedYear = ddl_bill_year.SelectedValue;  // Get selected year (e.g., "2024")

			using (SqlConnection conn = new SqlConnection(connectionstring))
			{
				conn.Open();

				string query = @"
    WITH AttendanceData AS (
        SELECT 
            s.stud_id AS StudentID,
            s.stud_name AS StudentName,
            COUNT(a.stud_id) AS PresentDays,
            COUNT(a.stud_id) * 80 AS Price,
            @SelectedMonth + ' ' + @SelectedYear AS MonthYear
        FROM 
            Attendance a
        INNER JOIN 
            Student s ON a.stud_id = s.stud_id
        WHERE 
            FORMAT(a.date, 'MMMM') = @SelectedMonth AND 
            FORMAT(a.date, 'yyyy') = @SelectedYear AND
            a.attend_role = 'Present'
        GROUP BY 
            s.stud_id, s.stud_name
    )
    SELECT 
        ad.StudentID,
        ad.StudentName,
        ad.PresentDays,
        ad.Price,
        CASE 
            WHEN p.month = ad.MonthYear THEN 'Paid' 
            ELSE 'Unpaid' 
        END AS PaymentStatus
    FROM 
        AttendanceData ad
    LEFT JOIN 
        Payment p ON ad.StudentID = p.stud_id AND p.month = ad.MonthYear";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@SelectedMonth", selectedMonth);
					cmd.Parameters.AddWithValue("@SelectedYear", selectedYear);

					SqlDataAdapter da = new SqlDataAdapter(cmd);
					DataTable dt = new DataTable();
					da.Fill(dt);

					gv_bills.DataSource = dt; // Bind the result to the GridView
					gv_bills.DataBind();
				}
			}
		}





		//-------------------------------- FOR Payment BUTTON ------------------------------------------------------------------------------------------------------------
		protected void btn_payment_Click(object sender, EventArgs e)
		{
            panel_attendance.Visible = false;
            panel_mess_cut.Visible = false;
			panel_bills.Visible = false;
			panel_payment.Visible = true;
		}

        protected void btn_paid_Click(object sender, EventArgs e)
        {
            string paymentId = payment_id.Text.Trim();
            string studentId = stud_id.Text.Trim();
            string studentName = stud_name.Text.Trim();
            string payMethod = ddl_pay_method.SelectedValue;
            string payDate = txt_pay_date.Text.Trim();
            string payMonth = ddl_pay_month.SelectedValue;
            string payYear = ddl_pay_year.SelectedValue;

            // Check for empty fields to ensure data integrity
            if (string.IsNullOrEmpty(paymentId) || string.IsNullOrEmpty(studentId) || string.IsNullOrEmpty(studentName) ||
                string.IsNullOrEmpty(txt_pay_amount.Text.Trim()) || string.IsNullOrEmpty(payDate))
            {
                error_msg.Text = "All fields are required.";
                return;
                //// Display error message if required fields are empty
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('All fields are required!');", true);
                //return;
            }

            // Parse payAmount as decimal
            if (!decimal.TryParse(txt_pay_amount.Text.Trim(), out decimal payAmount) || payAmount == 0.00m)
            {
                error_msg.Text = "Invalid payment amount.";
                return;
                //// Display error if pay amount is invalid
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invalid payment amount!');", true);
                //return;
            }

            // Convert month number to month name (e.g., 1 -> January, 2 -> February)
            string monthName = DateTime.ParseExact(payMonth, "MM", null).ToString("MMMM");

            // Combine month name and year to store in the "month" field (e.g., "January 2024")
            string monthYear = monthName + " " + payYear;

			// Ensure `stud_id` is integer
			if (!int.TryParse(studentId, out int parsedStudentId))
			{
                error_msg.Text = "Invalid Student ID.";
                return;
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Invalid Student ID!');", true);
				//return;
			}

			// Insert the payment record into the database
			using (SqlConnection conn = new SqlConnection(connectionstring))
			{
				try
				{
					conn.Open();

					// Check if payment already exists
					string checkQuery = "SELECT COUNT(*) FROM Payment WHERE stud_id = @studentId AND month = @monthYear";
					using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
					{
						checkCmd.Parameters.AddWithValue("@studentId", parsedStudentId); // Integer parameter
						checkCmd.Parameters.AddWithValue("@monthYear", monthYear); // Varchar parameter

						int count = Convert.ToInt32(checkCmd.ExecuteScalar());

						if (count > 0)
						{
                            error_msg.Text = "Payment for this Month is Already done.";
                            return;
       //                     // Record exists, show message and stop
       //                     ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Payment for this Month is Already done');", true);
							//return;
						}
						else
						{
							// Insert new payment record
							string insertQuery = @"
                        INSERT INTO Payment (payment_id, stud_id, stud_name, pay_amount, pay_method, pay_date, month)
                        VALUES (@paymentId, @studentId, @studentName, @payAmount, @payMethod, @payDate, @payMonth)";
							using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
							{
								insertCmd.Parameters.AddWithValue("@paymentId", paymentId);
								insertCmd.Parameters.AddWithValue("@studentId", parsedStudentId); // Integer parameter
								insertCmd.Parameters.AddWithValue("@studentName", studentName);
								insertCmd.Parameters.AddWithValue("@payAmount", payAmount); // Decimal parameter
								insertCmd.Parameters.AddWithValue("@payMethod", payMethod);
								insertCmd.Parameters.AddWithValue("@payDate", payDate);
								insertCmd.Parameters.AddWithValue("@payMonth", monthYear); // Varchar parameter

								int rowsAffected = insertCmd.ExecuteNonQuery();

								if (rowsAffected > 0)
								{
                                    success_msg.Text = "Payment recorded successfully.";                                    
                                    //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Payment recorded successfully!');", true);

									// Clear form fields
									payment_id.Text = "";
									stud_id.Text = "";
									stud_name.Text = "";
									txt_pay_amount.Text = "";
									txt_pay_date.Text = "";
									ddl_pay_method.SelectedIndex = 0;
									ddl_pay_month.SelectedIndex = 0;
									ddl_pay_year.SelectedIndex = 0;
                                    LoadNextPaymentID();
								}
								else
								{
                                    error_msg.Text = "Payment failed to record.";
                                    //ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Payment failed to record!');", true);
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
				}
			}

		}


		private void LoadNextPaymentID()
		{


			using (SqlConnection connection = new SqlConnection(connectionstring))
			{
				connection.Open();
				string query = "SELECT ISNULL(MAX(payment_id), 0) + 1 FROM Payment";
				SqlCommand command = new SqlCommand(query, connection);
				int nextID = Convert.ToInt32(command.ExecuteScalar());

				payment_id.Text = nextID.ToString();  // Display the next ID (optional)

			}
		}


		protected void stud_id_TextChanged(object sender, EventArgs e)
		{
			string studentId = stud_id.Text.Trim();

			if (!string.IsNullOrEmpty(studentId))
			{
				using (SqlConnection conn = new SqlConnection(connectionstring))
				{
					string query = "SELECT stud_name FROM Student WHERE stud_id = @stud_id";
					using (SqlCommand cmd = new SqlCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@stud_id", studentId);

						conn.Open();
						object result = cmd.ExecuteScalar();
						if (result != null)
						{
							stud_name.Text = result.ToString();
						}
						else
						{
							stud_name.Text = "Student not found";
						}
					}
				}
                AutoFillPaymentAmount();
            }
		}
        
        
        protected void ddl_pay_month_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto-fill payment amount when month is selected
            AutoFillPaymentAmount();
        }


        private void AutoFillPaymentAmount()
        {
            string studentId = stud_id.Text.Trim();
            string selectedMonth = ddl_pay_month.SelectedValue;
            string selectedYear = ddl_pay_year.SelectedValue;

            if (!string.IsNullOrEmpty(studentId) && !string.IsNullOrEmpty(selectedMonth) && !string.IsNullOrEmpty(selectedYear))
            {
                using (SqlConnection conn = new SqlConnection(connectionstring))
                {
                    try
                    {
                        conn.Open();

                        // Query to fetch attendance based on month and year
                        string query = @"
                        SELECT 
                        COUNT(a.stud_id) AS DaysPresent
                        FROM 
                        Attendance a
                        WHERE 
                        a.stud_id = @studentId AND 
                        FORMAT(a.date, 'MM') = @selectedMonth AND 
                        FORMAT(a.date, 'yyyy') = @selectedYear AND 
                        a.attend_role = 'Present'";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@studentId", studentId);
                            cmd.Parameters.AddWithValue("@selectedMonth", selectedMonth);
                            cmd.Parameters.AddWithValue("@selectedYear", selectedYear);

                            int daysPresent = 0;

                            // Execute the query and get the days present
                            object result = cmd.ExecuteScalar();
                            if (result != null)
                            {
                                daysPresent = Convert.ToInt32(result);
                            }

                            // Assuming the cost per day is 80
                            decimal paymentAmount = daysPresent * 80m;
                            txt_pay_amount.Text = paymentAmount.ToString("F2"); // Display amount with 2 decimal places
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error and show an alert
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('An error occurred: {ex.Message}');", true);
                    }
                }
            }
            else
            {
                // Clear the payment amount field if student ID or month/year is not selected
                txt_pay_amount.Text = "";
            }
        }




    }
}