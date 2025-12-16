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
using System.Data.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PROJECT
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            int a = textBox1.Text.Length;
            //if (String.IsNullOrEmpty(textBox1.Text) == true)
            //{
            //    textBox2.Focus();
            //    errorProvider1.SetError(this.textBox1, "This field is required");
            //}
            if (a <= 6)
            {
                errorProvider1.Clear();

            }
            else
            {

                errorProvider1.SetError(this.textBox1, " patient's Id must be of maximum 6 digits");
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsDigit(ch) == true)
            {
                e.Handled = false;
                errorProvider1.Clear();
            }
            else if (ch == 8)
            {
                e.Handled = false;
                errorProvider1.Clear();
            }
            else
            {
                errorProvider1.SetError(this.textBox1, "Invalid patient's Id! Id  must consist of digits");
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {

            //if (String.IsNullOrEmpty(textBox2.Text) == true)
            //{
            //    textBox1.Focus();
            //    errorProvider2.SetError(this.textBox2, "This Field is required");
            //}
            if ((textBox2.Text.Contains("arsgetdffjkyrufjkguirryvjgkljpjkghdgs")))
            {
                errorProvider2.SetError(this.textBox2, "Invalid Query");
            }
            else
            {
                errorProvider2.Clear();
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsLetter(ch) == true)
            {
                e.Handled = false;

            }
            //else if ((textBox1.Text.Contains("arsgetdffjkyrufjkguirryvjgkljpjkghdgs")))
            //{
            //    MessageBox.Show("Invalid Name");
            //}

            else if (ch == 8)
            {
                e.Handled = false;
                errorProvider2.Clear();
            }
            else if (ch == 32)
            {
                e.Handled = false;
                errorProvider2.Clear();
            }

            else
            {
                errorProvider2.SetError(this.textBox2, "Invalid Query");
            }
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        private void button6_Click(object sender, EventArgs e)
        {
            Hmsaggregation has = new Hmsaggregation("HMS", "895670", "Under affilation process");
            Supportcenter su = new Supportcenter(textBox1.Text,has);
            string supp = su.getinfo();
            try
            {
                int userid = int.Parse(textBox1.Text);
                string query = textBox2.Text;
                con.Open();
                string query1 = "Insert into patientsupportch13 (userid,query) values(@userid,@query)";
                SqlCommand cmd = new SqlCommand(query1, con);

                cmd.Parameters.AddWithValue("@userid", int.Parse(textBox1.Text));
                cmd.Parameters.AddWithValue("@query", textBox2.Text);
                int a = cmd.ExecuteNonQuery();
                con.Close();
                if (a > 0)
                {
                    MessageBox.Show( supp +"and our team contact you soon! Thankyou for your suggestions we will try to implement them.");


                }
                else
                {
                    MessageBox.Show("OOPs! failed to generate query");
                }
            }
            catch {
                MessageBox.Show("You deals with app wrongly many times pease try again latter !");
            }

        }
    }
}
