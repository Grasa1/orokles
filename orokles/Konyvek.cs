using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orokles
{
    public class Konyvek
    {
        protected string cim { get; set; }
        public int oldalszam { get; set; }

        public Konyvek(string cim, int oldalszam)
        {
            this.cim = cim;
            this.oldalszam = oldalszam;
        }
        public int GetOldalszam()
        {
            return oldalszam;
        }
    }
        public class Regeny : Konyvek
    {
        public string mufaj { get; set; }

        public Regeny(string cim, int oldalszam): base(cim, oldalszam)
        {
            this.mufaj = mufaj;
        }
        public bool HosszukonyvE()
        {
            return GetOldalszam() > 300 ? true : false;
        }

    }
    
}
