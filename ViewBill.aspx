<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="ViewBill.aspx.cs" Inherits="Clinic_mang_System.ViewBill" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

        <!-- Content -->
        
        <div class="container-xxl flex-grow-1 container-p-y">
          <h4 class="fw-bold py-3 mb-4"><span class="text-muted fw-light">Info/</span>View Bills</h4>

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
          <%--<asp:SqlDataSource runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT DISTINCT * FROM [Treatment] ORDER BY [EntryCode] DESC"></asp:SqlDataSource>--%>
         <div class="table-responsive text-nowrap">

             <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:myprojectConnectionString %>" SelectCommand="SELECT * FROM [MedSale] ORDER BY [BillNo] DESC"></asp:SqlDataSource>
             <asp:GridView ID="GridView1" runat="server" cssClass="table table-hover" AutoGenerateColumns="False" DataKeyNames="BillNo,SrNo" DataSourceID="SqlDataSource1">
                 <Columns>
                     <asp:BoundField DataField="BillNo" HeaderText="BillNo" ReadOnly="True" SortExpression="BillNo" />
                     <asp:BoundField DataField="SrNo" HeaderText="SrNo" ReadOnly="True" SortExpression="SrNo" />
                     <asp:BoundField DataField="MedName" HeaderText="MedName" SortExpression="MedName" />
                     <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                     <asp:BoundField DataField="Rate" HeaderText="Rate" SortExpression="Rate" />
                     <asp:BoundField DataField="Total" HeaderText="Total" SortExpression="Total" />
                     <asp:BoundField DataField="GrandTotal" HeaderText="GrandTotal" SortExpression="GrandTotal" />
                 </Columns>
             </asp:GridView>
             </div>
      </div>
      </div>
      </div>

    </div>
<!-- / Content -->
</div>
</asp:Content>
