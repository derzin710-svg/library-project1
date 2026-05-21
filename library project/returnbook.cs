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

namespace library_project
{
    public partial class returnbook : Form
    {
        public returnbook()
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
        string bookid;

        public void load()
        {
            
            string sql = "SELECT i.id, i.memberid, b.bname, i.qty, i.returndate " +
                         "FROM issuebooks i " +
                         "INNER JOIN book b ON i.book = b.id";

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

        public void load2()
        {
            string sql = "select * from returnbook";
            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();
            while (dr.Read())
            {
               
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5], dr[6]);
            }
            dr.Close();
            con.Close();
        }
       
        private void txtmid_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13) 
            {
                string sql = "SELECT i.book, b.bname, i.returndate, " +
                             "DATEDIFF(dd, i.returndate, GETDATE()) as elap " +
                             "FROM issuebooks i " +
                             "INNER JOIN book b ON i.book = b.id " +
                             "WHERE i.memberid = @memberid";

                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@memberid", txtmid.Text);

                con.Open();
                dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    bookid = dr["book"].ToString();
                    txtbname.Text = dr["bname"].ToString();
                    txtrdate.Text = dr["returndate"].ToString();
                    int elapp = Convert.ToInt32(dr["elap"]);
                    if (elapp > 0)
                    {
                        txtelap.Text = elapp.ToString();
                        int fine = elapp * 100;
                        txtfine.Text = fine.ToString() + "$";
                    }
                    else
                    {
                        txtelap.Text = "0";
                        txtfine.Text = "0";
                    }
                }
                else
                {
                    MessageBox.Show("Member ID not found or no books issued to this member!");
                }
                dr.Close();
                con.Close();
            }
        }

  
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please select a record from the list first!");
                return;
            }

            int returnQty = 0;
            if (!int.TryParse(txtqty.Text, out returnQty) || returnQty <= 0)
            {
                MessageBox.Show("Please enter a valid return quantity.");
                return;
            }

            try
            {
                con.Open();

              
                int currentBorrowedQty = 0;
                SqlCommand checkCmd = new SqlCommand("SELECT qty FROM issuebooks WHERE id = @id", con);
                checkCmd.Parameters.AddWithValue("@id", id);
                object qtyObj = checkCmd.ExecuteScalar();
                if (qtyObj != null)
                {
                    currentBorrowedQty = Convert.ToInt32(qtyObj);
                }

                if (returnQty > currentBorrowedQty)
                {
                    MessageBox.Show($"Error: User only borrowed {currentBorrowedQty} books. You cannot return {returnQty} books.");
                    con.Close();
                    return;
                }

                string fineClean = txtfine.Text.Replace("$", "").Trim();

               
                sql = "INSERT INTO returnbook(memberid, book, returndate, elap, fine, qty) VALUES(@mid, @book, @rdate, @elap, @fine, @qty)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@mid", txtmid.Text);
                cmd.Parameters.AddWithValue("@book", txtbname.Text);
                cmd.Parameters.AddWithValue("@rdate", txtrdate.Text);
                cmd.Parameters.AddWithValue("@elap", txtelap.Text);
                cmd.Parameters.AddWithValue("@fine", fineClean);
                cmd.Parameters.AddWithValue("@qty", returnQty); 
                cmd.ExecuteNonQuery();

              
                SqlCommand cmd2 = new SqlCommand("UPDATE book SET edition = edition + @rQty WHERE bname = @bookname", con);
                cmd2.Parameters.AddWithValue("@rQty", returnQty);
                cmd2.Parameters.AddWithValue("@bookname", txtbname.Text);
                cmd2.ExecuteNonQuery();

              
                if (returnQty == currentBorrowedQty)
                {
                    
                    SqlCommand cmd3 = new SqlCommand("DELETE FROM issuebooks WHERE id = @id", con);
                    cmd3.Parameters.AddWithValue("@id", id);
                    cmd3.ExecuteNonQuery();
                }
                else
                {

                    SqlCommand cmd3 = new SqlCommand("UPDATE issuebooks SET qty = qty - @rQty WHERE id = @id", con);
                    cmd3.Parameters.AddWithValue("@rQty", returnQty);
                    cmd3.Parameters.AddWithValue("@id", id);
                    cmd3.ExecuteNonQuery();
                }

                con.Close();
                MessageBox.Show("Book processing updated successfully!");

              
                load2();
                load();

                
                txtmid.Clear();
                txtbname.Clear();
                txtrdate.Clear();
                txtelap.Clear();
                txtfine.Clear();
                txtqty.Clear();
                id = "";
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open) con.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete all Return history?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                con.Open();
                string sql = "DELETE FROM returnbook; DBCC CHECKIDENT ('returnbook', RESEED, 0);";
                cmd = new SqlCommand(sql, con);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("All history deleted and ID reset!");
                load2();
            }
        }

        private void button2_Click(object sender, EventArgs e) => this.Close();
        private void button4_Click(object sender, EventArgs e) => load2();
        private void button6_Click(object sender, EventArgs e) => load();

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

             
                id = row.Cells[0].Value?.ToString();        
                txtmid.Text = row.Cells[1].Value?.ToString();    
                txtbname.Text = row.Cells[2].Value?.ToString();   

             
                txtqty.Text = row.Cells[3].Value?.ToString();

               
                try
                {
                    if (con.State == ConnectionState.Closed) con.Open();

                    SqlCommand dateCmd = new SqlCommand("SELECT returndate FROM issuebooks WHERE id = @id", con);
                    dateCmd.Parameters.AddWithValue("@id", id);
                    object dateObj = dateCmd.ExecuteScalar();

                    if (dateObj != null && dateObj != DBNull.Value)
                    {
                        DateTime retDate = Convert.ToDateTime(dateObj);
                        txtrdate.Text = retDate.ToShortDateString();

                     
                        TimeSpan ts = DateTime.Now - retDate;
                        int days = (int)ts.TotalDays;

                        txtelap.Text = days > 0 ? days.ToString() : "0";
                        txtfine.Text = days > 0 ? (days * 10).ToString() + "$" : "0";
                    }
                    else
                    {
                        txtrdate.Text = "";
                        txtelap.Text = "0";
                        txtfine.Text = "0";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading date: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string memberId = txtsearch.Text.Trim();
            if (string.IsNullOrEmpty(memberId))
            {
                load(); 
                return;
            }

            sql = "SELECT issuebooks.id, issuebooks.memberid, book.bname, issuebooks.returndate " +
                  "FROM issuebooks " +
                  "INNER JOIN book ON issuebooks.book = book.id " +
                  "WHERE issuebooks.memberid = @mid";

            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@mid", memberId);

            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();
            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3]);
            }
            con.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            load2();
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font headerFont = new Font("Arial", 16, FontStyle.Bold);
            Font subHeaderFont = new Font("Arial", 10, FontStyle.Bold);
            Font bodyFont = new Font("Arial", 10, FontStyle.Regular);
            int y = 20;
            e.Graphics.DrawString(" RETURN BOOK HISTORY REPORT", headerFont, Brushes.Black, 200, y);
            y += 50;
            e.Graphics.DrawString("Printed Date: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm"), subHeaderFont, Brushes.Black, 50, y);
            y += 40;
            e.Graphics.DrawString("ID", subHeaderFont, Brushes.Blue, 30, y);
            e.Graphics.DrawString("Member ID", subHeaderFont, Brushes.Blue, 60, y);
            e.Graphics.DrawString("Book Name", subHeaderFont, Brushes.Blue, 170, y);
            e.Graphics.DrawString("Book Qty", subHeaderFont, Brushes.Blue, 300, y);
            e.Graphics.DrawString("Return Date", subHeaderFont, Brushes.Blue, 450, y);
            e.Graphics.DrawString("Days", subHeaderFont, Brushes.Blue,650, y);
            e.Graphics.DrawString("Penalty", subHeaderFont, Brushes.Blue, 750, y);
            y += 20;
            e.Graphics.DrawLine(Pens.Black, 30, y, 750, y);
            y += 10;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    e.Graphics.DrawString(row.Cells[0].Value?.ToString(),  subHeaderFont, Brushes.Black, 30, y);
                    e.Graphics.DrawString(row.Cells[1].Value?.ToString(),  subHeaderFont, Brushes.Black, 60, y);
                    e.Graphics.DrawString(row.Cells[2].Value?.ToString(),  subHeaderFont, Brushes.Black, 170, y);
                    e.Graphics.DrawString(row.Cells[3].Value?.ToString(),  subHeaderFont, Brushes.Black, 300, y);
                    e.Graphics.DrawString(row.Cells[4].Value?.ToString(),  subHeaderFont, Brushes.Black, 450, y); 
                    e.Graphics.DrawString(row.Cells[5].Value?.ToString(),  subHeaderFont, Brushes.Black, 650, y);
                    e.Graphics.DrawString(row.Cells[6].Value?.ToString(), subHeaderFont, Brushes.Black, 750, y);
                    y += 25;

                }
            }
            int bottomY = 1000;
            e.Graphics.DrawLine(Pens.Black, 50, bottomY, 750, bottomY);
            e.Graphics.DrawString("Thank you for using our Library Service!", subHeaderFont, Brushes.Black, 250, bottomY + 20);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}