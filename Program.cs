using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryDesginPattren
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Repository Design Pattren");
            StudentRepository studentRepo = new StudentRepository();
            StudentModel student = studentRepo.GetStudentById(1);
            List<StudentModel> studentList = studentRepo.GetAllStudents();
            Console.WriteLine("Display Favourite student name = " + student.studentName);
            Console.WriteLine("Display top student name from list= " + studentList[0].studentName);
            Console.ReadLine();
        }
    }
}
