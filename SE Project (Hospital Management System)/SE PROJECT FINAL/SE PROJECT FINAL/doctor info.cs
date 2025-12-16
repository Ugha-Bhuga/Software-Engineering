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
    public abstract class doctor_info
    {
        public abstract string  show();
        public abstract int generateinfo();
    }

    public class Showandgen:doctor_info
    {
       
        public override string show() 
        {
            string proj = "HMS";
            return proj;

            
        }
        public override int generateinfo()
        {
            int noofdoc  = 300;
            return noofdoc;


        }

    }
}
