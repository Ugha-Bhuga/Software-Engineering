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
    interface getinto 
    {
        void signin();
    }
    
    internal class Signin:getinto
    {
        string email;
        string password;
        public Signin(string n,string pass)
        { 
           this. email = n;
            this.password = pass;
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-HO32LJM\\SQLEXPRESS;Initial Catalog=HMS1;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        public void signin() 
        {
            con.Open();
            string query = "select userid from UserAccntch24 where email ='" + email + "' And pass='" + password + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@pass", password);
            int a = cmd.ExecuteNonQuery();
            con.Close ();
        }
        public void next() 
        {
            Form4 form4 = new Form4();
            form4.Show();
        }

    }

    }
