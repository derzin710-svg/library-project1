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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace library_project
{
    public partial class author : Form
    {
        public author()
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
        private object printPreviewDialog1;
        private Font subHeaderFont;
        public void load()
        {
            sql = "select * from authors";
            cmd = new SqlCommand(sql, con);
            con.Open();

            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();

            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4]);
            }
            dr.Close();
            con.Close();
        }
        public void getid(string id)
        {
            sql = "select * from authors where id = '" + id + "'";

            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtname.Text = dr[1].ToString();
                txtgender.Text = dr[2].ToString();
                txtaddress.Text = dr[3].ToString();
                txtphone.Text = dr[4].ToString();
            }
            con.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtname.Text;
            string gender = txtgender.SelectedItem.ToString();
            string address = txtaddress.Text;
            string phone = txtphone.Text;

            if (Mode == true)
            {
                sql = "insert into authors(name,gender,address,phone)values(@name,@gender,@address,@phone)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@phone", phone);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Author created !!!");
                load();
            }
            else
            {
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
                sql = "update authors set name=@name,gender=@gender, address=@address, phone=@phone where id=@id";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@address", address);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Author Updated!!!");
                load();
                Mode = true;
            }
            txtname.Clear();
            txtaddress.Clear();
            txtphone.Clear();
            txtname.Focus();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

                sql = "delete from authors where id =@id";
                con.Open();
                cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Author Delete!!!");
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
            DialogResult result = MessageBox.Show("Are you sure you want to delete all author?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(
                    "Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand("DELETE FROM authors", con);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("All author data deleted successfully!");
                }
                using (SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM authors; DBCC CHECKIDENT ('authors', RESEED, 0);",
                        con);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("All data deleted and ID reset!");
                }
                load();
            }
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            printPreviewDialog2.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
          
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font subHeaderFont = new Font("Arial", 12, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 10, FontStyle.Regular);

            int y = 20;

 
            e.Graphics.DrawString("AUTHORS INVENTORY REPORT", headerFont, Brushes.Black, 250, y);
            y += 40;
            e.Graphics.DrawString("Date: " + DateTime.Now.ToShortDateString(), subHeaderFont, Brushes.Black, 50, y);
            y += 30;
        
            e.Graphics.DrawString("ID", subHeaderFont, Brushes.Blue, 10, y);
            e.Graphics.DrawString("Name", subHeaderFont, Brushes.Blue, 50, y);
            e.Graphics.DrawString("Gender", subHeaderFont, Brushes.Blue, 200, y);
            e.Graphics.DrawString("Address", subHeaderFont, Brushes.Blue, 400, y);
            e.Graphics.DrawString("Phone", subHeaderFont, Brushes.Blue, 600, y);
            y += 20;
            e.Graphics.DrawLine(Pens.Black, 50, y, 750, y);
            y += 10;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    e.Graphics.DrawString(row.Cells[0].Value.ToString(), subHeaderFont, Brushes.Black, 10, y);
                    e.Graphics.DrawString(row.Cells[1].Value.ToString(), subHeaderFont, Brushes.Black, 50, y);  
                    e.Graphics.DrawString(row.Cells[2].Value.ToString(), subHeaderFont, Brushes.Black, 200, y);
                    e.Graphics.DrawString(row.Cells[3].Value.ToString(), subHeaderFont, Brushes.Black, 400, y); 
                    e.Graphics.DrawString(row.Cells[4].Value.ToString(), subHeaderFont, Brushes.Black, 600, y);
                    y += 25;
                }
            }
            int bottomY = 1000;
            e.Graphics.DrawLine(Pens.Black, 50, bottomY, 750, bottomY);
            e.Graphics.DrawString("Thank you for using our Library Service!", subHeaderFont, Brushes.Black, 250, bottomY + 20);
        }
    }
}
