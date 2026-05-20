using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__6_dz
{
    internal class Student
    {
        public int id {  get; }

        private string name;
        public string Name
        {
            get { return name; }
            set { if(name != null) { name = value; } }
        }

        private double gpa;
        public double Gpa
        {
            get { return gpa; }
            set
            {
                if(gpa > 0.0 && gpa < 5.0) { gpa = value; }
            }
        }

        public Student(int id, string name, double gpa)
        {
            this.id = id;
            this.name = name;
            this.gpa = gpa;
        }
    }
}