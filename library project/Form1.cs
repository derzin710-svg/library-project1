using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace library_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            load();
        }

        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS; Initial Catalog= slibray; User ID= chetra; Password= 11112222;");
        SqlCommand cmd;
        SqlDataReader dr;
        string proid;
        string sql;
        bool Mode = true;
        string id;
        public void load()
        {
            sql = "select * from category";
            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();

            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2]);
            }
            dr.Close();
            con.Close();
        }
        public void getid(string id)
        {
            sql = "select * from category where id = @id";

            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtname.Text = dr["catname"].ToString();
                txtstatus.Text = dr["status"].ToString();
            }

            dr.Close();
            con.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string catname = txtname.Text;
            string status = txtstatus.SelectedItem.ToString();
            if (Mode == true)
            {
                sql = "insert into category(catname,status)values(@catname,@status)";
                cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@catname", catname);
                cmd.Parameters.AddWithValue("@status", status);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();   

                MessageBox.Show("Category created");

                txtname.Clear();
                txtstatus.SelectedIndex = -1;
                txtname.Focus();

                load();
            }
            else
            {
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                sql = "update category set catname= @catname, status= @status where id =@id";
                con.Open();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@catname", catname);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category Updatedd!!!");
                txtname.Clear();
                con.Close();
                txtname.Focus();
                txtstatus.SelectedIndex = -1;
                load();
                Mode = true;
            }
        }
   
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.ColumnIndex == dataGridView1.Columns["edit"].Index && e.RowIndex >= 0)
            {
                Mode = false;
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                getid(id);
            }
            else if(e.ColumnIndex == dataGridView1.Columns["delete"].Index && e.RowIndex >= 0)
            {
                Mode = false;
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                sql = "delete from category where id =@id";
                con.Open();
                cmd = new SqlCommand(sql, con);
               
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Category Delete!!!");
                txtname.Clear();
                txtname.Focus();
                txtstatus.SelectedIndex = -1;
                con.Close();
                load();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete all categories?","Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning); 
            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(
                    "Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("DELETE FROM category", con);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("All category data deleted successfully!");
                }
                using (SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM category; DBCC CHECKIDENT ('category', RESEED, 0);",
                        con);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("All data deleted and ID reset!");
                }
                load();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font subHeaderFont = new Font("Arial", 12, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 10, FontStyle.Regular);

            int y = 20; 

            e.Graphics.DrawString("CATEGORY INVENTORY REPORT", headerFont, Brushes.Black, 230, y);
            y += 40;
            e.Graphics.DrawString("Date: " + DateTime.Now.ToShortDateString(), subHeaderFont, Brushes.Black, 50, y);
            y += 30;

            e.Graphics.DrawString("ID", subHeaderFont, Brushes.Blue, 10, y);
            e.Graphics.DrawString("Category", subHeaderFont, Brushes.Blue, 50, y);
            e.Graphics.DrawString("Statue", subHeaderFont, Brushes.Blue, 400, y);

            y += 20;
            e.Graphics.DrawLine(Pens.Black, 50, y, 750, y);
            y += 10;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    e.Graphics.DrawString(row.Cells[0].Value.ToString(), subHeaderFont, Brushes.Black, 10, y);
                    e.Graphics.DrawString(row.Cells[1].Value.ToString(), subHeaderFont, Brushes.Black, 50, y);             
                    e.Graphics.DrawString(row.Cells[2].Value.ToString(), subHeaderFont, Brushes.Black, 400, y);
               
                    y += 25;
                }
            }
            int bottomY = 1000;
            e.Graphics.DrawLine(Pens.Black, 50, bottomY, 750, bottomY);
            e.Graphics.DrawString("Thank you for using our Library Service!", subHeaderFont, Brushes.Black, 250, bottomY + 20);
        }
    }
}

