<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="User register.aspx.cs" Inherits="Clinic_mang_System.User_register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
     <meta charset="utf-8" />
 <meta
   name="viewport"
   content="width=device-width, initial-scale=1.0, user-scalable=no, minimum-scale=1.0, maximum-scale=1.0"
 />

 <title>Register Basic - Pages | Sneat - Bootstrap 5 HTML Admin Template - Pro</title>

 <meta name="description" content="" />

 <!-- Favicon -->
 <link rel="icon" type="image/x-icon" href="../assets/img/favicon/clinic_32.png" />

 <!-- Fonts -->
 <link rel="preconnect" href="https://fonts.googleapis.com" />
 <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
 <link
   href="https://fonts.googleapis.com/css2?family=Public+Sans:ital,wght@0,300;0,400;0,500;0,600;0,700;1,300;1,400;1,500;1,600;1,700&display=swap"
   rel="stylesheet"
 />

 <!-- Icons. Uncomment required icon fonts -->
 <link rel="stylesheet" href="../assets/vendor/fonts/boxicons.css" />

 <!-- Core CSS -->
 <link rel="stylesheet" href="../assets/vendor/css/core.css" class="template-customizer-core-css" />
 <link rel="stylesheet" href="../assets/vendor/css/theme-default.css" class="template-customizer-theme-css" />
 <link rel="stylesheet" href="../assets/css/demo.css" />

 <!-- Vendors CSS -->
 <link rel="stylesheet" href="../assets/vendor/libs/perfect-scrollbar/perfect-scrollbar.css" />

 <!-- Page CSS -->
 <!-- Page -->
 <link rel="stylesheet" href="../assets/vendor/css/pages/page-auth.css" />
 <!-- Helpers -->
 <script src="../assets/vendor/js/helpers.js"></script>

 <!--! Template customizer & Theme config files MUST be included after core stylesheets and helpers.js in the <head> section -->
 <!--? Config:  Mandatory theme config file contain global vars & default theme options, Set your preferred theme option in this file.  -->
 <script src="../assets/js/config.js"></script>
</head>
<body>
     <form id="form1" runat="server">
    
     <!-- Content -->

 <div class="container-xxl">
   <div class="authentication-wrapper authentication-basic container-p-y">
     <div class="authentication-inner">
       <!-- Register Card -->
       <div class="card">
         <div class="card-body">
           <!-- Logo -->
           <div class="app-brand justify-content-center">
             <a href="index.html" class="app-brand-link gap-2">
    
                                   <img src="assets/img/favicon/clinic_32.png" /><span class="app-brand-text demo text-body fw-bolder">Sign UP</span>
                </a>
              </div>
              <!-- /Logo -->
              <!--<h4 class="mb-2">Adventure starts here 🚀</h4>
              <p class="mb-4">Make your app management easy and fun!</p>-->

              </div>
               
                <div class="mb-3">
                  <label for="username" class="form-label">Name</label>
                  <div class="input-group input-group-merge">
                  
            <asp:TextBox ID="txtUserName" cssClass="form-control" runat="server" placeholder="Enter your username"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtUserName" ErrorMessage="RequiredFieldValidator" ForeColor="#CC0000" SetFocusOnError="True">*</asp:RequiredFieldValidator>
                </div>
                    </div>
                <div class="mb-3">
                  <label for="email" class="form-label">Email</label>
                    <div class="input-group input-group-merge">
                  <%--<input type="text" class="form-control" id="email" name="email" placeholder="Enter your email" />--%>
            <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server" placeholder="Enter your email"></asp:TextBox>
                      
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ErrorMessage=" Please enter email" ForeColor="#CC0000" SetFocusOnError="True">*</asp:RequiredFieldValidator>
                     </div>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ErrorMessage="Please Enter Valid Email(e.g.abc@gmail.com)" ForeColor="#CC0000" SetFocusOnError="True" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </div>
                <div class="mb-3 form-password-toggle">
                  <label class="form-label" for="password">Password</label>
                  <div class="input-group input-group-merge">
                    
                <asp:TextBox ID="txtPass" cssClass="form-control" runat="server" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;"
aria-describedby="password" TextMode="Password"></asp:TextBox>
                      
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i>
                    </span>
                  </div>
                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtPass" ErrorMessage="RequiredFieldValidator" ForeColor="#CC0000" SetFocusOnError="True">*</asp:RequiredFieldValidator>--%>
                </div>

                <div class="mb-3 form-password-toggle">
                  <label class="form-label" for="password">Confirm Password</label>
                  <div class="input-group input-group-merge">
                   
                <asp:TextBox ID="txtConfirmPass" cssClass="form-control" runat="server" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;"
aria-describedby="password" TextMode="Password"></asp:TextBox>
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i>
                     </span>
                 
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtConfirmPass" ErrorMessage="RequiredFieldValidator" ForeColor="#CC0000">*</asp:RequiredFieldValidator>
                   </div>
                      <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtPass" ControlToValidate="txtConfirmPass" Display="Dynamic" ErrorMessage="Password Doesn't Match" ForeColor="#CC0000" SetFocusOnError="True"></asp:CompareValidator>
              
                    </div>
                  
        <%--<div class="mb-3">
      <label for="contact" class="form-label">Contact</label>
    
<asp:TextBox ID="txtContact" CssClass="form-control" runat="server" placeholder="Enter your contact number"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtContact" Display="Dynamic" ErrorMessage="RequiredFieldValidator" ForeColor="#CC0000" SetFocusOnError="True">*</asp:RequiredFieldValidator>

            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtContact" Display="Dynamic" ErrorMessage="Please Enter Valid Mobile Number" ForeColor="#CC0000" SetFocusOnError="True" ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
    </div>--%>


                
                <%--<button class="btn btn-primary d-grid w-100">Sign up</button>--%>
            <span class="button"><asp:Button ID="btnSignUp" cssClass="btn btn-primary d-grid w-100" runat="server" Text="SignUp" OnClick="btnSignUp_Click"/></span>
              </form>

              <p class="text-center">
                <span>Already have an account?</span>
                <a href="SignIn1.aspx">
                  <span>Sign in instead</span>
                </a>
              </p>
            </div>
          </div>
          <!-- Register Card -->
        </div>
      </div>
    </div>

    <!-- / Content -->

    <%--<div class="buy-now">
      <a
        href="https://themeselection.com/products/sneat-bootstrap-html-admin-template/"
        target="_blank"
        class="btn btn-danger btn-buy-now"
        >Upgrade to Pro</a
      >
    </div>--%>

    <!-- Core JS -->
    <!-- build:js assets/vendor/js/core.js -->
    <script src="../assets/vendor/libs/jquery/jquery.js"></script>
    <script src="../assets/vendor/libs/popper/popper.js"></script>
    <script src="../assets/vendor/js/bootstrap.js"></script>
    <script src="../assets/vendor/libs/perfect-scrollbar/perfect-scrollbar.js"></script>

    <script src="../assets/vendor/js/menu.js"></script>
    <!-- endbuild -->

    <!-- Vendors JS -->

    <!-- Main JS -->
    <script src="../assets/js/main.js"></script>

    <!-- Page JS -->

    <!-- Place this tag in your head or just before your close body tag. -->
    <script async defer src="https://buttons.github.io/buttons.js"></script>

    </form>
</body>
</html>
