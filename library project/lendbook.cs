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


namespace library_project
{
    public partial class lendbook : Form
    {
        public lendbook()
        {
            InitializeComponent();
            book();
            load();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS; Initial Catalog= slibray; User ID= chetra; Password= 11112222;");
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        string proid;
        string sql;
        bool Mode = true;
        string id;

      
        public void load()
        {
         
            string sql = "SELECT i.id, i.memberid, b.bname, i.qty, i.issuedate, i.returndate " +
                         "FROM issuebooks i " +
                         "INNER JOIN book b ON i.book = b.id";

            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();
            while (dr.Read())
            {
               
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5]);
            }
            dr.Close();
            con.Close();
        }
        public void getid(string id)
        {
            try
            {
                if (con.State == ConnectionState.Closed) con.Open();

                sql = "SELECT memberid, book, issuedate, returndate FROM issuebooks WHERE id = @id";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);

                dr = cmd.ExecuteReader();

                string mid = "";

                if (dr.Read())
                {
                    mid = dr["memberid"].ToString(); 
                    txtmid.Text = mid;
                    txtbook.SelectedValue = dr["book"].ToString();
                    txtidate.Value = Convert.ToDateTime(dr["issuedate"]);
                    txtrdate.Value = Convert.ToDateTime(dr["returndate"]);
                }
                dr.Close();
                if (!string.IsNullOrEmpty(mid))
                {
                    SqlCommand nameCmd = new SqlCommand("SELECT name FROM member WHERE id = @mid", con);
                    nameCmd.Parameters.AddWithValue("@mid", mid);
                    object result = nameCmd.ExecuteScalar();
                    if (result != null)
                    {
                        txtmname.Text = result.ToString();
                    }
                    else
                    {
                        txtmname.Text = "Not Found";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void txtmid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                cmd = new SqlCommand("select * from member where id = @id", con);
                cmd.Parameters.AddWithValue("@id", txtmid.Text);
                con.Open();
                dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtmname.Text = dr["name"].ToString();
                }
                else
                {
                    MessageBox.Show("Member ID Not Found");
                }
                con.Close();
            }
        }
        public void book()
        {
            string query = "select * from book";
            cmd = new SqlCommand(query, con);
            con.Open();
            DataSet ds = new DataSet();
            da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            txtbook.DataSource = ds.Tables[0];
            txtbook.DisplayMember = "bname";
            txtbook.ValueMember = "id";
            con.Close();
        }

 
        private void button1_Click(object sender, EventArgs e)
        {
            string mid = txtmid.Text;
            string bookid = txtbook.SelectedValue.ToString();
            string issuedate = txtidate.Value.ToString("yyyy-MM-dd");
            string returndate = txtrdate.Value.ToString("yyyy-MM-dd");

            int inputQty = 1;
            if (!int.TryParse(txtqty.Text, out inputQty) || inputQty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            try
            {
                con.Open();

                if (Mode == true)
                {
                  
                    sql = "INSERT INTO issuebooks(memberid, book, issuedate, returndate, qty) VALUES(@mid, @bid, @idate, @rdate, @qty)";
                    cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@mid", mid);
                    cmd.Parameters.AddWithValue("@bid", bookid);
                    cmd.Parameters.AddWithValue("@idate", issuedate);
                    cmd.Parameters.AddWithValue("@rdate", returndate);
                    cmd.Parameters.AddWithValue("@qty", inputQty);
                    cmd.ExecuteNonQuery();

                 
                    SqlCommand cmd2 = new SqlCommand("UPDATE book SET edition = edition - @qty WHERE id = @bookid", con);
                    cmd2.Parameters.AddWithValue("@qty", inputQty);
                    cmd2.Parameters.AddWithValue("@bookid", bookid);
                    cmd2.ExecuteNonQuery();
                }
                else
                {
                   
                    SqlCommand oldQtyCmd = new SqlCommand("SELECT qty FROM issuebooks WHERE id = @id", con);
                    oldQtyCmd.Parameters.AddWithValue("@id", id);
                    int oldQty = Convert.ToInt32(oldQtyCmd.ExecuteScalar());

                   
                    sql = "UPDATE issuebooks SET memberid=@mid, book=@bid, issuedate=@idate, returndate=@rdate, qty=@qty WHERE id=@id";
                    cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@mid", mid);
                    cmd.Parameters.AddWithValue("@bid", bookid);
                    cmd.Parameters.AddWithValue("@idate", issuedate);
                    cmd.Parameters.AddWithValue("@rdate", returndate);
                    cmd.Parameters.AddWithValue("@qty", inputQty);
                    cmd.ExecuteNonQuery();

                 
                    int differenceQty = inputQty - oldQty;
                    SqlCommand adjustStockCmd = new SqlCommand("UPDATE book SET edition = edition - @diff WHERE id = @bookid", con);
                    adjustStockCmd.Parameters.AddWithValue("@diff", differenceQty);
                    adjustStockCmd.Parameters.AddWithValue("@bookid", bookid);
                    adjustStockCmd.ExecuteNonQuery();
                }

                con.Close();
                MessageBox.Show(Mode ? "Issue Book Created!!!" : "Issue Book Updated!!!");

               
                Mode = true;
                txtmid.Clear();
                txtmname.Clear();
                txtqty.Clear();
                load(); 
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open) con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete all Lendbook?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM issuebooks", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("All Issuebook data deleted successfully!");
                }

                using (SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=slibray;User ID=chetra;Password=11112222"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM issuebooks; DBCC CHECKIDENT ('issuebooks', RESEED, 0);", con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("All data deleted and ID reset!");
                }
                load();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font subHeaderFont = new Font("Arial", 12, FontStyle.Bold);
            int y = 20;

            e.Graphics.DrawString("LENDBOOKS INVENTORY REPORT", headerFont, Brushes.Black, 250, y);
            y += 70;
            e.Graphics.DrawString("Date: " + DateTime.Now.ToShortDateString(), subHeaderFont, Brushes.Black, 50, y);
            y += 30;
   
            e.Graphics.DrawString("ID", subHeaderFont, Brushes.Blue, 10, y);
            e.Graphics.DrawString("Member ID", subHeaderFont, Brushes.Blue, 50, y);
            e.Graphics.DrawString("Book", subHeaderFont, Brushes.Blue, 160, y);
            e.Graphics.DrawString("Book qty", subHeaderFont, Brushes.Blue, 270, y);
            e.Graphics.DrawString("Issue Date", subHeaderFont, Brushes.Blue, 390, y);
            e.Graphics.DrawString("Return Date", subHeaderFont, Brushes.Blue, 580, y);
            y += 30;

            y += 10;
            e.Graphics.DrawLine(Pens.Black, 10, y, 800, y);
            y += 10;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    e.Graphics.DrawString(row.Cells[0].Value?.ToString(), subHeaderFont, Brushes.Black, 10, y);
                    e.Graphics.DrawString(row.Cells[1].Value?.ToString(), subHeaderFont, Brushes.Black, 50, y);
                    e.Graphics.DrawString(row.Cells[2].Value?.ToString(), subHeaderFont, Brushes.Black, 160, y);
                    e.Graphics.DrawString(row.Cells[3].Value?.ToString(), subHeaderFont, Brushes.Black, 270, y);
                    e.Graphics.DrawString(row.Cells[4].Value?.ToString(), subHeaderFont, Brushes.Black, 390, y); 
                    e.Graphics.DrawString(row.Cells[5].Value?.ToString(), subHeaderFont, Brushes.Black, 580, y); 
                    y += 25;
                }
            }
            int bottomY = 1000;
            e.Graphics.DrawLine(Pens.Black, 50, bottomY, 750, bottomY);
            e.Graphics.DrawString("Thank you for using our Library Service!", subHeaderFont, Brushes.Black, 250, bottomY + 20);
        }

        private void txtmname_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

           
            if (dataGridView1.Columns[e.ColumnIndex].Name == "edit")
            {
                Mode = false;
                id = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString(); 

            
                if (con.State == ConnectionState.Closed) con.Open();

           
                sql = "SELECT memberid, book, issuedate, returndate, qty FROM issuebooks WHERE id = @id";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", id);
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtmid.Text = dr["memberid"].ToString();
                    txtbook.SelectedValue = dr["book"].ToString();
                    txtidate.Value = Convert.ToDateTime(dr["issuedate"]);
                    txtrdate.Value = Convert.ToDateTime(dr["returndate"]);
                    txtqty.Text = dr["qty"].ToString();
                }
                dr.Close();

                
                SqlCommand nameCmd = new SqlCommand("SELECT name FROM member WHERE id = @mid", con);
                nameCmd.Parameters.AddWithValue("@mid", txtmid.Text);
                object result = nameCmd.ExecuteScalar();
                if (result != null)
                {
                    txtmname.Text = result.ToString();
                }
                con.Close();
            }
      
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "delete")
            {
                id = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

                DialogResult dialog = MessageBox.Show("Are you sure you want to delete?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dialog == DialogResult.Yes)
                {
                    try
                    {
                        con.Open();

                     
                        string getInfoSql = "SELECT book, qty FROM issuebooks WHERE id = @id";
                        SqlCommand getInfoCmd = new SqlCommand(getInfoSql, con);
                        getInfoCmd.Parameters.AddWithValue("@id", id);
                        SqlDataReader reader = getInfoCmd.ExecuteReader();

                        string currentBookId = "";
                        int currentQty = 0;

                        if (reader.Read())
                        {
                            currentBookId = reader["book"].ToString();
                            currentQty = Convert.ToInt32(reader["qty"]);
                        }
                        reader.Close();

                        if (!string.IsNullOrEmpty(currentBookId))
                        {
                         
                            SqlCommand returnStockCmd = new SqlCommand("UPDATE book SET edition = edition + @qty WHERE id = @bookid", con);
                            returnStockCmd.Parameters.AddWithValue("@qty", currentQty);
                            returnStockCmd.Parameters.AddWithValue("@bookid", currentBookId);
                            returnStockCmd.ExecuteNonQuery();

                          
                            cmd = new SqlCommand("DELETE FROM issuebooks WHERE id = @id", con);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Record Deleted and Quantity returned to stock!");
                        }
                        con.Close();
                        load(); 
                    }
                    catch (Exception ex)
                    {
                        if (con.State == ConnectionState.Open) con.Close();
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

    }
}