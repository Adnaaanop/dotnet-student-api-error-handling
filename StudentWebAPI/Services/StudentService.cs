using StudentWebAPI.Interfaces;
using StudentWebAPI.Models;

namespace StudentWebAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> _students = new();
        private int _nextId = 1;

        public List<Student> GetAll()
        {
            return _students;
        }

        public Student GetById(int id)
        {
            return _students.FirstOrDefault(e=>e.Id==id);
        }

        public Student Add(Student student)
        {
            student.Id=_nextId++;
            _students.Add(student);
            return student;
        }


        public bool Update(int id, Student student)
        {
            var existing=_students.FirstOrDefault(e=>e.Id == id);
            if (existing==null)
            {
                return false;
            }
            existing.Name = student.Name;
            existing.Age = student.Age;
            existing.Email = student.Email;
            return true;
        } 

        public bool Delete(int id)
        {
            var deletable = _students.FirstOrDefault(e => e.Id == id);
            if (deletable==null)
            {
                return false ;
            }
            _students.Remove(deletable);
            return true;    
        }
    }
}
