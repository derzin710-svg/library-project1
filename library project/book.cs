using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace library_project
{
    public partial class book : Form
    {
        public book()
        {
            InitializeComponent();
            category();
            author();
            publisher();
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
            sql = "select b.id,b.bname,c.catname,a.name,p.name,b.contents,b.page,b.edition from book b JOIN category c ON b.cat_id = c.id JOIN author a On b.author_id = a.id JOIN publisher p ON b.p_id = p.id";
            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();
            while (dr.Read())
            {
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3], dr[4], dr[5], dr[6], dr[7]);
            }
            dr.Close();
            con.Close();
        }
        public void getid(string id)
        {
            sql = "select * from book where id = '" + id + "'";
            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtname.Text = dr[1].ToString();
                txtcategory.SelectedValue = dr[2].ToString();
                txtauthor.SelectedValue = dr[3].ToString();
                txtpublisher.SelectedValue = dr[4].ToString();
                txtcontents.Text = dr[5].ToString();
                txtpages.Text = dr[6].ToString();
                txtedition.Text = dr[7].ToString();
            }
            con.Close();
        }
        public void category()
        {
            string query = "select * from category";
            cmd = new SqlCommand(query, con);
            con.Open();
            DataSet ds = new DataSet();
            da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            txtcategory.DataSource = ds.Tables[0];
            txtcategory.DisplayMember = "catname";
            txtcategory.ValueMember = "id";
            con.Close();
        }
        public void author()
        {
            string query = "select * from author";
            cmd = new SqlCommand(query, con);
            con.Open();
            DataSet ds = new DataSet();
            da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            txtauthor.DataSource = ds.Tables[0];
            txtauthor.DisplayMember = "name";
            txtauthor.ValueMember = "id";
            con.Close();
        }
        public void publisher()
        {
            string query = "select * from publisher";
            cmd = new SqlCommand(query, con);
            con.Open();
            DataSet ds = new DataSet();
            da = new SqlDataAdapter(cmd);
            da.Fill(ds);
            txtpublisher.DataSource = ds.Tables[0];
            txtpublisher.DisplayMember = "name";
            txtpublisher.ValueMember = "id";
            con.Close();



        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string bname = txtname.Text;
            string category = txtcategory.SelectedValue.ToString();
            string author = txtauthor.SelectedValue.ToString();
            string publisher = txtpublisher.SelectedValue.ToString();
            string contents = txtcontents.Text;
            string pages = txtpages.Text;
            string edition = txtedition.Text;
            if (Mode == true)
            {
                sql = "insert into book(bname,cat_id,author_id,p_id,contents,page,edition)values(@bname,@cat_id,@author_id,@p_id,@contents,@page,@edition)";
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@bname", bname);
                cmd.Parameters.AddWithValue("@cat_id", category);
                cmd.Parameters.AddWithValue("@author_id", author);
                cmd.Parameters.AddWithValue("@p_id", publisher);
                cmd.Parameters.AddWithValue("@contents", contents);
                cmd.Parameters.AddWithValue("@page", pages);
                cmd.Parameters.AddWithValue("@edition", edition);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book created !!!");

                load();
            }
            else
            {
                id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                SqlCommand cmd = new SqlCommand("update book set bname=@bname, category=@cat_id, author=@author_id, publisher=@p_id, contents=@contents, pages=@page, edition=@edition where id=@id", con);

                //cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@bname", bname);
                cmd.Parameters.AddWithValue("@cat_id", category);
                cmd.Parameters.AddWithValue("@author_id", author);
                cmd.Parameters.AddWithValue("@p_id", publisher);
                cmd.Parameters.AddWithValue("@contents", contents);
                cmd.Parameters.AddWithValue("@page", pages);
                cmd.Parameters.AddWithValue("@edition", edition);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book Updated!!!");

                load();
                Mode = true;
            }
            txtname.Focus();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; 

            id = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString(); 
            if (dataGridView1.Columns[e.ColumnIndex].Name == "edit")
            {
                Mode = false;
                getid(id);
            }          
            else if (dataGridView1.Columns[e.ColumnIndex].Name == "delete")
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to delete this book?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    try
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM book WHERE id=@id", con);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        con.Close();
                        MessageBox.Show("Book deleted successfully!");
                        load(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                        if (con.State == ConnectionState.Open)
                            con.Close();
                    }
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dr = MessageBox.Show("Are you sure you want to delete all books and reset IDs?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.Yes)
                {
                    con.Open();                
                    SqlCommand cmdDelete = new SqlCommand("DELETE FROM book", con);
                    cmdDelete.ExecuteNonQuery();
                    SqlCommand cmdReset = new SqlCommand("DBCC CHECKIDENT ('book', RESEED, 0)", con);
                    cmdReset.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("All books deleted and IDs reset to 1!");
                    load(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

     
    }
}
