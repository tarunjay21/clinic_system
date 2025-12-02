<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="ExpiryReport.aspx.cs" Inherits="Clinic_mang_System.ExpiryReport" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="card-body">
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt" Height="464px" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="977px">
        <LocalReport ReportPath="ExpiryMedicine.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="ObjectDataSource1" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>
        </div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData" TypeName="Clinic_mang_System.myprojectDataSetTableAdapters.Medicine1TableAdapter"></asp:ObjectDataSource>
</asp:Content>
