using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace л_дз3
{
    internal class Institut
    {
        public string Faculty { get; set; }
       
        public List<Course> Courses { get; set; } = new List<Course>();
    }

    public class Course
    {
        public int Number { get; set; }
        public List<Group> Groups { get; set; } = new List<Group>();
    }

    public class Group
    {
        public string Name { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();
        
        public double AverageMark
        {
            get 
            {
                if (Students == null) return 0;
                return Students.Average(s => s.AverageMark);
            }
        }
    }
    public class Student
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public double AverageMark { get; set; }
        public bool Excellent => AverageMark >= 4.5;

    }
}
