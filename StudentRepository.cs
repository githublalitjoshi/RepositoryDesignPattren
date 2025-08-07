using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryDesginPattren
{
    class StudentRepository : IStudentRepository
    {
        public List<StudentModel> GetAllStudents()
        {
            return new List<StudentModel>
             {
                 new StudentModel { studentId = 1, studentName = "lalit Joshi" },
                 new StudentModel { studentId = 2, studentName = "Sunaina Sharma" },
                  new StudentModel { studentId = 3, studentName = "Reeva Sharma" },
                   new StudentModel { studentId = 4, studentName = "prisha Sharma" }
             };
        }

        public StudentModel GetStudentById(int studentId)
        {
            return new StudentModel { studentId = 5, studentName = "Prisha" };
        }
    }
}
