using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace orokles
{
    public class Vehicle
    { 
            public string brand { get; set; }
            public int speed { get; set; }
        
    }

    public class Auto : Vehicle
    {
        public int DoorNumber { get; set; }
        public bool SpeedingFine()
        {
            return speed > 50 ? true : false;
            
        }

    }
}
