using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orokles
{
    public class Animal
    {
        public string name { get; set; }
        public int age { get; set; }

    }
    public class Dog : Animal
    {
        public string breed { get; set; }
        public void Kiirat()
        {
            Console.WriteLine($" A kutya Neve {name} \n Kora: {age} \n Fajtája: {breed}");
        }
    }

}
