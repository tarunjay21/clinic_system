<%@ Page Title="" Language="C#" MasterPageFile="~/master1.Master" AutoEventWireup="true" CodeBehind="Appointment.aspx.cs" Inherits="Clinic_mang_System.Appointment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

       <!-- Content -->

           <div class="container-xxl flex-grow-1 container-p-y">
             <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span> Book Appointment</h4>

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
  <label class="col-sm-2 col-form-label" for="basic-icon-default-fullname">Booking Id</label>
  <div class="col-sm-8">
    <div class="input-group input-group-merge">
      <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-id-card"></i></span>
      
        <asp:TextBox ID="txtBookId" runat="server" cssClass="form-control"></asp:TextBox>
    </div>

  </div>
</div>

                       <div class="row mb-3">
                         <label class="col-sm-2 col-form-label" for="basic-icon-default-fullname">Name</label>
                         <div class="col-sm-8">
                           <div class="input-group input-group-merge">
                             <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-user"></i></span>
                             <!--<input
                               type="text"
                               class="form-control"
                               id="basic-icon-default-fullname"
                               placeholder="John Doe"
                               aria-label="John Doe"
                               aria-describedby="basic-icon-default-fullname2"
                             />-->
                               <asp:TextBox ID="txtName" runat="server" cssClass="form-control"></asp:TextBox>
                           </div>

                         </div>
                       </div>

                       <div class="row mb-3">
                         <label class="col-sm-2 col-form-label" for="basic-icon-default-company">Email</label>
                         <div class="col-sm-8">
                           <div class="input-group input-group-merge">
                             <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-user"></i></span>
                            <asp:TextBox ID="txtEmail" runat="server" cssClass="form-control"></asp:TextBox>
                           </div>
                             <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Your Name" Text="*" ControlToValidate="txtSupName" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                         </div>
                       </div>
                       <div class="row mb-3">
                         <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Date</label>
                         <div class="col-sm-8">
                           <div class="input-group input-group-merge">
                             <span class="input-group-text"><i class="bx bx-calendar"></i></span>
                             <asp:TextBox ID="txtDate" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                             <br>
                             <asp:Button ID="btnCheck" runat="server" Text="Check Available Slots" cssClass="btn btn-primary" OnClick="btnCheck_Click" />
                             <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select Date" ControlToValidate="txtEntDate" ForeColor="Red">*</asp:RequiredFieldValidator>--%>
                         </div>
                       </div>
                       <div class="row mb-3">
                          <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Time</label>
                          <div class="col-sm-8">
                             <div class="input-group input-group-merge">
                              <span class="input-group-text"><i class="bx bx-envelope"></i></span>
                                 <asp:RadioButtonList ID="RadioButtonList1" runat="server" cssClass="form-control" Visible="False">
                                     <asp:ListItem>11:00 AM</asp:ListItem>
                                     <asp:ListItem>11:30 AM</asp:ListItem>
                                     <asp:ListItem>12:00 PM</asp:ListItem>
                                     <asp:ListItem>12:30 PM</asp:ListItem>
                                     <asp:ListItem>01:00 PM</asp:ListItem>
                                     <asp:ListItem>05:00 PM</asp:ListItem>
                                     <asp:ListItem>05:30 PM</asp:ListItem>
                                 </asp:RadioButtonList>
                            </div>
                              <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter Address" ControlToValidate="txtAddress" ForeColor="Red">*</asp:RequiredFieldValidator>--%>
                            </div>
                           </div>
                     
                       
                       <div class="row justify-content-end">
                         <div class="col-sm-10">
                             <asp:Button ID="btnBook" runat="server" cssClass="btn btn-primary" Text="Book Appointment" OnClick="btnBook_Click" /> &nbsp;
                           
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
