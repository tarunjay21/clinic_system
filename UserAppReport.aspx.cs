using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class UserAppReport : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string patientName = GetLoginPName();
                if(!string.IsNullOrEmpty(patientName) )
                {
                    LoadReportForPatient(patientName);
                }
                else
                {
                    Response.Redirect("SignIn1.aspx");
                }
            }
        }

        private string GetLoginPName()
        {
            return Session["Email"] as string;
        }

        private void LoadReportForPatient(string patientName)
        {
          
            SqlDataAdapter da = new SqlDataAdapter("select * from appointment where PEmail=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", patientName);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ReportViewer1.LocalReport.DataSources.Clear();
            Microsoft.Reporting.WebForms.ReportDataSource rd = new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", ds.Tables[0]);


            ReportViewer1.LocalReport.ReportPath = Server.MapPath("ReportAppoint.rdlc");
            ReportViewer1.LocalReport.DataSources.Add(rd);
            ReportViewer1.LocalReport.Refresh();
        }
    }
}