using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Runtime.InteropServices.ComTypes;
using static Guna.UI2.Native.WinApi;

namespace Clinic_mang_System
{
    public partial class Appointment : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int Id = 1;
                SqlDataAdapter da = new SqlDataAdapter("select Max(Id) as MaxId from appointment", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
                {
                    Id = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtBookId.Text = Id.ToString();

              
            }
        }
        protected void btnCheck_Click(object sender, EventArgs e)
        {
           
            findAvailableTable();
            RadioButtonList1.Visible = true;

        }

        private void findAvailableTable()
        {

            
            SqlCommand cmd = new SqlCommand("select DISTINCT time from appointment where date=@i1", con);
            
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.SelectCommand.Parameters.AddWithValue("@i1",txtDate.Text);
            da.Fill(ds);
            if (ds.Tables[0].Rows.Count > 0)
            {
                //RadioButtonList1.Items.Clear();
               // Response.Write("Available Time Slots are Given Below");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {


                    RadioButtonList1.Items.Remove(RadioButtonList1.Items.FindByValue(dr["time"].ToString()));

                }
                if (RadioButtonList1.Items.Count == 0)
                {
                
                    Response.Write("<script>alert('No Slots Available to Book..')</script>");

                }

            }
            else
            {
                
                Response.Write("<script>alert('Available Time Slots are Given Below..')</script>");
            }
            con.Close();
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("insert into appointment values (@i1,@i2,@i3,@i4,@i5)", con);
                cmd.Parameters.AddWithValue("@i1", txtBookId.Text);
                cmd.Parameters.AddWithValue("@i2", txtName.Text);
                cmd.Parameters.AddWithValue("@i3", txtEmail.Text);       
                cmd.Parameters.AddWithValue("@i4", txtDate.Text);
                cmd.Parameters.AddWithValue("@i5", RadioButtonList1.Text);
                


                con.Open();
                success = cmd.ExecuteNonQuery();                              
                if (success > 0)
                {
                    //Response.Write("Number " + RadioButtonList1.SelectedItem.Text + "has been booked!");
                    Response.Write("<script>alert('Appointment Booked__!')</script>");
                    //GridView1.DataBind();
                    txtBookId.Text = "";
                    txtName.Text = "";
                    txtEmail.Text = "";
                    txtDate.Text = "";
                


                }
                else
                {
                    Response.Write("<script>alert('Unable to Book Appointment__!')</script>");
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