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
    public partial class Treatment : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int EntCode = 1;
                SqlDataAdapter da = new SqlDataAdapter("select Max(EntryCode) as MaxId from treatment", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
                {
                    EntCode = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
                }
                else
                {
                                                                                      
                }
                txtEntCode.Text = EntCode.ToString();

                getCaseNo();

                int SrNo = 1;
                SqlDataAdapter da2 = new SqlDataAdapter("select Max(SrNo) as MaxId from prescription", con);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                if (dt2.Rows.Count > 0 && dt2.Rows[0][0].ToString() != "")
                {
                    SrNo = Convert.ToInt32(dt2.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtSrNo.Text = SrNo.ToString();

            }
        }
        void getCaseNo()
        {
            SqlDataAdapter da1 = new SqlDataAdapter("select CasepaperNo from casepaper", con);
            DataTable dataTable = new DataTable();
            da1.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
            {
                DropDownList1.Items.Clear();

                for (int i = 0; i < dataTable.Rows.Count; i++)
                {
                    DropDownList1.Items.Add(dataTable.Rows[i]["CasepaperNo"].ToString());
                }
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string checkboxselect = "";
                for (int i = 0; i < CheckBoxList1.Items.Count; i++)
                {
                    if (CheckBoxList1.Items[i].Selected)
                    {
                        if (checkboxselect == "")
                        {
                            checkboxselect = CheckBoxList1.Items[i].Text;
                        }
                        else
                        {
                            checkboxselect += "," + CheckBoxList1.Items[i].Text;
                        }
                    }
                }

                SqlCommand cmd = new SqlCommand("insert into prescription values (@i1,@i2,@i3,@i4,@i5,@i6)", con);
                cmd.Parameters.AddWithValue("@i1", txtSrNo.Text);
                cmd.Parameters.AddWithValue("@i2", txtPCode1.Text);
                cmd.Parameters.AddWithValue("@i3", txtPName1.Text);
                cmd.Parameters.AddWithValue("@i4", txtMedicine.Text);
                cmd.Parameters.AddWithValue("@i5", checkboxselect);
                cmd.Parameters.AddWithValue("@i6", txtQty.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Added__!')</script>");
                    GridView2.DataBind();
                    ClearAll1();
                }
                else
                {
                    Response.Write("<script>alert('Details Not Added__!')</script>");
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
        private void ClearAll1()
        {
            txtSrNo.Text = "";
            txtPCode1.Text = "";
            txtPName1.Text = "";
            txtMedicine.Text = "";
            // txtDose.Text = "";
            if (CheckBoxList1.Items[0].Selected == true || CheckBoxList1.Items[1].Selected == true || CheckBoxList1.Items[2].Selected == true)
                CheckBoxList1.Items[0].Selected = false;
                CheckBoxList1.Items[1].Selected = false;
                CheckBoxList1.Items[2].Selected = false;
            txtQty.Text = "";
        }
        private void ClearAll()
        {
            txtEntCode.Text = "";
            txtDate.Text = "";
            DropDownList1.SelectedIndex = 0;
            txtPcode.Text = "";
            txtPName.Text = "";
            txtComplaints.Text = "";
            txtDiagnosis.Text = "";
            txtTests.Text = "";
            txtFees.Text = "";
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                string checkboxselect = "";
                for (int i = 0; i < CheckBoxList1.Items.Count; i++)
                {
                    if (CheckBoxList1.Items[i].Selected)
                    {
                        if (checkboxselect == "")
                        {
                            checkboxselect = CheckBoxList1.Items[i].Text;
                        }
                        else
                        {
                            checkboxselect += "," + CheckBoxList1.Items[i].Text;
                        }
                    }
                }

                SqlCommand cmd = new SqlCommand("update prescription set PCode=@i2, PName=@i3, MedicineName=@i4, Dose=@i5, Quantity=@i6 where SrNo=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtSrNo.Text);
                cmd.Parameters.AddWithValue("@i2", txtPCode1.Text);
                cmd.Parameters.AddWithValue("@i3", txtPName1.Text);
                cmd.Parameters.AddWithValue("@i4", txtMedicine.Text);
                cmd.Parameters.AddWithValue("@i5", checkboxselect);
                cmd.Parameters.AddWithValue("@i6", txtQty.Text);



                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Edited__!')</script>");
                    GridView2.DataBind();
                    ClearAll1();
                }
                else
                {
                    Response.Write("<script>alert('Details Not Edited__!')</script>");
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

        protected void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("delete from prescription where SrNo=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtSrNo.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Deleted__!')</script>");
                    GridView2.DataBind();
                    ClearAll1();
                }
                else
                {
                    Response.Write("<script>alert('Details Not Deleted__!')</script>");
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

        

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter("select PatientCode,PatientName,Complaints from casepaper where CasepaperNo=@i1", con);
            da.SelectCommand.Parameters.AddWithValue("@i1", DropDownList1.Text);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)   
            {
                txtPcode.Text = dt.Rows[0]["PatientCode"].ToString();
                txtPName.Text = dt.Rows[0]["PatientName"].ToString();
                txtComplaints.Text = dt.Rows[0]["Complaints"].ToString();                  
                txtPCode1.Text = dt.Rows[0]["PatientCode"].ToString();
                txtPName1.Text = dt.Rows[0]["PatientName"].ToString();
            }
            else
            {
                Response.Write("Not found!");
            }
        }

        protected void btnAdd1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("insert into treatment values (@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8,@i9)", con);
                cmd.Parameters.AddWithValue("@i1", txtEntCode.Text);
                cmd.Parameters.AddWithValue("@i2", txtDate.Text);
                cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@i4", txtPcode.Text);
                cmd.Parameters.AddWithValue("@i5", txtPName.Text);
                cmd.Parameters.AddWithValue("@i6", txtComplaints.Text);
                cmd.Parameters.AddWithValue("@i7", txtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@i8", txtTests.Text);
                cmd.Parameters.AddWithValue("@i9", txtFees.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Added__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
                }
                else
                {
                    Response.Write("<script>alert('Details Not Added__!')</script>");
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

        protected void btnEdit1_Click(object sender, EventArgs e)
        {
            try
            {

                SqlCommand cmd = new SqlCommand("update treatment set Date=@i2, CasepaperNo=@i3, PatientCode=@i4, PatientName=@i5, Complaints=@i6, Diagnosis=@i7, Tests=@i8, Fees=@i9 where EntryCode=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtEntCode.Text);
                cmd.Parameters.AddWithValue("@i2", txtDate.Text);
                cmd.Parameters.AddWithValue("@i3", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@i4", txtPcode.Text);
                cmd.Parameters.AddWithValue("@i5", txtPName.Text);
                cmd.Parameters.AddWithValue("@i6", txtComplaints.Text);
                cmd.Parameters.AddWithValue("@i7", txtDiagnosis.Text);
                cmd.Parameters.AddWithValue("@i8", txtTests.Text);
                cmd.Parameters.AddWithValue("@i9", txtFees.Text);


                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Edited__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
                }
                else
                {
                    Response.Write("<script>alert('Details Not Edited__!')</script>");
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

        protected void btnRemove1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("delete from treatment where EntryCode=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtEntCode.Text);

                con.Open();
                success = cmd.ExecuteNonQuery();
                if (success > 0)
                {
                    Response.Write("<script>alert('Details Deleted__!')</script>");
                    GridView1.DataBind();
                    ClearAll();
                }
                else
                {
                    Response.Write("<script>alert('Details Not Deleted__!')</script>");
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
            txtEntCode.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
            txtDate.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[2].Text.ToString()).ToString("yyyy-MM-dd");
            DropDownList1.Text = GridView1.SelectedRow.Cells[3].Text.ToString();
            txtPcode.Text = GridView1.SelectedRow.Cells[4].Text.ToString();
            txtPName.Text = GridView1.SelectedRow.Cells[5].Text.ToString();
            txtComplaints.Text = GridView1.SelectedRow.Cells[6].Text.ToString();
            txtDiagnosis.Text = GridView1.SelectedRow.Cells[7].Text.ToString();
            txtTests.Text = GridView1.SelectedRow.Cells[8].Text.ToString();
            txtFees.Text = GridView1.SelectedRow.Cells[9].Text.ToString();
        }

        protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string Dose = "";

            txtSrNo.Text = GridView2.SelectedRow.Cells[1].Text.ToString();
            txtPCode1.Text = GridView2.SelectedRow.Cells[2].Text.ToString();
            txtPName1.Text = GridView2.SelectedRow.Cells[3].Text.ToString();
            txtMedicine.Text = GridView2.SelectedRow.Cells[4].Text.ToString();
            //txtDose.Text = GridView2.SelectedRow.Cells[5].Text.ToString();
            CheckBoxList1.ClearSelection();
            Dose = GridView2.SelectedRow.Cells[5].Text.ToString();

            string[] ch = Dose.Split(',');
            foreach (string value in ch)
            {
                ListItem item = CheckBoxList1.Items.FindByValue(value.Trim());
                if (item != null)
                {
                    item.Selected = true;
                }
            }

            txtQty.Text = GridView2.SelectedRow.Cells[6].Text.ToString();
        }
    }
}           