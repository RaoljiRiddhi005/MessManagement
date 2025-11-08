<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Manager.aspx.cs" Inherits="MessManagement.Manager" %>

<!DOCTYPE html>

<html lang="en">
<head runat="server">
    <meta name="viewport" content="width=device-width" initial-scale="1" shrink-to-fit="no" />
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>
    <title>MessManagement</title>
    <link rel="icon" type="image/x-icon" href="images/img1.jpeg"/>
    <style>
    /* Custom styling for sidebar */

    .sidebar {
        height: 100vh; /* Full-height sidebar */
        background-color: #f8f9fa; /* Light gray background */
        padding-top: 20px;
    }

    .sidebar .btn {
        width: 100%; /* Full-width buttons */
        margin-bottom: 10px;
    }

    .content {
        padding: 20px;
    }

    .center-message {
        text-align: center;
        margin-top: 20px; /* Optional: Adds some spacing */
    }
</style>
    <script>
    // JavaScript to hide the error message after a few seconds
    setTimeout(() => {
        const errorMsg = document.getElementById('<%= error_msg.ClientID %>');
    if (errorMsg) {
        errorMsg.style.display = 'none'; // Hide the error message
        }
    }, 3000); // Adjust the time in milliseconds (3000 = 3 seconds)

        setTimeout(() => {
            const successMsg = document.getElementById('<%= success_msg.ClientID %>');
        if (successMsg) {
            successMsg.style.display = 'none'; // Hide the success message
        }
    }, 2000);
    </script>

    
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <nav class="navbar navbar-dark bg-dark">
                <div class="container-fluid">  
                    <div class="justify-content-between">
                        <h3 style="color: white;">Mess Management System</h3>
                    </div>
                    <div class="justify-content-end">
                        <asp:Button ID="logout" runat="server" CssClass="btn btn-primary" Text="Logout" OnClick="btn_logout" />
                    </div>                    
                </div>
            </nav>

            <div class="container-fluid">
                <div class="row">
                    <!-- Sidebar on the left -->
                     <div class="col-md-2 sidebar">
                         <h4 class="text-center mb-4">Menu</h4>
                         <asp:Button ID="btn_attend" runat="server" CssClass="btn btn-primary" Text="Attendance" OnClick="btn_take_attend" />
                         <asp:Button ID="btn_mess_cut" runat="server" CssClass="btn btn-primary" Text="Mess Cut" OnClick="btn_mess_cut_Click" />
                         <asp:Button ID="btn_bills" runat="server" CssClass="btn btn-primary" Text="Bill" OnClick="btn_bills_Click" />
                         <asp:Button ID="btn_payment" runat="server" CssClass="btn btn-primary" Text="Payment" OnClick="btn_payment_Click" />
                     </div>
                    <!-- Sidebar on the right -->
                    <div class="col-md-9 content">
                        <h3 class="text-center">Manager Dashboard</h3>
                        <div id="Div1" runat="server">

                        <div class="center-message"><asp:Label ID="error_msg" runat="server" ForeColor="Red"></asp:Label></div>
                        <div class="center-message"><asp:Label ID="success_msg" runat="server" ForeColor="Green"></asp:Label></div>

<!---------------------------------------------------------- FOR Attendance BUTTON ---------------------------------------------------------->
    <asp:Panel ID="panel_attendance" runat="server" Visible="false">
    <h4>Select Date:</h4>
    <asp:TextBox type="date" ID="txt_date" runat="server" CssClass="form-control" AutoPostBack="True" OnTextChanged="txt_date_TextChanged" Width="25%"></asp:TextBox>

    <asp:GridView ID="gv_attendance" runat="server" CssClass="table mt-4" AutoGenerateColumns="False" OnRowDataBound="gv_attendance_RowDataBound" OnRowCommand="gv_attendance_RowCommand" DataKeyNames="stud_id">
        <Columns>
            <asp:BoundField DataField="stud_id" HeaderText="Student ID" />
            <asp:BoundField DataField="stud_name" HeaderText="Student Name" />
            <asp:TemplateField HeaderText="Action">
                <ItemTemplate>
                    <asp:Button ID="btnAbsent" runat="server" Text="Absent" 
                        CommandName="MarkAbsent" CommandArgument="<%# Container.DataItemIndex %>" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>        
    </asp:GridView>
    <asp:Button ID="btn_mark_present" runat="server" CssClass="btn btn-success mt-2" Text="Present Others" OnClick="btn_mark_present_Click" />
    </asp:Panel>


<!---------------------------------------------------------- FOR Mess Cut BUTTON ---------------------------------------------------------->
<asp:Panel ID="panel_mess_cut" runat="server" Visible="false">
    <div class="container mt-4">
        <h3>Apply for Mess Cut</h3>
            
        <%--<div class="center-message"><asp:Label ID="error_msg" runat="server" ForeColor="Red"></asp:Label></div>
        <div class="center-message"><asp:Label ID="success_msg" runat="server" ForeColor="Green"></asp:Label></div>--%>
        <%--<div id="msg"></div> <!-- Message container for success/error messages -->--%>
        
            <!-- Student ID -->
            <div class="form-group">
                <label for="mc_stud_id">Student ID</label>
                <asp:TextBox ID="mc_stud_id" runat="server" CssClass="form-control" OnTextChanged="mc_stud_id_TextChanged" AutoPostBack="true"></asp:TextBox>
            </div>

            <!-- Student Name -->
            <div class="form-group">
                <label for="mc_stud_name">Student Name</label>
                <asp:TextBox ID="mc_stud_name" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
            </div>

            <!-- Start Date -->
            <div class="form-group">
                <label for="mc_start_date">Start Date</label>
                <asp:TextBox ID="mc_start_date" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>

            <!-- End Date -->
            <div class="form-group">
                <label for="mc_end_date">End Date</label>
                <asp:TextBox ID="mc_end_date" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>

            <!-- Submit Button -->
            <div class="form-group mt-3">
                <asp:Button ID="btn_submit_mess_cut" runat="server" CssClass="btn btn-primary" Text="Apply" OnClick="btn_submit_mess_cut_Click" />
            </div>

    </div>
</asp:Panel>


<!---------------------------------------------------------- FOR Bill BUTTON ---------------------------------------------------------->
 <asp:Panel ID="panel_bills" runat="server" Visible="false">
    <h4>Select Month and Year:</h4>
    <div class="row">
        <div class="col-md-6">
            <!-- Dropdown for Months -->
            <asp:DropDownList ID="ddl_months" runat="server" CssClass="form-control">
                <asp:ListItem Text="January" Value="01"></asp:ListItem>
                <asp:ListItem Text="February" Value="02"></asp:ListItem>
                <asp:ListItem Text="March" Value="03"></asp:ListItem>
                <asp:ListItem Text="April" Value="04"></asp:ListItem>
                <asp:ListItem Text="May" Value="05"></asp:ListItem>
                <asp:ListItem Text="June" Value="06"></asp:ListItem>
                <asp:ListItem Text="July" Value="07"></asp:ListItem>
                <asp:ListItem Text="August" Value="08"></asp:ListItem>
                <asp:ListItem Text="September" Value="09"></asp:ListItem>
                <asp:ListItem Text="October" Value="10"></asp:ListItem>
                <asp:ListItem Text="November" Value="11"></asp:ListItem>
                <asp:ListItem Text="December" Value="12"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-6">
            <!-- Dropdown for Years -->
            <asp:DropDownList ID="ddl_bill_year" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
    </div>
    <asp:Button ID="btn_generate" runat="server" CssClass="btn btn-success mt-2" Text="Generate Bills" OnClick="btn_generate_Click" />
    <asp:GridView ID="gv_bills" runat="server" CssClass="table mt-4"></asp:GridView>
</asp:Panel>


<!--------------------------------------------------------- FOR Payment BUTTON --------------------------------------------------------->
<asp:Panel ID="panel_payment" runat="server" Visible="false">
    <h4>Payment Form</h4>

    <div class="mb-2">
        <label for="payment_id">Payment ID:</label>
        <asp:TextBox ID="payment_id" runat="server" CssClass="form-control" ReadOnly="true" ></asp:TextBox>
    </div>
    
    <div class="mb-2">
        <label for="stud_id">Student ID:</label>
        <asp:TextBox ID="stud_id" runat="server" CssClass="form-control" AutoPostBack="true" OnTextChanged="stud_id_TextChanged"></asp:TextBox>
    </div>
    
    <div class="mb-2">
        <label for="stud_name">Student Name:</label>
        <asp:TextBox ID="stud_name" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    
     <div class="row">
     <div class="col-md-6">
     <label for="ddl_pay_month">Payment Month:</label>
     <asp:DropDownList ID="ddl_pay_month" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_pay_month_SelectedIndexChanged">
         <asp:ListItem Text="January" Value="01"></asp:ListItem>
         <asp:ListItem Text="February" Value="02"></asp:ListItem>
         <asp:ListItem Text="March" Value="03"></asp:ListItem>
         <asp:ListItem Text="April" Value="04"></asp:ListItem>
         <asp:ListItem Text="May" Value="05"></asp:ListItem>
         <asp:ListItem Text="June" Value="06"></asp:ListItem>
         <asp:ListItem Text="July" Value="07"></asp:ListItem>
         <asp:ListItem Text="August" Value="08"></asp:ListItem>
         <asp:ListItem Text="September" Value="09"></asp:ListItem>
         <asp:ListItem Text="October" Value="10"></asp:ListItem>
         <asp:ListItem Text="November" Value="11"></asp:ListItem>
         <asp:ListItem Text="December" Value="12"></asp:ListItem>
     </asp:DropDownList>
     </div>
     <div class="col-md-6">
         <label for="ddl_pay_month">Payment Year:</label>
     <asp:DropDownList ID="ddl_pay_year" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddl_pay_month_SelectedIndexChanged"></asp:DropDownList>
     </div>
     </div>

    <div class="mb-2">
        <label for="txt_pay_amount">Payment Amount:</label>
        <asp:TextBox ID="txt_pay_amount" runat="server" CssClass="form-control"></asp:TextBox>
    </div>
    
    <div class="mb-2">
        <label for="ddl_pay_method">Payment Method:</label>
        <asp:DropDownList ID="ddl_pay_method" runat="server" CssClass="form-control">
            <asp:ListItem Text="Cash" Value="Cash"></asp:ListItem>
            <asp:ListItem Text="Online" Value="Online"></asp:ListItem>
        </asp:DropDownList>
    </div>
    
    <div class="mb-2">
        <label for="txt_pay_date">Payment Date:</label>
        <asp:TextBox type="date" ID="txt_pay_date" runat="server" CssClass="form-control" Placeholder="Enter Payment Date"></asp:TextBox>
    </div>  
    <div class="d-flex">
        <asp:Button ID="btn_paid" runat="server" CssClass="btn btn-success mt-2" Text="Paid" OnClick="btn_paid_Click" style="width: 20%;" />
    </div>

</asp:Panel>
<!-------------------------------------------------------------------------------------------------------------------------------------->
                        </div>
                    </div>

                </div>
            </div>
                                   
        </div>
    </form>
</body>
</html>
