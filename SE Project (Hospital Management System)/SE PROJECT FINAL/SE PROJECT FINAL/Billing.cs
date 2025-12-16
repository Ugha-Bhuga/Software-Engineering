using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public class Billing
    {
        public string patientid;
        public Billing(string id)
        {
            this.patientid = id;

        }
        public string getid()
        {
            return patientid;
        }
    }
    public class Bill
    {
        public string docid;
       
        Patient p1 = new Patient("xyz");
        public Bill(string di)
        {
            this.docid = di;
        }
        public string getbillpaanddocid()
        {
            return " Bill  of patient" + p1.getid() + "with doctor" + docid + "is";
        }

    }
}
