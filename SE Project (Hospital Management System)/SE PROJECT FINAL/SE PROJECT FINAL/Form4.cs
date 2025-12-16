using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.FileIO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PROJECT
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {



            Dashboard d1 = new Dashboard();
            d1.docinfo();

            this.Hide();


        }

        private void button3_Click(object sender, EventArgs e)
        {

            Dashboard d1 = new Dashboard();
            d1.appoint();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {

            Dashboard d1 = new Dashboard();
            d1.bill();
            this.Hide();

        }

        private void button5_Click(object sender, EventArgs e)
        {

            Dashboard d1 = new Dashboard();
            d1.phistory();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {

            Dashboard d1 = new Dashboard();
            d1.support();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
        
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
           
            Form10 form10 = new Form10();
            form10.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog da = new OpenFileDialog();
                if (da.ShowDialog() == DialogResult.OK)
                {
                    pictureBox2.Image = Image.FromFile(da.FileName);
                }
                else
                {
                    MessageBox.Show("Invalid Image");
                }
            }
            catch
            {
                MessageBox.Show("oops some thing went wrong");
            }
        }


        private void button10_Click(object sender, EventArgs e)
        {


        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Dashboard d1 = new Dashboard();
            d1.getid();

        }
    }
}
