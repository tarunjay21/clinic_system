using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace Clinic_mang_System
{
    public partial class firstcontent : System.Web.UI.Page                
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)               
        {                                                       
            //if (Session["Email"] != null)
            //{
            //    Label1.Text = "hello " + Session["Email"].ToString();    
            //}
            //else
            //{
            //    Response.Redirect("SignIn.aspx");
            //}

            if (!IsPostBack)
            {
                int ItemId = 1;
                SqlDataAdapter da1 = new SqlDataAdapter("select Max(ItemId) as MaxId from medicine", con);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                if (dt1.Rows.Count > 0 && dt1.Rows[0][0].ToString() != "")
                {
                    ItemId = Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtItemId.Text = ItemId.ToString();
                getSupplierList();
            }
        }
        void getSupplierList()
        {
            SqlDataAdapter da = new SqlDataAdapter("select Name from supplier",con);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            if(dataTable.Rows.Count > 0)
            {
                DropDownList1.Items.Clear();
                for(int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DropDownList1.Items.Add(dataTable.Rows[i]["Name"].ToString());  
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)  
        {
            try
            {
                SqlCommand cmd = new SqlCommand("insert into medicine values (@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8,@i9,@i10,@i11,@i12,@i13)", con);
                cmd.Parameters.AddWithValue("@i1", txtItemId.Text);
                cmd.Parameters.AddWithValue("@i2", txtEntryDate.Text);
                cmd.Parameters.AddWithValue("@i3", DropDownCategory.Text);    
                cmd.Parameters.AddWithValue("@i4", txtItemName.Text);
                cmd.Parameters.AddWithValue("@i5", txtMfg.Text);
                cmd.Parameters.AddWithValue("@i6", txtBatchNo.Text);
                cmd.Parameters.AddWithValue("@i7", txtPurRate.Text);
                cmd.Parameters.AddWithValue("@i8", txtSaleRate.Text);
                cmd.Parameters.AddWithValue("@i9", txtMRP.Text);
                cmd.Parameters.AddWithValue("@i10", txtExpDate.Text);
                cmd.Parameters.AddWithValue("@i11", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@i12", txtOpnStock.Text);
                cmd.Parameters.AddWithValue("@i13", txtROL.Text);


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
            txtItemId.Text = "";
            txtEntryDate.Text = "";
            DropDownCategory.Text = "";
            txtItemName.Text = "";
            txtMfg.Text = "";
            txtBatchNo.Text = "";
            txtPurRate.Text = "";
            txtSaleRate.Text = "";
            txtMRP.Text = "";
            txtExpDate.Text = "";
            DropDownList1.SelectedIndex = 0;
            txtOpnStock.Text = "";
            txtROL.Text = "";
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtItemId.Text = GridView1.SelectedRow.Cells[1].Text.ToString();     
            txtEntryDate.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[2].Text.ToString()).ToString("yyyy-MM-dd");
            DropDownCategory.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
            txtItemName.Text = GridView1.SelectedRow.Cells[4].Text.ToString();
            txtMfg.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[5].Text.ToString()).ToString("yyyy-MM-dd");
            txtBatchNo.Text = GridView1.SelectedRow.Cells[6].Text.ToString();
            txtPurRate.Text = GridView1.SelectedRow.Cells[7].Text.ToString();
            txtSaleRate.Text = GridView1.SelectedRow.Cells[8].Text.ToString();
            txtMRP.Text = GridView1.SelectedRow.Cells[9].Text.ToString();
            txtExpDate.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[10].Text.ToString()).ToString("yyyy-MM-dd");
            DropDownList1.Text = GridView1.SelectedRow.Cells[11].Text.ToString();
            txtOpnStock.Text = GridView1.SelectedRow.Cells[12].Text.ToString();
            txtROL.Text = GridView1.SelectedRow.Cells[13].Text.ToString();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != "")
            {
                try
                {
                    SqlDataAdapter da = new SqlDataAdapter("select * from medicine where ItemId like '%" + txtSearch.Text + "%' OR itemName like '%" + txtSearch.Text + "%'", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSourceID = null;
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                catch (Exception ex)
                {
                    Response.Write(ex.Message.ToString());
                }

            }
        }
        public void callId()
        {
            int ItemId = 1;
            SqlDataAdapter da1 = new SqlDataAdapter("select Max(ItemId) as MaxId from medicine", con);
            DataTable dt1 = new DataTable();
            da1.Fill(dt1);
            if (dt1.Rows.Count > 0 && dt1.Rows[0][0].ToString() != "")
            {
                ItemId = Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }
            txtItemId.Text = ItemId.ToString();
        }
            
    }
}