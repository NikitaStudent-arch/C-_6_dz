using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__6_dz
{
    internal class StudentGroup
    {
        private Student[] list;
        public string groupName { get; }
        public int maxCapacity { get; }

        private int count;
        public int Count { get { return count; } }

        public StudentGroup(string groupName, int maxCapacity)
        {
            this.groupName = groupName;
            this.maxCapacity = maxCapacity;
            list = new Student[maxCapacity];
            count = 0;
        }

        public Student this[int index]
        {
            get
            {
                if(index >= 0 && index < Count) { return list[index]; }
                else { throw new IndexOutOfRangeException(); }
            }
            set
            {
                if (index >= 0 && index < Count) { list[index] = value; }
                else { throw new IndexOutOfRangeException(); }
            }
        }

        public Student this[string name]
        {
            get
            {
                foreach(Student student in list)
                {
                    if(name == student.Name) return student;
                }
                return null;
            }
        }

        public void AddStudent(Student student)
        {
            if(Count < maxCapacity)
            {
                list[Count] = student;
                count++;
            }
            else { throw new InvalidOperationException(); }
        }
    }
}