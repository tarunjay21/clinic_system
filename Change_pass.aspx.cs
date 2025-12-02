using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Lifetime;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class Change_pass : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Email"] != null)
            {
                txtName.Text = Session["Email"].ToString();
            }
            else
            {
                Response.Redirect("SignIn.aspx");
            }
        }

        protected void btnChangePass_Click(object sender, EventArgs e)
        {
                   try
                   {
                        int s = 0;
                       
                        SqlCommand cmd = new SqlCommand("update users set Password=@i1 where email=@i2 and Password=@i3", conn);
                        cmd.Parameters.AddWithValue("@i1", txtConfirmPass.Text);
                        cmd.Parameters.AddWithValue("@i2", txtName.Text);
                        cmd.Parameters.AddWithValue("@i3", txtCurrPass.Text);
                        conn.Open();
                        s = cmd.ExecuteNonQuery();
                        
                        //Response.Write("Successful");
                        if (s > 0)
                        {
                            Response.Write("<Script>alert('Password Changed!')</Script>");
                        }
                        else
                        {
                            Response.Write("<Script>alert('Please enter correct current password!')</Script>");
                        }
                  
                   }
                   catch(Exception ex)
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