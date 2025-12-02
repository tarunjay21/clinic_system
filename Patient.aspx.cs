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
    public partial class Patient : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");
        int success = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int PCode = 1001;
                SqlDataAdapter da = new SqlDataAdapter("select Max(PCode) as MaxId from patient", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
                {
                    PCode = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
                }
                else
                {

                }
                txtPCode.Text = PCode.ToString();
            }
            
        }

        protected void btnSave_Click1(object sender, EventArgs e)
        {
            if (Page.IsValid)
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


                    SqlCommand cmd = new SqlCommand("insert into patient values (@i1,@i2,@i3,@i4,@i5,@i6,@i7,@i8,@i9)", con);
                    cmd.Parameters.AddWithValue("@i1", txtPCode.Text);
                    cmd.Parameters.AddWithValue("@i2", txtPName.Text);
                    cmd.Parameters.AddWithValue("@i3", txtEntDate.Text);
                    cmd.Parameters.AddWithValue("@i4", DropDownList1.Text);
                    cmd.Parameters.AddWithValue("@i5", txtAge.Text);
                    cmd.Parameters.AddWithValue("@i6", txtContact.Text);
                    cmd.Parameters.AddWithValue("@i7", DropDownList2.Text);
                    cmd.Parameters.AddWithValue("@i8", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@i9", checkboxselect);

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
        }
        private void ClearAll()
        {
            txtPCode.Text = "";
            txtPName.Text = "";
            txtEntDate.Text = "";
            DropDownList1.SelectedIndex = 0;
            txtAge.Text = "";
            txtContact.Text = "";
            DropDownList2.SelectedIndex = 0;
            txtAddress.Text = "";
            //CheckBoxList1.Text = "";
            if (CheckBoxList1.Items[0].Selected == true || CheckBoxList1.Items[1].Selected == true || CheckBoxList1.Items[2].Selected == true)
                CheckBoxList1.Items[0].Selected = false;
                CheckBoxList1.Items[1].Selected = false;
                CheckBoxList1.Items[2].Selected = false;
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string ClinicalHistory = "";
            
            txtPCode.Text = GridView1.SelectedRow.Cells[1].Text.ToString();
            txtPName.Text = GridView1.SelectedRow.Cells[2].Text.ToString(); 
            txtEntDate.Text = Convert.ToDateTime(GridView1.SelectedRow.Cells[3].Text.ToString()).ToString("yyyy-MM-dd"); 
            DropDownList1.Text = GridView1.SelectedRow.Cells[4].Text.ToString(); 
            txtAge.Text = GridView1.SelectedRow.Cells[5].Text.ToString(); 
            txtContact.Text = GridView1.SelectedRow.Cells[6].Text.ToString(); 
            DropDownList2.Text = GridView1.SelectedRow.Cells[7].Text.ToString(); 
            txtAddress.Text = GridView1.SelectedRow.Cells[8].Text.ToString();
         
            CheckBoxList1.ClearSelection();
            ClinicalHistory = GridView1.SelectedRow.Cells[9].Text.ToString();
            
            string[] ch = ClinicalHistory.Split(',');
            foreach (string value in ch)
            {
                ListItem item = CheckBoxList1.Items.FindByValue(value.Trim());
                if(item != null)
                {
                   item.Selected = true;
                }
            }
                //if (ch.Length == 1)
                //{
              
                //if (ch[0] == "BP")
                //{
                //    CheckBoxList1.Items[0].Selected = true;
                //}
                //else
                //{
                //    CheckBoxList1.Items[0].Selected = false;
                //}

                //if (ch[0] == "Diabetes")
                //{
                //    CheckBoxList1.Items[1].Selected = true;
                //}
                //else
                //{
                //    CheckBoxList1.Items[1].Selected = false;
                //}
            

            //if (ch.Length>1)
            //{

            //}

        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            Boolean ch = false;
            if (CheckBoxList1.Items[0].Selected == true || CheckBoxList1.Items[1].Selected == true || CheckBoxList1.Items[2].Selected == true)
                ch = true;
            args.IsValid = ch;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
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

                SqlCommand cmd = new SqlCommand("update patient set name=@i2, EntryDate=@i3, gender=@i4, Age=@i5, contact=@i6, BldGroup=@i7, address=@i8, ClinicHistory=@i9 where PCode=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtPCode.Text);
                cmd.Parameters.AddWithValue("@i2", txtPName.Text);
                cmd.Parameters.AddWithValue("@i3", txtEntDate.Text);
                cmd.Parameters.AddWithValue("@i4", DropDownList1.Text);
                cmd.Parameters.AddWithValue("@i5", txtAge.Text);
                cmd.Parameters.AddWithValue("@i6", txtContact.Text);
                cmd.Parameters.AddWithValue("@i7", DropDownList2.Text);
                cmd.Parameters.AddWithValue("@i8", txtAddress.Text);
                cmd.Parameters.AddWithValue("@i9", checkboxselect);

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
                SqlCommand cmd = new SqlCommand("delete from patient where PCode=@i1", con);
                cmd.Parameters.AddWithValue("@i1", txtPCode.Text);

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
        public void callId()
        {
            int PCode = 1001;
            SqlDataAdapter da = new SqlDataAdapter("select Max(PCode) as MaxId from patient", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0 && dt.Rows[0][0].ToString() != "")
            {
                PCode = Convert.ToInt32(dt.Rows[0][0].ToString()) + 1;
            }
            else
            {

            }
            txtPCode.Text = PCode.ToString();
        }
    }
}