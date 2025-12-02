using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class User_register : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                int success = 0;

                SqlCommand cmd = new SqlCommand("insert into PData values (@i1,@i2,@i3)", conn);
   
                cmd.Parameters.AddWithValue("@i1", txtUserName.Text);
                cmd.Parameters.AddWithValue("@i2", txtEmail.Text);
                //cmd.Parameters.AddWithValue("@i3", txtPass.Text);
                cmd.Parameters.AddWithValue("@i3", txtConfirmPass.Text);
                //cmd.Parameters.AddWithValue("@i5", txtContact.Text);

                conn.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    //Label5.Text = "Record Added!";
                    Response.Write("<script>alert('Registration Successfull_!')</script>");

                    txtUserName.Text = "";
                    txtEmail.Text = "";
                    //txtPass.Text = "";
                    txtConfirmPass.Text = "";
                    //txtContact.Text = "";
                }
                else
                {
                    //Label5.Text = "Record Not Added!";
                    Response.Write("<script>alert('Registration Failed_!')</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
            finally
            {
                conn.Close();
            }
        }
    }
}