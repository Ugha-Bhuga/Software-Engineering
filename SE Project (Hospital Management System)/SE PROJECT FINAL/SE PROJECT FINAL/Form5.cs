using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace PROJECT
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 form4 = new Form4();
            form4.Show();
        }

        public void comb()
        {

        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            
            string query = "select * from DoctorsInfoch2";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dataTable = new DataTable();
            sda.Fill(dataTable);

            dataGridView1.DataSource = dataTable;
            con.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Showandgen sh1 = new Showandgen();
            string ty=sh1.show();
            int b = sh1.generateinfo();
            try
            {
                con.Open();
                string query1 = "exec insertion";
                SqlCommand cmd = new SqlCommand(query1, con);
                int a = cmd.ExecuteNonQuery();
                con.Close();
                if (a > 0)
                {
                    MessageBox.Show("Data is generation is completed successfully plz click on show button to check datails from our "+ty+"we have information of  more then"+b+"doctors");
                }
                else
                {
                    MessageBox.Show("Data generation is failed");
                }
            }
            catch 
            {
                MessageBox.Show("You deals with app wrongly many times pease try again latter !");
            }

        }
    }
}
