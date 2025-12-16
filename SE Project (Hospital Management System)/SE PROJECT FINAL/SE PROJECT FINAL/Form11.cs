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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
namespace PROJECT
{
    public partial class Form11 : Form
    {


        public Form11()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        private void button1_Click(object sender, EventArgs e)

        {
            Polymorphismgetid gt1 = new Polymorphismgetid();
            string gttt=gt1.displayinfo();
            string @mail, @pass;


            if (errorProvider1.GetError(textBox1) != "" || errorProvider2.GetError(textBox2) != "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }
            else
            {
                con.Open();



                string query1 = "select userid from UserAccntch24 where email ='" + textBox1.Text + "' And pass='" + textBox2.Text+"'";


                SqlDataAdapter sda = new SqlDataAdapter(query1, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
                con.Close();
                if (dt.Rows.Count > 0)

                {
                    MessageBox.Show(gttt);

                }
                else
                {
                    MessageBox.Show("Invalid credentials");
                }
            }


        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox1.Text) == true)
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "This field is Required");
            }
            else
            {
                errorProvider1.Clear();
            }
            if (textBox1.Text.Contains("@gmail.com") || textBox1.Text.Contains("@hotmail.com") || textBox1.Text.Contains("@yahoo.com") || textBox1.Text.Contains("@outlook.com") || textBox1.Text.Contains("@gmail.com"))
            {
                errorProvider1.Clear();
            }
            else
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "Invalid Email");
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            //if (textBox3.Text.Contains("@gmail.com") || textBox3.Text.Contains("@hotmail.com") || textBox3.Text.Contains("@yahoo.com") || textBox3.Text.Contains("@outlook.com") || textBox3.Text.Contains("@gmail.com"))
            //{

            //}
            if (ch == 8)
            {
                e.Handled = false;
                errorProvider1.Clear();
            }
            else
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "Invalid Email");

            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            int a = textBox2.Text.Length;
            if (String.IsNullOrEmpty(textBox2.Text) == true)
            {
                textBox2.Focus();
                errorProvider2.SetError(this.textBox2, "This field is Required");
            }


            else
            {
                errorProvider2.Clear();
            }

            //if ((textBox2.Text.Contains("1") || textBox2.Text.Contains("2") || textBox2.Text.Contains("3") || textBox2.Text.Contains("4") || textBox2.Text.Contains("5") || textBox2.Text.Contains("6") || textBox2.Text.Contains("7") || textBox2.Text.Contains("8") || textBox2.Text.Contains("9") || textBox2.Text.Contains("0")) & (textBox2.Text.Contains("!") || textBox2.Text.Contains("@") || textBox2.Text.Contains("#") || textBox2.Text.Contains("$") || textBox2.Text.Contains("%") || textBox2.Text.Contains("^") || textBox2.Text.Contains("&") || textBox2.Text.Contains("*")))
            //{
            //    errorProvider2.Clear();
            //}

            //else
            //{
            //    textBox2.Focus();
            //    errorProvider2.SetError(this.textBox2, "oop your password is too weak");
            //}
            if (a <= 8)
            {
                errorProvider2.Clear();

            }
            else
            {
                errorProvider2.SetError(this.textBox2, "Password should not exceed from 8 Characters");

            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            //if ((textBox6.Text.Contains("1") || textBox6.Text.Contains("2") || textBox6.Text.Contains("3") || textBox6.Text.Contains("1") || textBox6.Text.Contains("4") || (textBox6.Text.Contains("1") || textBox6.Text.Contains("5") || textBox6.Text.Contains("6") || textBox6.Text.Contains("7") || textBox6.Text.Contains("8") || textBox6.Text.Contains("9") || textBox6.Text.Contains("0"))) && (textBox6.Text.Contains("!") || textBox6.Text.Contains("@") || textBox6.Text.Contains("#") || textBox6.Text.Contains("$") || textBox6.Text.Contains("%") || textBox6.Text.Contains("^") || textBox6.Text.Contains("&") || textBox6.Text.Contains("*") || textBox6.Text.Contains("(") || textBox6.Text.Contains(")")))
            //{

            //}
            if (ch == 8)
            {
                e.Handled = false;
                errorProvider2.Clear();
            }
            else
            {
                textBox2.Focus();
                errorProvider2.SetError(this.textBox2, "oop your password is too weak");
            }
            //if (checkBox1.Checked == true)
            //{
            //    textBox6.UseSystemPasswordChar = false;
            //}
            //else if (checkBox1.Checked == false)

            //{
            //    textBox6.UseSystemPasswordChar = true;
            //}

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void Form11_Load(object sender, EventArgs e)
        {

        }
    }
}
