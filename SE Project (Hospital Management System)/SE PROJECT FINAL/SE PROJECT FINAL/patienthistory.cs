using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public class Patienthistory
    {
       public string patientname;
       
        public virtual string displayinfo()
        {
            return patientname;
           
        }
    }
    public class  PolymorphPatenthistory: Patienthistory
    {
        public PolymorphPatenthistory(string name) 
        {
            this.patientname = name;
        }
        public override string displayinfo()
        {
            return "Mr"+patientname+ "Your Data has been generated and your file is created";
           
        }
    }
}
