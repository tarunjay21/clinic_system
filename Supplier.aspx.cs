using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;

namespace Clinic_mang_System
{
    public partial class Supplier : System.Web.UI.Page
    {
       SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int Id = 1;
                SqlDataAdapter da = new SqlDataAdapter("select Max(Id) as MaxId from supplier", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
                {
                    Id = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtSupId.Text = Id.ToString();
               
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                
                SqlCommand cmd = new SqlCommand("insert into supplier values (@i1,@i2,@i3,@i4,@i5,@i6)", con);
                cmd.Parameters.AddWithValue("@i1", txtSupId.Text);
                cmd.Parameters.AddWithValue("@i2", txtSupName.Text);
                cmd.Parameters.AddWithValue("@i3", txtEntDate.Text);
                cmd.Parameters.AddWithValue("@i4", txtAddress.Text);
                cmd.Parameters.AddWithValue("@i5", txtOwnerName.Text);
                cmd.Parameters.AddWithValue("@i6", txtContact.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Information Saved__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
                    callId();
                }
                else
                {
                    Response.Write("<script>alert('Information Not Saved__!')</script>");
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

        private void ClearAll()
        {
            txtSupId.Text = "";
            txtSupName.Text = "";
            txtEntDate.Text = "";
            txtAddress.Text = "";
            txtOwnerName.Text = "";
            txtContact.Text = "";
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                
                SqlCommand cmd = new SqlCommand("update supplier set name=@i2, EntryDate=@i3, address=@i4, OwnerName=@i5, contact=@i6 where id=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtSupId.Text);
                cmd.Parameters.AddWithValue("@i2", txtSupName.Text);
                cmd.Parameters.AddWithValue("@i3", txtEntDate.Text);
                cmd.Parameters.AddWithValue("@i4", txtAddress.Text);
                cmd.Parameters.AddWithValue("@i5", txtOwnerName.Text);
                cmd.Parameters.AddWithValue("@i6", txtContact.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Information Updated__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
                    callId();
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("delete from supplier where id=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtSupId.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Information Deleted__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
                    callId();
                }
                else
                {
                    Response.Write("<script>alert('Information Not Deleted__!')</script>");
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

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSupId.Text = GridView1.SelectedRow.Cells[1].Text.ToString(); 
            txtSupName.Text = GridView1.SelectedRow.Cells[2].Text.ToString();
            txtEntDate.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[3].Text.ToString()).ToString("yyyy-MM-dd");
            txtAddress.Text = GridView1.SelectedRow.Cells[4].Text.ToString(); 
            txtOwnerName.Text = GridView1.SelectedRow.Cells[5].Text.ToString();
            txtContact.Text = GridView1.SelectedRow.Cells[6].Text.ToString(); 
        }
        public void callId()
        {
            int Id = 1;
            SqlDataAdapter da = new SqlDataAdapter("select Max(Id) as MaxId from supplier", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                Id = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }
            txtSupId.Text = Id.ToString();
        }
    }
}