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
    public partial class SignIn1 : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignIN_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from PData where Email=@i2 and Password=@i3", conn);
            da.SelectCommand.Parameters.AddWithValue("@i2", txtUserName.Text);
            da.SelectCommand.Parameters.AddWithValue("@i3", txtPass.Text);

            DataTable dt = new DataTable();
            da.Fill(dt);

            //string utype = DropDownList1.SelectedItem.Text;
            if (dt.Rows.Count > 0)
            {

                    Response.Write("Login Success!");
                    Session["Email"] = txtUserName.Text;
                 
                    //DropDownList1.SelectedIndex = 0;
                    txtUserName.Text = "";
                    txtPass.Text = "";

                    Response.Redirect("PDashboard.aspx");
                    //string msg = "Hello" + txtUserName.Text;
                
              
             }
            else
            {
                    Response.Write("<script>alert('Your Username or Password is Incorrect_!')</script>");

            }
        }
    }
}