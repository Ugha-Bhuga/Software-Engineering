using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT
{
    public  class GetId
    {
       

        public virtual string displayinfo()
        {
            return "id";

        }
    }
    public class Polymorphismgetid : GetId
    {
        
        public override string displayinfo()
        {
            return "Please must remeber your id";

        }
    }

}
