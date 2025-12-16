using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    interface Main 
    {
        void signupbutt();
        void signinbutt();
    }
    internal class form1Class1:Main
    {
        public void signupbutt() 
        {
           
            Form3 form3 = new Form3();
            form3.Show();
        }
        public void signinbutt() 
        {
            Form2 form2 = new Form2();
            form2.Show();
        }
    }
}
