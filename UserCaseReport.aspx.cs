using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_mang_System
{
    public partial class UserCaseReport : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {
          if (!IsPostBack)
          {
                if (Session["Email"] != null)
                {
                    SqlDataAdapter da = new SqlDataAdapter("select Name from PData where Email=@i1", con);
                    da.SelectCommand.Parameters.AddWithValue("@i1", Session["Email"].ToString());
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        dt.Rows[0]["Name"].ToString();
                        
                    }


                    string patientName = dt.Rows[0]["Name"].ToString(); 
                    if (!string.IsNullOrEmpty(patientName))
                    {
                        LoadReportForPatient(patientName);
                    }
                    else
                    {
                        Response.Redirect("SignIn1.aspx");
                    }
                }
                else
                {
                    Response.Redirect("SignIn1.aspx");
                }
            }
        }

        private void LoadReportForPatient(string patientName)
        {

            SqlDataAdapter da = new SqlDataAdapter("select * from casepaper where PatientName=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", patientName);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ReportViewer1.LocalReport.DataSources.Clear();
            Microsoft.Reporting.WebForms.ReportDataSource rd = new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", ds.Tables[0]);


            ReportViewer1.LocalReport.ReportPath = Server.MapPath("Casepaper.rdlc");
            ReportViewer1.LocalReport.DataSources.Add(rd);
            ReportViewer1.LocalReport.Refresh();
        }
    }
}