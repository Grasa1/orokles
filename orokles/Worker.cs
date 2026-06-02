using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace orokles
{
    public class Worker
    {
        protected string name {  get; set; }
        private int salary { get; set; }
        public Worker(string name, int salary)
        {
            this.name = name;
            this.salary = salary;
        }
        public int GetSalary()
        {
            return salary;
        }
        public void RaiseSalary(int plus)
        {
            salary += plus;
        }
    }
    public class Teacher : Worker
    {
        public string subject { get; set; }
        public Teacher(string name, int salary, string subject): base(name, salary)
        {
            this.subject = subject;
        }
        public string Introduction()
        {
            return $"{name} vagyok és {subject} tanítok";
        }

    }
}
