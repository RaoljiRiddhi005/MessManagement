<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MessManagement.Login" %>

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
            background-color: #f8f9fa; /* Light background */
            height: 100vh;
            margin: 0;
            position: relative;
        }

        /* Background image with blur */
        body::before {
            content: "";
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-image: url("images/mess2.jpg"); /* Change to your desired background */
            background-size: cover;
            background-position: center;
            filter: blur(8px); /* Adjust the blur intensity */
            z-index: -1; /* Place the image behind the content */
        }

        .account-container {
            min-height: 100vh;
        }
        .account-box {
            width: 100%;
            max-width: 400px;
            padding: 2rem;
            border-radius: 10px;
            background: #ffffff;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }
        .form-label {
            font-weight: 600;
        }
        .btn {
            width: 100%;
            margin-top: 0.5rem;
        }
        #error_msg {
            font-size: 0.9rem;
        }
    </style>
</head>
<body>
        <form id="form1" runat="server">
<nav class="navbar navbar-expand-lg navbar-dark bg-dark">
<div class="container-fluid">
    <span class="navbar-text fs-4 text-light">Mess Management System</span>                     
    <div class="d-flex">
        <asp:Button ID="login" runat="server" CssClass="btn btn-primary" Text="Login" OnClick="btn_loginpage" />
    </div>       
</div>
</nav>        <div class="account-container d-flex justify-content-center align-items-center">
            <div class="account-box">
                <h3 class="text-center mb-4">Login</h3>

                <!-- Error Message -->
                <asp:Label ID="error_msg" runat="server" CssClass="text-danger d-block mb-3"></asp:Label>

                <!-- Email Input -->
                <div class="mb-3">
                    <label asp-for="Email" class="form-label">Email</label>
                    <asp:TextBox ID="txt_em" runat="server" CssClass="form-control" placeholder="Enter your email"></asp:TextBox>
                </div>

                <!-- Password Input -->
                <div class="mb-3">
                    <label asp-for="Password" class="form-label">Password</label>
                    <asp:TextBox ID="txt_pswd" type="password" runat="server" CssClass="form-control" placeholder="Enter your password"></asp:TextBox>
                </div>

                <!-- User Type Dropdown -->
                <div class="mb-3">
                    <label asp-for="User_Type" class="form-label">User Type</label>
                    <asp:DropDownList ID="user_type" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Admin" Value="Admin"></asp:ListItem>
                        <asp:ListItem Text="Manager" Value="Manager"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <!-- Buttons -->
                <div class="d-flex justify-content-between">
                    <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary me-3" Text="Login" OnClick="btn_login" />
                    <asp:Button ID="Button2" runat="server" CssClass="btn btn-secondary me-3" Text="Back" OnClick="btn_back" />
                </div>
            </div>
        </div>
    </form>

</body>
</html>
