using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace systemConstru
{
    internal class Program
    {
        class student
        {
            string sname;
            int sid;
            int smarks;
            internal void display()
            {
                Console.WriteLine("Student Name: " + sname);
                Console.WriteLine("Student ID: " + sid);
                Console.WriteLine("Student Marks: " + smarks);
            }
        }
        static void Main(string[] args)
        {
            student s1 = new student();
            s1.display();
            Console.ReadLine();
        }
    }
}
