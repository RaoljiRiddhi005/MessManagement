<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddStudents.aspx.cs" Inherits="MessManagement.AddStudents" %>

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
        body {
            background-color: #f8f9fa; /* Light background for better contrast */
        }
        .account-container {
            min-height: 100vh;
        }
        .account-box {
            width: 100%;
            max-width: 500px;
            border-radius: 10px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }
        .form-label {
            font-weight: 600;
        }
        .account-container .btn {
            min-width: 120px;
        }
        error_msg {
            font-size: 0.9rem;
        }
        succes_msg {
            font-size: 0.9rem;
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
        <!-- Nav Bar ------------------------>
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark">
        <div class="container-fluid">
            <span class="navbar-text fs-4 text-light">Mess Management System</span>                     
            <div class="d-flex">
                <asp:Button ID="logout" runat="server" CssClass="btn btn-primary" Text="Logout" OnClick="btn_logout" />
            </div>       
        </div>
        </nav>
        .
        <div class="account-container d-flex justify-content-center align-items-center">            
            <div class="account-box p-4 bg-white">
                <h3 class="text-center mb-4">Add Student</h3>
                <!-- Error Message -->
                <div class="center-message"><asp:Label ID="error_msg" runat="server" ForeColor="Red"></asp:Label></div>
                <div class="center-message"><asp:Label ID="success_msg" runat="server" ForeColor="Green"></asp:Label></div>

                
                <!-- Student ID -->
                <div class="mb-3">
                    <label asp-for="Stud_Id" class="form-label">Student ID</label>
                    <asp:TextBox ID="stud_id" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                </div>

                <!-- Student Name -->
                <div class="mb-3">
                    <label asp-for="Stud_Name" class="form-label">Student Name</label>
                    <asp:TextBox ID="stud_name" runat="server" CssClass="form-control" placeholder="Enter student name"></asp:TextBox>
                </div>

                <!-- Student Contact -->
                <div class="mb-3">
                    <label asp-for="Stud_Contact" class="form-label">Contact</label>
                    <asp:TextBox ID="stud_contact" runat="server" CssClass="form-control" placeholder="Enter contact number"></asp:TextBox>
                </div>

                <!-- Email -->
                <div class="mb-3">
                    <label asp-for="Stud_Email" class="form-label">Email</label>
                    <asp:TextBox ID="stud_email" type="email" runat="server" CssClass="form-control" placeholder="Enter email"></asp:TextBox>
                </div>

                <!-- College Name -->
                <div class="mb-3">
                    <label asp-for="Stud_Clg_Name" class="form-label">College Name</label>
                    <asp:TextBox ID="stud_clg_name" runat="server" CssClass="form-control" placeholder="Enter college name"></asp:TextBox>
                </div>

                <!-- Hostel Name -->
                <div class="mb-3">
                    <label asp-for="Stud_Hostel_Name" class="form-label">Hostel Name</label>
                    <asp:TextBox ID="stud_hostel_name" runat="server" CssClass="form-control" placeholder="Enter hostel name"></asp:TextBox>
                </div>

                <!-- Buttons -->
                <div class="d-flex justify-content-between">
                    <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary" Text="Save" OnClick="btn_save" />
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-secondary" Text="Back" OnClick="btn_back" />
                </div>
                
            </div>
        </div>
    </form>
</body>
</html>
