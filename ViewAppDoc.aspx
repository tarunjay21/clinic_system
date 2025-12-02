<%@ Page Title="" Language="C#" MasterPageFile="~/Doctor.Master" AutoEventWireup="true" CodeBehind="ViewAppDoc.aspx.cs" Inherits="Clinic_mang_System.ViewAppDoc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

        <!-- Content -->
        
        <div class="container-xxl flex-grow-1 container-p-y">
          <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Info/</span>Patient Appointments</h4>

         <!-- Basic Layout -->
      <div class="row">
      <div class="col-12">
      <div class="card mb-4">
 
      <div class="card-body">
           <label class="form-label" for="basic-default-phone">Search</label>
   <div class="input-group input-group-merge"> 
    <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>   
<asp:TextBox ID="txtSearch" runat="server" cssClass="form-control" TextMode="Search" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged" ></asp:TextBox>
    </div>
          <br>
          <div class="table-responsive text-nowrap">

              <asp:GridView ID="GridView1" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource1">
                  <Columns>
                      <asp:BoundField DataField="Id" HeaderText="Id" ReadOnly="True" SortExpression="Id" />
                      <asp:BoundField DataField="PName" HeaderText="PName" SortExpression="PName" />
                      <asp:BoundField DataField="PEmail" HeaderText="PEmail" SortExpression="PEmail" />
                      <asp:BoundField DataField="Date" HeaderText="Date" SortExpression="Date" DataFormatString="{0:d}" />
                      <asp:BoundField DataField="Time" HeaderText="Time" SortExpression="Time" />
                  </Columns>
              </asp:GridView>
              <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT * FROM [Appointment] ORDER BY [Id] DESC"></asp:SqlDataSource>
          </div>
      </div>
      </div>
      </div>

    </div>
<!-- / Content -->
</div>
</asp:Content>
