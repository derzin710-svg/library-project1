using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace library_project
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 category = new Form1();
            category.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            author a = new author();
            a.Show();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            lendbook l = new lendbook();
            l.Show();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            publisher p = new publisher();
            p.Show();
        }
        private void button3_Click_1(object sender, EventArgs e)
        {
            book b = new book();
            b.Show();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            returnbook r = new returnbook();
            r.Show();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            member m = new member();
            m.Show();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
