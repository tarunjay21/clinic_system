using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class MedicineSale : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        DataTable dt;
        Int64 totalRate;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                dt = new DataTable();
                dt.Columns.Add("SrNo");
                dt.Columns.Add("MedName");
                dt.Columns.Add("Quantity");
                dt.Columns.Add("Rate");
                dt.Columns.Add("Total");
                Session["data"] = dt;
                txtSrNo.Text = "1";

             
                    int BillNo = 1;
                    SqlDataAdapter da1 = new SqlDataAdapter("select Max(BillNo) as MaxId from MedSale", con);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);
                    if (dt1.Rows.Count > 0 && dt1.Rows[0][0].ToString() != "")
                    {
                       BillNo = Convert.ToInt32(dt1.Rows[0][0].ToString()) + 1;
                    }
                    else
                    {

                    }
                    txtBillNo.Text = BillNo.ToString();
             
            }
            txtDate.Text = DateTime.Now.ToString("yyyy-MM-dd").ToString();

            //fillGrid();
        }
       
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            dt = (DataTable)Session["data"];
            DataRow dr;
            dr = dt.NewRow();   
            if(dt.Rows.Count>0 )
            {
                dr["SrNo"] = txtSrNo.Text;
                dr["MedName"] = txtMedName.Text;
                dr["Quantity"] = txtQty.Text;
                dr["Rate"] = txtRate.Text;
                totalRate = Convert.ToInt64(txtQty.Text) * Convert.ToInt64(txtRate.Text);
                dr["Total"] = totalRate.ToString();
            }
            else
            {
                dr["SrNo"] = txtSrNo.Text;
                dr["MedName"] = txtMedName.Text;
                dr["Quantity"] = txtQty.Text;
                dr["Rate"] = txtRate.Text;
                totalRate = Convert.ToInt64(txtQty.Text) * Convert.ToInt64(txtRate.Text);
                dr["Total"] = totalRate.ToString();
            }
            dt.Rows.Add(dr);
            GridView2.DataSource = dt;
            GridView2.DataBind();
            Session["MedicineSale"] = dt;
            txtSrNo.Text = (dt.Rows.Count + 1).ToString();
            CalculateSum();
            //if (txtAmount.Text != "0" && txtAmount.Text != "")
            //{
            //    //DataTable dt = new DataTable();
            //    //dt.Rows.Add

            //    //total += int.Parse(txtTotal.Text);
            //    //labelTotalAmount.Text = "Rs. " + total;
            //}
            //else
            //{
            //    //MessageBox.Show("Minimum Quantity need to be 1", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}

        }
        private void CalculateSum()
        {
            Int32 TotalAmount = 0;
            foreach (GridViewRow row in GridView2.Rows)
            {
                TotalAmount = TotalAmount + Convert.ToInt32(row.Cells[4].Text);
            }
            GridView2.FooterRow.Cells[3].Text = "Grand Total";
            GridView2.FooterRow.Cells[4].Text = TotalAmount.ToString();

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPCode.Text = GridView1.SelectedRow.Cells[2].Text.ToString();
            txtPName.Text = GridView1.SelectedRow.Cells[3].Text.ToString();

        }

        protected void txtMedName_TextChanged(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select SaleRate from Medicine where ItemName=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", txtMedName.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                txtRate.Text = dt.Rows[0]["SaleRate"].ToString();
                txtQty.Focus();
            }
            else
            {
                Response.Write("Not found!");
            }
        }

        protected void txtQty_TextChanged(object sender, EventArgs e)
        {
            if(txtRate.Text != "" && txtQty.Text != "")
            {
                txtAmount.Text = (Convert.ToInt32(txtQty.Text) * Convert.ToDouble(txtRate.Text)).ToString();
                txtAmount.Focus();
            }
        }

        protected void btnAdd1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert into MedSale2 values (@i1,@i2,@i3,@i4)", con);
                cmd.Parameters.AddWithValue("@i1", txtBillNo.Text);
                cmd.Parameters.AddWithValue("@i2", System.DateTime.Today.Date);
                cmd.Parameters.AddWithValue("@i3", txtPCode.Text);
                cmd.Parameters.AddWithValue("@i4", txtPName.Text);
                success = cmd.ExecuteNonQuery();
                con.Close();
                con.Open();
                if (success > 0)
                {
                    int count = 0;
                    for (int i=0;i<GridView2.Rows.Count;i++)   
                    {
                        cmd = new SqlCommand("insert into MedSale values (@i1,@i2,@i3,@i4,@i5,@i6,@i7)", con);
                        cmd.Parameters.AddWithValue("@i1", txtBillNo.Text);       
                        cmd.Parameters.AddWithValue("@i2", GridView2.Rows[i].Cells[0].Text);
                        cmd.Parameters.AddWithValue("@i3", GridView2.Rows[i].Cells[1].Text);
                        cmd.Parameters.AddWithValue("@i4", GridView2.Rows[i].Cells[2].Text);
                        cmd.Parameters.AddWithValue("@i5", GridView2.Rows[i].Cells[3].Text);
                        cmd.Parameters.AddWithValue("@i6", GridView2.Rows[i].Cells[4].Text);
                        cmd.Parameters.AddWithValue("@i7", GridView2.FooterRow.Cells[4].Text);           
                        int s = cmd.ExecuteNonQuery();
                        if(s>0)
                        {
                            count++;
                        }
                    }
                    if(count==GridView2.Rows.Count)
                    {
                        Response.Write("<script>alert('Details Added__!')</script>");
                        fillGrid();
                        txtDate.Text = "";
                        txtPCode.Text = "";
                        txtPName.Text = "";
                        txtMedName.Text = "";
                        txtRate.Text = "";
                        txtQty.Text = "";
                        txtAmount.Text = "";
                        
                    }
                }
                //foreach (GridViewRow row in GridView2.Rows)
                //{
                //    SqlCommand cmd = new SqlCommand("insert into MedicineSale values (@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8,@i9)", con);
                //    cmd.Parameters.AddWithValue("@i1", txtBillNo.Text);
                //    cmd.Parameters.AddWithValue("@i2", txtPCode.Text);
                //    cmd.Parameters.AddWithValue("@i3", txtPName.Text);
                //    cmd.Parameters.AddWithValue("@i4", row.Cells[0].Text);
                //    cmd.Parameters.AddWithValue("@i5", row.Cells[1].Text);
                //    cmd.Parameters.AddWithValue("@i6", row.Cells[2].Text);
                //    cmd.Parameters.AddWithValue("@i7", row.Cells[3].Text);
                //    cmd.Parameters.AddWithValue("@i8", row.Cells[4].Text);
                //    cmd.Parameters.AddWithValue("@i9", GridView2.FooterRow.Cells[4].Text);

                //    con.Open();
                //    success = cmd.ExecuteNonQuery();
                //    if (success > 0)
                //    {
                //        Response.Write("<script>alert('Details Added__!')</script>");
                //        //GridView1.DataBind();
                //        //ClearAll();
                //    }
                //    else
                //    {
                //        Response.Write("<script>alert('Details Not Added__!')</script>");
                //    }
                //}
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

        public void fillGrid()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("select t1.PCode,t1.PName,t1.Date,t2.* from MedSale2 t1 left join MedSale t2 on t1.BillNo=t2.BillNo where t1.PCode=@i1", con);
                DataTable dt = new DataTable();
                da.SelectCommand.Parameters.AddWithValue("@i1", txtPCode.Text);          
                da.Fill(dt);                                                       
                GridView3.DataSourceID = null;
                GridView3.DataSource = dt;
                GridView3.DataBind();
            }
            catch (Exception ex)
            {

            }
        }

        //protected void txtPCode_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        SqlDataAdapter da = new SqlDataAdapter("select t1.PCode,t1.PName,t2.* from MedSale2 t1 left join MedSale t2 on t1.BillNo=t2.BillNo where t1.PCode=@i1", con);
        //        DataTable dt = new DataTable();
        //        da.SelectCommand.Parameters.AddWithValue("@i1", txtPCode.Text);
        //        da.Fill(dt);
        //        GridView3.DataSourceID = null;
        //        GridView3.DataSource = dt;
        //        GridView3.DataBind();
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}
    }
}