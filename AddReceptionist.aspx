<%@ Page Title="" Language="C#" MasterPageFile="~/Doctor.Master" AutoEventWireup="true" CodeBehind="AddReceptionist.aspx.cs" Inherits="Clinic_mang_System.Receptionist" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Content -->

        <div class="container-xxl flex-grow-1 container-p-y">
          <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span> Manage Receptionist</h4>

          <!-- Basic Layout & Basic with Icons -->
          <div class="row">
              <!-- Basic with Icons -->
            <div class="col-xxl">
              <div class="card mb-4">
                <div class="card-header d-flex align-items-center justify-content-between">
                  <h5 class="mb-0">Basic with Icons</h5>
                  <small class="text-muted float-end">Merged input group</small>
                </div>
                <div class="card-body">
                 <!-- <form>-->
                    <div class="row mb-3">
                      <label class="col-sm-2 col-form-label" for="basic-icon-default-fullname">ID</label>
                      <div class="col-sm-8">
                        <div class="input-group input-group-merge">              
                          <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-id-card"></i></span>
                          
                            <asp:TextBox ID="txtId" runat="server" cssClass="form-control"></asp:TextBox>
                        </div>

                      </div>
                    </div>
                    <div class="row mb-3">
                      <label class="col-sm-2 col-form-label" for="basic-icon-default-company">Name</label>
                      <div class="col-sm-8">
                        <div class="input-group input-group-merge">
                          <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-user"></i></span>
                         <asp:TextBox ID="txtName" runat="server" cssClass="form-control"></asp:TextBox>
                        
                        </div>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Your Name" Text="*" ControlToValidate="txtName" ForeColor="Red"></asp:RequiredFieldValidator>
                      </div>
                    </div>
                    <div class="row mb-3">
                      <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Email</label>
                      <div class="col-sm-8">
                        <div class="input-group input-group-merge">
                          <span class="input-group-text"><i class="bx bx-calendar"></i></span>
                          <asp:TextBox ID="txtEmail" runat="server" cssClass="form-control"></asp:TextBox>
                         </div>
                          <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" Display="Dynamic" ErrorMessage="Please Select Email" ControlToValidate="txtEmail" ForeColor="Red">*</asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ErrorMessage="Please Enter Valid Email(e.g.abc@gmail.com)" ForeColor="#CC0000" SetFocusOnError="True" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                          </div>
                    </div>
                   <div class="row mb-3 form-password-toggle">
              <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Password</label>
              <div class="col-sm-8">
              <div class="input-group input-group-merge">
             <span class="input-group-text"><i class="bx bx-user"></i></span>
            <asp:TextBox ID="txtPass" runat="server" cssClass="form-control" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;"
aria-describedby="password" TextMode="Password"></asp:TextBox>
                   <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i></span>
         </div>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter Password" ControlToValidate="txtPass" ForeColor="Red">*</asp:RequiredFieldValidator>
           </div>
           </div>
                  <div class="row mb-3 form-password-toggle">
              <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Confirm Password</label>                  
                  <div class="col-sm-8">
                  <div class="input-group input-group-merge">
                   <span class="input-group-text"><i class="bx bx-user"></i></span>
                <asp:TextBox ID="txtConfirmPass" cssClass="form-control" runat="server" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;" aria-describedby="password" TextMode="Password"></asp:TextBox>
                    <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i> </span>
                 </div>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtConfirmPass" ErrorMessage="RequiredFieldValidator" ForeColor="#CC0000">*</asp:RequiredFieldValidator>
                      <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtPass" ControlToValidate="txtConfirmPass" Display="Dynamic" ErrorMessage="Password Doesn't Match" ForeColor="#CC0000" SetFocusOnError="True"></asp:CompareValidator>                  
                      </div>
                    </div>

                    <div class="row mb-3">
                       <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Address</label>
                       <div class="col-sm-8">
                          <div class="input-group input-group-merge">
                           <span class="input-group-text"><i class="bx bx-map"></i></span>
                            <asp:TextBox ID="txtAddress" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>  
                         </div>
                      <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please Enter Name" ControlToValidate="txtAddress" ForeColor="Red">*</asp:RequiredFieldValidator>
                         </div>
                        </div>
                    
                    <div class="row mb-3">
                      <label class="col-sm-2 form-label" for="basic-icon-default-phone">Contact</label>
                      <div class="col-sm-8">
                        <div class="input-group input-group-merge">
                          <span id="basic-icon-default-phone2" class="input-group-text"><i class="bx bx-phone"></i></span>
                           <asp:TextBox ID="txtContact" runat="server" cssClass="form-control phone-mask"></asp:TextBox>
                        </div>
                          <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage=" Enter Valid Contact Number" ControlToValidate="txtContact" Display="Dynamic" ForeColor="Red" ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                          <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Please Enter Contact Number" ControlToValidate="txtContact" Display="Dynamic" ForeColor="Red">*</asp:RequiredFieldValidator>
                          </div>
                    </div>
                    
                    <div class="row justify-content-end">
                      <div class="col-sm-10">
                          <asp:Button ID="btnAdd" runat="server" cssClass="btn btn-primary" Text="Add" /> &nbsp;
                          <asp:Button ID="btnUpdate" runat="server" Text="Update" cssClass="btn btn-primary"/> &nbsp;
                          <asp:Button ID="btnDelete" runat="server" Text="Delete" cssClass="btn btn-primary"/>
                      </div>
                    </div>
                    <br>
                  <!--</form>-->
                    <br>



                        <!--</div>-->
                 </div>
               </div>
             </div>
           </div>
           <!-- / Content -->

</div>
</asp:Content>
