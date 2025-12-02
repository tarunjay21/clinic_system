using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class PatientHistory : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")                                          
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("select * from treatment where PatientCode like '%" + txtSearch.Text + "%' OR PatientName like '%" + txtSearch.Text + "%'", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSourceID = null;
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message.ToString());
                }

            }
        }
    }
}