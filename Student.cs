using System;

namespace Assignemt_4._3
{
    public class Student : IComparable<Student>
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal GPA { get; set; }

        public int CompareTo(Student other)
        {
            return other == null ? -1 : other.GPA.CompareTo(GPA);
        }
    }
}
