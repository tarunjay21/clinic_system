using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.Mail;
using System.Net;

namespace Clinic_mang_System
{
    public partial class forgot_pass : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            string email = "";
            string password = "";
            SqlCommand cmd = new SqlCommand("select email, password from users where email=@i1", con);
            cmd.Parameters.AddWithValue("@i1", txtEmail.Text);
            con.Open();
            using (SqlDataReader sdr = cmd.ExecuteReader())
            {

                if (sdr.Read())
                {
                    email = sdr["email"].ToString();
                    password = sdr["password"].ToString();

                }

            }
            con.Close();

            if (!string.IsNullOrEmpty(password))
            {
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress("tarunjay2001@gmail.com");
                msg.To.Add(txtEmail.Text);
                msg.Subject = " Recover your Password";
                msg.Body = ("Your Username is:" + email + "<br/><br/>" + "Your Password is:" + password);
                msg.IsBodyHtml = true;

                SmtpClient smt = new SmtpClient();
                smt.Host = "smtp.gmail.com";
                System.Net.NetworkCredential ntwd = new NetworkCredential();
                ntwd.UserName = "tarunjay2001@gmail.com"; //Your Email ID  
                ntwd.Password = "dhph ybwi jeii mxje"; // Your Password  
                smt.UseDefaultCredentials = true;
                smt.Credentials = ntwd;
                smt.Port = 587;
                smt.EnableSsl = true;
                smt.Send(msg);
                Label1.Text = "Username and Password Sent Successfully";
                Label1.ForeColor = System.Drawing.Color.ForestGreen;
                txtEmail.Text = "";
            }

        }

        protected void LinkButton1_Click(object sender, EventArgs e)   
        {
            Response.Redirect("SignIn.aspx");
        }
    }
}