<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="MessManagement.Home" %>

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
            background-image: url('Images/mess2.jpg'); /* Path to your image */
            background-size: cover;          /* Ensures the image covers the entire screen */
            background-repeat: no-repeat;    /* Prevents image repetition */
            background-position: center;     /* Centers the background image */
            height: 100vh;                   /* Full viewport height */
            margin: 0;                       /* Removes default margin */
            font-family: Arial, sans-serif;  /* Optional: sets a consistent font */           
        }
        .content {
            color: white;                    /* Ensures text is readable */
            text-align: center;
            padding: 20px;
            background: rgba(0, 0, 0, 0.5);  /* Optional: semi-transparent background for content */
            border-radius: 10px;
            margin-top: 10%;                 /* Adjust based on your layout */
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
    </nav>
    </form>
</body>
</html>
