<%@ Page Title="" Language="C#" MasterPageFile="~/Doctor.Master" AutoEventWireup="true" CodeBehind="PatientHistory.aspx.cs" Inherits="Clinic_mang_System.PatientHistory" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Content -->
        
        <div class="container-xxl flex-grow-1 container-p-y">
          <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Info/</span>Patient History</h4>

         <!-- Basic Layout -->
      <div class="row">
      <div class="col-12">
      <div class="card mb-4">
 
      <div class="card-body">
     <label class="form-label" for="basic-default-phone">Search</label>
   <div class="input-group input-group-merge"> 
    <span class="input-group-text"><i class="bx bx-search fs-4 lh-0"></i></span>   
<asp:TextBox ID="txtSearch" runat="server" cssClass="form-control" TextMode="Search" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
    </div>
          <br>
          <%--<asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Treatment] ORDER BY [EntryCode] DESC"></asp:SqlDataSource>--%>
         <div class="table-responsive text-nowrap">
             <asp:GridView runat="server" ID="GridView1" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="EntryCode" DataSourceID="SqlDataSource1">
                 <Columns>
                     <asp:BoundField DataField="EntryCode" HeaderText="EntryCode" ReadOnly="True" SortExpression="EntryCode" />
                     <asp:BoundField DataField="Date" HeaderText="Date" SortExpression="Date" />
                     <asp:BoundField DataField="CasepaperNo" HeaderText="CasepaperNo" SortExpression="CasepaperNo" />
                     <asp:BoundField DataField="PatientCode" HeaderText="PatientCode" SortExpression="PatientCode" />
                     <asp:BoundField DataField="PatientName" HeaderText="PatientName" SortExpression="PatientName" />
                     <asp:BoundField DataField="Complaints" HeaderText="Complaints" SortExpression="Complaints" />
                     <asp:BoundField DataField="Diagnosis" HeaderText="Diagnosis" SortExpression="Diagnosis" />
                     <asp:BoundField DataField="Tests" HeaderText="Tests" SortExpression="Tests" />
                     <asp:BoundField DataField="Fees" HeaderText="Fees" SortExpression="Fees" />
                 </Columns>
             </asp:GridView>
             <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Treatment] ORDER BY [EntryCode] DESC"></asp:SqlDataSource>
      </div>
          </div>
          </div>
          </div>

        </div>
    <!-- / Content -->
    </div>
</asp:Content>
