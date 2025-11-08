<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="MessManagement.Admin" %>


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
        .navbar {
            width: 100%;
        }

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
    </style>
    
    <script>
        // JavaScript to hide the error message after a few seconds
        setTimeout(() => {
            const errorMsg = document.getElementById('<%= error_msg.ClientID %>');
        if (errorMsg) {
            errorMsg.style.display = 'none'; // Hide the error message
            }
        }, 3000); // Adjust the time in milliseconds (3000 = 3 seconds)

    </script>


</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!-- Nav Bar ------------------------>
            <nav class="navbar navbar-expand-lg navbar-dark bg-dark w-100">
            <div class="container-fluid">
                <span class="navbar-text fs-4 text-light">Mess Management System</span>                     
                <div class="d-flex">
                    <asp:Button ID="audit" runat="server" CssClass="btn btn-secondary me-2" Text="Audit" OnClick="btn_audit" />
                    <asp:Button ID="logout" runat="server" CssClass="btn btn-primary" Text="Logout" OnClick="btn_logout" />
                </div>       
            </div>
            </nav>

            <div class="container-fluid">
            <div class="row">
                <!-- Left Menu ----------------------->
                <div class="col-md-2 sidebar">
                    <h4 class="text-center mb-4">Menu</h4>
                    <asp:Button ID="btnAddData" runat="server" CssClass="btn btn-primary" Text="Add Students" OnClick="btn_add_data" />                   
                    <asp:Button ID="btnShowData" runat="server" CssClass="btn btn-primary" Text="Students Details" OnClick="btn_show_data" />
                    <asp:Button ID="btnPaymentDetails" runat="server" CssClass="btn btn-primary" Text="Payment Details" OnClick="btn_payment_details" />
                </div>
                <!-- Right Menu --------------------------->
                <div class="col-md-9 content">
                    <h3 class="text-center">Admin Dashboard</h3>
                    <div id="mainContent" runat="server">
                        <div><asp:Label ID="error_msg" runat="server" ForeColor="Red"></asp:Label></div>
                       <!-- Bill Table --------------------->
                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered" 
                            OnRowCommand="GridView1_RowCommand" OnRowEditing="GridView1_RowEditing" OnRowCancelingEdit="GridView1_RowCancelingEdit"
                            OnRowUpdating="GridView1_RowUpdating" DataKeyNames="stud_id">
                            <Columns>
                                <asp:BoundField DataField="stud_id" HeaderText="Student ID" ReadOnly="true" />
                                <asp:BoundField DataField="stud_name" HeaderText="Student Name" />
                                <asp:BoundField DataField="stud_contact" HeaderText="Contact No." />
                                <asp:BoundField DataField="stud_email" HeaderText="Student Email" />
                                <asp:BoundField DataField="stud_clg_name" HeaderText="College Name" />
                                <asp:BoundField DataField="stud_hostel_name" HeaderText="Hostel Name" />
                                <asp:CommandField ShowEditButton="true" EditText="Edit" UpdateText="Update" CancelText="Cancel" />                                
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CssClass="text-danger" 
                                            CommandName="DeleteRecord" CommandArgument='<%# Eval("stud_id") %>' 
                                            OnClientClick="return confirm('Are you sure you want to delete this record?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <!-- Payment Table -->
                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="true" CssClass="table table-bordered" Visible="false" />
                        <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="true" CssClass="table table-bordered" Visible="false" />
                              
                        <!-------------------------------------->
                         
                    </div>
                </div>
                <!------------------------ Right Menu End ----->
            </div>
            </div>
    
        </div>
    </form>
</body>
</html>
