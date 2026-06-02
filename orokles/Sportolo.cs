using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orokles
{
    public class Sportolo
    {
        public string name { get; set; }
        public int age { get; set; }
        private int pontszam { get; set; }


        public Sportolo(string name, int age, int pontszam)
        {
            this.name = name;
            this.age = age;
            this.pontszam = pontszam;
        }

        public int PontNovel(int plusz)
        {
            return pontszam += plusz;
        }
        public int GetPontszam()
        {
            return pontszam;
        }
    }
    public class Focista : Sportolo
    {
        public int golok { get; set; }
        public Focista(string name, int age, int pontszam, int golok) : base(name, age, pontszam)
        {
            this.golok = golok;
        }
        public void Golnovel()
        {
            golok++;
        }
        public int HanyPontKell1000Hez()
        {
            return 1000 - GetPontszam();
        }
    

        
    }
}
