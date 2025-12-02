using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;
using System.Xml.Linq;

namespace Clinic_mang_System
{
        
    public partial class SignUp : System.Web.UI.Page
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
                
                SqlCommand cmd = new SqlCommand("insert into users values (@i1,@i2,@i3,@i4)", conn);
                cmd.Parameters.AddWithValue("@i1", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@i2", txtUserName.Text);
                cmd.Parameters.AddWithValue("@i3", txtEmail.Text);
                //cmd.Parameters.AddWithValue("@i3", txtPass.Text);
                cmd.Parameters.AddWithValue("@i4", txtConfirmPass.Text);
                //cmd.Parameters.AddWithValue("@i5", txtContact.Text);

                conn.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    //Label5.Text = "Record Added!";
                    Response.Write("Registered Successfully_!");
                    DropDownList1.SelectedIndex = 0;
                    txtUserName.Text = "";
                    txtEmail.Text = "";
                    //txtPass.Text = "";
                    txtConfirmPass.Text = "";
                    //txtContact.Text = "";
                }
                else
                {
                    //Label5.Text = "Record Not Added!";
                    Response.Write("Registration Failed__!");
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