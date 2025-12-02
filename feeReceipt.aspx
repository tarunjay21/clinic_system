<%@ Page Title="" Language="C#" MasterPageFile="~/Doctor.Master" AutoEventWireup="true" CodeBehind="feeReceipt.aspx.cs" Inherits="Clinic_mang_System.feeReceipt" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="card-body">
    <div class="row">
        <div class="col-md-4">
            <asp:Label ID="Label1" runat="server" Text="Date"></asp:Label>
            <asp:TextBox ID="TextBox1" cssClass="form-control" runat="server" TextMode="Date"></asp:TextBox>
            <asp:Button ID="Button1" cssClass="btn btn-primary" runat="server" Text="Show" OnClick="Button1_Click"/>
         
        </div>
        </div>

        <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt" Height="431px" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="800px">
            <LocalReport ReportPath="ReportFees.rdlc">
                <DataSources>
                    <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="DataSet1" />
                </DataSources>
            </LocalReport>
        </rsweb:ReportViewer>
        </div>
        <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData" TypeName="Clinic_mang_System.myprojectDataSetTableAdapters.TreatmentTableAdapter"></asp:ObjectDataSource>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    
</asp:Content>
