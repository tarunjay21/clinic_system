<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="MedicineSale.aspx.cs" Inherits="Clinic_mang_System.MedicineSale" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <!-- Content -->      
     
      <div class="container-xxl flex-grow-1 container-p-y">
        <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span>Medicine Sale</h4>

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
                    <label class="form-label" for="basic-default-email">Bill No</label>
                   <div class="input-group input-group-merge">
                   <asp:TextBox ID="txtBillNo" runat="server" cssClass="form-control" ReadOnly="True"></asp:TextBox>
                    </div>
                     </div>  
                  <div class="col-md-4">
                    <label class="form-label" for="basic-default-email">Date</label>
                    <div class="input-group input-group-merge">
                        <asp:TextBox ID="txtDate" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                    </div>
                    <!--<div class="form-text">You can use letters, numbers & periods</div>-->
                  </div>
                        <div class="col-md-4">
                        <label class="form-label" for="basic-default-company">Patient Code</label>
                        <!--<input type="text" class="form-control" id="basic-default-company" placeholder="ACME Inc." />-->
                        <asp:TextBox ID="txtPCode" runat="server" cssClass="form-control"></asp:TextBox>
                       </div>
                  
                   </div>

                   <div class="row">
                   <div class="col-md-4">
                <label class="form-label" for="basic-default-company">Patient Name</label>
             <asp:TextBox ID="txtPName" runat="server" cssClass="form-control"></asp:TextBox>
                  </div>
               <div class="col-md-4">
              <label class="form-label" for="basic-default-phone">Sr.No</label>
                       <asp:TextBox ID="txtSrNo" runat="server" cssClass="form-control"></asp:TextBox>
              </div>
                  <div class="col-md-4">
                    <label class="form-label" for="basic-default-message">Medicine Name</label>
                      <asp:TextBox ID="txtMedName" runat="server" cssClass="form-control" AutoPostBack="True" OnTextChanged="txtMedName_TextChanged" ></asp:TextBox>
                  </div>
                        
              </div>

               <div class="row">
                 <div class="col-md-4">
               <label class="form-label" for="basic-default-phone">Rate</label>
             <asp:TextBox ID="txtRate" runat="server" cssClass="form-control"></asp:TextBox>
                </div>
             <div class="col-md-4">
             <label class="form-label" for="basic-default-message">Quantity</label>
            <asp:TextBox ID="txtQty" runat="server" cssClass="form-control" AutoPostBack="True" OnTextChanged="txtQty_TextChanged" TextMode="Number"></asp:TextBox>
           </div>
                <div class="col-md-4">
              <label class="form-label" for="basic-default-message">Amount</label>            
            <asp:TextBox ID="txtAmount" runat="server" cssClass="form-control"></asp:TextBox>
             </div>
                  
              </div>

                  <br><br>
                <!-- <center> <button type="submit" class="btn btn-primary">Send</button> </center>-->
                  <asp:Button ID="btnAdd" runat="server" cssClass="btn btn-primary" Text="Add" Width="88px" OnClick="btnAdd_Click" />&nbsp;
                
                  
                  <br>
                <!--</form>-->
                 <br>
                     <div class="card mb-3"> 
            <div class="table-responsive text-nowrap">
                  <asp:GridView ID="GridView2" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" ShowFooter="True">
                      <Columns>
                          <asp:BoundField DataField="SrNo" HeaderText="Sr.No">
                          </asp:BoundField>
                          <asp:BoundField DataField="MedName" HeaderText="Medicine Name">
                          </asp:BoundField>
                          <asp:BoundField DataField="Quantity" HeaderText="Quantity">        
                          </asp:BoundField>
                          <asp:BoundField DataField="Rate" HeaderText="Rate"> 
                          </asp:BoundField>
                          <asp:BoundField DataField="Total" HeaderText="Total">
                          </asp:BoundField>
                      </Columns>
                      
                  </asp:GridView>
                </div>
                  </div>
                  <asp:Button ID="btnAdd1" runat="server" cssClass="btn btn-primary" Text="Save" Width="88px" OnClick="btnAdd1_Click" />
                  <br>
                  <br>
                  <div class="table-responsive text-nowrap">
      <asp:GridView ID="GridView3" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" ShowFooter="True">
          <Columns>
              <asp:BoundField DataField="PCode" HeaderText="Patient Code">
              </asp:BoundField>
              <asp:BoundField DataField="PName" HeaderText="Patient Name">
              </asp:BoundField>
              <asp:BoundField DataField="Date" HeaderText="Date">
              </asp:BoundField>
              <asp:BoundField DataField="BillNo" HeaderText="Bill No">        
              </asp:BoundField>
              <asp:BoundField DataField="SrNo" HeaderText="Sr.No"> 
              </asp:BoundField>
              <asp:BoundField DataField="MedName" HeaderText="Medicine Name">
              </asp:BoundField>
              <asp:BoundField DataField="Quantity" HeaderText="Quantity">
              </asp:BoundField>
              <asp:BoundField DataField="Rate" HeaderText="Rate">
              </asp:BoundField>
              <asp:BoundField DataField="Total" HeaderText="Total">
              </asp:BoundField>
              <asp:BoundField DataField="GrandTotal" HeaderText="Grand Total">
              </asp:BoundField>
          </Columns>
          
      </asp:GridView>
    </div>
                  <%--<div class="col-md-4">
  <label class="form-label" for="basic-default-message">Total Amount</label>            
<asp:TextBox ID="txtTotalAmt" runat="server" cssClass="form-control"></asp:TextBox>    
 </div>--%>
      <!-- prescription -->
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Prescription]"></asp:SqlDataSource>
       <div class="card mb-3">
       <h5 class="card-header">Prescription History</h5>
    <div class="table-responsive text-nowrap">
        <asp:GridView ID="GridView1" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="SrNo" DataSourceID="SqlDataSource1" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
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
<!-- end prescription -->
                </div>
            </div>
          </div>
        </div>
        <!-- / Content -->
</div>

</asp:Content>
