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
    public partial class Login : System.Web.UI.Page
    {
        private int audit_id;
        private string connectionstring = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["audit_id"] = null;
            }
        }

        protected void btn_loginpage(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
        protected void btn_login(object sender, EventArgs e)
        {
            string email = txt_em.Text;
            DateTime login = DateTime.Now;

            

            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                try
                {
                    string qry = @"select user_email, user_pswd, user_role from [User] where user_email = @mail and user_pswd = @pass and user_role in ('Admin', 'Manager')";
                   
                    SqlDataAdapter sda = new SqlDataAdapter(qry, conn);
                    sda.SelectCommand.Parameters.AddWithValue("@mail", email);
                    sda.SelectCommand.Parameters.AddWithValue("@pass", txt_pswd.Text); // Assuming txt_pswd is the password textbox

                    DataTable dt = new DataTable();
                    conn.Open();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        string role = dt.Rows[0]["user_role"].ToString();
                        // Login successful, redirect to Admin.aspx
                        Session["id"] = email;
                        Session["role"] = role;

                        if (user_type.SelectedIndex == 0 && role == "Admin")
                        {
                            audit_id = InsertLoginRecord(email, login);
                            Session["audit_id"] = audit_id;
                            Session["id"] = email;
                            Response.Redirect("Admin.aspx");
                        }
                        else if(user_type.SelectedIndex == 1 && role == "Manager")
                        {
                            audit_id = InsertLoginRecord(email, login);
                            Session["audit_id"] = audit_id;
                            Session["id"] = email;
                            Response.Redirect("Manager.aspx");
                        }
                        else if (user_type.SelectedIndex == 0 && role == "Manager")
                        {
                            error_msg.Text = "Access Denied: Manager cannot access Admin Page.";                            
                        }
                        else if (user_type.SelectedIndex == 1 && role == "Admin")
                        {
                            error_msg.Text = "Access Denied: Admin cannot access Manager Page.";
                        }

                    }
                    else
                    {
                        error_msg.Text = "Invalid Username or Password.";
                    }
                }
                catch (Exception ex)
                {
                    error_msg.Text = "An error occurred: " + ex.Message;
                }
            }
        }

        private int InsertLoginRecord(string email, DateTime login)
        {
            string qry = "insert into Audit(email_id,login_time) OUTPUT inserted.audit_id values(@mail,@login)";

            using (SqlConnection conn = new SqlConnection(connectionstring))
            {
                using (SqlCommand cmd = new SqlCommand(qry, conn))
                {
                    cmd.Parameters.AddWithValue("@mail", email);
                    cmd.Parameters.AddWithValue("@login", login);

                    conn.Open();
                    int audit_id = (int)cmd.ExecuteScalar();
                    return audit_id;
                }
            }
        }
        protected void btn_back(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
    }
}
