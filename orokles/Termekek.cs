using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orokles
{
    public class Termekek
    {
        protected string name {  get; set; }
        private int ar {  get; set; }
        
        public Termekek(string  name, int ar)
        {
            this.name = name;
            this.ar = ar;
        }
        public int GetAr()
        {
            return ar;
        }
        public double AkciosAr(double szazalek)
        {
          return  (100 - szazalek) / 100 * GetAr();
        }


    }
    public class MuszakiCikk : Termekek
    {
        public int garanciaEv { get; set; }


        public MuszakiCikk(string name, int ar, int garanciaEv) :base(name, ar)
        {
            this.garanciaEv = garanciaEv;
        }

        public int Garancialejarta(int aktualisEv)
        {
            return aktualisEv += garanciaEv;
        }

    }
}
