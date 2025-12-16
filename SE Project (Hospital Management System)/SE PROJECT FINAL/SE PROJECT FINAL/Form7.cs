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

namespace PROJECT
{
    public partial class Form7 : Form
    {
        public Form7()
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
            int a = textBox2.Text.Length;
            //if (String.IsNullOrEmpty(textBox2.Text) == true)
            //{
            //    textBox2.Focus();
            //    errorProvider2.SetError(this.textBox2, "This field is required");
            //}
            if (a <= 6)
            {

                errorProvider2.Clear();
            }
            else
            {
                errorProvider2.SetError(this.textBox2, " Doctors's Id must be of maximum 6 digits");

            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {

            char ch = e.KeyChar;
            if (char.IsDigit(ch) == true)
            {
                e.Handled = false;
                errorProvider2.Clear();
            }
            else if (ch == 8)
            {
                e.Handled = false;
                errorProvider2.Clear();
            }
            else
            {
                errorProvider2.SetError(this.textBox2, "Invalid Doctor's Id! Id  must consist of digits");
            }
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                int @doctorid = int.Parse(textBox2.Text);
                int userid = int.Parse(textBox1.Text);
                con.Open();
                //string query = "select u.userid,u.firstname,u.phoneno,u.adress,u.email ,u.gender ,d.doctorid ,d.doctorName,d.fees from UserAccntch23 as u  inner join DoctorsInfoch2 as d on u.userid=userid And d.doctorid=doctorid"
                string query = "select fees from DoctorsInfoch2 where doctorid ='" + int.Parse(textBox2.Text) + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                //cmd.Parameters.AddWithValue("userid", int.Parse(textBox1.Text));
                //cmd.Parameters.AddWithValue("doctorid", int.Parse(textBox2.Text));
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dataGridView1.DataSource = dt;
                con.Close();
            }
            catch 
            {
                MessageBox.Show("You deals with app wrongly many times pease try again latter !");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Billing p2 = new Billing(textBox1.Text);
            Bill b2 = new Bill(textBox2.Text);
            string pd1 = b2.getbillpaanddocid();
            try
            {
                int @doctorid = int.Parse(textBox2.Text);
                int @useridid = int.Parse(textBox1.Text);
                con.Open();
                string query = "Insert into billingch13 values(@doctorid,@useridid) ";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@doctorid", int.Parse(textBox2.Text));
                cmd.Parameters.AddWithValue("@useridid", int.Parse(textBox1.Text));

                int a = cmd.ExecuteNonQuery();
                con.Close();
                if (a > 0)
                {
                    MessageBox.Show("Thankyou for choosing us! "+ pd1+" generated and saved successfully!");
                }
                else
                {
                    MessageBox.Show("oop their is semething wrong");
                }
            }
            catch 
            {
                MessageBox.Show("You deals with app wrongly many times pease try again latter !");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Billing p3 = new Billing(textBox1.Text);
            Bill b3 = new Bill(textBox2.Text);
            string pd2 = b3.getbillpaanddocid();
            try
            {
                //int @userid = int.Parse(textBox1.Text);
                //int @Uid = int.Parse(textBox2.Text);
                con.Open();
                string query = "delete  billingch13   where  doctorid='" + int.Parse(textBox2.Text) + "' And useridid='" + int.Parse(textBox1.Text) + "'";
                SqlCommand cmd = new SqlCommand(query, con);
                //cmd.Parameters.AddWithValue("@doctorid", int.Parse(textBox2.Text));
                //cmd.Parameters.AddWithValue("@useridid", int.Parse(textBox1.Text));

                int a = cmd.ExecuteNonQuery();
                con.Close();
                if (a > 0)
                {
                    MessageBox.Show(pd2+" is Deleted! if their is some issues to you REagaeding our services you can tell us through your query! ");
                }
                else
                {
                    MessageBox.Show("oop can't Delete plz visit Hospital");
                }
            }
            catch {
                MessageBox.Show("You deals with app wrongly many times pease try again latter !");
            }
        }
    }
}
