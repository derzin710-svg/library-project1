using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace library_project
{
    public partial class member : Form
    {
        public member()
        {
            InitializeComponent();
            load();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS; Initial Catalog= slibray; User ID= chetra; Password= 11112222;");
        SqlCommand cmd;
        SqlDataAdapter da;
        SqlDataReader dr;
        string proid;
        string sql;
        bool Mode = true;
        string id;
        public void load()
        {
            sql = "select * from member";
            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();

            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5] );
            }
            dr.Close();
            con.Close();
        }
        public void getid(string id)
        {
            sql = "select * from member where id = '" + id + "'";

            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtname.Text = dr[1].ToString();
                txtaddress.Text = dr[2].ToString();
                txtphone.Text = dr[3].ToString();
                txtregister.Text = dr[4].ToString();
                txtexpire.Text = dr[5].ToString();

            }
            con.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;
            string address = txtaddress.Text;
            string phone = txtphone.Text;
            string registerdate = txtregister.Value.ToString("yyyy-MM-dd");
            string expiredate = txtexpire.Value.ToString("yyyy-MM-dd");

            if (Mode == true)
            {
                sql = "insert into member(name,address,phone,registerdate,expiredate)values(@name,@address,@phone,@registerdate,@expiredate)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@registerdate", registerdate);
                cmd.Parameters.AddWithValue("@expiredate", expiredate);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Member created !!!");
                load();
            }
            else
            {
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                sql = "update member set name=@name, address=@address, phone=@phone, registerdate=@registerdate, expiredate=@expiredate where id=@id";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@registerdate", registerdate);
                cmd.Parameters.AddWithValue("@expiredate", expiredate);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Member Updated!!!");
                load();
                Mode = true;
            }

            txtname.Clear();
            txtaddress.Clear();
            txtphone.Clear();
            txtname.Focus();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["edit"].Index && e.RowIndex >= 0)
            {
                Mode = false;
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                getid(id);
            }
            else if (e.ColumnIndex == dataGridView1.Columns["delete"].Index && e.RowIndex >= 0)
            {
                Mode = false;
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                sql = "delete from member where id =@id";
                con.Open();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Member Delete!!!");
                txtname.Clear();
                txtname.Focus();
                con.Close();
                load();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show( "Are you sure you want to delete all member?", "Confirm Delete", MessageBoxButtons.YesNo,  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(
                    "Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("DELETE FROM member", con);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("All Member data deleted successfully!");
                }
                using (SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM member; DBCC CHECKIDENT ('member', RESEED, 0);",
                        con);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("All data deleted and ID reset!");
                }
                load();
            }
        }

        private void member_Load(object sender, EventArgs e)
        {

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

            e.Graphics.DrawString("MEMBERS INVENTORY REPORT", headerFont, Brushes.Black, 250, y);
            y += 40;
            e.Graphics.DrawString("Date: " + DateTime.Now.ToShortDateString(), subHeaderFont, Brushes.Black, 50, y);
            y += 30;

            e.Graphics.DrawString("ID", subHeaderFont, Brushes.Blue, 10, y);
            e.Graphics.DrawString("Name", subHeaderFont, Brushes.Blue, 50, y);
            e.Graphics.DrawString("Address", subHeaderFont, Brushes.Blue, 180, y);
            e.Graphics.DrawString("Phone", subHeaderFont, Brushes.Blue, 320, y);
            e.Graphics.DrawString("Register Date", subHeaderFont, Brushes.Blue, 440, y);
            e.Graphics.DrawString("Expire Date", subHeaderFont, Brushes.Blue, 650, y);
            y += 20;
            e.Graphics.DrawLine(Pens.Black, 50, y, 800, y); 
            y += 10;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    e.Graphics.DrawString(row.Cells[0].Value.ToString(), subHeaderFont, Brushes.Black, 10, y);
                    e.Graphics.DrawString(row.Cells[1].Value.ToString(), subHeaderFont, Brushes.Black, 50, y); 
                    e.Graphics.DrawString(row.Cells[2].Value.ToString(), subHeaderFont, Brushes.Black, 180, y); 
                    e.Graphics.DrawString(row.Cells[3].Value.ToString(), subHeaderFont, Brushes.Black, 320, y); 
                    e.Graphics.DrawString(row.Cells[4].Value.ToString(), subHeaderFont, Brushes.Black, 440, y);
                    e.Graphics.DrawString(row.Cells[5].Value.ToString(), subHeaderFont, Brushes.Black, 650, y);
                    y += 25;
                }
            }

            int bottomY = 1000;
            e.Graphics.DrawLine(Pens.Black, 50, bottomY, 750, bottomY);
            e.Graphics.DrawString("Thank you for using our Library Service!", subHeaderFont, Brushes.Black, 250, bottomY + 20);
        }
    }
}
