using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public class Hms
    {
        public string name  { get; set; }
        public string id { get; set; }
        public string affiliation { get; set; }

        public Hms(string n,string i,string a) 
        {
            this.name = n;
            this.id = i;
            this.affiliation = a;

        }
        public string getname() 
        {
            return name;
        }
        public string getid() 
        {
            return id;
        }
        public string Affiliation()
        {
            return  affiliation;
        }

    }
    public class User 
    {
        public string name;
        public User(string n) 

        {
            this.name = n;

        }
        public string getinfo(Hms h)
        {
            return "welcom MR," + name + "congratulation Your Account is created on our " + h.name + " our hms registration cade is" + h.id + "And it is" + h.affiliation;
        }

    }
}
