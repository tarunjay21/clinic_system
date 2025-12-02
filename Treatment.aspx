<%@ Page Title="" Language="C#" MasterPageFile="~/Doctor.Master" AutoEventWireup="true" CodeBehind="Treatment.aspx.cs" Inherits="Clinic_mang_System.Treatment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Content -->
        
        <div class="container-xxl flex-grow-1 container-p-y">
          <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span>Treatment</h4>

          <!-- Basic Layout -->
          <div class="row">
            <div class="col-12">
              <div class="card mb-4">
                <div class="card-header d-flex justify-content-between align-items-center">
                  <%--<h5 class="mb-0">Basic Layout</h5>--%>
                   <%--<h5><asp:Label ID="Label1" runat="server" Text="." class="mb-0"></asp:Label></h5>--%>
                  <small class="text-muted float-end">Default label</small>
                </div>
                <div class="card-body">
                  <!--<form>-->
                    <div class="row">
                    <div class="col-md-4">
                      <label class="form-label" for="basic-default-email">Entry Code</label>
                      <div class="input-group input-group-merge">
                          <asp:TextBox ID="txtEntCode" runat="server" cssClass="form-control" ReadOnly="True"></asp:TextBox>
                      </div>
                      <!--<div class="form-text">You can use letters, numbers & periods</div>-->
                    </div>
                          <div class="col-md-4">
                          <label class="form-label" for="basic-default-company">Date</label>
                          <!--<input type="text" class="form-control" id="basic-default-company" placeholder="ACME Inc." />-->
                          <asp:TextBox ID="txtDate" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                         </div>
                     <div class="col-md-4">
                    <label class="form-label" for="basic-default-company">Casepaper No</label>
                     <asp:DropDownList ID="DropDownList1" runat="server" cssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
                     
                    </div>
                     </div>

                     <div class="row">
                 <div class="col-md-4">
                <label class="form-label" for="basic-default-phone">Patient Code</label>
                         <asp:TextBox ID="txtPcode" runat="server" cssClass="form-control"></asp:TextBox>
                </div>
                    <div class="col-md-4">
                      <label class="form-label" for="basic-default-message">Patient Name</label>
                        <asp:TextBox ID="txtPName" runat="server" cssClass="form-control" ></asp:TextBox>
                    </div>
                     <div class="col-md-4">
                   <label class="form-label" for="basic-default-phone">Complaints</label>
               <asp:TextBox ID="txtComplaints" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                   </div>
                          
                </div>

                 <div class="row">
                     <div class="col-md-4">
                    <label class="form-label" for="basic-default-phone">Diagnosis</label>
                    <asp:TextBox ID="txtDiagnosis" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                     </div>
               <div class="col-md-4">
               <label class="form-label" for="basic-default-message">Tests</label>
              <asp:TextBox ID="txtTests" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>
             </div>
                  <%--<div class="col-md-4">
                <label class="form-label" for="basic-default-message">Prescription</label>            
              <asp:TextBox ID="txtMRP" runat="server" cssClass="form-control"></asp:TextBox>
               </div>--%>
                    
                </div>

         
                    <div class="row">
                     <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span>Prescription</h4> 
              <div class="col-md-4">
              <label class="form-label" for="basic-default-phone">Sr.No</label>
              <asp:TextBox ID="txtSrNo" runat="server" cssClass="form-control" ReadOnly="True"></asp:TextBox>
              </div>   
                     <div class="col-md-4">
                  <label class="form-label" for="basic-default-phone">Patient Code</label>
                    <asp:TextBox ID="txtPCode1" runat="server" cssClass="form-control"></asp:TextBox>
                    </div>
                        <div class="col-md-4">
                      <label class="form-label" for="basic-default-message">Patient Name</label>
                   <asp:TextBox ID="txtPName1" runat="server" cssClass="form-control" ></asp:TextBox>
                     </div>
               </div>     

              <div class="row">  
                   <div class="col-md-4">
               <label class="form-label" for="basic-default-message">Medicine Name</label>
                <asp:TextBox ID="txtMedicine" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>
                    </div>   
              <div class="col-md-4">
           <label class="form-label" for="basic-default-message">Dose</label>
            <%--<asp:TextBox ID="txtDose" runat="server" cssClass="form-control" TextMode="MultiLine"></asp:TextBox>--%> 
             <asp:CheckBoxList ID="CheckBoxList1" runat="server" cssClass="form-control">
               <asp:ListItem>Morning</asp:ListItem>
               <asp:ListItem>AfterNoon</asp:ListItem>
               <asp:ListItem>Night</asp:ListItem>
               </asp:CheckBoxList>
               </div>      
                <div class="col-md-4">
              <label class="form-label" for="basic-default-phone">Quantity</label>
             <asp:TextBox ID="txtQty" runat="server" cssClass="form-control"></asp:TextBox>
              </div>             
            </div>
                    <br><br>
                  <!-- <center> <button type="submit" class="btn btn-primary">Send</button> </center>-->
                    <asp:Button ID="btnAdd" runat="server" cssClass="btn btn-primary" Text="Add" Width="88px" OnClick="btnAdd_Click" />&nbsp;
                    <asp:Button ID="btnEdit" runat="server" cssClass="btn btn-primary" Text="Edit" Width="88px" OnClick="btnEdit_Click" />&nbsp;
                    <asp:Button ID="btnRemove" runat="server" cssClass="btn btn-primary" Text="Remove" Width="88px" OnClick="btnRemove_Click" />
                    <br>
                  <!--</form>-->
                   <br>
                    <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Prescription]"></asp:SqlDataSource>
                    <div class="card mb-3">
                 <h5 class="card-header">Prescription Table</h5>
                 <div class="table-responsive text-nowrap">
                        <asp:GridView ID="GridView2" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="SrNo" DataSourceID="SqlDataSource2" OnSelectedIndexChanged="GridView2_SelectedIndexChanged">
                            <Columns>
                                <asp:CommandField ShowSelectButton="True" />
                                <asp:BoundField DataField="SrNo" HeaderText="SrNo" ReadOnly="True" SortExpression="SrNo" />
                                <asp:BoundField DataField="PCode" HeaderText="PCode" SortExpression="PCode" />
                                <asp:BoundField DataField="PName" HeaderText="PName" SortExpression="PName" />
                                <asp:BoundField DataField="MedicineName" HeaderText="MedicineName" SortExpression="MedicineName" />
                                <asp:BoundField DataField="Dose" HeaderText="Dose" SortExpression="Dose" />
                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                            </Columns>
                        </asp:GridView>
                     <br>
                     </div>
                        </div>
                    
                       <div class="row">      
                       <div class="col-md-4">
                      <label class="form-label" for="basic-default-phone">Fees</label>
                    <asp:TextBox ID="txtFees" runat="server" cssClass="form-control"></asp:TextBox>
                       </div>
                        </div>
                    <br><br>
                   <asp:Button ID="btnAdd1" runat="server" cssClass="btn btn-primary" Text="Add" Width="88px" OnClick="btnAdd1_Click" />&nbsp;
                   <asp:Button ID="btnEdit1" runat="server" cssClass="btn btn-primary" Text="Edit" Width="88px" OnClick="btnEdit1_Click" />&nbsp;
                   <asp:Button ID="btnRemove1" runat="server" cssClass="btn btn-primary" Text="Remove" Width="88px" OnClick="btnRemove1_Click" />
             <br><br>
                  <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Treatment]"></asp:SqlDataSource>
 <div class="card mb-3">
 <h5 class="card-header">Treatment Table</h5>
 <div class="table-responsive text-nowrap">
     <asp:GridView ID="GridView1" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="EntryCode" DataSourceID="SqlDataSource1" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
         <Columns>
             <asp:CommandField ShowSelectButton="True" />
             <asp:BoundField DataField="EntryCode" HeaderText="EntryCode" ReadOnly="True" SortExpression="EntryCode" />
             <asp:BoundField DataField="Date" HeaderText="Date" SortExpression="Date" DataFormatString="{0:d}" />
             <asp:BoundField DataField="CasepaperNo" HeaderText="CasepaperNo" SortExpression="CasepaperNo" />
             <asp:BoundField DataField="PatientCode" HeaderText="PatientCode" SortExpression="PatientCode" />
             <asp:BoundField DataField="PatientName" HeaderText="PatientName" SortExpression="PatientName" />
             <asp:BoundField DataField="Complaints" HeaderText="Complaints" SortExpression="Complaints" />
             <asp:BoundField DataField="Diagnosis" HeaderText="Diagnosis" SortExpression="Diagnosis" />
             <asp:BoundField DataField="Tests" HeaderText="Tests" SortExpression="Tests" />
             <asp:BoundField DataField="Fees" HeaderText="Fees" SortExpression="Fees" />
         </Columns>
     </asp:GridView>
          </div>
           </div>
               </div>
            </div>
          </div>
        </div>
        <!-- / Content -->
</div>

</asp:Content>
