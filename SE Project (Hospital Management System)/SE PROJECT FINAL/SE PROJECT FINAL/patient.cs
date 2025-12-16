using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public  class Patient
    {
        public string patientid;
        public Patient(string id) 
        {
            this.patientid = id;

        }
        public string getid() 
        {
            return patientid;
        }
    }
    public class Appointment
    {
        public string docid;

        Patient p1 = new Patient("xyz");
        public Appointment(string di) 
        {
            this.docid = di;
        }
        public string getpaanddocid() 
        {
            return " Appointment  of patient" + p1.getid() + "with doctor" + docid + "is";
        }
      
    }
}
