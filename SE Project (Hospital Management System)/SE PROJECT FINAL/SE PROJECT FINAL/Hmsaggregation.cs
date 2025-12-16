using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public class Hmsaggregation
    {
        public string name { get; set; }
        public string id { get; set; }
        public string affiliation { get; set; }

        public Hmsaggregation(string n, string i, string a)
        {
            this.name = n;
            this.id = i;
            this.affiliation = a;

        }
       
        

    }
    public class Supportcenter
    {
        public string pid;
        Hmsaggregation ha;
        public Supportcenter(string i,Hmsaggregation ha)

        {
            this.pid = i;
            this.ha = ha;

        }
        public string getinfo()
        {
            return "Hey!patient with id " + pid + " your query has been  generated to" + ha.name + "Having registration code" +ha.id+" which is"+ha.affiliation;
        }

    }

}
