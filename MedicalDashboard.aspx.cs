using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Clinic_mang_System
{
    public partial class MedicalDashboard : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\myproject.mdf;Integrated Security=True;Connect Timeout=30");

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int count = 0;

                SqlDataAdapter da = new SqlDataAdapter("select count(id) from supplier", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    Label1.Text = dt.Rows[0][count].ToString();
                }


                SqlDataAdapter da1 = new SqlDataAdapter("SELECT Sum(ISNULL(t1.OpStock, 0) + ISNULL(t2.inw, 0) - ISNULL(t3.outward, 0)) AS Stock FROM Medicine AS t1 LEFT OUTER JOIN (SELECT MedName, ISNULL(SUM(Quantity), 0) AS outward FROM MedSale GROUP BY MedName) AS t3 ON t1.ItemName = t3.MedName LEFT OUTER JOIN (SELECT ItemName, ISNULL(SUM(QtyInward), 0) AS inw FROM Inward GROUP BY ItemName) AS t2 ON t1.ItemName = t2.ItemName", con);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);
                if (dt1.Rows.Count > 0)
                {
                    Label2.Text = dt1.Rows[0][count].ToString();
                }


                SqlDataAdapter da2 = new SqlDataAdapter("select sum(OpStock) from Medicine where ExpiryDate < '15-Nov-23'", con);
                //da2.SelectCommand.Parameters.AddWithValue("@i1", System.DateTime.Now.Date.ToString("yyyy-MM-dd"));
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);
                if (dt2.Rows.Count > 0)
                {
                    Label3.Text = dt2.Rows[0][count].ToString();
                }
                else
                {
                    Label3.Text = "0";
                }

                SqlDataAdapter da3 = new SqlDataAdapter("select t1.Date,isnull(sum(t2.Total),0) as Date from MedSale2 t1 left join MedSale t2 on t1.BillNo=t2.BillNo where t1.Date=@i1 group by t1.Date", con);
                da3.SelectCommand.Parameters.AddWithValue("@i1", System.DateTime.Now.Date.ToString("yyyy-MM-dd"));
                DataTable dt3 = new DataTable();
                da3.Fill(dt3);
                if (dt3.Rows.Count > 0 && dt3.Rows[0][count].ToString() != "")
                {
                    Label4.Text = dt3.Rows[0][1].ToString();
                }
                else
                {
                    Label4.Text = "0";
                }
                //SqlDataAdapter da3 = new SqlDataAdapter("select sum(total) from medsale", con);

                //DataTable dt3 = new DataTable();
                //da3.Fill(dt3);
                //if (dt3.Rows.Count > 0)
                //{
                //    Label4.Text = dt3.Rows[0][count].ToString();
                //}
                //else
                //{
                //    Label4.Text = "0";
                //}
            }
        }
    }
}