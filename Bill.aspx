<%@ Page Title="" Language="C#" MasterPageFile="~/Medical.Master" AutoEventWireup="true" CodeBehind="Bill.aspx.cs" Inherits="Clinic_mang_System.Bill" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=12.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="card-body">
        <div class="row">
            <div class="col-md-4">
                <asp:Label ID="Label1" runat="server" Text="BillNO"></asp:Label>
                <asp:TextBox ID="TextBox1" cssClass="form-control" runat="server"></asp:TextBox>
                <asp:Button ID="Button1" cssClass="btn btn-primary" runat="server" Text="Show" OnClick="Button1_Click" />
                <%--<asp:Button ID="Button2" cssClass="btn btn-primary" runat="server" Text="Print"/>--%>
            </div>
            </div>
<rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" Font-Size="8pt" WaitMessageFont-Names="Verdana" WaitMessageFont-Size="14pt" Width="1037px" Height="505px">
    </rsweb:ReportViewer>
    </div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:ObjectDataSource ID="ObjectDataSource1" runat="server" SelectMethod="GetData" TypeName="Clinic_mang_System.billTableAdapters.MedSale2TableAdapter"></asp:ObjectDataSource>
    
</asp:Content>
