using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;


namespace Schedule_Arhaan_2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["FormDBConnection"].ConnectionString;
        protected void LoadData2() {
            
            
            
            
            SqlConnection conn = new SqlConnection(connStr);
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT * FROM OFFON WHERE Status='OffAir'", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                GridView2.DataSource = dt;
                GridView2.DataBind();

            }

        }
        protected void LoadData1()
        {
            SqlConnection conn = new SqlConnection(connStr);
            {
                SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT * FROM OFFON WHERE Status='OnAir'", conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                DataTable gv = new DataTable();
                gv.Columns.Add("ID");
                gv.Columns.Add("Text1");
                if (dt.Rows.Count > 0)
                {
                    DataRow sqlRow = dt.Rows[0];
                    gv.Rows.Add(1, sqlRow["Text1"]);
                    gv.Rows.Add(2, sqlRow["Text2"]);
                    gv.Rows.Add(3, sqlRow["Text3"]);
                    gv.Rows.Add(4, sqlRow["Text4"]);
                    gv.Rows.Add(5, sqlRow["Text5"]);
                }
                //else
                //{
                //    gv.Rows.Add(1, "Headline 1");
                //    gv.Rows.Add(2, "Headline 2");
                //    gv.Rows.Add(3, "Headline 3");
                //    gv.Rows.Add(4, "Headline 4");
                //    gv.Rows.Add(5, "Headline 5");
                //}
                    GridView1.DataSource = gv;
                GridView1.DataBind();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData2();
                LoadData1 ();
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connStr);
            string t1 = txttext1.Text.Trim();
            string t2 = txttext2.Text.Trim();
            string t3 = txttext3.Text.Trim();
            string t4 = txttext4.Text.Trim();
            string t5 = txttext5.Text.Trim();
            string status = "OffAir";
            if (status == "0" || t1 == "" || t2 == "" || t3 == "" || t4 == "")
            {
                Response.Write("<script>alert('Insert all Fields')</script>");
            }
            else
            {

                string query = "INSERT INTO OFFON (Text1,Text2,Text3,Text4,Text5,Status) VALUES (@t1,@t2,@t3,@t4,@t5,@status)";
                SqlCommand cmd1 = new SqlCommand(query, conn);
                cmd1.Parameters.AddWithValue("@t1", t1);
                cmd1.Parameters.AddWithValue("@t2", t2);
                cmd1.Parameters.AddWithValue("@t3", t3);
                cmd1.Parameters.AddWithValue("@t4", t4);
                cmd1.Parameters.AddWithValue("@t5", t5);
                cmd1.Parameters.AddWithValue("@status", status);

                try
                {
                    conn.Open();
                    cmd1.ExecuteNonQuery();
                    Response.Write("<script>alert('ADDED')</script>");
                    LoadData2();
                    LoadData1();
                    txttext1.Text = "";
                    txttext2.Text = "";
                    txttext3.Text = "";
                    txttext4.Text = "";
                    txttext5.Text = "";
                    
                   
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error')</script>" + ex.Message);

                }
                finally { conn.Close(); }
            }

        }




        protected void btn_Offair_Click(object sender, EventArgs e)
        {
            String queryCount = "SELECT COUNT(*) FROM OFFON WHERE Status='OnAir'";
            SqlConnection conn = new SqlConnection(connStr);
            SqlCommand cmdx = new SqlCommand(queryCount, conn);
            conn.Open();
            int count = Convert.ToInt32(cmdx.ExecuteScalar());
            conn.Close();
            if (count == 0)
            {
                Response.Write("<script>alert('Nothing ON AIR')</script>");
            }
            else
            {
               
                
                string status = "OffAir";
                string onAir = "OnAir";
                string query = "UPDATE OFFON SET Status=@status WHERE Status=@onAir";
                SqlCommand cmd1 = new SqlCommand(query, conn);
                cmd1.Parameters.AddWithValue("@status", status);
                cmd1.Parameters.AddWithValue("@onAir", onAir);
                conn.Open();
                cmd1.ExecuteNonQuery();
                LoadData1();
                LoadData2();
                Response.Write("<script>alert('OFF AIR')</script>");
                conn.Close();
            }
        }

        protected void GridView2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ONAIR")
            {
                string queryCount = "SELECT COUNT(*) FROM OFFON WHERE Status='OnAir'";
                SqlConnection conn = new SqlConnection(connStr);
                SqlCommand cmdx = new SqlCommand(queryCount, conn);
                conn.Open();
                int count = Convert.ToInt32(cmdx.ExecuteScalar());
                conn.Close();
                if (count > 0)
                {
                    Response.Write("<script>alert('Already something ON AIR')</script>");
                }
                else
                {
                    int rowIndex = Convert.ToInt32(e.CommandArgument);
                    var keys = GridView2.DataKeys[rowIndex].Values;
                    int sno = Convert.ToInt32(keys["ID"].ToString());

                    //string t1 = keys["Text1"].ToString();
                    //string t2 = keys["Text2"].ToString();
                    //string t3 = keys["Text3"].ToString();
                    //string t4 = keys["Text4"].ToString();
                    //string t5 = keys["Text5"].ToString();
                    string status = "OnAir";
                    //DataTable dt = new DataTable();
                    //dt.Columns.Add("ID");
                    //dt.Columns.Add("Text1");

                    //var dr = dt.NewRow();


                    //dr["ID"] = 1;
                    //dr["Text1"] = t1;
                    //dt.Rows.Add(dr);

                    //dr["ID"] = 2;
                    //dr["Text1"] = t2;

                    //dt.Rows.Add(dr);

                    //dr["ID"] = 3;
                    //dr["Text1"] = t3;

                    //dt.Rows.Add(dr);

                    //dr["ID"] = 1;
                    //dr["Text1"] = t4;

                    //dt.Rows.Add(dr);

                    //dr["ID"] = 1;
                    //dr["Text1"] = t4;
                    //dt.Rows.Add(dr);

                    //dr["ID"] = 5;
                    //dr["Text1"] = t5;
                    //dt.Rows.Add(dr);


                    string query = "UPDATE OFFON SET Status=@status WHERE ID=@sno";
                    SqlCommand cmd1 = new SqlCommand(query, conn);
                    cmd1.Parameters.AddWithValue("@status", status);
                    cmd1.Parameters.AddWithValue("@sno", sno);
                    //string queryDelete = "DELETE FROM OFFON WHERE Status = @status";
                    //SqlCommand cmd2 = new SqlCommand(queryDelete, conn);
                    //cmd2.Parameters.AddWithValue("@status", status);
                    conn.Open();
                    cmd1.ExecuteNonQuery();
                    //cmd2.ExecuteNonQuery();
                    LoadData1();
                    LoadData2();
                    Response.Write("<script>alert('ON AIR')</script>");
                    conn.Close();

                }
            }
        }

        protected void GridView2_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            {
                GridView2.EditIndex = -1;
                GridView2.DataBind();
                LoadData2();
                LoadData1();

            }
        }

        protected void GridView2_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView2.EditIndex = e.NewEditIndex;
            LoadData2();
            LoadData1();
        }

        protected void GridView2_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            SqlConnection conn = new SqlConnection(connStr);
            int sno = Convert.ToInt32(GridView2.DataKeys[e.RowIndex].Value);
            int rowIndex = Convert.ToInt32(e.RowIndex);
            GridViewRow row = GridView2.Rows[rowIndex];
            TextBox txtbox1 = ((TextBox)GridView2.Rows[e.RowIndex].FindControl("edittxt1"));
            TextBox txtbox2 = ((TextBox)GridView2.Rows[e.RowIndex].FindControl("edittxt2"));
            TextBox txtbox3 = ((TextBox)GridView2.Rows[e.RowIndex].FindControl("edittxt3"));
            TextBox txtbox4 = ((TextBox)GridView2.Rows[e.RowIndex].FindControl("edittxt4"));
            TextBox txtbox5 = ((TextBox)GridView2.Rows[e.RowIndex].FindControl("edittxt5"));
            string t1 = txtbox1.Text.Trim();
            string t2 = txtbox2.Text.Trim();
            string t3 = txtbox3.Text.Trim();
            string t4 = txtbox4.Text.Trim();
            string t5 = txtbox5.Text.Trim();



            if (t1 == "" || t2 == "" || t3 == "" || t4 == "")
            {
                Response.Write("<script>alert('Insert all Fields')</script>");
                GridView2.EditIndex = -1;
                GridView2.DataBind();
                LoadData2();
                LoadData1();

            }
            else
            {
                string updateQuery = "UPDATE OFFON SET Text1=@t1,Text2=@t2,Text3=@t3,Text4=@t4,Text5=@t5 WHERE ID = @sno";
                SqlCommand cmd1 = new SqlCommand(updateQuery, conn);
                cmd1.Parameters.AddWithValue("@t1", t1);
                cmd1.Parameters.AddWithValue("@t2", t2);
                cmd1.Parameters.AddWithValue("@t3", t3);
                cmd1.Parameters.AddWithValue("@t4", t4);
                cmd1.Parameters.AddWithValue("@t5", t5);

                cmd1.Parameters.AddWithValue("@sno", sno);

                try
                {
                    conn.Open();
                    cmd1.ExecuteNonQuery();
                    Response.Write("<script>alert('UPDATED')</script>");
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error')</script>" + ex.Message);
                }
                finally
                {
                    conn.Close();
                    GridView2.EditIndex = -1;
                    LoadData1();
                    LoadData2();
                }
            }


        }

    }
}
