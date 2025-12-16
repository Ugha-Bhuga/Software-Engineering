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
using Microsoft.Identity.Client;

namespace PROJECT
{
    
    public partial class Form3 : Form
        
    {
       
        string ep = "(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|\"(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21\\x23-\\x5b\\x5d-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])*\")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\\x01-\\x08\\x0b\\x0c\\x0e-\\x1f\\x21-\\x5a\\x53-\\x7f]|\\\\[\\x01-\\x09\\x0b\\x0c\\x0e-\\x7f])+)\\])";
        string pass = "^(?!.*[#!])(?=.*[A-Z])(?=.*[0-9]).{9,}$";
        string gender;
        public Form3()
        {
            InitializeComponent();
            textBox6.PasswordChar = '*';
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        private void button2_Click(object sender, EventArgs e)
        {
            Hms h1 = new Hms("HMS","895670","Under affilation process");
            User u1 = new User(textBox1.Text);
           string mess= u1.getinfo(h1);

            try
            {
                 string name = textBox1.Text;

                string adress = textBox5.Text;
                string email = textBox3.Text;
                string pass = textBox6.Text;
                bool male = radioButton1.Checked;
                bool female = radioButton2.Checked;
                if (errorProvider1.GetError(textBox1) != "" || errorProvider2.GetError(textBox4) != "" || errorProvider3.GetError(textBox2) != "" || errorProvider4.GetError(textBox5) != "" || errorProvider5.GetError(textBox3) != "" || errorProvider6.GetError(textBox6) != "")
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }

                else
                {

                    if (radioButton1.Checked)
                    {
                        gender = "Male";
                    }
                    else if (radioButton2.Checked)
                    {
                        gender = "Female";
                    }
                    con.Open();
                    string query = "Insert into UserAccntch24(firstname,age,adress,email,pass,phoneno,gender) values (@firstname,@age,@adress,@email,@pass,@phoneno,@gender)";
                    SqlCommand cmd = new SqlCommand(query, con);


                    cmd.Parameters.AddWithValue("@firstname", textBox1.Text);
                    cmd.Parameters.AddWithValue("@age", int.Parse(textBox4.Text));
                    cmd.Parameters.AddWithValue("@adress", textBox5.Text);

                    cmd.Parameters.AddWithValue("@email", textBox3.Text);
                    cmd.Parameters.AddWithValue("@pass", textBox6.Text);
                    cmd.Parameters.AddWithValue("@phoneno", textBox2.Text);
                    cmd.Parameters.AddWithValue("@gender", gender);

                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a > 0)
                    {
                        MessageBox.Show(mess);
                        this.Hide();
                        Form1 form1 = new Form1();
                        form1.Show();
                    }
                    else
                    {
                        MessageBox.Show("OOPs! failed to signup");
                    }
                }
            }
            catch 
            {
                MessageBox.Show("You dealt with the app wrongly many times please try again later !");
            }
            



        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox1.Text) == true)
            {
                textBox1.Focus();
                errorProvider1.SetError(this.textBox1, "This Field is required");
            }

            else if ((textBox1.Text.Contains("arsgetdffjkyrufjkguirryvjgkljpjkghdgs")))
            {
                errorProvider1.SetError(this.textBox1, "This Field is required");
            }
            else
            {
                errorProvider1.Clear();
            }

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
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
            }
            else if (ch == 32)
            {
                e.Handled = false;
            }

            else
            {
                errorProvider1.SetError(this.textBox1, "Invalid Name");
            }

        }
        private void textBox4_Leave(object sender, EventArgs e)
        {
            int a = int.Parse(textBox4.Text);
            if (String.IsNullOrEmpty(textBox4.Text) == true)
            {
                textBox4.Focus();
                errorProvider2.SetError(this.textBox4, "This Field is required");
            }
            else
            {
                errorProvider2.Clear();
            }
            if (a == 0)
            {
                errorProvider2.SetError(this.textBox4, "Invalid Age");
            }

            else if (a > 149)
            {
                errorProvider2.SetError(this.textBox4, "Invalid Age");
            }
            else
            {
                errorProvider2.Clear();
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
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
            //else if (int.Parse(textBox4.Text) == 0)
            //{
            //    MessageBox.Show("Invalid Age");
            //}
            //else if (int.Parse(textBox4.Text) > 149)
            //{
            //    MessageBox.Show("Invalid Age");
            //}
            else
            {
                errorProvider2.SetError(this.textBox4, "Age should be in digit");

            }


        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            int a = textBox2.Text.Length;
            if (String.IsNullOrEmpty(textBox2.Text) == true)
            {
                textBox2.Focus();
                errorProvider3.SetError(this.textBox2, "This field is required");
            }
            else
            {
                errorProvider3.SetError(this.textBox2, "Invalid!,Contact number must starts with 03 or 012");

            }
            //if (a != 11)
            //{
            //    errorProvider3.SetError(this.textBox2, "Contact number must be of 11 digits");

            //}
            //else
            //{
            //    errorProvider3.Clear();
            //}
            if (textBox2.Text.StartsWith("03") || textBox2.Text.StartsWith("021") )

            {
                errorProvider3.Clear();
            }
            else
            {
                errorProvider3.SetError(this.textBox2, "Invalid!,Contact number must starts with 03 or 012 and lenght should be 11 digit");

            }
            if ( textBox2.Text.Length != 11)
            {
                errorProvider3.SetError(this.textBox2, "Invalid!,Contact number must starts with 03 or 012 and lenght should be 11 digit");
            }
            else
            {
                errorProvider3.Clear();
            }


        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsDigit(ch) == true)
            {
                e.Handled = false;
                errorProvider3.Clear();
            }
            else if (ch == 8)
            {
                e.Handled = false;
                errorProvider3.Clear();
            }
            else
            {
                errorProvider3.SetError(this.textBox2, "Invalid Contact number must consist ogf digits");
            }

        }

        private void textBox5_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox5.Text) == true)
            {
                textBox5.Focus();
                errorProvider4.SetError(this.textBox5, "This field is Required");
            }
            else
            {
                errorProvider5.Clear();
            }



        }
        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            //if (textBox5.Text.Contains("arsgetdffjkyrufjkguirryvjgkljpjkghdgs"))
            //{
            //    MessageBox.Show("Not acceptable");
            ////}
            //if (ch == 8)
            //{
            //    e.Handled = false;
            //   errorProvider4.Clear();
            //}
            //else
            //{
            //    errorProvider4.SetError(this.textBox5, "Invalid adress");
            //}

        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox3.Text) == true)
            {
                textBox3.Focus();
                errorProvider5.SetError(this.textBox3, "This field is Required");
            }


            else
            {
                errorProvider5.Clear();
            }


            if (textBox3.Text.Contains("@gmail.com") || textBox3.Text.Contains("@hotmail.com") || textBox3.Text.Contains("@yahoo.com") || textBox3.Text.Contains("@outlook.com") || textBox3.Text.Contains("@gmail.com"))
            {
                errorProvider5.Clear();
            }

            else
            {
                textBox3.Focus();
                errorProvider5.SetError(this.textBox3, "Invalid Email");
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            //if (textBox3.Text.Contains("@gmail.com") || textBox3.Text.Contains("@hotmail.com") || textBox3.Text.Contains("@yahoo.com") || textBox3.Text.Contains("@outlook.com") || textBox3.Text.Contains("@gmail.com"))
            //{

            //}
            if (ch == 8)
            {
                e.Handled = false;
                errorProvider5.Clear();
            }
            else
            {
                textBox3.Focus();
                errorProvider5.SetError(this.textBox3, "Invalid Email");

            }




        }

        private void textBox6_Leave(object sender, EventArgs e)
        {
            int a = textBox6.Text.Length;
            if (String.IsNullOrEmpty(textBox6.Text) == true)
            {
                textBox6.Focus();
                errorProvider6.SetError(this.textBox6, "This field is Required");
            }


            else
            {
                errorProvider6.Clear();
            }

            //if ((textBox6.Text.Contains("1") || textBox6.Text.Contains("2") || textBox6.Text.Contains("3") || textBox6.Text.Contains("4") || textBox6.Text.Contains("5") || textBox6.Text.Contains("6") || textBox6.Text.Contains("7") || textBox6.Text.Contains("8") || textBox6.Text.Contains("9") || textBox6.Text.Contains("0")) & (textBox6.Text.Contains("!") || textBox6.Text.Contains("@") || textBox6.Text.Contains("#") || textBox6.Text.Contains("$") || textBox6.Text.Contains("%") || textBox6.Text.Contains("^") || textBox6.Text.Contains("&") || textBox6.Text.Contains("*")))
            //{
            //    errorProvider6.Clear();
            //}

            //else
            //{
            //    textBox6.Focus();
            //    errorProvider6.SetError(this.textBox6, "oop your password is too weak");
            //}
            //if (a <= 8)
            //{
            //    errorProvider6.Clear();

            //}
            //else
            //{
            //    errorProvider6.SetError(this.textBox2, "Password should not exceed from 8 Characters");

            //}
            //if (checkBox1.Checked == true)
            //{
            //    textBox6.UseSystemPasswordChar = false;
            //}
            //else if (checkBox1.Checked == false)

            //{
            //    textBox6.UseSystemPasswordChar = true;
            //}
            if (checkBox1.Checked)
            {
                textBox6.UseSystemPasswordChar = true;

            }
            else
            {
                textBox6.UseSystemPasswordChar = false;
            }


        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            //if ((textBox6.Text.Contains("1") || textBox6.Text.Contains("2") || textBox6.Text.Contains("3") || textBox6.Text.Contains("1") || textBox6.Text.Contains("4") || (textBox6.Text.Contains("1") || textBox6.Text.Contains("5") || textBox6.Text.Contains("6") || textBox6.Text.Contains("7") || textBox6.Text.Contains("8") || textBox6.Text.Contains("9") || textBox6.Text.Contains("0"))) && (textBox6.Text.Contains("!") || textBox6.Text.Contains("@") || textBox6.Text.Contains("#") || textBox6.Text.Contains("$") || textBox6.Text.Contains("%") || textBox6.Text.Contains("^") || textBox6.Text.Contains("&") || textBox6.Text.Contains("*") || textBox6.Text.Contains("(") || textBox6.Text.Contains(")")))
            //{

            //}
            if (ch == 8)
            {
                e.Handled = false;
                errorProvider6.Clear();
            }
            else
            {
                textBox6.Focus();
                errorProvider6.SetError(this.textBox6, "oops ! your password is too weak");
            }
            


        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (checkBox1.Checked == true)
            //{
            //    textBox6.UseSystemPasswordChar = false;
            //}
            //else if (checkBox1.Checked == false)

            //{
            //    textBox6.UseSystemPasswordChar = true;
            //}
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox6.PasswordChar = (char)0;

            }
            else
            {
                textBox6.PasswordChar = '*';
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
