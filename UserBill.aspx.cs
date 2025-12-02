using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class UserBill : System.Web.UI.Page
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

            SqlDataAdapter da = new SqlDataAdapter("select t1.PCode,t1.PName,t1.Date,t2.* from MedSale2 t1 left join MedSale t2 on t1.BillNo=t2.BillNo where t1.PName=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", patientName);
            DataSet ds = new DataSet();
            da.Fill(ds);

            ReportViewer1.LocalReport.DataSources.Clear();
            Microsoft.Reporting.WebForms.ReportDataSource rd = new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", ds.Tables[0]);


            ReportViewer1.LocalReport.ReportPath = Server.MapPath("ReportBill.rdlc");
            ReportViewer1.LocalReport.DataSources.Add(rd);
            ReportViewer1.LocalReport.Refresh();
        }
    }
}