using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class MyProfile : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Email"] != null)
            {
                if (!IsPostBack)
                {
                    SqlDataAdapter da = new SqlDataAdapter("select name,email,password from users where email=@i1", con);
                    da.SelectCommand.Parameters.AddWithValue("@i1", Session["Email"].ToString());
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        txtUserName.Text = dt.Rows[0]["name"].ToString();
                        txtEmail.Text = dt.Rows[0]["email"].ToString();
                        txtPass.Text = dt.Rows[0]["password"].ToString();

                    }
                    //Label1.Text = Session["Email"].ToString();
                    //Label2.Text = Session["UserType"].ToString();
                }
            }
            else
            {
                Response.Redirect("MyProfile.aspx");
            }
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {

                SqlCommand cmd = new SqlCommand("update users set name=@i1, email=@i2 where password=@i3", con);
               
                cmd.Parameters.AddWithValue("@i1", txtUserName.Text);
                cmd.Parameters.AddWithValue("@i2", txtEmail.Text);
                cmd.Parameters.AddWithValue("@i3", txtPass.Text);


                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Edited__!')</script>");
                }
                else
                {
                    Response.Write("<script>alert('Information Not Updated__!')</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message.ToString());
            }
            finally
            {
                con.Close();
            }
        }

       
    }
}