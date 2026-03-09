<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="WebApplication4.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../assets/lib/css/bootstrap.min.css"/>
    <link rel="stylesheet" href="../assets/css/style.css" />
    <style>
        body{
            background-color:#34495E;
        }
    </style>
</head>
<body class="">

  <div class="container">

    <!-- Outer Row -->
    <div class="row justify-content-center">

      <div class="col-xl-6 col-lg-6 col-md-9">

        <div class="card o-hidden border-0 shadow-lg my-5">
          <div class="card-body p-0">
            <!-- Nested Row within Card Body -->
            <div class="row">
              <div class="col-lg-12">
                <div class="p-5">
                  <div class="text-center">
                    <h1 class="h4 text-gray-900 mb-4">Welcome Back!</h1>
                  </div>
              <form id="form1" runat="server" class="user">
                    <div class="form-group">
                      <input type="email" runat="server" id="UnameTb" class="form-control form-control-user"  aria-describedby="emailHelp" placeholder="Enter Email Address..."/>
                    </div>
                    <div class="form-group">
                      <input type="password" runat="server" id="PasswordTb" class="form-control form-control-user"  placeholder="Password"/>
                    </div>
                    <div class="form-group">
                      <div class="custom-control custom-checkbox small">
                        <asp:Label runat="server" ID="ErrMsg" class="text-danger align-items-center" ></asp:Label>
                        
                      </div>
                    </div>
                    <div >
                        
                      <asp:Button class="btn btn-block btn-success" Text="Login" ID="loginbtn" runat="server" OnClick="loginbtn_Click" OnClientClick="loginbtn_click" />
                    </div>
                   <div class="text-center">
                    <asp:Button class="btn btn-block btn-success mt-4" Text="ForgetPassword?" ID="Button1" runat="server" OnClick="Button1_Click"   />
                  </div>
                    
                    
                  </form>
                  <hr>
                 
                </div>
              </div>
            </div>
          </div>
        </div>

      </div>

    </div>

  </div>
   
        <div>
        </div>

      <script src="https://cdn.jsdelivr.net/npm/js-confetti@latest/dist/js-confetti.browser.js"></script>
        <script src="../assets/NewFolder1/JavaScript.js"></script>
</body>
</html>
