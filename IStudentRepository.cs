using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryDesginPattren
{
    internal interface IStudentRepository
    {
        StudentModel GetStudentById(int studentId);
        List<StudentModel> GetAllStudents();
    }
}
