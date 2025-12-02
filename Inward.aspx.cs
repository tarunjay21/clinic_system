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
    public partial class Inward : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int InwardNo = 1;
                SqlDataAdapter da1 = new SqlDataAdapter("select Max(InwardNo) as MaxId from inward", con);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                if (dt1.Rows.Count > 0 && dt1.Rows[0][0].ToString() != "")
                {
                    InwardNo = Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtInwardNo.Text = InwardNo.ToString();

                getSupplierList();
            }
        }

        void getSupplierList()
        {
            SqlDataAdapter da = new SqlDataAdapter("select Name from supplier", con);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                DropDownList1.Items.Clear();
                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DropDownList1.Items.Add(dataTable.Rows[i]["Name"].ToString());
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("insert into inward values (@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8,@i9,@i10,@i11,@i12,@i13)", con);
                cmd.Parameters.AddWithValue("@i1", txtInwardNo.Text);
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
                cmd.Parameters.AddWithValue("@i12", txtQtyInward.Text);
                cmd.Parameters.AddWithValue("@i13", txtROLX.Text);


                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Information Saved__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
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
            txtInwardNo.Text = "";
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
            txtQtyInward.Text = "";
            txtROLX.Text = "";
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtInwardNo.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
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
            txtQtyInward.Text = GridView1.SelectedRow.Cells[12].Text.ToString();
            txtROLX.Text = GridView1.SelectedRow.Cells[13].Text.ToString();
        }

        protected void txtItemName_TextChanged(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select EntryDate,ItemCategory,MfgDate,BatchNo,PurchaseRate,SaleRate,MRP,ExpiryDate,SupplierName from medicine where ItemName=@i1",con);
            da.SelectCommand.Parameters.AddWithValue("@i1", txtItemName.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if(dt.Rows.Count > 0)
            {
                txtEntryDate.Text = dt.Rows[0]["EntryDate"].ToString();
                DropDownCategory.Text = dt.Rows[0]["ItemCategory"].ToString();
                txtMfg.Text = dt.Rows[0]["MfgDate"].ToString();
                txtBatchNo.Text = dt.Rows[0]["BatchNo"].ToString();
                txtPurRate.Text = dt.Rows[0]["PurchaseRate"].ToString();
                txtSaleRate.Text = dt.Rows[0]["SaleRate"].ToString();
                txtMRP.Text = dt.Rows[0]["MRP"].ToString();
                txtExpDate.Text = dt.Rows[0]["ExpiryDate"].ToString();
                DropDownList1.Text = dt.Rows[0]["SupplierName"].ToString();
            }
            else
            {
                Response.Write("<script>alert('Not Found!')</script>");
            }
        }
    }
}