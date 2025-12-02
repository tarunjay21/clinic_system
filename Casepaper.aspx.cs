using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class Casepaper : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int CasepaperNo = 1001;
                SqlDataAdapter da1 = new SqlDataAdapter("select Max(CasepaperNo) as MaxId from casepaper", con);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                if (dt1.Rows.Count > 0 && dt1.Rows[0][0].ToString() != "")
                {
                    CasepaperNo = Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtCaseNo.Text = CasepaperNo.ToString();

                getPatientCode();
               // getPatientName();
            }

        }
        void getPatientCode() 
        {
            SqlDataAdapter da2 = new SqlDataAdapter("select PCode from Patient", con); 
            DataTable dataTable = new DataTable();  
            da2.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                DropDownList1.Items.Clear();
                DropDownList1.Items.Add("");
                 
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DropDownList1.Items.Add(dataTable.Rows[i]["PCode"].ToString());
                }
            }
        }
        //void getPatientName()
        //{
        //    SqlDataAdapter da3 = new SqlDataAdapter("select Name from patient", con);
        //    DataTable dataTable1 = new DataTable();
        //    da3.Fill(dataTable1);
        //    if (dataTable1.Rows.Count > 0)
        //    {
        //        DropDownList2.Items.Clear();
        //        for (int i = 0; i < dataTable1.Rows.Count; i++)
        //        {
        //            DropDownList2.Items.Add(dataTable1.Rows[i]["Name"].ToString());
        //        }
        //    }
        //}

        protected void btnSave_Click(object sender, EventArgs e)
        {   
            try
            {


                SqlCommand cmd = new SqlCommand("insert into casepaper values (@i1,@i2,@i3,@i4,@i5,@i6)", con);
                cmd.Parameters.AddWithValue("@i1", txtCaseNo.Text);
                cmd.Parameters.AddWithValue("@i2", txtDate.Text);
                cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);    
                cmd.Parameters.AddWithValue("@i4", txtPName.Text);
                cmd.Parameters.AddWithValue("@i5", txtContact.Text);
                cmd.Parameters.AddWithValue("@i6", txtComplaints.Text);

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
            txtCaseNo.Text = "";
            txtDate.Text = "";
            DropDownList1.SelectedIndex = 0;
            txtPName.Text = "";
            txtContact.Text = "";
            txtComplaints.Text = "";
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                SqlCommand cmd = new SqlCommand("update casepaper set Date=@i2, PatientCode=@i3, PatientName=@i4, Contact=@i5, Complaints=@i6 where CasepaperNo=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtCaseNo.Text);
                cmd.Parameters.AddWithValue("@i2", txtDate.Text);
                cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@i4", txtPName.Text);
                cmd.Parameters.AddWithValue("@i5", txtContact.Text);
                cmd.Parameters.AddWithValue("@i6", txtComplaints.Text);      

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

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCaseNo.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
            txtDate.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[2].Text.ToString()).ToString("yyyy-MM-dd");
            DropDownList1.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
            txtPName.Text = GridView1.SelectedRow.Cells[4].Text.ToString();
            txtContact.Text = GridView1.SelectedRow.Cells[5].Text.ToString();
            txtComplaints.Text = GridView1.SelectedRow.Cells[6].Text.ToString();
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select Name from patient where PCode=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList1.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0 ) 
            { 
                txtPName.Text = dt.Rows[0]["Name"].ToString();
            }
            else
            {
                Response.Write("Not found!");
            }
        }
        public void callId()
        {
            int CasepaperNo = 1001;
            SqlDataAdapter da1 = new SqlDataAdapter("select Max(CasepaperNo) as MaxId from casepaper", con);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            if (dt1.Rows.Count > 0 && dt1.Rows[0][0].ToString() != "")
            {
                CasepaperNo = Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }
            txtCaseNo.Text = CasepaperNo.ToString();
        }
    }
}