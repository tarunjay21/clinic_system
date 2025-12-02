using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Drawing;


namespace Clinic_mang_System
{
    public partial class Login : System.Web.UI.Page
    {                
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        protected void Page_Load(object sender, EventArgs e) 
        {
            
        }
       
        protected void btnSignIN_Click(object sender, EventArgs e)
        {              
            SqlDataAdapter da = new SqlDataAdapter("select * from users where Email=@i2 and Password=@i3", conn);
            da.SelectCommand.Parameters.AddWithValue("@i2", txtUserName.Text); 
            da.SelectCommand.Parameters.AddWithValue("@i3", txtPass.Text);
            
            DataTable dt = new DataTable();  
            da.Fill(dt);

            //string utype = DropDownList1.SelectedItem.Text;
            if (dt.Rows.Count > 0)
            {

                if (dt.Rows[0]["UserType"].ToString() == "Doctor") 
                {
                    // Response.Write("You are login as " + dt.Rows[0][1]);

                    Response.Write("Login Success!");
                    Session["Email"] = txtUserName.Text;
                    Session["UserType"] = "Doctor";
                    //DropDownList1.SelectedIndex = 0;
                    txtUserName.Text = "";
                    txtPass.Text = "";

                    Response.Redirect("DoctorDashboard.aspx");
                    //string msg = "Hello" + txtUserName.Text;
                }
                else if (dt.Rows[0]["UserType"].ToString() == "Receptionist")
                {
                    Response.Write("Login Success!");
                    Session["Email"] = txtUserName.Text;
                    Session["UserType"] = "Receptionist";
                    //DropDownList1.SelectedIndex = 0;
                    txtUserName.Text = "";
                    txtPass.Text = "";

                    Response.Redirect("ReceptDashboard.aspx");

                }
                else if(dt.Rows[0]["UserType"].ToString() == "Medical")
                {
                    Response.Write("Login Success!");
                    Session["Email"] = txtUserName.Text;
                    Session["UserType"] = "Medical";
                    //DropDownList1.SelectedIndex = 0;
                    txtUserName.Text = "";
                    txtPass.Text = "";

                    Response.Redirect("MedicalDashboard.aspx");

                }
                //    {
                //    Response.Write("Wrong User__!");
                //}  
                //if (Session["Email"] == null)
                //{
                //    Response.Redirect("SignIn.aspx");
                //}

            }
            else
            {
                Response.Write("<script>alert('Your Username or Password is Incorrect_!')</script>");

            }

        }
    }
}