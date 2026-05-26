using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StaticConstructor
{
    class Student
    {
        int sid;
        string sname;
        static string college;

        public Student(int sid, string sname)
        {
            this.sid = sid;
            this.sname = sname;
        }
            static Student()
            {
                college = "JNTU";
            }
        public void StudentDisplay()
        {
            Console.WriteLine("Student id is " + sid);
            Console.WriteLine("Student name is " + sname);
        }
        public static void collegeDisplay()
        {
            Console.WriteLine("College name is " + college);
        }
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student obj = new Student(1, "ABC");
            obj.StudentDisplay();
            Student sobj = new Student(2, "XYZ");
            sobj.StudentDisplay();
            Student s = new Student(3, "JKL");
            s.StudentDisplay();
            Student.collegeDisplay();
        }
    }
}
