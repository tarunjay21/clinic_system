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
    public partial class master1 : System.Web.UI.MasterPage
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["Email"] != null)
            {
                SqlDataAdapter da = new SqlDataAdapter("select name from PData where email=@i1", con);
                da.SelectCommand.Parameters.AddWithValue("@i1", Session["Email"].ToString());
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Label1.Text = dt.Rows[0]["name"].ToString();
                    // Label2.Text = dt.Rows[0]["UserType"].ToString();
                }
                //Label1.Text = Session["Email"].ToString();
                //Label2.Text = Session["UserType"].ToString();
                Label2.Text = "WELCOME  " + dt.Rows[0]["name"].ToString();
            }
            else
            {
                Response.Redirect("SignIn.aspx");
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("SignIn1.aspx");
        }
    }
}