<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="Supplier.aspx.cs" Inherits="Clinic_mang_System.Supplier" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Content -->

            <div class="container-xxl flex-grow-1 container-p-y">
              <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span> Supplier Details</h4>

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
                          <label class="col-sm-2 col-form-label" for="basic-icon-default-fullname">Sup. ID</label>
                          <div class="col-sm-8">
                            <div class="input-group input-group-merge">
                              <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-id-card"></i></span>
                              <!--<input
                                type="text"
                                class="form-control"
                                id="basic-icon-default-fullname"
                                placeholder="John Doe"
                                aria-label="John Doe"
                                aria-describedby="basic-icon-default-fullname2"
                              />-->
                                <asp:TextBox ID="txtSupId" runat="server" cssClass="form-control" ReadOnly="True"></asp:TextBox>
                            </div>

                          </div>
                        </div>
                        <div class="row mb-3">
                          <label class="col-sm-2 col-form-label" for="basic-icon-default-company">Sup. Name</label>
                          <div class="col-sm-8">
                            <div class="input-group input-group-merge">
                              <span id="basic-icon-default-fullname2" class="input-group-text"><i class="bx bx-user"></i></span>
                             <asp:TextBox ID="txtSupName" runat="server" cssClass="form-control"></asp:TextBox>
                            </div>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Your Name" Text="*" ControlToValidate="txtSupName" ForeColor="Red"></asp:RequiredFieldValidator>
                          </div>
                        </div>
                        <div class="row mb-3">
                          <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Entry Date</label>
                          <div class="col-sm-8">
                            <div class="input-group input-group-merge">
                              <span class="input-group-text"><i class="bx bx-calendar"></i></span>
                              <asp:TextBox ID="txtEntDate" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                             </div>
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Please Select Date" ControlToValidate="txtEntDate" ForeColor="Red">*</asp:RequiredFieldValidator>
                          </div>
                        </div>
                        <div class="row mb-3">
                           <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Address</label>
                           <div class="col-sm-8">
                              <div class="input-group input-group-merge">
                               <span class="input-group-text"><i class="bx bx-map"></i></span>
                                <asp:TextBox ID="txtAddress" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>  
                             </div>
                               <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Please Enter Address" ControlToValidate="txtAddress" ForeColor="Red">*</asp:RequiredFieldValidator>
                             </div>
                            </div>
                        <div class="row mb-3">
                          <label class="col-sm-2 col-form-label" for="basic-icon-default-email">Owner Name</label>
                         <div class="col-sm-8">
                         <div class="input-group input-group-merge">
                         <span class="input-group-text"><i class="bx bx-user"></i></span>
                      <asp:TextBox ID="txtOwnerName" runat="server" cssClass="form-control"></asp:TextBox>
                        </div>
                             <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Please Enter Name" ControlToValidate="txtOwnerName" ForeColor="Red">*</asp:RequiredFieldValidator>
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
                              <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Please Enter Contact Number" ControlToValidate="txtContact" Display="Dynamic" ForeColor="Red">*</asp:RequiredFieldValidator>
                              </div>
                        </div>
                        
                        <div class="row justify-content-end">
                          <div class="col-sm-10">
                              <asp:Button ID="btnSave" runat="server" cssClass="btn btn-primary" Text="Save" OnClick="btnSave_Click" /> &nbsp;
                              <asp:Button ID="btnUpdate" runat="server" Text="Update" cssClass="btn btn-primary" OnClick="btnUpdate_Click"/> &nbsp;
                              <asp:Button ID="btnDelete" runat="server" Text="Delete" cssClass="btn btn-primary" OnClick="btnDelete_Click"/>
                          </div>
                        </div>
                        <br>
                      <!--</form>-->
                        <br>
                        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Supplier]"></asp:SqlDataSource>
                       
                        <div class="card mb-3">
                        <h5 class="card-header">Patient Table</h5>
                      <div class="table-responsive text-nowrap">
                        <asp:GridView ID="GridView1" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource1" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                            <Columns>
                                <asp:CommandField ShowSelectButton="True" />
                                <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                                <asp:BoundField DataField="Name" HeaderText="Name" SortExpression="Name" />
                                <asp:BoundField DataField="EntryDate" HeaderText="EntryDate" SortExpression="EntryDate" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="Address" HeaderText="Address" SortExpression="Address" />
                                <asp:BoundField DataField="OwnerName" HeaderText="OwnerName" SortExpression="OwnerName" />
                                <asp:BoundField DataField="Contact" HeaderText="Contact" SortExpression="Contact" />
                            </Columns>
                        </asp:GridView><br>
                       </div>
                            </div>

                    <!--</div>-->
                  </div>
                </div>
              </div>
            </div>
            <!-- / Content -->

 </div>
   
</asp:Content>
