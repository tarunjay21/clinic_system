<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="Medicine.aspx.cs" Inherits="Clinic_mang_System.firstcontent" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <!-- Content -->
            
            <div class="container-xxl flex-grow-1 container-p-y">
              <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Forms/</span>Medicines</h4>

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
                          <label class="form-label" for="basic-default-email">Item ID</label>
                          <div class="input-group input-group-merge">
                              <asp:TextBox ID="txtItemId" runat="server" cssClass="form-control" ReadOnly="True"></asp:TextBox>
                          </div>
                          <!--<div class="form-text">You can use letters, numbers & periods</div>-->
                        </div>
                              <div class="col-md-4">
                              <label class="form-label" for="basic-default-company">Entry Date</label>
                              <!--<input type="text" class="form-control" id="basic-default-company" placeholder="ACME Inc." />-->
                              <asp:TextBox ID="txtEntryDate" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                             </div>
                         <div class="col-md-4">
                        <label class="form-label" for="basic-default-company">Item Category</label>
                             <asp:DropDownList ID="DropDownCategory" runat="server" cssClass="form-control" AutoPostBack="True">
                                 <asp:ListItem></asp:ListItem>
                                 <asp:ListItem>Tablets</asp:ListItem>
                                 <asp:ListItem>Capsules</asp:ListItem>
                                 <asp:ListItem>Gel</asp:ListItem>
                                 <asp:ListItem>Syrup</asp:ListItem>
                                 <asp:ListItem>Other</asp:ListItem>
                             </asp:DropDownList>
                        </div>
                        
                      </div>

                         <div class="row">
                     <div class="col-md-4">
                    <label class="form-label" for="basic-default-phone">Item Name</label>
                   <asp:TextBox ID="txtItemName" runat="server" cssClass="form-control"></asp:TextBox>
                    </div>
                        <div class="col-md-4">
                          <label class="form-label" for="basic-default-message">Mfg Date</label>
                          <!--<textarea
                            id="basic-default-message"
                            class="form-control"
                            placeholder="Hi, Do you have a moment to talk Joe?"
                          ></textarea>-->
                            <asp:TextBox ID="txtMfg" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                         <div class="col-md-4">
                       <label class="form-label" for="basic-default-phone">Batch No.</label>
                   <asp:TextBox ID="txtBatchNo" runat="server" cssClass="form-control"></asp:TextBox>
                       </div>
                              
                    </div>

                     <div class="row">
                         <div class="col-md-4">
                        <label class="form-label" for="basic-default-phone">Purchase Rate</label>
                        <asp:TextBox ID="txtPurRate" runat="server" cssClass="form-control"></asp:TextBox>
                         </div>
                   <div class="col-md-4">
                   <label class="form-label" for="basic-default-message">Sale Rate</label>
                  <asp:TextBox ID="txtSaleRate" runat="server" cssClass="form-control"></asp:TextBox>
                 </div>
                      <div class="col-md-4">
                    <label class="form-label" for="basic-default-message">MRP</label>
                  <asp:TextBox ID="txtMRP" runat="server" cssClass="form-control"></asp:TextBox>
                   </div>
                        
                    </div>

                        <div class="row">
                  <div class="col-md-4">
                  <label class="form-label" for="basic-default-phone">Expiry Date</label>
                  <asp:TextBox ID="txtExpDate" runat="server" cssClass="form-control" TextMode="Date"></asp:TextBox>
                  </div>
                         <div class="col-md-4">
                         <label class="form-label" for="basic-default-message">Supplier Name</label>
                             <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control"></asp:DropDownList>         
                        </div>
                   <div class="col-md-4">
                  <label class="form-label" for="basic-default-message">OpStock</label>
                  <asp:TextBox ID="txtOpnStock" runat="server" cssClass="form-control"></asp:TextBox>
                  </div>
                   </div>

                  <div class="row">      
                <div class="col-md-4">
                 <label class="form-label" for="basic-default-phone">ROL</label>
               <asp:TextBox ID="txtROL" runat="server" cssClass="form-control"></asp:TextBox>
                </div>
                </div>
                        <br><br>
                      <!-- <center> <button type="submit" class="btn btn-primary">Send</button> </center>-->
                        <center><asp:Button ID="btnSave" runat="server" cssClass="btn btn-primary" Text="Save" Width="88px" OnClick="btnSave_Click" /></center>
                        <br>
                      <!--</form>-->
                        <br>
                        <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Medicine] ORDER BY [ItemId] DESC"></asp:SqlDataSource>
                        
                          <div class="card mb-3">
                          <h5 class="card-header">Medicine Table</h5>
                          <label class="form-label" for="basic-default-phone">Search</label>
                          <div class="input-group input-group-merge"> 
                           <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>   
                       <asp:TextBox ID="txtSearch" runat="server" cssClass="form-control" TextMode="Search" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                           </div>
                          <div class="table-responsive text-nowrap">
                              <br>
                        <asp:GridView ID="GridView1" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="ItemId" DataSourceID="SqlDataSource2" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                            <Columns>
                                <asp:CommandField ShowSelectButton="True" />
                                <asp:BoundField DataField="ItemId" HeaderText="ItemId" ReadOnly="True" SortExpression="ItemId" />
                                <asp:BoundField DataField="EntryDate" HeaderText="EntryDate" SortExpression="EntryDate" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="ItemCategory" HeaderText="ItemCategory" SortExpression="ItemCategory" />
                                <asp:BoundField DataField="ItemName" HeaderText="ItemName" SortExpression="ItemName" />
                                <asp:BoundField DataField="MfgDate" HeaderText="MfgDate" SortExpression="MfgDate" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="BatchNo" HeaderText="BatchNo" SortExpression="BatchNo" />
                                <asp:BoundField DataField="PurchaseRate" HeaderText="PurchaseRate" SortExpression="PurchaseRate" />
                                <asp:BoundField DataField="SaleRate" HeaderText="SaleRate" SortExpression="SaleRate" />
                                <asp:BoundField DataField="MRP" HeaderText="MRP" SortExpression="MRP" />
                                <asp:BoundField DataField="ExpiryDate" HeaderText="ExpiryDate" SortExpression="ExpiryDate" DataFormatString="{0:d}" />
                                <asp:BoundField DataField="SupplierName" HeaderText="SupplierName" SortExpression="SupplierName" />
                                <asp:BoundField DataField="OpStock" HeaderText="OpStock" SortExpression="OpStock" />
                                <asp:BoundField DataField="ROL" HeaderText="ROL" SortExpression="ROL" />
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
