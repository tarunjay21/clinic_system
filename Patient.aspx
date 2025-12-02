<%@ Page Title="" Language="C#" MasterPageFile="~/Receptionist.Master" AutoEventWireup="true" CodeBehind="Patient.aspx.cs" Inherits="Clinic_mang_System.Patient" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Content -->
     
     <div class="container-xxl flex-grow-1 container-p-y">
       <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span>Patient Details</h4>

       <!-- Basic Layout -->
       <div class="row">
         <div class="col-12">
           <div class="card mb-3">
             <div class="card-header d-flex justify-content-between align-items-center">
              <%-- <h5 class="mb-0">Basic Layout</h5>
               <small class="text-muted float-end">Default label</small>--%>
             </div>
             <div class="card-body">
               <!--<form>-->
                 <div class="row">
                 <div class="col-md-6">
                   <label class="form-label" for="basic-default-email">Patient Code</label>
                   <div class="input-group input-group-merge">
                       <asp:TextBox ID="txtPCode" runat="server" cssClass="form-control" ReadOnly="True"></asp:TextBox>
                   </div>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="RequiredFieldValidator" ControlToValidate="txtPCode"></asp:RequiredFieldValidator>
                   <!--<div class="form-text">You can use letters, numbers & periods</div>-->
                 </div>
                       <div class="col-md-6">
                       <label class="form-label" for="basic-default-company">Name</label>
                       <!--<input type="text" class="form-control" id="basic-default-company" placeholder="ACME Inc." />-->
                       <asp:TextBox ID="txtPName" runat="server" cssClass="form-control"></asp:TextBox>
                 <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Your Name" Text="*" ControlToValidate="txtPName" ForeColor="Red"></asp:RequiredFieldValidator> 

                      </div>  
                     
               </div>
                 <br>

                  <div class="row">
                      <div class="col-md-6">
                     <label class="form-label" for="basic-default-phone">Entry Date</label>
                   <asp:TextBox ID="txtEntDate" runat="server" cssClass="form-control" TextMode="Date" AutoPostBack="True"></asp:TextBox>
               <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select Date" ControlToValidate="txtEntDate" ForeColor="Red">*</asp:RequiredFieldValidator>
                      </div>
                 
                      <div class="col-md-6">
                   <label class="form-label" for="basic-default-message">Gender</label>
                   <!--<textarea
                     id="basic-default-message"
                     class="form-control"
                     placeholder="Hi, Do you have a moment to talk Joe?"
                   ></textarea>-->
                     <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                         <asp:ListItem></asp:ListItem>
                         <asp:ListItem>Male</asp:ListItem>
                         <asp:ListItem>Female</asp:ListItem>
                     </asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Select Gender" ControlToValidate="DropDownList1" ForeColor="Red">*</asp:RequiredFieldValidator>

                 </div>
             </div><br>

              <div class="row">
                        <div class="col-md-6">
                         <label class="form-label" for="basic-default-phone">Age</label>
                        <asp:TextBox ID="txtAge" runat="server" cssClass="form-control"></asp:TextBox>
                  <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please Enter Age" ControlToValidate="txtAge" ForeColor="Red">*</asp:RequiredFieldValidator>
                       </div>
                    <div class="col-md-6">
                  <label class="form-label" for="basic-default-message">Contact</label>
                <asp:TextBox ID="txtContact" runat="server" cssClass="form-control"></asp:TextBox>
             <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage=" Enter Valid Contact Number" ControlToValidate="txtContact" Display="Dynamic" ForeColor="Red" ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please Enter Contact Number" ControlToValidate="txtContact" Display="Dynamic" ForeColor="Red">*</asp:RequiredFieldValidator>
              </div>
             </div><br>

                 <div class="row">
                           <div class="col-md-6">
                         <label class="form-label" for="basic-default-message">Blood Group</label>
                   <!-- <asp:TextBox ID="txtBldGroup" runat="server" cssClass="form-control"></asp:TextBox>-->
                       <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control">
                       <asp:ListItem></asp:ListItem>
                       <asp:ListItem>A-</asp:ListItem>
                       <asp:ListItem>B+</asp:ListItem>
                       <asp:ListItem>B-</asp:ListItem>
                       <asp:ListItem>AB+</asp:ListItem>
                       <asp:ListItem>AB-</asp:ListItem>
                       <asp:ListItem>O+</asp:ListItem>
                       <asp:ListItem>O-</asp:ListItem>
                           <asp:ListItem>A+</asp:ListItem>
                       </asp:DropDownList>
                     <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Please Select Blood Group" ControlToValidate="DropDownList2" ForeColor="Red">*</asp:RequiredFieldValidator>
                       </div> 
                        <div class="col-md-6">
                     <label class="form-label" for="basic-default-phone">Address</label>
                  <asp:TextBox ID="txtAddress" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                   <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Please Enter Address" ControlToValidate="txtAddress" ForeColor="Red">*</asp:RequiredFieldValidator>
                      
                      </div>
               </div><br>

                   <div class="row">
                       <div class="col-md-6">
                    <label class="form-label" for="basic-default-phone">Clinical History</label>
                <!-- <asp:TextBox ID="txtClinicHistory" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox> -->
                   <asp:CheckBoxList ID="CheckBoxList1" runat="server" cssClass="form-control">
                   <asp:ListItem>BP</asp:ListItem>
                   <asp:ListItem>Diabetes</asp:ListItem>
                   <asp:ListItem>Nothing</asp:ListItem>
                   </asp:CheckBoxList>
                    </div>
              <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="You must select this box to proceed." EnableClientScript="true" OnServerValidate="CustomValidator1_ServerValidate" ClientValidationFunction="CustomValidator1_ClientValidate" ForeColor="Red"></asp:CustomValidator>
                   </div>
                 <br>
               <!-- <center> <button type="submit" class="btn btn-primary">Send</button> </center>-->
                 <asp:Button ID="btnSave" runat="server" cssClass="btn btn-primary" Text="Save" Width="88px" OnClick="btnSave_Click1" /> &nbsp;
                <asp:Button ID="btnUpdate" runat="server" Text="Update" cssClass="btn btn-primary" OnClick="btnUpdate_Click"/> &nbsp;
                <asp:Button ID="btnDelete" runat="server" Text="Delete" cssClass="btn btn-primary" OnClick="btnDelete_Click"/>
                 <br><br>
                 
               <!--</form>-->
             </div>
           </div>
               </div>
            </div>

             <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" ProviderName="<%$ ConnectionStrings:myprojectConnectionString.ProviderName %>" SelectCommand="SELECT DISTINCT * FROM [Patient]"></asp:SqlDataSource>
           <div class="col-12"> 
         <div class="card mb-3">
   <h5 class="card-header">Patient Table</h5>
   <div class="table-responsive text-nowrap">
             <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" cssClass="table table-hover" DataKeyNames="PCode" DataSourceID="SqlDataSource1" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                 <Columns>
                     <asp:CommandField ShowSelectButton="True" />
                     <asp:BoundField DataField="PCode" HeaderText="PCode" ReadOnly="True" SortExpression="PCode" />
                     <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                     <asp:BoundField DataField="EntryDate" HeaderText="EntryDate" SortExpression="EntryDate" DataFormatString="{0:d}" />
                     <asp:BoundField DataField="Gender" HeaderText="Gender" SortExpression="Gender" />
                     <asp:BoundField DataField="Age" HeaderText="Age" SortExpression="Age" />
                     <asp:BoundField DataField="Contact" HeaderText="Contact" SortExpression="Contact" />
                     <asp:BoundField DataField="BldGroup" HeaderText="BldGroup" SortExpression="BldGroup" />
                     <asp:BoundField DataField="Address" HeaderText="Address" SortExpression="Address" />
                     <asp:BoundField DataField="ClinicHistory" HeaderText="ClinicHistory" SortExpression="ClinicHistory" />
                 </Columns>
             </asp:GridView>
       <br><br>
                    </div>
                </div>
               </div>

         <!--</div>
       </div>-->
     </div>
     <!-- / Content -->


</asp:Content>
