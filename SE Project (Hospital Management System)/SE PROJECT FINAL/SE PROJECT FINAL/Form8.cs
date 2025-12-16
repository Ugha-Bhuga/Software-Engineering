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
    public partial class Form8 : Form
    {
        public Form8()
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
            //if (String.IsNullOrEmpty(textBox1.Text) == true)
            //{
            //    textBox1.Focus();
            //    errorProvider1.SetError(this.textBox1, "This Field is required");
            //}
            if ((textBox1.Text.Contains("arsgetdffjkyrufjkguirryvjgkljpjkghdgs")))
            {
                errorProvider1.SetError(this.textBox1, "Invalid First Name");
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
                errorProvider1.Clear();
            }
            else if (ch == 32)
            {
                e.Handled = false;
                errorProvider1.Clear();
            }

            else
            {
                errorProvider1.SetError(this.textBox1, "Invalid First Name");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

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
                errorProvider2.SetError(this.textBox2, "Invalid Last name");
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
                errorProvider2.SetError(this.textBox2, "Invalid lastName");
            }
        }

        private void textBox4_Leave(object sender, EventArgs e)
        {
            int a = int.Parse(textBox4.Text);
            //if (String.IsNullOrEmpty(textBox4.Text) == true)
            //{
            //    textBox4.Focus();
            //    errorProvider3.SetError(this.textBox4, "This Field is required");
            //}
            if (a == 0)
            {
                errorProvider3.SetError(this.textBox4, "Invalid Age");
            }

            else if (a > 149)
            {
                errorProvider3.SetError(this.textBox4, "Invalid Age");
            }
            else
            {
                errorProvider3.Clear();
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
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
                errorProvider3.SetError(this.textBox4, "age should be in digit");

            }
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            int a = int.Parse(textBox3.Text);
            //if (String.IsNullOrEmpty(textBox3.Text) == true)
            //{
            //    textBox3.Focus();
            //    errorProvider4.SetError(this.textBox3, "This Field is required");
            //}
            if (a == 0)
            {
                errorProvider4.SetError(this.textBox3, "Invalid Weight");
            }

            else if (a > 149)
            {
                errorProvider4.SetError(this.textBox3, "Invalid Wieght");
            }
            else
            {
                errorProvider4.Clear();
            }

        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsDigit(ch) == true)
            {
                e.Handled = false;

            }
            else if (ch == 8)
            {
                e.Handled = false;
                errorProvider4.Clear();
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
                errorProvider4.SetError(this.textBox3, "Weight should be in digit");

            }
        }

        private void textBox6_Leave(object sender, EventArgs e)
        {
            //if (String.IsNullOrEmpty(textBox1.Text) == true)
            //{
            //    textBox6.Focus();
            //    errorProvider5.SetError(this.textBox1, "This Field is required");
            //}
            if ((textBox6.Text.Contains("arsgetdffjkyrufjkguirryvjgkljpjkghdgs")))
            {
                errorProvider5.SetError(this.textBox6, "Invalid Disease type");
            }
            else
            {
                errorProvider5.Clear();
            }

        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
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
                errorProvider5.Clear();
            }
            else if (ch == 32)
            {
                e.Handled = false;
                errorProvider5.Clear();
            }

            else
            {
                errorProvider5.SetError(this.textBox6, "Invalid Disease type");
            }
        }

        private void textBox5_Leave(object sender, EventArgs e)
        {
            //if (String.IsNullOrEmpty(textBox5.Text) == true)
            //{
            //    textBox5.Focus();
            //    errorProvider6.SetError(this.textBox5, "This Field is required");
            //}
            //else
            //{
            //    errorProvider6.Clear();
            //}
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        private void button6_Click(object sender, EventArgs e)
        {
            PolymorphPatenthistory po1 = new PolymorphPatenthistory(textBox1.Text);
           string poly= po1.displayinfo();
            try
            {
                string patientfirstname = textBox1.Text;

                string patientlastname = textBox2.Text;
                int patienthage = int.Parse(textBox4.Text);
                int patientweight = int.Parse(textBox3.Text);
                string patientdisease = textBox6.Text;
                string patientdiseasetimeperiod = textBox5.Text;

                if (errorProvider1.GetError(textBox1) != "" || errorProvider2.GetError(textBox4) != "" || errorProvider3.GetError(textBox2) != "" || errorProvider4.GetError(textBox5) != "" || errorProvider5.GetError(textBox3) != "" || errorProvider6.GetError(textBox6) != "")
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }

                else
                {


                    con.Open();
                    string query = "Insert into PatientHistory2(patientfirstname ,patientlastname ,patienthage,patientweight,patientdisease,patientdiseasetimeperiod) values (@patientfirstname,@patientlastname,@patienthage,@patientweight,@patientdisease,@patientdiseasetimeperiod)";
                    string query2 = "select * from PatientHistory2 where patientfirstname='"+ textBox1.Text+"'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@patientfirstname", textBox1.Text);
                    cmd.Parameters.AddWithValue("@patientlastname", textBox2.Text);
                    cmd.Parameters.AddWithValue("@patienthage", int.Parse(textBox4.Text));

                    cmd.Parameters.AddWithValue("@patientweight", int.Parse(textBox3.Text));
                    cmd.Parameters.AddWithValue("@patientdisease", textBox6.Text);
                    cmd.Parameters.AddWithValue("@patientdiseasetimeperiod", textBox5.Text);


                    int a = cmd.ExecuteNonQuery();
                    con.Close();
                    if (a > 0)
                    {
                        MessageBox.Show(poly);
                        con.Open();

                        SqlDataAdapter sda = new SqlDataAdapter(query2, con);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        dataGridView1.DataSource = dt;
                        con.Close();

                    }
                    else
                    {
                        MessageBox.Show("OOPs! failed to signup");
                    }
                }


            }
            catch 
            {
                MessageBox.Show("You deals with app wrongly many times pease try again latter !");
            }
        }
    }
}
