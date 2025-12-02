using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using Microsoft.Reporting.WinForms;

namespace Clinic_mang_System
{
    public partial class Bill : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select t1.PCode,t1.PName,t1.Date,t2.* from MedSale2 t1 left join MedSale t2 on t1.BillNo=t2.BillNo where t1.BillNo=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1",TextBox1.Text);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ReportViewer1.LocalReport.DataSources.Clear();
            Microsoft.Reporting.WebForms.ReportDataSource rd = new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", ds.Tables[0]);

            
            ReportViewer1.LocalReport.ReportPath = Server.MapPath("ReportBill.rdlc");
            ReportViewer1.LocalReport.DataSources.Add(rd);
            ReportViewer1.LocalReport.Refresh();
            
        }

        //protected void Button2_Click(object sender, EventArgs e)
        //{
        //    SqlDataAdapter da = new SqlDataAdapter("select t1.PCode,t1.PName,t1.Date,t2.* from MedSale2 t1 left join MedSale t2 on t1.BillNo=t2.BillNo where t1.BillNo=@i1", con);
        //    da.SelectCommand.Parameters.AddWithValue("@i1", TextBox1.Text);
        //    DataSet ds = new DataSet();
        //    da.Fill(ds);
         
        //    ReportViewer1.LocalReport.DataSources.Clear();
        //    Microsoft.Reporting.WebForms.ReportDataSource rd = new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", ds.Tables[0]);


        //    ReportViewer1.LocalReport.ReportPath = Server.MapPath("ReportBill.rdlc");
        //    ReportViewer1.LocalReport.DataSources.Add(rd);
        //    ReportViewer1.LocalReport.Refresh();

        //    //Microsoft.Reporting.WebForms.ReportViewer reportViewer = new Microsoft.Reporting.WebForms.ReportViewer();
        //    //reportViewer.LocalReport.ReportPath="ReportBill.rdlc";
        //    //reportViewer.LocalReport.DataSources.Add(rd);
        //    //Microsoft.Reporting.WebForms.LocalReport lr = reportViewer.LocalReport;
        //    //lr.PrintToPrinter = "ReportBill.rdlc";


    
        //}
    }
}