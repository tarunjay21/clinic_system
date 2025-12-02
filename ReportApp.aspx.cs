using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Reporting.WebForms;

namespace Clinic_mang_System
{
    public partial class ReportApp : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT Id, PName, PEmail, Date, Time FROM Appointment where date=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", TextBox1.Text);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ReportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource rd = new ReportDataSource("DataSet1", ds.Tables[0]);


            ReportViewer1.LocalReport.ReportPath = Server.MapPath("ReportAppoint.rdlc");
            ReportViewer1.LocalReport.DataSources.Add(rd);
            ReportViewer1.LocalReport.Refresh();
        }
    }
}